using System.Globalization;
using System.Text.Json;

namespace XrayLive.Server;

/// <summary>Solo candele M1 del contratto registrato in ATAS. Nessuna serie sintetica, nessun feed nuovo.</summary>
internal sealed class CandeleAtlas(string bridge, HttpMessageHandler? handler = null)
{
    private readonly HttpClient _http = new(handler ?? new HttpClientHandler()) { Timeout = TimeSpan.FromSeconds(8) };
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Dictionary<(string radice, string giorno), (DateTime quando, Risposta risposta)> _cache = new();
    public sealed record Candela(long Ts, double Open, double High, double Low, double Close, double Volume);
    public sealed record Risposta(string Radice, string Giorno, string? Contratto, string Fonte,
        long Quando, bool Troncato, string? Errore, IReadOnlyList<Candela> Candele);

    public async Task<Risposta> Di(string radice, string giorno, CancellationToken ct)
    {
        await _gate.WaitAsync(ct);
        try
        {
            var key = (radice, giorno);
            if (_cache.TryGetValue(key, out var cached) && DateTime.UtcNow - cached.quando < TimeSpan.FromSeconds(12))
                return cached.risposta;
            var result = await Leggi(radice, giorno, ct);
            if (_cache.Count >= 16) _cache.Clear();
            _cache[key] = (DateTime.UtcNow, result);
            return result;
        }
        finally { _gate.Release(); }
    }

    private async Task<Risposta> Leggi(string radice, string giorno, CancellationToken ct)
    {
        string? contratto = null;
        long adesso = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        Risposta Vuota(string motivo) => new(radice, giorno, contratto, "ATAS Data Bridge M1", adesso, false, motivo, []);
        if (radice is not ("ES" or "NQ")) return Vuota("Radice non supportata");
        if (!DateTime.TryParseExact(giorno, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            return Vuota("Giorno non valido");
        static long Ms(DateTime x) => new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(x, DateTimeKind.Unspecified), Cassa.NewYork)).ToUnixTimeMilliseconds();
        long da = Ms(d.Date.AddDays(-1).AddHours(18)), a = Ms(d.Date.AddHours(18));
        try
        {
            using var charts = JsonDocument.Parse(await _http.GetStringAsync(bridge.TrimEnd('/') + "/charts", ct));
            var candidati = charts.RootElement.GetProperty("charts").EnumerateArray().Where(c =>
                c.GetProperty("timeFrame").GetString() == "M1" &&
                c.GetProperty("instrument").GetString() is { } s &&
                System.Text.RegularExpressions.Regex.IsMatch(s, "^" + radice + "[FGHJKMNQUVXZ][0-9]{1,4}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant)).ToArray();
            if (candidati.Length != 1)
                return Vuota(candidati.Length == 0 ? "Nessun chart del contratto M1 sul bridge" :
                    "Più chart M1: identificare un solo contratto sul bridge");
            var chart = candidati[0];
            contratto = chart.GetProperty("instrument").GetString();
            string id = Uri.EscapeDataString(chart.GetProperty("id").GetString() ?? "");
            static string Iso(long t) => Uri.EscapeDataString(DateTimeOffset.FromUnixTimeMilliseconds(t).UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
            using var doc = JsonDocument.Parse(await _http.GetStringAsync(
                $"{bridge.TrimEnd('/')}/candles?chart={id}&from={Iso(da)}&to={Iso(a)}", ct));
            var r = doc.RootElement;
            if (r.GetProperty("instrument").GetString() != contratto || r.GetProperty("timeFrame").GetString() != "M1")
                return Vuota("Il chart è cambiato durante la lettura");
            bool troncato = r.GetProperty("truncated").GetBoolean();
            int totale = r.GetProperty("totalBars").GetInt32();
            var barre = new SortedDictionary<long, Candela>();
            foreach (var k in r.GetProperty("candles").EnumerateArray())
            {
                // Il timestamp è l'apertura: la barra finale del chart può essere in formazione.
                if (k.GetProperty("bar").GetInt32() >= totale - 1) continue;
                long t = DateTimeOffset.Parse(k.GetProperty("time").GetString()!, CultureInfo.InvariantCulture).ToUnixTimeMilliseconds();
                if (t < da || t >= a || t + 60_000 > adesso) continue;
                double o = k.GetProperty("open").GetDouble(), h = k.GetProperty("high").GetDouble(),
                    l = k.GetProperty("low").GetDouble(), c = k.GetProperty("close").GetDouble(), v = k.GetProperty("volume").GetDouble();
                if (!double.IsFinite(o) || !double.IsFinite(h) || !double.IsFinite(l) || !double.IsFinite(c) ||
                    !double.IsFinite(v) || l <= 0 || h < Math.Max(o, c) || l > Math.Min(o, c) || v < 0) continue;
                barre[t] = new(t, o, h, l, c, v);
            }
            return new(radice, giorno, contratto, "ATAS Data Bridge M1", adesso, troncato,
                barre.Count == 0 ? "Nessuna candela chiusa del giorno sul chart" : null, barre.Values.ToArray());
        }
        catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException or
            InvalidOperationException or FormatException or ArgumentException || ex is TaskCanceledException && !ct.IsCancellationRequested)
        {
            return Vuota("Candele ATAS non disponibili: " + ex.Message);
        }
    }
}
