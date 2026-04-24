using System;
using System.Security.Cryptography;
using System.Text;
using System.Runtime.Versioning;
using FacturacionDGII.Core.Interfaces;
using Microsoft.Extensions.Configuration;

namespace FacturacionDGII.Infrastructure.Services
{
    [SupportedOSPlatform("windows")]
    public sealed class CertificatePasswordProtector : ICertificatePasswordProtector
    {
        private const string CurrentUserPrefix = "enc-v1:";
        private const string LocalMachinePrefix = "enc-machine-v1:";
        private const string MasterKeyPrefix = "enc-master-v1:";
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("FacturacionDGII.CertificatePassword.v1");
        private readonly IConfiguration _configuration;

        public CertificatePasswordProtector(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Protect(string plainText)
        {
            if (string.IsNullOrWhiteSpace(plainText))
            {
                return string.Empty;
            }

            if (IsProtected(plainText))
            {
                return plainText;
            }

            string? masterKey = GetMasterKey();
            if (!string.IsNullOrWhiteSpace(masterKey))
            {
                return ProtectWithMasterKey(plainText, masterKey);
            }

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] protectedBytes = ProtectedData.Protect(plainBytes, Entropy, DataProtectionScope.LocalMachine);
            return LocalMachinePrefix + Convert.ToBase64String(protectedBytes);
        }

        public string? Unprotect(string? protectedValue)
        {
            if (string.IsNullOrWhiteSpace(protectedValue))
            {
                return protectedValue;
            }

            if (!IsProtected(protectedValue))
            {
                return protectedValue;
            }

            if (protectedValue.StartsWith(MasterKeyPrefix, StringComparison.Ordinal))
            {
                string? masterKey = GetMasterKey();
                if (string.IsNullOrWhiteSpace(masterKey))
                {
                    throw new InvalidOperationException(
                        "La clave maestra para proteger contrasenas de certificados no esta configurada.");
                }

                return UnprotectWithMasterKey(protectedValue, masterKey);
            }

            if (protectedValue.StartsWith(LocalMachinePrefix, StringComparison.Ordinal))
            {
                return UnprotectWithDpapi(protectedValue[LocalMachinePrefix.Length..], DataProtectionScope.LocalMachine);
            }

            if (protectedValue.StartsWith(CurrentUserPrefix, StringComparison.Ordinal))
            {
                return UnprotectWithDpapi(protectedValue[CurrentUserPrefix.Length..], DataProtectionScope.CurrentUser);
            }

            return protectedValue;
        }

        public bool IsProtected(string? value)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   (value.StartsWith(CurrentUserPrefix, StringComparison.Ordinal) ||
                    value.StartsWith(LocalMachinePrefix, StringComparison.Ordinal) ||
                    value.StartsWith(MasterKeyPrefix, StringComparison.Ordinal));
        }

        public bool NeedsReprotection(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return false;
            }

            string? masterKey = GetMasterKey();
            if (!string.IsNullOrWhiteSpace(masterKey))
            {
                return !value.StartsWith(MasterKeyPrefix, StringComparison.Ordinal);
            }

            return !value.StartsWith(LocalMachinePrefix, StringComparison.Ordinal);
        }

        private static string UnprotectWithDpapi(string payload, DataProtectionScope scope)
        {
            byte[] protectedBytes = Convert.FromBase64String(payload);
            byte[] plainBytes = ProtectedData.Unprotect(protectedBytes, Entropy, scope);
            return Encoding.UTF8.GetString(plainBytes);
        }

        private static string ProtectWithMasterKey(string plainText, string masterKey)
        {
            using Aes aes = Aes.Create();
            aes.Key = DeriveMasterKey(masterKey);
            aes.GenerateIV();

            using ICryptoTransform encryptor = aes.CreateEncryptor();
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

            byte[] payloadBytes = new byte[aes.IV.Length + cipherBytes.Length];
            Buffer.BlockCopy(aes.IV, 0, payloadBytes, 0, aes.IV.Length);
            Buffer.BlockCopy(cipherBytes, 0, payloadBytes, aes.IV.Length, cipherBytes.Length);
            return MasterKeyPrefix + Convert.ToBase64String(payloadBytes);
        }

        private static string UnprotectWithMasterKey(string protectedValue, string masterKey)
        {
            byte[] payloadBytes = Convert.FromBase64String(protectedValue[MasterKeyPrefix.Length..]);
            using Aes aes = Aes.Create();
            aes.Key = DeriveMasterKey(masterKey);

            int ivLength = aes.BlockSize / 8;
            if (payloadBytes.Length <= ivLength)
            {
                throw new CryptographicException("El valor protegido no tiene un formato valido.");
            }

            byte[] iv = new byte[ivLength];
            byte[] cipherBytes = new byte[payloadBytes.Length - ivLength];
            Buffer.BlockCopy(payloadBytes, 0, iv, 0, ivLength);
            Buffer.BlockCopy(payloadBytes, ivLength, cipherBytes, 0, cipherBytes.Length);

            aes.IV = iv;

            using ICryptoTransform decryptor = aes.CreateDecryptor();
            byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
            return Encoding.UTF8.GetString(plainBytes);
        }

        private string? GetMasterKey()
        {
            string? masterKey = _configuration["Security:CertificatePasswordProtectionKey"];
            return string.IsNullOrWhiteSpace(masterKey)
                ? null
                : masterKey;
        }

        private static byte[] DeriveMasterKey(string masterKey)
        {
            return SHA256.HashData(Encoding.UTF8.GetBytes(masterKey));
        }
    }
}
