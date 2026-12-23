using System.Text.Json;
using SKNY.PlutoControl.Models;

namespace SKNY.PlutoControl.Services;

public sealed record StoreLoadResult<T>(T Value, string Warning)
{
    public bool HasWarning => Warning.Length > 0;
}

public sealed class ConfigurationStore(AppPaths paths)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public StoreLoadResult<AppConfiguration> Load()
    {
        if (!File.Exists(paths.ConfigurationFile))
            return new StoreLoadResult<AppConfiguration>(new AppConfiguration { RecordingDirectory = paths.DefaultRecordingDirectory }, string.Empty);
        try
        {
            var value = JsonSerializer.Deserialize<AppConfiguration>(File.ReadAllText(paths.ConfigurationFile));
            var clean = ConfigurationValidator.Sanitize(value);
            if (string.IsNullOrWhiteSpace(clean.RecordingDirectory)) clean.RecordingDirectory = paths.DefaultRecordingDirectory;
            return new StoreLoadResult<AppConfiguration>(clean, string.Empty);
        }
        catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
        {
            var warning = JsonStorage.PreserveCorrupted(paths.ConfigurationFile, exception);
            return new StoreLoadResult<AppConfiguration>(new AppConfiguration { RecordingDirectory = paths.DefaultRecordingDirectory }, warning);
        }
    }

    public async Task SaveAsync(AppConfiguration configuration)
    {
        Directory.CreateDirectory(paths.ConfigurationDirectory);
        await JsonStorage.WriteAtomicallyAsync(paths.ConfigurationFile, configuration, JsonOptions);
    }
}

public sealed class PresetStore(AppPaths paths)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public StoreLoadResult<List<Preset>> Load()
    {
        if (!File.Exists(paths.PresetsFile)) return new StoreLoadResult<List<Preset>>([], string.Empty);
        try
        {
            var presets = JsonSerializer.Deserialize<List<Preset>>(File.ReadAllText(paths.PresetsFile)) ?? [];
            var valid = presets.Where(preset => preset.Custom && !string.IsNullOrWhiteSpace(preset.Name) && ConfigurationValidator.TryValidate(preset.ToConfiguration(), out _)).ToList();
            return new StoreLoadResult<List<Preset>>(valid, string.Empty);
        }
        catch (Exception exception) when (exception is JsonException or IOException or UnauthorizedAccessException)
        {
            var warning = JsonStorage.PreserveCorrupted(paths.PresetsFile, exception);
            return new StoreLoadResult<List<Preset>>([], warning);
        }
    }

    public async Task SaveAsync(IEnumerable<Preset> presets)
    {
        Directory.CreateDirectory(paths.ConfigurationDirectory);
        await JsonStorage.WriteAtomicallyAsync(paths.PresetsFile, presets.Where(preset => preset.Custom).ToList(), JsonOptions);
    }
}

internal static class JsonStorage
{
    public static string PreserveCorrupted(string path, Exception exception)
    {
        try
        {
            var preserved = $"{path}.corrupted-{DateTime.Now:yyyyMMdd-HHmmss}";
            File.Copy(path, preserved, false);
            return $"Configuration could not be read and was preserved as {Path.GetFileName(preserved)}. Safe defaults are active.";
        }
        catch
        {
            return $"Configuration could not be read ({exception.GetType().Name}). The original file was left unchanged; safe defaults are active.";
        }
    }

    public static async Task WriteAtomicallyAsync<T>(string path, T value, JsonSerializerOptions options)
    {
        var temporary = path + ".tmp";
        var json = JsonSerializer.Serialize(value, options);
        await File.WriteAllTextAsync(temporary, json);
        File.Move(temporary, path, true);
    }
}
