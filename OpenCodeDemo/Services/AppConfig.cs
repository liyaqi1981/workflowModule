using System.IO;

namespace OpenCodeDemo.Services;

public static class AppConfig
{
    private static readonly string ConfigDir = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "OpenCodeDemo");
    private static readonly string ConfigFilePath = Path.Combine(ConfigDir, "app.ini");
    private static readonly Dictionary<string, Dictionary<string, string>> _cache = new();
    private static bool _isLoaded = false;

    public static string LogFileName { get; set; } = "app.log";
    public static string LogPath { get; set; } = "logs";
    public static string DbType { get; set; } = "sqlite";
    public static string DbConnectionString { get; set; } = "";
    public static string DbFilePath { get; set; } = "workflows.db";
    public static int DbPort { get; set; } = 3306;

    public static void Load()
    {
        if (_isLoaded) return;

        if (!File.Exists(ConfigFilePath))
        {
            EnsureConfigExists();
            _isLoaded = true;
            return;
        }

        try
        {
            var lines = File.ReadAllLines(ConfigFilePath);
            Dictionary<string, string>? currentSection = null;

            foreach (var line in lines)
            {
                var trimmed = line.Trim();
                if (string.IsNullOrEmpty(trimmed)) continue;

                if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
                {
                    var sectionName = trimmed.Substring(1, trimmed.Length - 2);
                    if (!_cache.ContainsKey(sectionName))
                        _cache[sectionName] = new Dictionary<string, string>();
                    currentSection = _cache[sectionName];
                }
                else if (currentSection != null && trimmed.Contains('='))
                {
                    var idx = trimmed.IndexOf('=');
                    var key = trimmed.Substring(0, idx).Trim();
                    var value = trimmed.Substring(idx + 1).Trim();
                    currentSection[key] = value;
                }
            }

            if (_cache.TryGetValue("Log", out var logSection))
            {
                if (logSection.TryGetValue("FileName", out var fileName))
                    LogFileName = fileName;
                if (logSection.TryGetValue("Path", out var path))
                    LogPath = path;
            }

            if (_cache.TryGetValue("Database", out var dbSection))
            {
                if (dbSection.TryGetValue("Type", out var dbType))
                    DbType = dbType;
                if (dbSection.TryGetValue("ConnectionString", out var connStr))
                    DbConnectionString = connStr;
                if (dbSection.TryGetValue("FilePath", out var filePath))
                    DbFilePath = filePath;
                if (dbSection.TryGetValue("Port", out var portStr) && int.TryParse(portStr, out var port))
                    DbPort = port;
            }

            _isLoaded = true;
        }
        catch
        {
            _isLoaded = true;
        }
    }

    private static void EnsureConfigExists()
    {
        try
        {
            if (!Directory.Exists(ConfigDir))
            {
                Directory.CreateDirectory(ConfigDir);
            }

            _cache["Log"] = new Dictionary<string, string>
            {
                { "FileName", LogFileName },
                { "Path", LogPath }
            };

            _cache["Database"] = new Dictionary<string, string>
            {
                { "Type", DbType },
                { "ConnectionString", DbConnectionString },
                { "FilePath", DbFilePath },
                { "Port", DbPort.ToString() }
            };

            Save();
        }
        catch
        {
        }
    }

    public static void Save()
    {
        try
        {
            if (!Directory.Exists(ConfigDir))
            {
                Directory.CreateDirectory(ConfigDir);
            }

            _cache["Log"] = new Dictionary<string, string>
            {
                { "FileName", LogFileName },
                { "Path", LogPath }
            };

            _cache["Database"] = new Dictionary<string, string>
            {
                { "Type", DbType },
                { "ConnectionString", DbConnectionString },
                { "FilePath", DbFilePath },
                { "Port", DbPort.ToString() }
            };

            var lines = new List<string>();
            foreach (var section in _cache)
            {
                lines.Add($"[{section.Key}]");
                foreach (var kvp in section.Value)
                {
                    lines.Add($"{kvp.Key}={kvp.Value}");
                }
                lines.Add("");
            }

            File.WriteAllLines(ConfigFilePath, lines);
        }
        catch
        {
        }
    }

    public static string GetLogFilePath()
    {
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var baseName = Path.GetFileNameWithoutExtension(LogFileName);
        var extension = Path.GetExtension(LogFileName);
        return Path.Combine(LogPath, $"{baseName}_{today}{extension}");
    }

    public static string GetFullLogFilePath()
    {
        var today = DateTime.Now.ToString("yyyy-MM-dd");
        var baseName = Path.GetFileNameWithoutExtension(LogFileName);
        var extension = Path.GetExtension(LogFileName);
        var fileName = $"{baseName}_{today}{extension}";

        var logDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogPath));
        return Path.Combine(logDir, fileName);
    }

    public static string GetDefaultSqliteConnectionString()
    {
        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "OpenCodeDemo");
        Directory.CreateDirectory(appDataPath);
        var dbPath = Path.Combine(appDataPath, DbFilePath);
        return $"Data Source={dbPath}";
    }
}