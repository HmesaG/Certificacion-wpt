using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;

namespace FacturacionDGII.Infrastructure.Services
{
    public class FileSendLogService : ISendLogService
    {
        private readonly string _logPath;
        private readonly object _lock = new();
        private readonly List<SendLogEntry> _entries;
        private int _nextSequence;

        public FileSendLogService()
        {
            var basePath = Directory.GetCurrentDirectory();
            var logDirectory = Path.Combine(basePath, "tmp");
            Directory.CreateDirectory(logDirectory);

            _logPath = Path.Combine(logDirectory, "send-log.json");
            _entries = LoadEntries();
            _nextSequence = _entries.Count == 0 ? 1 : _entries.Max(e => e.Sequence) + 1;
        }

        public Task AppendAsync(SendLogEntry entry)
        {
            lock (_lock)
            {
                entry.Sequence = _nextSequence++;
                entry.TimestampUtc = entry.TimestampUtc == default ? DateTime.UtcNow : entry.TimestampUtc;
                _entries.Add(entry);
                SaveEntries();
            }

            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<SendLogEntry>> GetEntriesAsync(int? limit = null)
        {
            lock (_lock)
            {
                IEnumerable<SendLogEntry> entries = _entries.OrderBy(e => e.Sequence);
                if (limit.HasValue && limit.Value > 0)
                {
                    entries = entries.Take(limit.Value);
                }

                return Task.FromResult((IReadOnlyList<SendLogEntry>)entries.ToList());
            }
        }

        public Task ClearAsync()
        {
            lock (_lock)
            {
                _entries.Clear();
                _nextSequence = 1;

                if (File.Exists(_logPath))
                {
                    File.Delete(_logPath);
                }
            }

            return Task.CompletedTask;
        }

        private List<SendLogEntry> LoadEntries()
        {
            if (!File.Exists(_logPath))
            {
                return new List<SendLogEntry>();
            }

            try
            {
                var json = File.ReadAllText(_logPath);
                var entries = JsonSerializer.Deserialize<List<SendLogEntry>>(json, JsonOptions());
                return entries ?? new List<SendLogEntry>();
            }
            catch
            {
                return new List<SendLogEntry>();
            }
        }

        private void SaveEntries()
        {
            var json = JsonSerializer.Serialize(_entries.OrderBy(e => e.Sequence), JsonOptions());
            File.WriteAllText(_logPath, json);
        }

        private static JsonSerializerOptions JsonOptions() => new()
        {
            WriteIndented = true
        };
    }
}
