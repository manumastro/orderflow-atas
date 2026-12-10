using System.Text.Json;

namespace XrayLive.Server;

/// <summary>
/// Dove ascolta il bridge di ATAS, adesso (24 novembre 2026). Il Data Bridge prende la prima porta libera fra
/// 8787 e 8796 e la scrive in <c>~/.fabio-data-bridge.json</c>: dopo un deploy ATAS ricarica gli indicatori, e
/// la nuova istanza trova spesso la 8787 ancora occupata dalla vecchia e passa alla 8788. Con l'indirizzo fisso
/// la catena CME, la base ES-SPX, i bordi e gli scalini restavano senza bridge fino al riavvio del server.
///
/// La regola: se l'indirizzo e' quello predefinito, vale quello annunciato nel file (riletto ogni 3 secondi);
/// un indirizzo dato a mano con <c>--bridge</c> (le prove) non si tocca.
/// </summary>
internal static class IndirizzoDelBridge
{
    public const string Predefinito = "http://127.0.0.1:8787";

    private static readonly string Annuncio =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".fabio-data-bridge.json");

    private static readonly object Lock = new();
    private static string? _letto;
    private static DateTime _quando = DateTime.MinValue;

    public static string Di(string configurato)
    {
        string c = configurato.TrimEnd('/');
        if (!string.Equals(c, Predefinito, StringComparison.OrdinalIgnoreCase)) return c;
        lock (Lock)
        {
            if (DateTime.UtcNow - _quando > TimeSpan.FromSeconds(3))
            {
                _quando = DateTime.UtcNow;
                _letto = Leggi();
            }
            return _letto ?? c;
        }
    }

    private static string? Leggi()
    {
        try
        {
            if (!File.Exists(Annuncio)) return null;
            using var doc = JsonDocument.Parse(File.ReadAllText(Annuncio));
            return doc.RootElement.TryGetProperty("baseUrl", out var u) && u.GetString() is { Length: > 0 } s ? s.TrimEnd('/') : null;
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            return null; // il file si sta scrivendo: vale l'indirizzo di prima, o il predefinito
        }
    }
}
