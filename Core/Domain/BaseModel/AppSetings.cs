namespace I4Test.Core.Domain;

using System.Text.Json;

public static class AppSetings
{
    public static string WriteConnection { get; private set; }
    public static string BaseDirectory { get; private set; }
    public static string ReadConnection { get; private set; }
    public static int Cooldown { get; private set; }

    private static bool _loaded;

    public static void SetProperty(string baseDirectory)
    {
        if (_loaded) return;

        try
        {
            BaseDirectory = baseDirectory;

            var path = Path.Combine(BaseDirectory, "appsettings.json");
            using var stream = File.OpenRead(path);
            using var doc = JsonDocument.Parse(stream);

            if (doc.RootElement.TryGetProperty("Connections", out var conn))
            {
                if (conn.TryGetProperty("WriteConnection", out var w))
                    WriteConnection = w.GetString();

                if (conn.TryGetProperty("ReadConnection", out var r))
                    ReadConnection = r.GetString();
            }

            if (doc.RootElement.TryGetProperty("Cooldown", out var c))
                Cooldown = int.Parse(c.ToString());

            if (string.IsNullOrWhiteSpace(WriteConnection) || string.IsNullOrWhiteSpace(ReadConnection))
                throw new InvalidOperationException("ConnectionStrings null");

            _loaded = true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[AppSetings] Failed to read appsettings.json: {ex.Message}");
            throw;
        }
    }

}