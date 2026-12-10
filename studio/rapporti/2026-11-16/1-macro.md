# Fase 1 · La Macro · 16 novembre 2026 · NQZ6 ed ESZ6

**Stato**: fatto (la struttura della volatilita' di oggi e' parziale: VXN, VIX9D e VIX3M sono di venerdi')
**Dati**: `macro.json` e `ore-*.json` di `dati/` e `dati-ES/` (settori, `ampiezza_sp500`, trimestrali S&P), i due
`raccolta.json`: raccolta 16/11 alle 15:24 italiane (14:24 UTC), errori nessuno. Freschezza: future, VIX, 10 anni,
fed funds future di oggi (15:09-15:14); Treasury 13/11; FRED 12-13/11 (stress 6/11); ETF, titoli, ampiezza 13/11;
VXN, VIX9D, VIX3M 13/11 22:15; 2YY=F fermo al 13/10. `esiti` vuoto (nessun evento della settimana uscito), niente web.

**In una riga**: tassi alti e in salita con un rialzo della Fed quasi certo a dicembre, volatilita' tesa ma senza
paura vicina, dollaro al massimo dell'anno, credito calmo; si vende la tecnologia e l'AI e si tiene il resto, e NQ
guida al ribasso con circa il doppio della mossa di ES.

## In Parole Semplici

**Il punto**: il mondo e' di tassi alti, e a dicembre la Fed (la banca centrale USA) quasi certamente li alza
ancora. Dentro questo mondo la tecnologia scende da sola: NQ perde il doppio di ES, e il titolo medio
dell'S&P regge. Oggi alle 18:00 parla il presidente della Fed; domani sera escono i conti di Nvidia.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: il Treasury a 10 anni rende il 5,1%, vicino al massimo dell'anno (5,31%); un rialzo Fed il 9 dicembre e' dato a circa 9 su 10.
   → I soldi costano tanto: in teoria pesa di piu' sui titoli valutati sugli utili lontani, cioe' la tecnologia.
2. **La paura**: il VIX (la paura sull'S&P) e' a 20,5, sopra 4 giorni su 5 dell'ultimo anno; il VXN (la paura sul Nasdaq) era 29,4 venerdi'.
   → Mercato teso, non in panico: venerdi' la paura a 9 giorni era sotto quella a 3 mesi.
3. **Dollaro, oro, credito**: il dollaro e' al massimo dell'anno, l'oro al minimo dell'anno; il credito delle aziende piu' deboli non si allarga.
   → Coerente con tassi in salita; non e' una fuga generale dal rischio.
4. **Chi guida**: in 20 sedute NQ -6,9%, ES -2,6%, l'S&P a pesi uguali +3,3%; Nvidia al minimo dell'anno, salute e consumi di base ai massimi.
   → Si vende la tecnologia e si compra il resto: ES scende meno perche' contiene il resto.
5. **Stanotte**: NQ da 28.279 a 27.554 (circa -725 punti, -2,6%), ES da 7.614 a 7.520 (circa -94, -1,2%), minimo fra le 13 e le 14 sulle notizie di Nvidia.
   → Oggi guida NQ, al ribasso: la mossa e' della tecnologia, non dei tassi (il 10 anni oggi scende un poco).

**Quando**: oggi 18:00 Warsh (presidente Fed) · domani 14:30 vendite al dettaglio, prima delle 15:30 Home Depot,
dopo le 22:00 Nvidia · mercoledi' 18/11 20:00 verbali della Fed
**Cambia idea se**: Warsh apre a una pausa e il 2 anni scende di molto; NQ torna a fare meglio di ES mentre il
titolo medio scende; la paura a 9 giorni supera quella a 3 mesi.
**Quanto e' provato**: i numeri sono misurati (fonti sotto); "tassi alti, tecnologia giu'" e' teoria, nessuno
studio del repo la prova su NQ; le notizie spiegano i movimenti solo per vicinanza d'orario.

**Le parole**: **VIX / VXN** = quanto le opzioni prezzano che l'S&P / il Nasdaq-100 si muoveranno nei prossimi
30 giorni, in % annua; **pesi uguali** = l'S&P dove ogni azienda conta uguale (il titolo medio); **credito** =
quanto rendono in piu' le obbligazioni delle aziende piu' rischiose.

## I Fatti

**Tassi** (home.treasury.gov, curva par; ^TNX e ZT=F da Yahoo di oggi; DFF, T10YIE, WALCL, STLFSI4 da FRED)

| | 3 mesi | 2 anni | 10 anni | 30 anni | 10A-2A | 10A-3M |
|---|---|---|---|---|---|---|
| 13/11 | 4,32% | 4,88% | 5,15% | 5,47% | 0,27 | 0,83 |
| 15/10 (20 sedute) | 4,28% | 4,77% | 5,10% | 5,43% | 0,33 | 0,82 |
| variazione | +4 pb | +11 pb | +5 pb | +4 pb | -6 pb | +1 pb |

- 10 anni oggi 5,135% alle 15:09, -1,9 pb sulla chiusura; percentile a un anno 92,8%, massimo 5,311%. ZT=F (future
  sul 2 anni, e' un **prezzo**: sale se il rendimento scende) 101,836, +0,07 alle 15:13.
- Fed funds effettivo 3,88% (12/11). Inflazione attesa a 10 anni (breakeven) 2,24% (13/11), percentile a 2 anni 11,6%.
  Bilancio Fed 6.758,9 mld $ (11/11, +10,7 mld). Stress finanziario St. Louis -0,49 (6/11; sotto zero = sotto la media).

**La Fed del 9 dicembre** (decisione alle 20:00 italiane)

- Polymarket (ora non data): +25 pb 87,5%, +50 pb o piu' 8,6%, fermi 3,5%; nessun taglio nel 2026 98,5%; primo
  taglio entro marzo 2027 9,5%, entro luglio 2027 50%.
- Future ZQ (CBOT, metodo CME FedWatch, 15:09-15:10): dicembre 4,07%, gennaio 4,17%, tasso prima 3,83%; variazione
  attesa +34,4 pb, "probabilita'" 137,8%.

**Volatilita'** (Yahoo; realizzata dal bridge, rendimenti log a 5 minuti annualizzati con 276 x 252)

| | ultimo | ora | percentile 1 anno | realizzata |
|---|---|---|---|---|
| VIX | 20,49 (+1,19) | 16/11 15:09 | 82,6 | ES 20 sedute 21,4; ESZ6 24 ore 14,7 |
| VIX9D / VIX3M | 17,82 / 20,62 | 13/11 22:15 | 71,3 / 65,3 | struttura del 13/11: 17,82 < 19,30 < 20,62 (contango) |
| VXN | 29,38 | 13/11 22:15 | 91,6 (max 38,26) | NQ 20 sedute 33,8; NQZ6 24 ore 27,1, 4 ore 25,0 |

**Dollaro, materie prime, credito** (Yahoo; spread da FRED)

| | ultimo | 5 sedute | 20 sedute | percentile 1 anno |
|---|---|---|---|---|
| dollaro DXY (16/11 15:14) | 103,46 | +1,78% | +1,45% | 100 (massimo) |
| petrolio WTI (16/11) | 87,43 | +0,67% | -15,66% | 53 |
| oro (16/11) | 3.867,7 | -6,0% | -7,03% | 0,4 (minimo) |
| TLT / HYG (13/11) | 79,38 / 76,94 | -3,1 / -0,38% | -0,84 / +0,1% | 6 / 2,8 |
| spread high yield (12/11) | 3,20 punti % (-0,10) | | | 85,4 a 2 anni |

**Chi guida** (future alle 15:14 di oggi; ETF e titoli alla chiusura del 13/11)

| | 1 seduta | 5 sedute | 20 sedute | percentile 1 anno |
|---|---|---|---|---|
| NQ=F 27.660,5 | -1,33% | -1,26% | -6,94% | 46,6 |
| ES=F 7.536 | -0,62% | -0,51% | -2,57% | 62,5 |
| RSP (pesi uguali) | +0,2% | +2,37% | +3,3% | 95,6 |
| SMH (chip) | -2,99% | +4,91% | -9,83% | 45 |
| NVDA | -2,01% | -12,75% | -23,95% | 0 (minimo) |

- Altre grandi, 20 sedute: AAPL +3,7% (al massimo dell'anno), AMZN +6,7, MSFT -1,0, GOOGL -13,2, META -9,5, AVGO +5,6.
- Nasdaq-100 il 13/11 (api.nasdaq.com): 35 salgono, 50 scendono; media -1,32%, mediana -0,70%, pesata -1,17%.
- S&P (`ampiezza_sp500`): RSP meno SPY +0,56 punti in 1 seduta, -0,22 in 5, **+4,46 in 20**. Settori il 13/11: 7 su
  11 salgono, migliore XLP consumi di base +1,42%, peggiore XLK tecnologia -2,01%; in 20 sedute migliore XLV salute
  +6,87%, peggiore XLK -7,19%. Percentile 1 anno: XLP 100, XLF 99,2, XLV 98,4. KRE +0,3%, IWM -0,32%.
- Trimestrali (api.nasdaq.com): NVDA 17/11 dopo la chiusura, EPS atteso 2,49 $ (9,3% della capitalizzazione fra i
  grandi del Nasdaq-100); HD 17/11 prima della cassa, 3,86 $; WMT 19/11 prima della cassa, 0,64 $.
- Dati usciti (FRED, m/m dall'indice destagionalizzato, +-0,1 dal comunicato): CPI ottobre 0,35 (4,08 a/a), core 0,30
  (2,87); PPI ottobre 0,35 (6,52), core PPICOR 0,58; vendite al dettaglio settembre 0,77, esclusi auto 0,90; sussidi
  200 mila (sett. al 7/11, prec. 191); Philly Fed ottobre 20,9 (prec. 37,8).
- Sentiment (CNN Fear & Greed, ora non data): 37,8 "paura"; una settimana fa 31,5, un mese fa 18,2.

**Le notizie e l'ora** (barre di 60 minuti del bridge in ora italiana; NQZ6 / ESZ6)

| ora | notizia (fonte) | movimento nell'ora |
|---|---|---|
| 02:00 | nessuna nei feed | NQ 28.178 -> 27.866 (-312), ES 7.601,5 -> 7.563 (-38): senza causa nei dati |
| 05:10, 07:45 | dollaro su con i rendimenti; rendimenti giapponesi su (investingLive, Finimize) | ora 06: NQ -114, delta -1.090; ES -14, delta -1.093 |
| 10:14 | FMI: finanziamento circolare dell'AI oltre 1.000 mld $, due terzi a debito (CNBC) | ora 10: NQ -42, ES -6: rumore per il prezzo |
| 13:13-14:16 | chip AI alla Cina (Cantwell); voci sul ritorno di Huang, NVDA circa -4% pre-mercato (CNBC, TradingKey, IBD) | ora 13: NQ min 27.554, volume 21.702 (doppio); ES min 7.520, volume 37.130, delta -842 |
| 15:18 | Commercio USA chiude la via dei paesi terzi per il calcolo alla Cina (CNBC) | 15:00-15:25: NQ +44, ES +5,5: ancora nessun movimento |
| 10:17, 11:03 | rendimenti in calo in attesa di Warsh (CNBC, WSJ) | 10 anni -1,9 pb e NQ non sale: oggi i tassi non sono la causa |

## Cosa Dicono Per NQ Ed ES

1. **I tassi salgono dalla parte corta.** In 20 sedute il 2 anni +11 pb, il 10 anni +5: la curva si appiattisce
   perche' il mercato prezza la Fed (osservazione). Con l'inflazione attesa bassa (2,24%), il 10 anni al 5,1% e'
   quasi tutto tasso reale (differenza nostra). Per la teoria dello sconto pesa piu' su NQ, titoli di lunga durata,
   che su ES: **modello, non provato** su NQ nel repo.
2. **La Fed e' data per certa al rialzo, e i future dicono piu' di Polymarket.** ZQ da' +34 pb attesi, oltre un
   passo: il metodo vale per un passo solo, e il 137,8% si legge come "25 pb pieni piu' circa un terzo di un secondo
   passo" (lettura fuori dal dominio del metodo). Polymarket da' il +50 all'8,6%. Contro il fed funds effettivo
   (3,88%) la variazione e' +29 pb: il resto dipende dal tasso "prima". Warsh alle 18:00 parla con questo prezzo dentro.
3. **Volatilita' tesa, con la paura sul Nasdaq circa 10 punti sopra quella sull'S&P** (venerdi' VXN 29,4, VIX 19,3).
   La realizzata conferma: NQZ6 27,1 contro ESZ6 14,7 nelle 24 ore, circa 1,8 volte. Venerdi' la struttura era in
   contango; oggi il VIX (20,5) e' gia' al VIX3M di venerdi', ma il VIX3M di oggi non c'e'.
4. **Non e' una fuga dal rischio generale.** Spread high yield in calo, stress sotto zero, RSP al percentile 95,6,
   difensivi e finanziari ai massimi: la vendita e' di settore (tecnologia, chip, AI), coerente con le notizie
   (Nvidia, finanziamento circolare, IPO di Anthropic). HYG e TLT bassi per i tassi, non per il credito (osservazione).
5. **Chi guida: NQ, al ribasso.** In 20 sedute RSP fa +4,46 punti su SPY e NQ perde circa 2,7 volte ES; stanotte
   NQ -2,6% dal massimo, ES -1,2%. **Concordano** su direzione e ore (02, 06, 13). **Divergono** sull'ampiezza e sul
   delta delle 14 (NQ -483, ES +408). ES regge perche' contiene consumi di base, salute e finanziari; NQ no.
6. **Il calendario e' Nvidia.** Domani dopo le 22:00 il conto del titolo al minimo dell'anno (-24% in 20 sedute), il
   primo dopo l'uscita di Huang, con le voci di oggi sul suo ritorno. Per ES contano anche HD (domani) e WMT (19/11);
   le vendite al dettaglio di domani 14:30 sono attese in frenata (0,2% da 0,8%).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| 10 anni 5,31% | massimo a un anno (^TNX) | sopra, tassi a nuovi massimi: contesto peggiore per NQ (modello) |
| VXN 38,26; VIX9D sopra VIX3M | massimo a un anno (5/11); struttura | paura sul Nasdaq al picco dei chip; paura vicina (venerdi' no) |
| NQZ6 28.279,25 / 27.554; ESZ6 7.614,25 / 7.520 | massimo e minimo della notte (bridge) | il raggio della mossa di oggi; cosa c'e' intorno lo dicono le fasi 3 e 4 |
| 16/11 18:00 | Warsh, presidente Fed (Forex Factory, peso alto) | conferma o raffredda il rialzo; da guardare ZT=F e 10 anni |
| 17/11 14:30 | vendite al dettaglio ottobre (att. 0,2%, prec. 0,8; core 0,4, prec. 0,9) | un dato forte rafforza il +50 pb |
| 17/11 prima delle 15:30 / dopo le 22:00 | trimestrali HD (3,86 $) e NVDA (2,49 $) | ES (consumi) / NQ e chip |
| 18/11 20:00 e 9/12 20:00 | verbali del FOMC del 28/10; FOMC | quanto erano vicini al rialzo (voto 10-2); il rialzo prezzato |

## Cosa Non Sappiamo

- **lacuna del collettore**: `ore-<strumento>.json` copre 48 ore di calendario, e il lunedi' non contiene la seduta di
  venerdi' 13/11: manca cosa hanno fatto NQ ed ES nella cassa di venerdi'.
- **lacuna del collettore**: VXN, VIX9D e VIX3M di oggi (Yahoo li da' alla chiusura): struttura di oggi non misurabile.
- **lacuna del collettore**: `fomc_future` vale per un passo; con +34 pb attesi serve la scomposizione 25/50 pb.
- **lacuna del collettore**: le quotazioni pre-mercato delle grandi; il -4% di NVDA e' un titolo (TradingKey).
- 2YY=F fermo al 13/10: il 2 anni di oggi c'e' solo come prezzo (ZT=F). Fear & Greed e Polymarket senza ora. Il PPI
  core e' PPICOR di FRED, corrispondenza approssimata. Un titolo (Binance 14:06) dice "minimi trimestrali": per NQZ6
  non torna (26.366,5 il 6/11, da `eventi.json`), non si usa. Tassi -> tecnologia e notizie per orario: ipotesi.

## Per Il Quadro

1. **NQ guida al ribasso con circa il doppio della mossa di ES** (stanotte -2,6% contro -1,2%, realizzata 27,1 contro
   14,7): il COT e la gamma lo confermano? La gamma di ES (X-Ray) e quella di NQ dicono la stessa cosa?
2. **Rialzo Fed prezzato quasi al 100%, 10 anni al 5,1%**: coerente con le posizioni degli speculatori (COT)?
3. **Rotazione, non fuga**: RSP +4,46 punti su SPY in 20 sedute, difensivi ai massimi, credito calmo. La fase 4 dice
   se il flusso di ES in cassa segue i difensivi o la tecnologia.
4. **Nvidia domani dopo le 22:00**: la gamma vede la volatilita' attesa concentrata sulla scadenza dopo i conti?
