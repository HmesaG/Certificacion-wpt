namespace FacturacionDGII.Core.Interfaces
{
    public interface ICertificatePasswordProtector
    {
        string Protect(string plainText);
        string? Unprotect(string? protectedValue);
        bool IsProtected(string? value);
        bool NeedsReprotection(string? value);
    }
}
