using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Text.Json;
using ATAS.Indicators;
using OFT.Rendering.Context;
using OFT.Rendering.Tools;
using Utils.Common.Logging;

namespace FabioOrderFlow.Observation;

/// <summary>
/// <b>I nodi di gamma sul chart</b> (24 novembre 2026, richiesta dell'utente): la schermata "Atlas" di
/// Skylit rifatta su ATAS con i dati che abbiamo. Per ogni candela, un pallino a ogni strike dove la gamma
/// dei dealer e' concentrata (un <i>nodo</i>): piu' grande e piu' luminoso vuol dire piu' forte, il piu'
/// forte e' il <i>king</i>. Il colore dice il segno, non la direzione: azzurro positivo (i dealer frenano),
/// bianco negativo (accelerano).
///
/// <para><b>Da dove vengono i dati.</b> Dal server della pagina X-Ray, rotta <c>/api/nodi</c>
/// (<c>quant/strumenti/xray/XrayLive/Server/Nodi.cs</c>): il server calcola, l'indicatore disegna.
/// Su ES: X-Ray (OptionsDepth su SPX: <c>SPXW</c> lo 0DTE, <c>SPXW+1</c>, <c>SPX</c> la mensile) e la
/// catena CME (<c>ES</c>, <c>ES 0DTE</c>). Su NQ: solo la catena CME (<c>NQ</c>, <c>NQ 0DTE</c>), con
/// l'open interest di ieri. Ogni etichetta porta il nome della sua fonte.</para>
///
/// <para><b>Da SPX a ES.</b> Gli strike di X-Ray sono in SPX. Si portano su ES con la differenza fra ES
/// e lo spot, misurata come mediana sulle candele di cassa di ogni giornata: dentro una giornata ogni
/// strike resta su una retta sola (in Skylit: "Derived at latest ratio"). Prima della cassa vale la
/// differenza della seduta prima.</para>
///
/// <para><b>Il resto della schermata</b>: massimo e minimo della notte (OVNH, OVNL: 18:00-09:30 di New
/// York), massimi e minimi di ASIA (20:00-00:00), LNDN (02:00-05:00), NYAM (09:30-11:00) e NYPM
/// (13:30-16:00), fino a che il prezzo li attraversa; il VWAP del giorno CME e una EMA. Gli orari sono di
/// New York, convertiti per data con <see cref="LeSedute"/>.</para>
///
/// <para><b>Cosa non fa.</b> Non dice LONG o SHORT e non giudica: mostra dove sta la gamma. I muri e i
/// nodi non sono provati come livelli (<c>quant/metodo/come-si-leggono-le-opzioni-dal-vivo.md</c>).</para>
/// </summary>
[DisplayName("Nodi di gamma")]
public sealed class NodiDiGamma : Indicator
{
    // ------------------------------------------------------------------ impostazioni: dati

    [Display(Name = "Server", GroupName = "1. Dati", Order = 10,
        Description = "L'indirizzo del server della pagina X-Ray (XrayLive --serve).")]
    public string Server { get; set; } = "http://127.0.0.1:8790";

    [Display(Name = "Fonti", GroupName = "1. Dati", Order = 20,
        Description = "Le fonti da disegnare, separate da virgola. Vuoto = le predefinite: su ES \"SPXW, SPX, ES\", su NQ \"NQ, NQ 0DTE\". Disponibili su ES: SPXW, SPXW+1, SPX, SPX tutte, ES, ES 0DTE; su NQ: NQ, NQ 0DTE.")]
    public string Fonti
    {
        get => _fontiScelte;
        set { _fontiScelte = value ?? string.Empty; _versione++; Ridisegna(); }
    }

    [Display(Name = "Giornate", GroupName = "1. Dati", Order = 30, Description = "Quante giornate di nodi caricare.")]
    [Range(1, 10)]
    public int Giornate { get; set; } = 3;

    [Display(Name = "Tieni l'ultimo quadro (ore)", GroupName = "1. Dati", Order = 40,
        Description = "Fuori dalla cassa i nodi non si aggiornano: l'ultimo quadro resta disegnato per queste ore.")]
    [Range(0, 72)]
    public int TieniOre { get; set; } = 20;

    // ------------------------------------------------------------------ impostazioni: nodi

    [Display(Name = "Nodi per candela", GroupName = "2. Nodi", Order = 10,
        Description = "Quanti strike disegnare per candela e per fonte, dal piu' forte (in Skylit: Nodes).")]
    [Range(1, 20)]
    public int NodiPerCandela { get; set; } = 5;

    [Display(Name = "Soglia % del king", GroupName = "2. Nodi", Order = 20,
        Description = "Disegna solo i nodi che valgono almeno questa percentuale del king (in Skylit: P15...P60). 0 = spenta.")]
    [Range(0, 100)]
    public int SogliaPercento { get; set; } = 0;

    [Display(Name = "Altezza minima (px)", GroupName = "2. Nodi", Order = 30)]
    [Range(1, 20)]
    public int AltezzaMinima { get; set; } = 3;

    [Display(Name = "Altezza massima (px)", GroupName = "2. Nodi", Order = 40)]
    [Range(2, 40)]
    public int AltezzaMassima { get; set; } = 12;

    [Display(Name = "Opacita' minima", GroupName = "2. Nodi", Order = 50)]
    [Range(5, 255)]
    public int OpacitaMinima { get; set; } = 45;

    [Display(Name = "Positivo (frena)", GroupName = "2. Nodi", Order = 60)]
    public Color ColorePositivo { get; set; } = Color.FromArgb(118, 176, 255);

    [Display(Name = "Negativo (accelera)", GroupName = "2. Nodi", Order = 70)]
    public Color ColoreNegativo { get; set; } = Color.FromArgb(245, 245, 245);

    // ------------------------------------------------------------------ impostazioni: etichette

    [Display(Name = "Etichette dei nodi", GroupName = "3. Etichette", Order = 10)]
    public bool Etichette { get; set; } = true;

    [Display(Name = "Etichette per fonte", GroupName = "3. Etichette", Order = 20)]
    [Range(1, 20)]
    public int EtichettePerFonte { get; set; } = 6;

    [Display(Name = "Carattere", GroupName = "3. Etichette", Order = 30)]
    [Range(6, 20)]
    public int Carattere { get; set; } = 9;

    // ------------------------------------------------------------------ impostazioni: sessioni e medie

    [Display(Name = "Notte (OVNH, OVNL)", GroupName = "4. Sessioni", Order = 10)]
    public bool MostraNotte { get; set; } = true;

    [Display(Name = "ASIA, LNDN, NYAM, NYPM", GroupName = "4. Sessioni", Order = 20)]
    public bool MostraKillzone { get; set; } = true;

    [Display(Name = "Livelli sigma (Day, Wk, Mo)", GroupName = "4. Sessioni", Order = 30,
        Description = "Il movimento atteso dalle opzioni, fissato alla chiusura prima: giorno, settimana, mese (dall'ultima scadenza mensile). Dalla volatilita' a 30 giorni (VIX su ES, VXN su NQ): un'approssimazione.")]
    public bool MostraSigma { get; set; } = true;

    [Display(Name = "VWAP", GroupName = "5. Medie", Order = 10)]
    public bool MostraVwap { get; set; } = true;

    [Display(Name = "EMA (periodo, 0 = spenta)", GroupName = "5. Medie", Order = 20)]
    [Range(0, 500)]
    // spenta di serie dal 24 novembre 2026, su richiesta: resta l'impostazione per riaccenderla
    public int Ema
    {
        get => _emaPeriodo;
        set { _emaPeriodo = value; RecalculateValues(); }
    }

    // ------------------------------------------------------------------ lo stato

    private sealed record Colonna(long Ts, double Riferimento, double[] Strike, double[] Valore);

    private sealed class Fonte
    {
        public required string Id { get; init; }
        public string Origine = string.Empty;
        public string Unita = string.Empty;
        public bool InSpx;
        public readonly List<Colonna> Lista = new();
        public volatile Colonna[] Colonne = Array.Empty<Colonna>();
    }

    private sealed record Livello(string Sigla, decimal Prezzo, int DaBarra, int ABarra, Color Colore, bool Pillola);
    private sealed record LivelloValore(string Sigla, decimal Prezzo);
    private volatile LivelloValore[] _valore = Array.Empty<LivelloValore>();
    private volatile string? _erroreValore;

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };
    private static readonly Color Sfondo = Color.FromArgb(11, 11, 12);
    private static readonly Color ColoreVwap = Color.FromArgb(245, 197, 24);
    private static readonly Color ColoreEma = Color.FromArgb(255, 95, 162);
    private static readonly Color ColoreNotte = Color.FromArgb(215, 220, 230);
    private static readonly (string Sigla, string Da, string A, Color Colore)[] Killzone =
    {
        ("ASIA", "20:00NY", "00:00NY", Color.FromArgb(70, 130, 235)),
        ("LNDN", "02:00NY", "05:00NY", Color.FromArgb(225, 75, 65)),
        ("NYAM", "09:30NY", "11:00NY", Color.FromArgb(45, 170, 150)),
        ("NYPM", "13:30NY", "16:00NY", Color.FromArgb(170, 120, 230)),
    };

    private readonly Dictionary<string, Fonte> _fonti = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _lock = new();
    private System.Threading.Timer? _timer;
    private int _inCorso;
    private long _ultimoTs;
    private volatile int _versione;
    private volatile string? _errore;
    private string _fontiScelte = string.Empty;
    private int _emaPeriodo;

    private readonly List<decimal> _cumPv = new();
    private readonly List<decimal> _cumV = new();
    private readonly List<decimal> _vwap = new();
    private readonly List<decimal> _ema = new();
    private readonly List<DateTime> _giorno = new();
    private Livello[] _livelli = Array.Empty<Livello>();
    private int _ultimaBarra = -1;

    private sealed record Sigma(string Nome, decimal Prezzo, Color Colore);

    private static readonly Color ColoreSigmaGiorno = Color.FromArgb(96, 140, 200);
    private static readonly Color ColoreSigmaLungo = Color.FromArgb(150, 152, 160);
    private volatile Dictionary<DateTime, double> _vol = new();
    private volatile string _volNome = string.Empty;
    private Sigma[] _sigma = Array.Empty<Sigma>();
    private int _sigmaVersione = -1;
    private int _sigmaBarra = -1;

    private Dictionary<DateTime, double> _basi = new();
    private int _basiVersione = -1;
    private int _basiBarra = -1;

    public NodiDiGamma()
        : base(true)
    {
        DenyToChangePanel = true;
        EnableCustomDrawing = true;
        SubscribeToDrawingEvents(DrawingLayouts.Historical | DrawingLayouts.Final);
        DataSeries[0].IsHidden = true;
        ((ValueDataSeries)DataSeries[0]).VisualType = VisualMode.Hide;
    }

    // ------------------------------------------------------------------ il ciclo di vita

    protected override void OnInitialize()
    {
        base.OnInitialize();
        _timer ??= new System.Threading.Timer(_ => Raccogli(), null, 1500, 15000);
    }

    protected override void OnDispose()
    {
        _timer?.Dispose();
        _timer = null;
        base.OnDispose();
    }

    protected override void OnRecalculate()
    {
        _cumPv.Clear();
        _cumV.Clear();
        _vwap.Clear();
        _ema.Clear();
        _giorno.Clear();
        _livelli = Array.Empty<Livello>();
        _ultimaBarra = -1;
        _basiBarra = -1;
        base.OnRecalculate();
    }

    protected override void OnCalculate(int bar, decimal value)
    {
        var c = GetCandle(bar);
        while (_vwap.Count <= bar)
        {
            _cumPv.Add(0);
            _cumV.Add(0);
            _vwap.Add(0);
            _ema.Add(0);
            _giorno.Add(default);
        }

        // IL VWAP DEL GIORNO CME: riparte alle 18:00 di New York (LeSedute.GiornoDiMercato).
        var giorno = LeSedute.GiornoDiMercato(c.Time);
        var nuovo = bar == 0 || giorno != _giorno[bar - 1];
        _giorno[bar] = giorno;
        var tipico = (c.High + c.Low + c.Close) / 3m;
        _cumPv[bar] = (nuovo ? 0 : _cumPv[bar - 1]) + tipico * c.Volume;
        _cumV[bar] = (nuovo ? 0 : _cumV[bar - 1]) + c.Volume;
        _vwap[bar] = _cumV[bar] > 0 ? _cumPv[bar] / _cumV[bar] : c.Close;

        if (_emaPeriodo > 0)
        {
            var k = 2m / (_emaPeriodo + 1);
            _ema[bar] = bar == 0 ? c.Close : _ema[bar - 1] + k * (c.Close - _ema[bar - 1]);
        }

        // I livelli di sessione: una volta per barra nuova, sulle barre chiuse (come TraderYush).
        if (bar >= CurrentBar - 1 && bar > _ultimaBarra && bar >= 2)
        {
            _ultimaBarra = bar;
            try
            {
                _livelli = Sessioni(bar);
            }
            catch (Exception errore)
            {
                this.LogError("Nodi di gamma: sessioni non calcolate", errore);
            }
        }
    }

    // ------------------------------------------------------------------ la raccolta, fuori dal thread del chart

    private string? Radice()
    {
        var s = (InstrumentInfo?.Instrument ?? string.Empty).ToUpperInvariant();
        if (s.StartsWith("MES", StringComparison.Ordinal) || s.StartsWith("ES", StringComparison.Ordinal)) { return "ES"; }
        if (s.StartsWith("MNQ", StringComparison.Ordinal) || s.StartsWith("NQ", StringComparison.Ordinal)) { return "NQ"; }
        return null;
    }

    private void Raccogli()
    {
        if (Interlocked.Exchange(ref _inCorso, 1) == 1)
        {
            return;
        }

        try
        {
            var radice = Radice();
            if (radice is null)
            {
                _errore = "strumento senza nodi: l'indicatore lavora su ES, MES, NQ, MNQ";
                return;
            }

            RaccogliValore();

            // DA DOVE SI RICHIEDE (2 dicembre 2026). Il server taglia TUTTE le fonti con lo stesso "da". Le colonne di X-Ray
            // portano l'istante del minuto e arrivano dopo quelle della catena CME, che hanno l'istante del calcolo: chiedendo
            // dall'istante piu' recente fra tutte le fonti, le colonne di X-Ray arrivate in ritardo non si leggevano piu', lo
            // spot restava vecchio e la differenza ES - SPX usciva sbagliata (su ES M30 SPXW 7400 stava a 7402 invece che a 7411).
            // Si chiede dalla fonte rimasta piu' indietro, ma non oltre dieci minuti prima dell'ultima colonna: i doppioni li
            // scarta gia' il controllo per fonte qui sotto.
            var da = Interlocked.Read(ref _ultimoTs);
            if (da > 0)
            {
                lock (_lock)
                {
                    foreach (var f in _fonti.Values)
                    {
                        if (f.Lista.Count > 0)
                        {
                            da = Math.Min(da, f.Lista[^1].Ts);
                        }
                    }
                }

                da = Math.Max(da, Interlocked.Read(ref _ultimoTs) - 600_000);
            }

            var url = $"{Server.TrimEnd('/')}/api/nodi?radice={radice}&giorni={Giornate}&massimo=20&ampiezza=5" + (da > 0 ? $"&da={da}" : string.Empty);
            using var risposta = Http.GetAsync(url).GetAwaiter().GetResult();
            risposta.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(risposta.Content.ReadAsStringAsync().GetAwaiter().GetResult());
            var nuove = 0;
            lock (_lock)
            {
                foreach (var f in doc.RootElement.GetProperty("fonti").EnumerateArray())
                {
                    var id = f.GetProperty("id").GetString() ?? string.Empty;
                    if (!_fonti.TryGetValue(id, out var fonte))
                    {
                        _fonti[id] = fonte = new Fonte { Id = id };
                    }

                    fonte.Origine = f.GetProperty("origine").GetString() ?? string.Empty;
                    fonte.Unita = f.GetProperty("unita").GetString() ?? string.Empty;
                    fonte.InSpx = string.Equals(f.GetProperty("prezzi").GetString(), "SPX", StringComparison.Ordinal);
                    var ultimo = fonte.Lista.Count > 0 ? fonte.Lista[^1].Ts : 0;
                    var aggiunte = 0;
                    foreach (var col in f.GetProperty("colonne").EnumerateArray())
                    {
                        var ts = col[0].GetInt64();
                        if (ts <= ultimo)
                        {
                            continue;
                        }

                        var nodi = col[2];
                        var n = nodi.GetArrayLength();
                        var strike = new double[n];
                        var valore = new double[n];
                        var i = 0;
                        foreach (var nodo in nodi.EnumerateArray())
                        {
                            strike[i] = nodo[0].GetDouble();
                            valore[i++] = nodo[1].GetDouble();
                        }

                        fonte.Lista.Add(new Colonna(ts, col[1].GetDouble(), strike, valore));
                        ultimo = ts;
                        aggiunte++;
                    }

                    if (aggiunte > 0)
                    {
                        fonte.Colonne = fonte.Lista.ToArray();
                        nuove += aggiunte;
                        if (ultimo > Interlocked.Read(ref _ultimoTs))
                        {
                            Interlocked.Exchange(ref _ultimoTs, ultimo);
                        }
                    }
                }
            }

            if (doc.RootElement.TryGetProperty("volatilita", out var vol) && vol.ValueKind == JsonValueKind.Object)
            {
                var chiusure = new Dictionary<DateTime, double>();
                foreach (var c in vol.GetProperty("chiusure").EnumerateArray())
                {
                    if (DateTime.TryParseExact(c.GetProperty("giorno").GetString(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                            DateTimeStyles.None, out var g))
                    {
                        chiusure[g] = c.GetProperty("valore").GetDouble();
                    }
                }

                _vol = chiusure;
                _volNome = vol.GetProperty("nome").GetString() ?? string.Empty;
                nuove++;
            }

            _errore = null;
            if (nuove > 0)
            {
                _versione++;
                Ridisegna();
            }
        }
        catch (Exception errore)
        {
            _errore = "server dei nodi non raggiungibile (" + Server + "): " + errore.Message;
        }
        finally
        {
            Interlocked.Exchange(ref _inCorso, 0);
        }
    }

    // Le zone sono calcolate dal Data Bridge sul chart M1; qui si occupa solo del disegno.
    private void RaccogliValore()
    {
        try
        {
            var nome = InstrumentInfo?.Instrument ?? string.Empty;
            var percorso = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".fabio-data-bridge.json");
            using var annuncio = JsonDocument.Parse(System.IO.File.ReadAllText(percorso));
            var indirizzo = annuncio.RootElement.GetProperty("baseUrl").GetString() ?? throw new InvalidOperationException("indirizzo bridge assente");
            using var risposta = Http.GetAsync($"{indirizzo.TrimEnd('/')}/ruolo?chart={Uri.EscapeDataString(nome)}").GetAwaiter().GetResult();
            risposta.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(risposta.Content.ReadAsStringAsync().GetAwaiter().GetResult());
            if (doc.RootElement.GetProperty("ruolo").GetString() != "Seduta") throw new InvalidOperationException("chart M1 non disponibile");
            var livelli = new List<LivelloValore>();
            foreach (var zona in doc.RootElement.GetProperty("dati").EnumerateArray())
            {
                var sigla = zona.GetProperty("sigla").GetString() ?? "";
                foreach (var tipo in new[] { "vah", "poc", "val" })
                    livelli.Add(new LivelloValore($"{sigla} {tipo.ToUpperInvariant()}", zona.GetProperty(tipo).GetDecimal()));
            }
            _valore = livelli.ToArray();
            _erroreValore = null;
        }
        catch (Exception e)
        {
            _valore = Array.Empty<LivelloValore>();
            _erroreValore = "Livelli di valore non disponibili: " + e.Message;
        }
    }

    private void Ridisegna()
    {
        try
        {
            if (ChartInfo is not null)
            {
                RedrawChart(new RedrawArg(ChartArea));
            }
        }
        catch
        {
            // il chart non e' pronto: i nodi compaiono al prossimo ridisegno
        }
    }

    private List<Fonte> FontiAccese()
    {
        var radice = Radice();
        var scelte = _fontiScelte.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (scelte.Length == 0)
        {
            scelte = radice == "ES" ? new[] { "SPXW", "SPX", "ES" } : new[] { "NQ", "NQ 0DTE" };
        }

        var accese = new List<Fonte>();
        lock (_lock)
        {
            foreach (var s in scelte)
            {
                if (_fonti.TryGetValue(s, out var f) && f.Colonne.Length > 0)
                {
                    accese.Add(f);
                }
            }
        }

        return accese;
    }

    // ------------------------------------------------------------------ le sessioni

    private Livello[] Sessioni(int ultima)
    {
        var chiusa = ultima - 1;
        var adesso = GetCandle(ultima).Time;
        var giorno = LeSedute.GiornoDiMercato(adesso).Date;
        var limite = adesso.AddDays(-5);
        var inizio = chiusa;
        while (inizio > 0 && GetCandle(inizio - 1).Time >= limite)
        {
            inizio--;
        }

        var livelli = new List<Livello>();

        (int Hi, int Lo)? Estremi(DateTime da, DateTime a)
        {
            int hi = -1, lo = -1;
            for (var i = inizio; i <= ultima; i++)
            {
                var t = GetCandle(i).Time;
                if (t < da || t >= a)
                {
                    continue;
                }

                if (hi < 0 || GetCandle(i).High > GetCandle(hi).High) { hi = i; }
                if (lo < 0 || GetCandle(i).Low < GetCandle(lo).Low) { lo = i; }
            }

            return hi < 0 ? null : (hi, lo);
        }

        // la retta corre fino alla prima barra che la attraversa (in Skylit: "Until taken")
        int FinoA(int da, decimal prezzo, bool massimo, DateTime dopo)
        {
            for (var i = da + 1; i <= ultima; i++)
            {
                var c = GetCandle(i);
                if (c.Time < dopo)
                {
                    continue;
                }

                if (massimo ? c.High > prezzo : c.Low < prezzo)
                {
                    return i;
                }
            }

            return -1;
        }

        // LA NOTTE: dalle 18:00 di New York del giorno prima all'apertura della cassa.
        if (MostraNotte)
        {
            var da = LeSedute.InizioDelGiorno(giorno);
            var a = LeSedute.Momento(LeSedute.AperturaCassa, giorno);
            if (Estremi(da, a) is { } n)
            {
                livelli.Add(new("OVNH", GetCandle(n.Hi).High, n.Hi, -1, ColoreNotte, true));
                livelli.Add(new("OVNL", GetCandle(n.Lo).Low, n.Lo, -1, ColoreNotte, true));
            }
        }

        // LE KILLZONE: l'ultima sessione di ognuna (anche in corso), massimo e minimo.
        if (MostraKillzone)
        {
            foreach (var (sigla, daOra, aOra, colore) in Killzone)
            {
                for (var d = 0; d <= 3; d++)
                {
                    // ASIA comincia la sera prima del giorno di mercato: 20:00 del giorno solare precedente
                    var data = giorno.AddDays(-d);
                    var da = LeSedute.Momento(daOra, sigla == "ASIA" ? data.AddDays(-1) : data);
                    var a = LeSedute.Momento(aOra, data);
                    if (da > adesso || Estremi(da, a) is not { } k)
                    {
                        continue;
                    }

                    var hi = GetCandle(k.Hi).High;
                    var lo = GetCandle(k.Lo).Low;
                    livelli.Add(new(sigla + " High", hi, k.Hi, FinoA(k.Hi, hi, true, a), colore, false));
                    livelli.Add(new(sigla + " Low", lo, k.Lo, FinoA(k.Lo, lo, false, a), colore, false));
                    break;
                }
            }
        }

        return livelli.ToArray();
    }

    // ------------------------------------------------------------------ da SPX a ES

    private static long Ms(DateTime utc) => new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)).ToUnixTimeMilliseconds();

    private static Colonna? Ultima(Colonna[] colonne, long ts)
    {
        int lo = 0, hi = colonne.Length - 1, trovata = -1;
        while (lo <= hi)
        {
            var m = (lo + hi) / 2;
            if (colonne[m].Ts <= ts)
            {
                trovata = m;
                lo = m + 1;
            }
            else
            {
                hi = m - 1;
            }
        }

        return trovata < 0 ? null : colonne[trovata];
    }

    /// <summary>La differenza ES - SPX di ogni giornata: la mediana sulle candele chiuse della cassa che hanno un quadro.</summary>
    private Dictionary<DateTime, double> Basi(List<Fonte> fonti)
    {
        var versione = _versione;
        if (_basiVersione == versione && _basiBarra == CurrentBar)
        {
            return _basi;
        }

        var basi = new Dictionary<DateTime, double>();
        var campioni = new Dictionary<DateTime, List<double>>();
        var spx = fonti.FirstOrDefault(f => f.InSpx)?.Colonne;
        if (spx is { Length: > 0 })
        {
            var primo = spx[0].Ts;
            for (var i = CurrentBar - 2; i >= 0; i--)
            {
                var c = GetCandle(i);
                var fine = Ms(GetCandle(i + 1).Time);
                if (fine < primo)
                {
                    break;
                }

                var giorno = LeSedute.GiornoDiMercato(c.Time).Date;
                var (apre, chiude) = LeSedute.Cassa(giorno);
                if (c.Time < apre || c.Time >= chiude)
                {
                    continue;
                }

                var col = Ultima(spx, fine - 1);
                if (col is null || fine - col.Ts > 5 * 60_000)
                {
                    continue;
                }

                if (!campioni.TryGetValue(giorno, out var lista))
                {
                    campioni[giorno] = lista = new List<double>();
                }

                lista.Add((double)c.Close - col.Riferimento);
            }

            // la mediana delle candele di cassa: una sola differenza per giornata, che un minuto storto non sposta
            foreach (var (giorno, lista) in campioni)
            {
                lista.Sort();
                basi[giorno] = lista[lista.Count / 2];
            }
        }

        _basi = basi;
        _basiVersione = versione;
        _basiBarra = CurrentBar;
        return basi;
    }

    private static double? BaseDi(Dictionary<DateTime, double> basi, DateTime giorno)
    {
        if (basi.Count == 0)
        {
            return null;
        }

        if (basi.TryGetValue(giorno, out var b))
        {
            return b;
        }

        // prima della cassa (o senza cassa): la differenza della seduta prima, altrimenti la piu' vicina dopo
        DateTime? prima = null, dopo = null;
        foreach (var g in basi.Keys)
        {
            if (g < giorno && (prima is null || g > prima)) { prima = g; }
            if (g > giorno && (dopo is null || g < dopo)) { dopo = g; }
        }

        return basi[(prima ?? dopo)!.Value];
    }

    // ------------------------------------------------------------------ il disegno

    protected override void OnRender(RenderContext context, DrawingLayouts layout)
    {
        if (ChartInfo is null || CurrentBar < 3)
        {
            return;
        }

        try
        {
            // ChartArea puo' comprendere anche i pannelli inferiori: i livelli di prezzo
            // devono restare nel solo pannello principale.
            var area = ChartInfo.PriceChartContainer?.Region ?? ChartArea;
            var destra = DataAreaRight(context, area);
            var fonti = FontiAccese();
            var basi = fonti.Any(f => f.InSpx) ? Basi(fonti) : _basi;
            var ultima = CurrentBar - 1;
            var prima = Math.Max(0, FirstVisibleBarNumber);
            var fine = Math.Min(ultima, LastVisibleBarNumber);

            if (layout == DrawingLayouts.Historical)
            {
                Medie(context, prima, Math.Min(fine, ultima), destra);
                Pallini(context, fonti, basi, prima, Math.Min(fine, ultima - 1), area, destra);
                return;
            }

            // FINAL: la candela in formazione, i livelli, le etichette (poche cose: si ridisegna a ogni mossa del mouse)
            if (fine >= ultima)
            {
                Pallini(context, fonti, basi, ultima, ultima, area, destra);
            }

            if (MostraSigma)
            {
                if (_sigmaVersione != _versione || _sigmaBarra != CurrentBar)
                {
                    _sigma = LivelliSigma(ultima);
                    _sigmaVersione = _versione;
                    _sigmaBarra = CurrentBar;
                }

                DisegnaSigma(context, area, destra);
            }

            LivelliDiSessione(context, area, destra, ultima);
            DisegnaValore(context, area, destra);
            Targhe(context, area, destra, ultima);
            if (Etichette)
            {
                EtichetteDeiNodi(context, fonti, basi, area, ultima);
            }

            if (_errore is { } errore)
            {
                context.DrawString(errore, new RenderFont("Arial", 9), Color.FromArgb(255, 235, 120, 90), area.Left + 8, area.Bottom - 40);
            }
            if (_erroreValore is { } erroreValore)
                context.DrawString(erroreValore, new RenderFont("Arial", 9), Color.FromArgb(235, 180, 120), area.Left + 8, area.Bottom - 55);
        }
        catch (Exception errore)
        {
            this.LogError("Nodi di gamma: disegno non riuscito", errore);
        }
    }

    private void DisegnaValore(RenderContext context, Rectangle area, int destra)
    {
        var font = new RenderFont("Arial", Carattere, FontStyle.Bold);
        var colore = Color.FromArgb(150, 185, 225);
        var altezza = context.MeasureString("Hg", font).Height + 3;
        var occupati = new List<(int Alto, int Basso)>();
        void Riserva(decimal prezzo)
        {
            var y = ChartInfo!.GetYByPrice(prezzo, false);
            if (y >= area.Top && y <= area.Bottom) occupati.Add((y - altezza, y + 4));
        }
        foreach (var l in _livelli) Riserva(l.Prezzo);
        if (MostraSigma) foreach (var s in _sigma) Riserva(s.Prezzo);
        if (MostraVwap && _vwap.Count > 0 && _vwap[^1] > 0) Riserva(_vwap[^1]);
        foreach (var livello in _valore.OrderBy(l => l.Prezzo))
        {
            var y = ChartInfo!.GetYByPrice(livello.Prezzo, false);
            if (y < area.Top + 8 || y > area.Bottom - 8) continue;
            context.DrawLine(new RenderPen(colore, 1f), area.Left, y, destra, y);
            var misura = context.MeasureString(livello.Sigla, font);
            var ideale = y - misura.Height - 1;
            int? scelto = null;
            for (var distanza = 0; distanza <= area.Height; distanza += altezza)
            {
                foreach (var candidato in new[] { ideale - distanza, ideale + distanza })
                {
                    if (candidato < area.Top || candidato + misura.Height > area.Bottom) continue;
                    if (occupati.Any(o => candidato < o.Basso && candidato + misura.Height + 2 > o.Alto)) continue;
                    scelto = candidato;
                    break;
                }
                if (scelto.HasValue) break;
            }
            if (!scelto.HasValue) continue;
            var x = destra - misura.Width - 4;
            occupati.Add((scelto.Value, scelto.Value + misura.Height + 2));
            if (Math.Abs(scelto.Value - ideale) > 2)
                context.DrawLine(new RenderPen(colore, 1f), destra - 2, y, destra - 2, scelto.Value + misura.Height / 2);
            context.DrawString(livello.Sigla, font, colore, x, scelto.Value);
        }
    }

    private Colonna? ColonnaDi(Fonte fonte, int bar, int ultima)
    {
        var colonne = fonte.Colonne;
        if (colonne.Length == 0)
        {
            return null;
        }

        var inizio = Ms(GetCandle(bar).Time);
        var fine = bar < ultima ? Ms(GetCandle(bar + 1).Time) - 1 : long.MaxValue;
        var col = Ultima(colonne, fine);
        if (col is null || inizio - col.Ts > TieniOre * 3_600_000L + 5 * 60_000)
        {
            return null;
        }

        return col;
    }

    private void Pallini(RenderContext context, List<Fonte> fonti, Dictionary<DateTime, double> basi, int da, int a,
        Rectangle area, int destra)
    {
        if (a < da || fonti.Count == 0)
        {
            return;
        }

        var passo = Math.Max(1, ChartInfo!.GetXByBar(Math.Min(a + 1, CurrentBar - 1), true) - ChartInfo.GetXByBar(Math.Min(a + 1, CurrentBar - 1) - 1, true));
        var ultima = CurrentBar - 1;
        context.SetClip(new Rectangle(area.Left, area.Top, Math.Max(1, destra - area.Left), area.Height));
        try
        {
            foreach (var fonte in fonti)
            {
                for (var bar = da; bar <= a; bar++)
                {
                    var col = ColonnaDi(fonte, bar, ultima);
                    if (col is null || col.Valore.Length == 0)
                    {
                        continue;
                    }

                    double scarto = 0;
                    if (fonte.InSpx)
                    {
                        if (BaseDi(basi, _giorno.Count > bar ? _giorno[bar].Date : LeSedute.GiornoDiMercato(GetCandle(bar).Time).Date) is not { } b)
                        {
                            continue;
                        }

                        scarto = b;
                    }

                    var x = ChartInfo.GetXByBar(bar, true);
                    var king = Math.Abs(col.Valore[0]);
                    if (king <= 0)
                    {
                        continue;
                    }

                    // dal piu' debole al piu' forte: il king resta sopra
                    for (var i = Math.Min(NodiPerCandela, col.Valore.Length) - 1; i >= 0; i--)
                    {
                        var quota = Math.Abs(col.Valore[i]) / king;
                        if (quota * 100 < SogliaPercento)
                        {
                            continue;
                        }

                        var y = ChartInfo.GetYByPrice((decimal)(col.Strike[i] + scarto), false);
                        if (y < area.Top - 20 || y > area.Bottom + 20)
                        {
                            continue;
                        }

                        var (h, colore) = Aspetto(quota, col.Valore[i] >= 0);
                        if (passo >= 4)
                        {
                            // i pallini si toccano: larghi quanto il passo delle candele, un pixel in piu' per fondersi
                            context.FillEllipse(colore, new Rectangle(x, y - h / 2, passo + 1, h));
                        }
                        else
                        {
                            context.FillRectangle(colore, new Rectangle(x, y - Math.Max(1, h / 2) / 2, passo, Math.Max(1, h / 2)));
                        }
                    }
                }
            }
        }
        finally
        {
            context.ResetClip();
        }
    }

    /// <summary>Altezza e colore di un pallino: la forza (quota del king) fa la grandezza e la luminosita', il segno il colore.</summary>
    private (int Altezza, Color Colore) Aspetto(double quota, bool positivo)
    {
        quota = Math.Clamp(quota, 0, 1);
        var h = (int)Math.Round(AltezzaMinima + (Math.Max(AltezzaMassima, AltezzaMinima) - AltezzaMinima) * Math.Pow(quota, 0.75));
        var alfa = (int)Math.Round(OpacitaMinima + (255 - OpacitaMinima) * Math.Pow(quota, 1.2));
        return (Math.Max(1, h), Color.FromArgb(Math.Clamp(alfa, 0, 255), positivo ? ColorePositivo : ColoreNegativo));
    }

    private void EtichetteDeiNodi(RenderContext context, List<Fonte> fonti, Dictionary<DateTime, double> basi, Rectangle area, int ultima)
    {
        var piccolo = new RenderFont("Arial", Carattere);
        var grande = new RenderFont("Arial", Carattere + 2, FontStyle.Bold);
        var giorno = LeSedute.GiornoDiMercato(GetCandle(ultima).Time).Date;
        var voci = new List<(double Quota, string Testo, Color Colore, int Y, bool King)>();
        foreach (var fonte in fonti)
        {
            var col = ColonnaDi(fonte, ultima, ultima);
            if (col is null || col.Valore.Length == 0)
            {
                continue;
            }

            double scarto = 0;
            if (fonte.InSpx)
            {
                if (BaseDi(basi, giorno) is not { } b)
                {
                    continue;
                }

                scarto = b;
            }

            var king = Math.Abs(col.Valore[0]);
            if (king <= 0)
            {
                continue;
            }

            for (var i = 0; i < Math.Min(Math.Min(EtichettePerFonte, NodiPerCandela), col.Valore.Length); i++)
            {
                var quota = Math.Abs(col.Valore[i]) / king;
                if (quota * 100 < SogliaPercento)
                {
                    continue;
                }

                var y = ChartInfo!.GetYByPrice((decimal)(col.Strike[i] + scarto), false);
                if (y < area.Top + 4 || y > area.Bottom - 4)
                {
                    continue;
                }

                var strike = col.Strike[i].ToString("0.##", CultureInfo.InvariantCulture);
                var testo = i == 0
                    ? $"{Valore(col.Valore[i], fonte)} · {fonte.Id} {strike}"
                    : $"{Math.Round(quota * 100):0}% · {fonte.Id} {strike}";
                var colore = Aspetto(i == 0 ? 1 : Math.Max(quota, 0.45), col.Valore[i] >= 0).Colore;
                voci.Add((i == 0 ? 2 : quota, testo, colore, y, i == 0));
            }
        }

        // prima i king, poi i piu' forti: un'etichetta che cadrebbe sopra un'altra non si scrive
        var occupati = new List<(int Da, int A)>();
        foreach (var v in voci.OrderByDescending(v => v.Quota))
        {
            var font = v.King ? grande : piccolo;
            var sz = context.MeasureString(v.Testo, font);
            var yt = v.Y - sz.Height / 2;
            if (occupati.Any(o => yt < o.A && yt + sz.Height > o.Da))
            {
                continue;
            }

            occupati.Add((yt, yt + sz.Height));
            context.FillRectangle(Color.FromArgb(v.King ? 215 : 170, Sfondo), new Rectangle(area.Left + 4, yt - 1, sz.Width + 8, sz.Height + 2));
            context.DrawString(v.Testo, font, v.Colore, area.Left + 8, yt);
        }
    }

    /// <summary>Il valore del king: in dollari per la catena (milioni di $ per 1%), il numero nudo per X-Ray (unita' non dichiarata).</summary>
    private static string Valore(double v, Fonte fonte)
    {
        var segno = v < 0 ? "-" : string.Empty;
        var a = Math.Abs(v);
        if (!string.Equals(fonte.Origine, "catena", StringComparison.Ordinal))
        {
            return segno + a.ToString(a >= 100 ? "0" : a >= 10 ? "0.0" : "0.00", CultureInfo.InvariantCulture);
        }

        return a >= 1000
            ? $"{segno}${(a / 1000).ToString("0.0", CultureInfo.InvariantCulture)}B"
            : a >= 1
                ? $"{segno}${a.ToString("0.0", CultureInfo.InvariantCulture)}M"
                : $"{segno}${(a * 1000).ToString("0", CultureInfo.InvariantCulture)}K";
    }

    private void Medie(RenderContext context, int da, int a, int destra)
    {
        void Linea(List<decimal> serie, Color colore, float spessore)
        {
            var punti = new List<Point>(a - da + 1);
            for (var i = da; i <= a && i < serie.Count; i++)
            {
                if (serie[i] <= 0)
                {
                    continue;
                }

                // il VWAP riparte a ogni giorno CME: la linea si spezza li'
                if (ReferenceEquals(serie, _vwap) && i > da && i < _giorno.Count && _giorno[i] != _giorno[i - 1] && punti.Count > 1)
                {
                    context.DrawLines(new RenderPen(colore, spessore), punti.ToArray());
                    punti.Clear();
                }

                var x = ChartInfo!.GetXByBar(i, false);
                if (x > destra)
                {
                    break;
                }

                punti.Add(new Point(x, ChartInfo.GetYByPrice(serie[i], false)));
            }

            if (punti.Count > 1)
            {
                context.DrawLines(new RenderPen(colore, spessore), punti.ToArray());
            }
        }

        if (MostraVwap)
        {
            Linea(_vwap, ColoreVwap, 2f);
        }

        if (_emaPeriodo > 0)
        {
            Linea(_ema, ColoreEma, 1f);
        }
    }

    /// <summary>Le targhe a destra, come sull'asse di Skylit: "VWAP 7206.13" gialla, "EMA 21 7261.79" rosa.</summary>
    private void Targhe(RenderContext context, Rectangle area, int destra, int ultima)
    {
        var font = new RenderFont("Arial", Carattere);
        void Targa(string nome, decimal prezzo, Color colore)
        {
            var y = ChartInfo!.GetYByPrice(prezzo, false);
            if (y < area.Top + 6 || y > area.Bottom - 6)
            {
                return;
            }

            var testo = $"{nome}  {prezzo.ToString("0.00", CultureInfo.InvariantCulture)}";
            var sz = context.MeasureString(testo, font);
            var box = new Rectangle(destra - sz.Width - 10, y - sz.Height / 2 - 2, sz.Width + 10, sz.Height + 4);
            context.FillRectangle(colore, box, 2);
            context.DrawString(testo, font, Color.FromArgb(20, 20, 20), box.Left + 5, box.Top + 2);
        }

        if (MostraVwap && ultima < _vwap.Count && _vwap[ultima] > 0)
        {
            Targa("VWAP", _vwap[ultima], ColoreVwap);
        }

        if (_emaPeriodo > 0 && ultima < _ema.Count && _ema[ultima] > 0)
        {
            Targa("EMA " + _emaPeriodo.ToString(CultureInfo.InvariantCulture), _ema[ultima], ColoreEma);
        }
    }

    private void LivelliDiSessione(RenderContext context, Rectangle area, int destra, int ultima)
    {
        var font = new RenderFont("Arial", Carattere, FontStyle.Bold);
        foreach (var l in _livelli)
        {
            var y = ChartInfo!.GetYByPrice(l.Prezzo, false);
            if (y < area.Top + 6 || y > area.Bottom - 6)
            {
                continue;
            }

            if (l.Pillola)
            {
                // OVNH e OVNL: la retta per tutto il chart, la pillola a sinistra, il prezzo a destra
#pragma warning disable CA1416
                context.DrawLine(new RenderPen(Color.FromArgb(120, l.Colore), 1f, DashStyle.Dot), area.Left, y, destra, y);
#pragma warning restore CA1416
                var sz = context.MeasureString(l.Sigla, font);
                var pillola = new Rectangle(area.Left + 26, y - sz.Height / 2 - 3, sz.Width + 16, sz.Height + 6);
                context.FillRectangle(Sfondo, pillola, pillola.Height / 2);
                context.DrawRectangle(new RenderPen(l.Colore, 1f), pillola, pillola.Height / 2);
                context.DrawString(l.Sigla, font, l.Colore, pillola.Left + 8, pillola.Top + 3);

                var prezzo = l.Prezzo.ToString("0.00", CultureInfo.InvariantCulture);
                var ps = context.MeasureString(prezzo, font);
                var box = new Rectangle(destra - ps.Width - 10, y - ps.Height / 2 - 2, ps.Width + 10, ps.Height + 4);
                context.FillRectangle(l.Colore, box, 2);
                context.DrawString(prezzo, font, Color.FromArgb(20, 20, 20), box.Left + 5, box.Top + 2);
                continue;
            }

            var x1 = Math.Max(area.Left, ChartInfo.GetXByBar(l.DaBarra, false));
            var x2 = l.ABarra >= 0 ? Math.Min(destra, ChartInfo.GetXByBar(l.ABarra, false)) : destra;
            if (x2 <= area.Left || x1 >= destra || x2 <= x1)
            {
                continue;
            }

            context.DrawLine(new RenderPen(l.Colore, 1f), x1, y, x2, y);
            var ts = context.MeasureString(l.Sigla, font);
            context.DrawString(l.Sigla, font, l.Colore, Math.Max(area.Left + 2, x2 - ts.Width - 4), y - ts.Height - 1);
        }
    }

    // ------------------------------------------------------------------ i livelli sigma

    private static DateTime TerzoVenerdi(int anno, int mese)
    {
        var d = new DateTime(anno, mese, 1);
        while (d.DayOfWeek != DayOfWeek.Friday)
        {
            d = d.AddDays(1);
        }

        return d.AddDays(14);
    }

    private static DateTime Lunedi(DateTime d) => d.AddDays(-(((int)d.DayOfWeek + 6) % 7)).Date;

    /// <summary>
    /// Day, Wk e Mo +-1 e +-2 sigma: il movimento atteso, fissato alla chiusura di cassa prima (ieri, l'ultima
    /// della settimana scorsa, l'ultima scadenza mensile). sigma = chiusura x volatilita' x radice(giorni / 252).
    /// </summary>
    private Sigma[] LivelliSigma(int ultima)
    {
        var vol = _vol;
        if (vol.Count == 0)
        {
            return Array.Empty<Sigma>();
        }

        var adesso = GetCandle(ultima).Time;
        var giorno = LeSedute.GiornoDiMercato(adesso).Date;
        var limite = adesso.AddDays(-50);
        var chiusure = new SortedDictionary<DateTime, decimal>();
        for (var i = ultima - 1; i >= 0; i--)
        {
            var c = GetCandle(i);
            if (c.Time < limite)
            {
                break;
            }

            var g = LeSedute.GiornoDiMercato(c.Time).Date;
            if (chiusure.ContainsKey(g))
            {
                continue;
            }

            // andando indietro, la prima candela di cassa di una giornata e' la sua ultima: la chiusura
            var (apre, chiude) = LeSedute.Cassa(g);
            if (c.Time >= apre && c.Time < chiude && adesso >= chiude)
            {
                chiusure[g] = c.Close;
            }
        }

        double? VolDi(DateTime d)
        {
            for (var k = 0; k <= 4; k++)
            {
                if (vol.TryGetValue(d.AddDays(-k), out var v))
                {
                    return v;
                }
            }

            return null;
        }

        var livelli = new List<Sigma>();
        void Aggiungi(string nome, DateTime? riferimento, double giorni, Color colore)
        {
            if (riferimento is not { } r || !chiusure.TryGetValue(r, out var chiusura) || VolDi(r) is not { } v)
            {
                return;
            }

            var sigma = (double)chiusura * v / 100 * Math.Sqrt(giorni / 252);
            foreach (var k in new[] { 1, 2 })
            {
                livelli.Add(new($"{nome} +{k}\u03C3", chiusura + (decimal)(sigma * k), colore));
                livelli.Add(new($"{nome} -{k}\u03C3", chiusura - (decimal)(sigma * k), colore));
            }
        }

        DateTime? UltimaData(Func<DateTime, bool> quale)
        {
            DateTime? trovata = null;
            foreach (var d in chiusure.Keys)
            {
                if (quale(d))
                {
                    trovata = d;
                }
            }

            return trovata;
        }

        Aggiungi("Day", UltimaData(d => d < giorno), 1, ColoreSigmaGiorno);
        Aggiungi("Wk", UltimaData(d => Lunedi(d) < Lunedi(giorno)), 5, ColoreSigmaLungo);

        // il mese va dall'ultima scadenza mensile (il terzo venerdi') alla prossima
        var scadenza = TerzoVenerdi(giorno.Year, giorno.Month);
        if (scadenza >= giorno)
        {
            var prima = giorno.AddMonths(-1);
            scadenza = TerzoVenerdi(prima.Year, prima.Month);
        }

        var dopo = scadenza.AddMonths(1);
        var prossima = TerzoVenerdi(dopo.Year, dopo.Month);
        var sedute = 0;
        for (var d = scadenza.AddDays(1); d <= prossima; d = d.AddDays(1))
        {
            if (d.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday))
            {
                sedute++;
            }
        }

        Aggiungi("Mo", UltimaData(d => d <= scadenza && d >= scadenza.AddDays(-4)), sedute, ColoreSigmaLungo);
        return livelli.ToArray();
    }

    private void DisegnaSigma(RenderContext context, Rectangle area, int destra)
    {
        var font = new RenderFont("Arial", Carattere);
        foreach (var l in _sigma)
        {
            var y = ChartInfo!.GetYByPrice(l.Prezzo, false);
            if (y < area.Top + 6 || y > area.Bottom - 6)
            {
                continue;
            }

#pragma warning disable CA1416
            context.DrawLine(new RenderPen(Color.FromArgb(110, l.Colore), 1f, DashStyle.Dot), area.Left, y, destra, y);
#pragma warning restore CA1416
            var testo = $"{l.Nome}  {l.Prezzo.ToString("0.00", CultureInfo.InvariantCulture)}";
            var sz = context.MeasureString(testo, font);
            var box = new Rectangle(destra - sz.Width - 10, y - sz.Height / 2 - 2, sz.Width + 10, sz.Height + 4);
            context.FillRectangle(l.Colore, box, 2);
            context.DrawString(testo, font, Color.FromArgb(20, 20, 20), box.Left + 5, box.Top + 2);
        }

        if (_sigma.Length > 0)
        {
            var nota = $"\u03C3 \u00B7 da {_volNome} a 30 giorni";
            var ns = context.MeasureString(nota, font);
            context.DrawString(nota, font, Color.FromArgb(150, 150, 152, 160), destra - ns.Width - 8, area.Bottom - ns.Height - 26);
        }
    }

    /// <summary>Il bordo destro dei dati, prima della scala dei prezzi (come nel Data Bridge e in TraderYush).</summary>
    private int DataAreaRight(RenderContext context, Rectangle area)
    {
        try
        {
            if (ChartInfo is { HidePriceAxis: false } chart)
            {
                var widest = chart.PriceChartContainer?.High ?? 0m;
                var text = widest.ToString(
                    string.IsNullOrWhiteSpace(chart.StringFormat) ? "0.##" : chart.StringFormat,
                    CultureInfo.InvariantCulture);
                var right = area.Right - (context.MeasureString(text, chart.PriceAxisFont).Width + 12);
                if (right > area.Left)
                {
                    return right;
                }
            }
        }
        catch
        {
            // font o container non pronti: si resta sul bordo dell'area
        }

        return area.Right;
    }
}
