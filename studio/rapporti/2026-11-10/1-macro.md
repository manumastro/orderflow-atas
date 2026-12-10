# Fase 1 · La Macro · 10 novembre 2026 · NQZ6 ed ESZ6

**Stato**: parziale (manca il CPI di ottobre: esce alle 14:30, la raccolta e' delle 14:19; non trovato in due ricerche web)
**Dati**: `dati/macro.json`, `dati-ES/macro.json` (stessi numeri, piu' settori e ampiezza S&P), `dati/ore-NQZ6.json`, `dati-ES/ore-ESZ6.json`, `raccolta.json` di entrambe. Raccolta 14:19-14:20 ora italiana. Freschezza: future NQ, ES, dollaro, petrolio, oro alle 14:09; VIX alle 14:04; future sul 2 anni (ZT=F) e future sui fed funds alle 14:09; **VIX9D, VIX3M, VXN e 10 anni fermi alla chiusura del 9/11**; curva Treasury del 9/11; FRED giornalieri al 6/11; CPI, PPI e vendite di FRED al mese di settembre. Errori: ampiezza del Nasdaq-100 (HTTP 403); `esiti` vuoto; 2YY=F fermo al 13/10; scalini (server X-Ray spento, non e' di questa fase).

**In una riga**: Fed avviata verso un rialzo a dicembre quasi certo, rendimenti scesi in un mese ma risaliti con Waller, volatilita' alta tornata appena in contango, dollaro forte, credito largo ma fermo: un contesto di rischio in cui il Nasdaq, appeso ai chip, e' piu' fragile dell'S&P.

## In Parole Semplici

**Il punto**: la banca centrale americana si prepara ad alzare i tassi a dicembre, e oggi un suo governatore ha detto che il rialzo potrebbe essere anche doppio. Ieri le borse sono rimbalzate forte; stamattina il Nasdaq ha ceduto un po', l'S&P no. Il dato sull'inflazione delle 14:30 e' il fatto del giorno, e nei nostri file non c'e' ancora.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: i titoli di Stato a 10 anni rendono il 4,88%, ma un mese fa erano al 5,24%.
   → il costo del denaro resta alto; nell'ultimo mese pero' e' sceso, e questo ha aiutato le borse.
2. **La Fed**: i mercati danno per quasi certo un rialzo di un quarto di punto il 9 dicembre (circa 9 su 10), con una piccola parte che scommette su mezzo punto.
   → piu' la Fed stringe, piu' soffrono i titoli di crescita, cioe' il Nasdaq; e' l'idea comune, non uno studio nostro.
3. **La paura**: l'indice della paura sull'S&P (VIX) e' a 20, quello sul Nasdaq (VXN) a 29: alti rispetto all'ultimo anno, ma molto scesi ieri.
   → il mercato si aspetta ancora movimenti ampi, soprattutto sul Nasdaq; la paura di breve pero' non e' piu' sopra quella di lungo.
4. **Chi guida**: nell'ultimo mese il Nasdaq ha perso il 9%, l'S&P il 3,5%, e il titolo medio dell'S&P ha guadagnato il 3,6%.
   → i soldi sono usciti dai grandi della tecnologia e dai chip; ieri sono tornati, oggi di nuovo i chip pesano (il caso Nvidia).
5. **Oggi**: Waller alle 10:00 ha fatto scendere il Nasdaq di circa 150 punti in un'ora, poi recuperati; l'S&P ha perso 25 punti e li ha ripresi.
   → il mercato reagisce alle parole sui tassi; il CPI delle 14:30 e' la prova piu' grossa della settimana.

**Quando**: 14:30 inflazione CPI di ottobre · giovedi' 12 14:30 sussidi di disoccupazione · venerdi' 13 14:30 prezzi alla produzione (PPI) · 9 dicembre Fed
**Cambia idea se**: il CPI esce molto sotto l'attesa e la probabilita' del rialzo scende (allora la pressione dei tassi si allenta); o il VIX a 9 giorni torna sopra quello a 3 mesi (la paura di breve riprende).
**Quanto e' provato**: i numeri sono misurati (Treasury, FRED, Yahoo, Polymarket); il legame "tassi su, Nasdaq giu'" e' l'idea comune del mercato, nessuno studio del repository lo prova su NQ o ES.

**Le parole**: **rendimento** = quanto paga un titolo di Stato, l'anno; **punto base** = un centesimo di punto percentuale; **VIX / VXN** = la volatilita' che il mercato si aspetta per 30 giorni su S&P e Nasdaq; **contango** = la paura di lungo sopra quella di breve, la situazione normale; **CPI** = l'indice dei prezzi al consumo.

## I Fatti

**I tassi** (curva par Treasury del 9/11, home.treasury.gov; FRED al 6/11)

| scadenza | 9/11 | 6/11 | 9/10 (20 sedute fa) | in 20 sedute |
|---|---|---|---|---|
| 3 mesi | 4,24% | 4,19% | 4,25% | -1 pb |
| 2 anni | 4,56% | 4,51% | 4,80% | -24 pb |
| 10 anni | 4,88% | 4,86% | 5,24% | -36 pb |
| 30 anni | 5,26% | 5,26% | 5,60% | -34 pb |
| 10A - 2A | +0,32 | +0,35 | +0,44 | si appiattisce |
| 10A - 3M | +0,64 | +0,67 | +0,99 | si appiattisce |

- Oggi: il future sul 2 anni (ZT=F, un **prezzo**: scende quando il rendimento sale) 102,203 contro 102,348 di ieri, alle 14:09: il 2 anni sale. Il 10 anni di oggi non c'e' (^TNX fermo a 4,864% alle 20:59 del 9/11).
- Fed funds effettivo 3,88% (FRED, 6/11). Inflazione attesa a 10 anni 2,22% (FRED, 9/11; 4° percentile su due anni). Bilancio Fed 6.748 miliardi $ (4/11, +2,5 mld). Stress finanziario St. Louis -0,52 (30/10).

**La Fed del 9 dicembre**

| fonte | ora | lettura |
|---|---|---|
| future sui fed funds ZQZ26/ZQF27, metodo FedWatch | 14:09 | tasso da 3,85% a 4,14%: +29 pb attesi, cioe' 117% di un passo da 25 pb (un rialzo pieno e circa un 17% per il secondo) |
| Polymarket "Fed Decision in December?" | raccolta 14:19 | +25 pb 87,5%; +50 pb 4,5%; fermi 6,5%; taglio 0,8% |
| Polymarket, tasso a fine 2026 | idem | 4,25% al 86,3% |
| Polymarket, primo taglio | idem | entro aprile 2027 47%, luglio 2027 48% |

**La volatilita'** (Yahoo; percentile a un anno; vol. realizzata dal bridge, rendimenti log a 5 minuti annualizzati con 276 x 252)

| indice | valore | ora | giorno prima | percentile 1 anno |
|---|---|---|---|---|
| VIX | 20,06 | 10/11 14:04 | 19,92 | 81 |
| VIX9D | 19,88 | 9/11 22:15 | 27,18 | 82 |
| VIX3M | 20,85 | 9/11 22:15 | 24,60 | 71 |
| VXN | 28,97 | 9/11 22:00 | 34,02 | 90 (massimo 1 anno 38,26) |

- Struttura: il 6/11 VIX9D 27,18 sopra VIX3M 24,60 (**invertita**); il 9/11 VIX9D 19,88 < VIX 19,92 < VIX3M 20,85 (**contango sottile**). Oggi il confronto mescola le 14:04 con la chiusura di ieri.
- Realizzata ultime 24 ore: NQZ6 23,5%, ESZ6 13,9%. Implicita sopra realizzata: VXN di circa 5,5 punti, VIX di circa 6.
- Realizzata a 20 giorni, giornaliera (Yahoo): NQ 33,8%, ES 21,4% (rapporto circa 1,6).

**Dollaro, petrolio, oro, credito** (Yahoo, 14:09 per i future; ETF alla chiusura del 9/11; FRED)

| | ultimo | 1 giorno | 5 giorni | 20 giorni | percentile 1 anno |
|---|---|---|---|---|---|
| dollaro DXY | 101,78 | +0,13% | -0,09% | -0,39% | 92 |
| petrolio WTI | 84,85 | -2,30% | -11,70% | -9,87% | 50 |
| oro | 4.087,2 | -0,66% | +3,73% | -2,16% | 14 |
| HYG (obbligazioni ad alto rendimento) | 77,51 | +0,36% | +0,81% | +0,28% | 10 |
| TLT (Treasury oltre 20 anni) | 81,96 | +0,05% | +0,28% | +5,01% | 19 |
| spread high yield (FRED, 6/11) | 3,42 punti | -0,06 | | | 94 su due anni |

**Chi guida** (Yahoo; future alle 14:09, il resto alla chiusura del 9/11)

| | 1 giorno | 5 giorni | 20 giorni | percentile 1 anno |
|---|---|---|---|---|
| NQ=F (27.905,25) | -0,39% | -1,41% | -9,37% | 49 |
| ES=F (7.576,00) | +0,02% | -0,27% | -3,56% | 70 |
| QQQ / SPY / RSP | +3,54 / +2,37 / +2,27% | -0,26 / +0,08 / +0,44% | -8,94 / -3,27 / +3,64% | 50 / 70 / 96 |
| SMH (chip) / XLK / IWM | +5,05 / +3,73 / +3,23% | -4,11 / -1,92 / +1,21% | -17,53 / -12,98 / +1,66% | 46 / 50 / 63 |

- Le otto grandi il 9/11: AVGO +8,78%, TSLA +5,54%, META +5,12%, AMZN +2,94%, MSFT +2,75%, AAPL +2,43%, GOOGL +1,18%, **NVDA -4,27%**. A 20 giorni: NVDA -21,05% (percentile 10), GOOGL -18,31% (6), AAPL +2,85% e MSFT +0,74% vicino al massimo d'anno (99,6).
- S&P (`ampiezza_sp500`): RSP meno SPY -0,10 punti in 1 giorno, +0,36 in 5, **+6,91 in 20** (il titolo medio batte i grandi). Settori: 11 su 11 in salita il 9/11 (mediana +1,91%, migliore industriali +3,82%, peggiore energia +0,52%); in 20 giorni 7 su 11, migliore salute +9,50%, peggiore tecnologia -12,98%. Finanziari XLF percentile 96, salute 99, consumi di base 99.
- Ampiezza del Nasdaq-100 per titolo: non raccolta (HTTP 403).
- Trimestrali: nessuna nei prossimi 14 giorni fra le 14 grandi del Nasdaq e i 43 titoli dell'S&P cercati (api.nasdaq.com).

**Il sentiment**: Fear & Greed CNN 32,2 (paura), una settimana fa 23,5, un mese fa 43,5.

**Il calendario USD** (Forex Factory; ora italiana)

| giorno | ora | evento | attesa | precedente | uscito |
|---|---|---|---|---|---|
| mar 10/11 | 10:00 | Waller (Fed) | | | rialzo a dicembre probabile, aperto a 50 pb (CNBC 10:00) |
| mar 10/11 | 14:30 | CPI m/m | 0,3% | 0,6% | **non nei file** (raccolta 14:19); non trovato in 2 ricerche web |
| mar 10/11 | 14:30 | CPI core m/m | 0,2% | 0,3% | idem |
| mer 11/11 | | nessun evento USD in calendario | | | |
| gio 12/11 | 14:30 | sussidi di disoccupazione | 194 mila | 189 mila | |
| ven 13/11 | 14:30 | PPI m/m / core | 0,4% / 0,3% | 1,3% / 0,7% | |

- Riferimento settembre (FRED): CPI +0,65% m/m, 3,72% a/a; core +0,33% m/m, 2,57% a/a. Polymarket sul CPI annuo di ottobre: 3,7% al 93,6%.
- Prossimo FOMC 9/12 (federalreserve.gov). Settimana prossima non ancora pubblicata (404).

**Le ore** (bridge, barre orarie, ora italiana; l'ultima e' aperta, 20 minuti)

| finestra | NQZ6 | ESZ6 |
|---|---|---|
| 9/11 00:00-22:00 | 26.878,5 -> 28.073,25 (+1.195), minimo 26.751,25 alle 08 | 7.371 -> 7.580,25 (+209) |
| 9/11 cassa, ore 15-21 | 27.316,25 -> 28.004,75 (+689, +2,5%); ora 15 delta +2.902 | 7.466,75 -> 7.572 (+105, +1,4%); delta orario negativo dalle 17 alle 22 (-1.137 ... -9.474) |
| 10/11 ora 10 (Waller) | 28.022 -> min 27.870 (-152) -> 28.008,5; delta -281 | 7.591 -> min 7.566 (-25) -> 7.587,25; delta +1.867 |
| 10/11 00:00 -> 14:20 | 28.064 -> 27.882,25 (-182, -0,65%) | 7.580,75 -> 7.570,25 (-10,5, -0,14%) |
| 10/11 13:00-14:20 | 27.910,75 -> min 27.844,75 -> 27.882,25; delta ora 14 -292 | 7.575,5 -> min 7.566 -> 7.570,25 |

**Le notizie che contano** (feed RSS, ora italiana)

| ora | fonte | notizia | prezzo nell'ora |
|---|---|---|---|
| 10/11 10:00 | CNBC, Reuters, Bloomberg, FT | Waller: "propende" per un rialzo a dicembre, possibile mezzo punto | NQ -152 e recupera, ES -25; rendimenti in salita (WSJ 11:40) |
| 10/11 13:00 | CNBC | Huang (Nvidia) e la presunta spia cinese: il problema Cina si complica | NQ 13:00-14:20 fino a -66; "chip trascinano i future", Intel e Marvell -2% (NDTV 14:03) |
| 10/11 13:57 | CNBC | IPO di Anthropic: forchetta 70-78 $, quotazione dal 19/11 | stessa finestra, non separabile |
| 09/11 07:56 | TradingView | "pausa dopo il rally mostruoso della tecnologia, con un'eccezione" (NVDA) | descrive il 9/11: QQQ +3,5%, NVDA -4,3% |
| 10/11 13:45 | Reuters (sondaggio) | la Fed alzera' ancora a dicembre | nessun movimento proprio |

- **Rumore o non attuale**: ABC 09:36 "la Fed alza per la prima volta dal 2023" (il rialzo fu il 16/9, secondo il calendario del giro); WSJ 07:45 "in attesa dei risultati delle elezioni" (si sono tenute il 3/11); Hegseth e l'Iran (14:15), GLP-1, GM: nessun movimento orario associato.
- **Il rally del 9/11 non ha una causa nei feed**: e' una lacuna, non un'assenza di causa.

## Cosa Dicono Per NQ Ed ES

- **I tassi comandano il quadro.** Il rialzo a dicembre e' prezzato quasi per intero (117% di un passo nei future, 87,5% su Polymarket). Waller non ha aggiunto il rialzo, che c'era gia': ha aggiunto la coda del mezzo punto. **Osservazione**: la reazione delle 10 e' stata piccola e riassorbita in un'ora.
- **Il mese ha due facce.** I rendimenti lunghi sono scesi di circa 35 pb, ma NQ ha perso il 9,4%: il calo non viene dai tassi, viene dai chip (SMH -17,5%, NVDA -21%). L'S&P equipesato sale del 3,6% e sta al 96° percentile: e' una **rotazione**, non una fuga dal rischio. **Osservazione**, nessuno studio del repository lo misura.
- **Chi guida.** Sul mese guida l'S&P largo, e NQ e' il ritardatario. Il 9/11 NQ ha guidato il rimbalzo (+2,5% in cassa contro +1,4% di ES). Oggi torna la divergenza: NQ -0,65% dalla mezzanotte, ES -0,14%, sulla notizia di Nvidia. Il fattore che separa i due strumenti e' il gruppo dei chip, non la macro.
- **La volatilita'.** Il passaggio da struttura invertita (6/11) a contango sottile (9/11) dice che la paura di breve si e' sgonfiata. Il VXN al 90° percentile resta circa 9 punti sopra il VIX: il mercato chiede piu' protezione su NQ che su ES, coerente con la realizzata (23,5% contro 13,9% in 24 ore).
- **Il resto non spinge.** Il dollaro e' forte ma fermo; il petrolio scende (-11,7% in 5 giorni), e toglie un pezzo di inflazione attesa (breakeven al 4° percentile); il credito e' largo rispetto a due anni (spread al 94° percentile, HYG al 10°) ma in leggero miglioramento.
- **Il CPI e' il bivio di oggi.** L'attesa e' un rallentamento netto (0,3% da 0,6%; core 0,2% da 0,3%). Con il rialzo gia' prezzato, conta di piu' la coda del mezzo punto. In che direzione si muove lo strumento non lo dice questa fase.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQZ6 27.316 / ESZ6 7.467 | apertura delle ore di cassa del 9/11 (bridge) | tornarci cancellerebbe il rimbalzo del 9/11: misura di quanto regge |
| NQZ6 28.129 / ESZ6 7.600,5 | massimo del 9/11, ora 21 | il rimbalzo che si estende oltre il giorno di ieri |
| NQZ6 27.844,75 / ESZ6 7.566 | minimo di oggi fino alle 14:20 | il prezzo prima del CPI, riferimento della reazione |
| 10/11 14:30 | CPI di ottobre | il dato del giorno: la reazione si misura nell'ora 14 e 15 |
| 12/11 14:30 e 13/11 14:30 | sussidi; PPI (att. 0,4% da 1,3%) | la seconda prova d'inflazione della settimana |
| 9/12 | FOMC | rialzo +25 pb prezzato all'87,5-100% |

## Cosa Non Sappiamo

- **Il CPI di ottobre**: esce alle 14:30, dopo la raccolta delle 14:19. Due ricerche web non lo trovano. `lacuna del collettore: esiti vuoto, nemmeno il CPI con uscito null e il perche'`.
- `lacuna del collettore: ampiezza del Nasdaq-100 per titolo (api.nasdaq.com, HTTP 403)`: non si sa quanti titoli del Nasdaq partecipano.
- `lacuna del collettore: VIX9D, VIX3M, VXN e 10 anni di oggi` (Yahoo li da' solo alla chiusura del 9/11); `2YY=F fermo al 13/10`. La struttura della volatilita' di oggi non e' misurata.
- `lacuna del collettore: notizie del pomeriggio e sera del 9/11` (nessuna causa del rally in cassa nei feed); e i titoli non datati bene (ABC, WSJ) passano come freschi.
- **Trimestrali vuote**: l'elenco a 14 giorni e' vuoto anche per l'S&P; se una data non confermata manca dalla fonte, qui non si vede.
- Il legame tassi -> NQ e la rotazione verso il titolo medio sono **osservazioni**, non misure del repository. Il tasso attuale (3,75-4,00%) viene dal calendario del giro, non da `dati/`.

## Per Il Quadro

- Il rialzo di dicembre e' prezzato per intero: il posizionamento della fase 2 (COT) e' coerente con una Fed restrittiva gia' nota, o in ritardo?
- VXN 29 contro VIX 20, e contango sottile solo dal 9/11: la gamma della fase 3 su ES e NQ conferma una volatilita' che si comprime o no?
- La divergenza NQ-ES di oggi viene dai chip (Nvidia): l'order flow della fase 4 vede la stessa separazione nel delta (NQ ora 14 -292, ES ora 10 +1.867)?
- Il CPI delle 14:30 non c'e': il quadro va letto come "prima del dato", e la reazione va presa dal bridge dopo le 14:30.
