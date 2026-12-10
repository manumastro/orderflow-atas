using System.Text;
using System.Text.Json.Nodes;

namespace XrayLive.Server;

/// <summary>
/// I nodi di gamma nel tempo, per l'indicatore "Nodi di gamma" di ATAS (24 novembre 2026): per ogni minuto,
/// gli strike dove la gamma dei dealer e' piu' concentrata, dal piu' forte. E' la materia dei pallini che
/// l'indicatore disegna barra per barra sul chart di ES e di NQ.
///
/// LE FONTI, ognuna dichiarata e mai mescolata con le altre:
/// - su ES, X-Ray (OptionsDepth, su SPX): la GEX dei market maker per strike delle tre scadenze che arrivano,
///   <c>SPXW</c> (lo 0DTE), <c>SPXW+1</c> (la scadenza dopo), <c>SPX</c> (la mensile), e <c>SPX tutte</c>, la
///   loro somma. Gli strike sono in SPX: l'indicatore li porta su ES con la differenza fra ES e lo spot;
/// - su ES e su NQ, la catena CME via ATAS (<see cref="Volatilita.GexViva"/>): <c>ES</c>/<c>NQ</c> (tutte le
///   scadenze fino a 70 giorni) e <c>ES 0DTE</c>/<c>NQ 0DTE</c>. Open interest di ieri, strike gia' in prezzi
///   del future.
///
/// Il valore di un nodo e' la GEX netta dello strike, con il segno: call piu' put. Positivo: i dealer
/// frenano; negativo: accelerano. Non dice la direzione. L'unita' di X-Ray non e' dichiarata dal fornitore
/// (quant/metodo/x-ray-in-vivo.md); quella della catena e' milioni di dollari per l'1% di movimento.
///
/// Il server calcola e taglia (i <c>massimo</c> strike piu' forti entro <c>ampiezza</c> per cento dal
/// prezzo); l'indicatore sceglie quanti disegnarne e come.
/// </summary>
internal sealed class Nodi
{
    private readonly Magazzino _m;
    private readonly Misure _misure;
    private readonly Volatilita.Raccolta _r;
    private readonly Volatilita.Yahoo _yahoo;

    public Nodi(Magazzino m, Misure misure, Volatilita.Raccolta r, Volatilita.Yahoo yahoo)
    {
        _m = m;
        _misure = misure;
        _r = r;
        _yahoo = yahoo;
    }

    private static readonly (string Id, string Famiglia, string Descrizione)[] Xray =
    {
        ("SPXW", "gex__mm_0dte", "X-Ray (OptionsDepth): GEX dei market maker su SPX, scadenza di oggi (0DTE)"),
        ("SPXW+1", "gex__mm_next_expiry", "X-Ray (OptionsDepth): GEX dei market maker su SPX, la scadenza dopo"),
        ("SPX", "gex__mm_opex", "X-Ray (OptionsDepth): GEX dei market maker su SPX, la scadenza mensile"),
    };

    private const string UnitaXray = "unita' del fornitore, non dichiarata";
    private const string UnitaCatena = "milioni di $ per 1% di movimento";

    /// <summary>Ogni fonte con le sue colonne: <c>[ts, riferimento, [[strike, valore], ...]]</c>, dal nodo piu' forte.</summary>
    public object Di(string radice, int giorni, long? da, int massimo, double ampiezza)
    {
        var fonti = new List<object>();
        if (radice == "ES") fonti.AddRange(DaXray(giorni, da, massimo, ampiezza));
        fonti.AddRange(DaCatena(radice, giorni, da, massimo));
        return new
        {
            radice,
            quando = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
            massimo,
            ampiezza,
            nota = "valore = GEX netta dello strike (call + put), con il segno; le colonne sono al minuto, dal nodo piu' forte",
            fonti,
            volatilita = da is null ? VolatilitaAlleChiusure(radice) : null,
        };
    }

    // ---------------------------------------------------------------- la volatilita' alle chiusure, per i livelli sigma

    /// <summary>
    /// L'indice di volatilita' a 30 giorni alla chiusura di ogni giornata (VIX ufficiale per ES, VXN per
    /// NQ, le barre giornaliere di Yahoo): l'indicatore ne ricava i livelli Day, Wk e Mo +-1 sigma, fissati alla chiusura prima. E' una
    /// volatilita' a 30 giorni usata per tutti e tre gli orizzonti: un'approssimazione, dichiarata sul chart.
    /// </summary>
    private object VolatilitaAlleChiusure(string radice)
    {
        string simbolo = radice == "ES" ? "^VIX" : "^VXN";
        return new
        {
            id = radice == "ES" ? "vix-ufficiale" : "vxn-ufficiale",
            nome = radice == "ES" ? "VIX" : "VXN",
            descrizione = "indice di volatilita' a 30 giorni del Cboe, chiusure giornaliere via Yahoo",
            chiusure = _yahoo.ChiusureGiornaliere(simbolo).Select(c => new { giorno = c.giorno, valore = c.v }).ToList(),
        };
    }

    // ---------------------------------------------------------------- X-Ray, su SPX

    private IEnumerable<object> DaXray(int giorni, long? da, int massimo, double ampiezza)
    {
        var giornate = _misure.Giorni().Take(giorni).Reverse().ToList();
        var perFonte = Xray.ToDictionary(x => x.Id, _ => new List<object[]>());
        var somma = new List<object[]>();
        foreach (var g in giornate)
        {
            var serie = Xray.Select(x => _m.Strike(x.Famiglia, g)).ToArray();
            for (int f = 0; f < Xray.Length; f++)
            {
                foreach (var c in serie[f])
                {
                    if (da is { } d && c.Ts <= d) continue;
                    if (Colonna(c.Ts, c.Spot, Netti(c), massimo, ampiezza) is { } col) perFonte[Xray[f].Id].Add(col);
                }
            }
            // la somma delle tre scadenze, sugli istanti dello 0DTE: una scadenza ferma da piu' di 10 minuti non entra
            foreach (var c in serie[0])
            {
                if (da is { } d && c.Ts <= d) continue;
                var tot = new Dictionary<double, double>();
                foreach (var s in serie)
                {
                    var u = Misure.Ultima(s, c.Ts);
                    if (u is null || c.Ts - u.Ts > 600_000) continue;
                    foreach (var (k, v) in Netti(u)) tot[k] = tot.GetValueOrDefault(k) + v;
                }
                if (Colonna(c.Ts, c.Spot, tot.Select(kv => (kv.Key, kv.Value)), massimo, ampiezza) is { } col) somma.Add(col);
            }
        }
        foreach (var x in Xray)
        {
            yield return new
            {
                id = x.Id, origine = "xray", descrizione = x.Descrizione, unita = UnitaXray,
                prezzi = "SPX", riferimento = "spot SPX", colonne = perFonte[x.Id],
            };
        }
        yield return new
        {
            id = "SPX tutte", origine = "xray",
            descrizione = "X-Ray (OptionsDepth): la somma delle tre scadenze che arrivano (0DTE, la dopo, la mensile)",
            unita = UnitaXray, prezzi = "SPX", riferimento = "spot SPX", colonne = somma,
        };
    }

    private static IEnumerable<(double strike, double valore)> Netti(ColStrike c)
    {
        for (int i = 0; i < c.Strike.Length; i++) yield return (c.Strike[i], c.Netto(i));
    }

    /// <summary>Una colonna: i <paramref name="massimo"/> strike piu' forti entro l'ampiezza dal riferimento.</summary>
    private static object[]? Colonna(long ts, double riferimento, IEnumerable<(double strike, double valore)> nodi, int massimo, double ampiezza)
    {
        if (!double.IsFinite(riferimento) || riferimento <= 0) return null;
        double basso = riferimento * (1 - ampiezza / 100), alto = riferimento * (1 + ampiezza / 100);
        var scelti = nodi.Where(n => n.valore != 0 && double.IsFinite(n.valore) && n.strike >= basso && n.strike <= alto)
            .OrderByDescending(n => Math.Abs(n.valore)).Take(massimo)
            .Select(n => new[] { n.strike, Math.Round(n.valore, 4) }).ToArray();
        return scelti.Length == 0 ? null : new object[] { ts, Math.Round(riferimento, 2), scelti };
    }

    // ---------------------------------------------------------------- la catena CME, gia' in prezzi del future

    private IEnumerable<object> DaCatena(string radice, int giorni, long? da, int massimo)
    {
        var tutte = new List<object[]>();
        var oggi = new List<object[]>();
        var cartelle = Directory.Exists(_r.Dati)
            ? Directory.GetDirectories(_r.Dati).Select(Path.GetFileName).Where(n => n is { Length: 10 } && n[4] == '-')
                .OrderByDescending(n => n, StringComparer.Ordinal).Take(giorni).Reverse().ToList()
            : new List<string?>();
        foreach (var g in cartelle)
        {
            string path = Path.Combine(_r.Dati, g!, $"nodi-{radice}.jsonl");
            if (!File.Exists(path)) continue;
            using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using var r = new StreamReader(fs, Encoding.UTF8);
            while (r.ReadLine() is { } riga)
            {
                if (riga.Length < 2) continue;
                try
                {
                    if (JsonNode.Parse(riga) is not JsonObject n) continue;
                    long ts = n["ts"]!.GetValue<long>();
                    if (da is { } d && ts <= d) continue;
                    double future = n["future"]!.GetValue<double>();
                    if (Tagliata(n["tutte"], massimo) is { } t) tutte.Add(new object[] { ts, future, t });
                    if (Tagliata(n["oggi"], massimo) is { } o) oggi.Add(new object[] { ts, future, o });
                }
                catch (Exception e) when (e is System.Text.Json.JsonException or InvalidOperationException or NullReferenceException or FormatException)
                {
                    // una riga scritta a meta' (il lettore gira mentre si scrive): si salta
                }
            }
        }
        yield return new
        {
            id = radice, origine = "catena",
            descrizione = $"catena CME di {radice} via ATAS: GEX di tutte le scadenze fino a 70 giorni, open interest di ieri (convenzione A)",
            unita = UnitaCatena, prezzi = radice, riferimento = "future", colonne = tutte,
        };
        yield return new
        {
            id = radice + " 0DTE", origine = "catena",
            descrizione = $"catena CME di {radice} via ATAS: GEX della scadenza di oggi, open interest di ieri (convenzione A)",
            unita = UnitaCatena, prezzi = radice, riferimento = "future", colonne = oggi,
        };
    }

    private static double[][]? Tagliata(JsonNode? nodi, int massimo)
    {
        if (nodi is not JsonArray a || a.Count == 0) return null;
        return a.Take(massimo).Select(x => new[] { x![0]!.GetValue<double>(), x[1]!.GetValue<double>() }).ToArray();
    }
}
