using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace SIARAWEB.Models
{
    public class PeriodConfig
    {
        private static readonly object FileLock = new();
        private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };
        private static PeriodConfig? _cachedConfig;

        public string Periodo1 { get; set; } = "Enero - Junio";
        public string Periodo2 { get; set; } = "Julio - Diciembre";
        public string? PeriodoExtra { get; set; } = "";

        private static string GetFilePath() =>
            Path.Combine(Directory.GetCurrentDirectory(), "period_settings.json");

        public static PeriodConfig Load()
        {
            lock (FileLock)
            {
                if (_cachedConfig != null)
                {
                    return _cachedConfig.Clone();
                }

                var path = GetFilePath();
                if (File.Exists(path))
                {
                    try
                    {
                        var json = File.ReadAllText(path);
                        var cfg = JsonSerializer.Deserialize<PeriodConfig>(json);
                        if (cfg != null)
                        {
                            _cachedConfig = cfg;
                            return cfg.Clone();
                        }
                    }
                    catch (IOException ex)
                    {
                        System.Diagnostics.Trace.TraceWarning($"Error de lectura en period_settings.json: {ex.Message}");
                    }
                    catch (JsonException ex)
                    {
                        System.Diagnostics.Trace.TraceWarning($"JSON inválido en period_settings.json: {ex.Message}");
                    }
                }
                return new PeriodConfig();
            }
        }

        public void Save()
        {
            lock (FileLock)
            {
                var path = GetFilePath();
                var tempPath = $"{path}.tmp";
                var json = JsonSerializer.Serialize(this, SerializerOptions);
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, path, overwrite: true);
                _cachedConfig = Clone();
            }
        }

        public List<string> GetOpciones()
        {
            var list = new List<string>();
            if (!string.IsNullOrWhiteSpace(Periodo1)) list.Add(Periodo1.Trim());
            if (!string.IsNullOrWhiteSpace(Periodo2)) list.Add(Periodo2.Trim());
            if (!string.IsNullOrWhiteSpace(PeriodoExtra))
            {
                list.AddRange(PeriodoExtra
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Where(s => !string.IsNullOrWhiteSpace(s)));
            }
            return list.Distinct().ToList();
        }

        private PeriodConfig Clone() => new()
        {
            Periodo1 = Periodo1,
            Periodo2 = Periodo2,
            PeriodoExtra = PeriodoExtra
        };
    }
}

