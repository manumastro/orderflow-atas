# Fase 1 · La Macro · 1 dicembre 2026 (NQZ6 ed ESZ6)

**Stato**: fatto (VXN fermo al 27/11 e struttura del VIX di oggi non misurata; vedi Cosa Non Sappiamo)
**Dati**: `dati/macro.json`, `dati-ES/macro.json` (raccolti 15:18 italiane, `errori` vuoto), `ore-NQZ6.json`, `ore-ESZ6.json` (bridge, ultima barra aperta alle 15:19), `raccolta.json` di NQ ed ES (errore solo sugli scalini: server X-Ray spento).
Freschezza: curva Treasury al 30/11; FRED giornalieri al 27/11, breakeven al 30/11, stress al 20/11; VIX, 10 anni e future fed funds di oggi 15:00-15:08; VIX9D, VIX3M, ETF e titoli alla chiusura del 30/11; **VXN al 27/11**. `esiti` vuoto: nessun dato USA uscito fra il 30/11 e le 15:18 di oggi, quindi nessuna ricerca web. Confronto con `../2026-11-27/1-macro.md`, `../2026-11-25/1-macro.md` e, per ottobre, `../2026-10-27/1-macro.md`.

**In una riga**: tassi a breve in salita verso un rialzo Fed dato per certo il 9 dicembre e 10 anni di nuovo al 5%, volatilita' scesa dal picco ma ancora alta con struttura quasi piatta, dollaro al massimo dell'anno, credito debole; dentro, un rimbalzo dal minimo del 25/11 che ha recuperato circa un terzo della discesa del Nasdaq, guidato dai grandi titoli e dai chip.

## In Parole Semplici

**Il punto**: da fine ottobre il mondo intorno al Nasdaq e all'S&P e' peggiorato e non e' ancora migliorato: la Fed si prepara ad alzare i tassi, il dollaro e' al massimo dell'anno, il credito e' debole.
Il crollo di novembre e' stato recuperato solo in parte, e la settimana decide molto: venerdi' escono i dati sul lavoro, il 9 la Fed.

**Dal piu' ampio al piu' vicino**

1. **Ottobre contro oggi**: a fine ottobre la Fed era attesa al rialzo a dicembre al 75%; oggi al 95%, e un altro a gennaio e' una moneta (53%).
   → Il costo del denaro sale invece di scendere: e' il contesto meno favorevole per i titoli tecnologici, che valgono per gli utili futuri.
2. **Il crollo di novembre**: dal massimo dell'anno al minimo del 25/11 il future Nasdaq ha perso circa il 20%, quello dell'S&P circa l'11%.
   → E' stata una caduta dei grandi della tecnologia e dei chip; il "titolo medio" dell'S&P e' quasi fermo sul mese.
3. **Il rimbalzo**: dal minimo il Nasdaq e' risalito di circa 2.200 punti (+9%), l'S&P di circa 400 (+6%); resta circa -13% e -6% dal massimo.
   → Il Nasdaq ha ripreso circa un terzo della discesa, l'S&P quasi meta'; il rimbalzo e' guidato dai grandi titoli, non da tutto il mercato.
4. **La paura**: l'indice della paura sull'S&P (VIX) e' a 20,9, da 31 del 25/11; l'indice "paura e avidita'" della CNN e' a 30, da 11 una settimana fa.
   → La paura cala ma resta sopra quella di quattro giorni su cinque dell'ultimo anno; il dollaro forte e il credito debole non hanno seguito il rimbalzo.
5. **Oggi**: il 10 anni americano torna al 5,00% alle 15:03; nell'ora delle 14 il Nasdaq perde circa 150 punti dal massimo di giornata, l'S&P circa 20.
   → E' la tensione della settimana: se le azioni salgono, i rendimenti salgono e la Fed ha meno ragioni per fermarsi.

**Quando**: oggi 16:00 ISM manifattura e posti vacanti (JOLTS) · 2/12 22:00 Salesforce · 3/12 16:00 ISM servizi · **4/12 14:30 occupati e disoccupazione** · 9/12 20:00 Fed, 22:00 Broadcom
**Quanto e' provato**: i numeri sono misurati alle loro fonti; il legame fra tassi, dollaro, credito e prezzo e' una lettura di contesto, non una regola provata su NQ o ES. La paura del Nasdaq (VXN) di oggi non e' nei dati.

**Le parole**: **Fed** = la banca centrale americana; **10 anni** = il rendimento del titolo di Stato a 10 anni; **VIX** = quanto il mercato delle opzioni si aspetta che l'S&P si muova nel prossimo mese; **credito debole** = le obbligazioni delle aziende piu' fragili valgono poco; **titolo medio** = l'S&P con ogni azienda a peso uguale (RSP).

## I Fatti

**Tassi** (curva par Treasury, home.treasury.gov; 20 sedute fa = 29/10)

| | 3 mesi | 2 anni | 10 anni | 30 anni | 10A-2A | 10A-3M |
|---|---|---|---|---|---|---|
| 30/11 | 4,32 | 4,74 | 4,93 | 5,31 | +0,19 | +0,61 |
| 27/11 | 4,35 | 4,69 | 4,94 | 5,33 | +0,25 | +0,59 |
| 29/10 | 4,18 | 4,61 | 4,98 | 5,32 | +0,37 | +0,80 |

- 10 anni oggi **5,004%** alle 15:03 (Yahoo ^TNX), +8 pb (punti base, centesimi di punto) sul 4,923 di ieri; percentile 88 a un anno, massimo 5,311. Future sul 2 anni ZT=F -0,11 alle 15:08 (prezzo giu' = rendimento su). Fed funds effettivo 3,88% (FRED DFF, 27/11).
- Breakeven a 10 anni (l'inflazione attesa dal mercato) 2,15% (FRED, 30/11), percentile 1,2 di due anni; era 2,34% il 26/10.
- Polymarket (gamma-api, ora della raccolta): 9/12 rialzo 25 pb **95,3%**, 50 pb 2,9%, fermo 1,8%; gennaio rialzo 53,5%, fermo 42,5%;
  zero tagli nel 2026 99,1%; fed funds a fine anno 4,25% al 94,9%. Il 27/11: 94,5% e 54,5%. Il 27/10: dicembre 75,5%.
- Future fed funds (Yahoo ZQ, 15:00-15:08, metodo CME FedWatch): dicembre implicito 4,075%, gennaio 4,17%, febbraio 4,315%;
  variazione attesa +32,7 pb. Il metodo stampa "130,9%": **non e' una probabilita'**; dice che un passo da 25 pb e' piu' che scontato. Bilancio Fed 6.732 miliardi $ (WALCL, 25/11).
- **Dati gia' usciti** (FRED; mensili di ottobre): PCE annuo 3,8%, core 3,3% (prima 3,6% e 3,1%; AP, 25/11); PIL 3T +4,3% (prima +3,4%; AP);
  CPI 4,08% annuo, core 2,87%; PPI domanda finale 6,52%; vendite al dettaglio +0,21% mensile (prima +0,83%);
  sussidi 189.000 al 21/11 (prima 202.000, percentile 1,9 di due anni); Philly Fed novembre 6,3 (prima 20,9).

**Volatilita'** (Yahoo; percentile a un anno)

| | ultimo | quando | 5 giorni | 20 giorni | percentile | 27/11 |
|---|---|---|---|---|---|---|
| VIX | 20,91 | oggi 15:03 | -20,7% | +0,4% | 82,4 | 25,50 |
| VIX9D | 22,89 | 30/11 22:15 | -43,8% | +18,9% | 86,1 | 29,61 (25/11) |
| VIX3M | 22,63 | 30/11 22:15 | -26,9% | +8,9% | 85,3 | 26,29 (25/11) |
| VXN | 33,34 | **27/11** 22:00 | -26,3% | +17,0% | 96,0 | 38,53 (25/11) |

Struttura al 30/11: VIX9D 22,89 sopra VIX3M 22,63 di 0,26 punti, **appena invertita, quasi piatta** (25/11: 3,3 punti). VIX di oggi sotto il VIX3M di ieri; massimo dell'anno 35,89.
Realizzata (bridge, log 5 minuti, 276x252) a 4/24/48 ore: NQ 18,6/25,5/23,6% (il 27/11: 34,6 a 48), ES 12,4/16,6/15,4%. A 20 giorni (Yahoo): NQ 45,3%, ES 30,9%.

**Dollaro, materie prime, credito** (Yahoo, future di oggi 15:08, ETF al 30/11; FRED)

| | ultimo | 1 giorno | 20 giorni | percentile | 27/11 |
|---|---|---|---|---|---|
| Dollaro DXY | 104,44 | +0,04% | +2,64% | **100** (massimo dell'anno) | 103,92 |
| Petrolio WTI | 85,71 | +4,02% | -11,1% | 49,2 | 84,47 |
| Oro | 3.665 | -0,03% | -7,7% | 2,0 (massimo 5.318) | 3.664 |
| HYG (high yield) | 76,62 | +0,01% | -1,05% | 2,4 (minimo 76,33) | 76,52 |
| TLT (Treasury 20+ anni) | 81,51 | +0,30% | -0,40% | 17,1 | 82,24 |

Spread high yield 3,68 punti (27/11, da 3,77), percentile 95,6 di due anni. Stress St. Louis Fed -0,07 (20/11, da -0,87), percentile 98,1.

**Chi guida** (Yahoo; future di oggi 15:08, ETF e titoli alla chiusura del 30/11)

| | 1 giorno | 5 giorni | 20 giorni | percentile | 20 giorni al 27/11 |
|---|---|---|---|---|---|
| NQ=F 27.220,75 | +0,44% | +1,54% | -3,22% | 44,4 | -9,83% |
| ES=F 7.382,5 | +0,43% | +1,76% | -2,53% | 48,0 | -5,84% |
| QQQ | +1,10% | +8,17% | -4,68% | 43,4 | |
| RSP (titolo medio) | -0,31% | +4,95% | -0,28% | 85,7 | -0,78% |
| SMH (chip) | +2,08% | +12,29% | -14,02% | 38,6 | -25,6% |
| XLK (tecnologia) | +1,06% | +8,62% | -9,84% | 43,4 | -18,4% |

- Le grandi, a 5 / 20 giorni: NVDA +21,5% / -25,5% (percentile 2), TSLA +19,6% / +3,5%, META +13,0% / +3,0%, GOOGL +11,3% / +5,5%,
  AVGO +6,5% / -0,6%, AMZN +4,8% / +7,7%, AAPL +3,3% / +2,7% (percentile 97,6), MSFT +0,6% / -6,7%.
- ES: RSP meno SPY **-0,94** punti a 1 giorno, **-1,30** a 5, +2,74 a 20 (il 27/11: +1,12, +1,99, +6,42). Settori a 5 giorni 11 su 11 in salita (mediana +4,21%, migliore comunicazioni XLC, peggiore consumi di base XLP);
  il 30/11 5 su 11, XLP -1,59%; a 20 giorni 6 su 11, XLC +9,4%, energia XLE -11,1%. KRE (banche regionali) -3,6%, IWM (Russell) -2,1% a 20 giorni.
- Dal massimo dell'anno (Yahoo `max_1a`) e dal minimo del 25/11 (bridge, rapporto del 27/11), al prezzo di oggi 15:08:
  NQ 31.483,25 → 25.027,5 (-20,5%) → 27.220,75: **-13,5%** dal massimo, **+8,8%** dal minimo, circa un terzo della discesa ripreso.
  ES 7.874 → 6.982,5 (-11,3%) → 7.382,5: **-6,2%** e **+5,7%**, circa il 45% ripreso. Il 27/10 NQ era a circa 29.600 (rapporto di allora).

**Sentiment**: CNN Fear & Greed 30,2, "paura"; una settimana fa 11,0, un mese fa 26,3. Il 27/11 era 19,9, il 27/10 29.

**Il calendario e cosa ha fatto lo strumento** (ora italiana; bridge, barre orarie)

| quando | evento | NQZ6 | ESZ6 |
|---|---|---|---|
| 27/11 15:19 | ultima barra del Black Friday (rapporto 27/11) | 26.624,5 | 7.294 |
| 30/11 00:00 | riapertura della settimana | 26.824,75 | 7.318 |
| 30/11 15:00-22:00 | cassa, nessun dato USA nei nostri dati | da 26.886 a 27.239,5 di massimo (ora 21), chiude 27.085 | fra 7.314,5 e 7.383,75, chiude 7.358 |
| 01/12 03:00 | notte asiatica (rialzo dei chip, notizia 01:41) | 27.098 → 27.292,5: circa +195 | 7.362 → 7.382: circa +20 |
| 01/12 11:00-12:00 | nessun evento | sale a 27.421,75, massimo di giornata | sale a 7.408 |
| 01/12 14:00 | 10 anni verso il 5% | 27.340 → 27.235, minimo 27.193 (alle 15:19: 27.190) | 7.398 → 7.387, minimo 7.377 (alle 15:19: 7.375) |

Volume orario della cassa del 30/11: NQ 50-115 mila contratti, ES 105-353 mila: di nuovo una seduta piena, dopo gli 8-14 mila del venerdi'.

Prossimi eventi (Forex Factory; attesa, tra parentesi il precedente): **oggi 16:00** ISM manifattura 55,0 (55,5), posti vacanti JOLTS 7,44 milioni (7,52);
**3/12 16:00** ISM servizi 54,6 (54,5); **4/12 14:30** occupati non agricoli 94 mila (165 mila), disoccupazione 4,1% (4,1%), salari orari +0,3% mensile (+0,4%);
**4/12 16:00** Michigan preliminare 53,4 (51,0), attese d'inflazione senza attesa (4,3%).
Trimestrali (api.nasdaq.com): Salesforce 2/12 dopo la chiusura (utile per azione atteso 2,41 $), Broadcom 9/12 (3,45 $),
Costco 10/12 (4,89 $), Oracle 14/12 (1,56 $). La settimana del 7/12 non e' pubblicata alla fonte (404).

**Le notizie** (ora italiana; CNBC e Google News)

| ora | notizia | prezzo nell'ora |
|---|---|---|
| 01/12 01:41 | Future in salita: rally dei chip in Asia | ora 03: NQ +195, ES +20; il rialzo vero arriva un'ora dopo il titolo |
| 01/12 10:15 | "Il rally AI si spegne, il Nasdaq cancella i guadagni; 10 anni vicino al 5%" | ora 10: NQ 27.167 → 27.152, ES 7.376 → 7.367: calo piccolo, il titolo esagera |
| 01/12 13:22-13:42 | Reuters: le banche d'affari attendono rialzi Fed nel 2027; "rendimenti in salto sulle scommesse di rialzo" | ora 14: NQ circa -106, ES circa -12 dall'apertura dell'ora: coerente |
| 01/12 14:19 | CNBC: un rimbalzo piu' grande del Nasdaq alzerebbe i rendimenti e spingerebbe la Fed | commento, non evento: descrive l'ora 14 |
| 01/12 15:17 | Huang (Nvidia) testimonia al Congresso, a porte chiuse | ora 15 (19 minuti): NQ 27.234 → 27.190; troppo presto per dire |
Rumore: Ford in Germania, Prada, Kim-Xi a Pechino, calendari dell'Avvento: nessun movimento misurabile attribuibile.

## Cosa Dicono Per NQ Ed ES

- **Da ottobre il regime dei tassi si e' stretto, non allentato.** Il 3 mesi sale di 14 pb in 20 sedute e sta 44 pb sopra il fed funds:
  il mercato monetario sconta il rialzo del 9/12. Il 2 anni sale (4,61 → 4,74), il 10 anni e' fermo intorno al 5%, la curva si appiattisce
  (10A-2A da +0,37 a +0,19). Breakeven al minimo di due anni con PCE al 3,8%: il mercato crede che la Fed fermera' l'inflazione a costo della crescita.
  **Osservazione**: per azioni a lunga durata come il Nasdaq e' il contesto di tassi meno favorevole; nessuno studio del repo lo misura su NQ.
- **La paura si e' sgonfiata in fretta, il resto no.** VIX da 31 (25/11) a 20,9; struttura da invertita di 3,3 punti a quasi piatta (regola della skill:
  VIX9D sopra VIX3M = paura vicina; oggi lo e' appena). Ma dollaro al massimo dell'anno, HYG al percentile 2,4 e oro al 2: **credito e dollaro
  non confermano il rimbalzo**. **Osservazione**, non regola.
- **Dove concordano**: stessa direzione in quasi ogni ora delle ultime 48; il calo dell'ora 14 di oggi e' in entrambi, mentre il 10 anni tocca il 5%.
- **Dove divergono**: il Nasdaq e' sceso di piu' (circa -20% contro -11%) e ha ripreso meno in proporzione (un terzo contro quasi meta').
  Nel rimbalzo guidano i grandi e i chip (NVDA +21,5%, SMH +12,3% in 5 giorni) e il titolo medio resta indietro (RSP meno SPY -1,3 a 5 giorni):
  a novembre ES era sorretto dai difensivi e dal titolo medio (+6,4 a 20 giorni il 27/11), oggi quel cuscinetto si e' ridotto a +2,7.
- **La settimana ha un nodo**: i dati sul lavoro del 4/12 (attesa 94 mila, meta' del mese prima) arrivano cinque giorni prima della Fed,
  con un rialzo gia' al 95% e gennaio sul filo (53,5%). **Osservazione**: un dato forte tocca gennaio piu' di dicembre.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 31.483,25 · ES 7.874 | massimo dell'anno, Yahoo `max_1a` | posizionamento: da dove e' partito il crollo (data non nei dati) |
| NQ 25.027,5 · ES 6.982,5 | minimo del 25/11, bridge | posizionamento: il fondo di novembre, NQ circa -20% dal massimo |
| NQ 27.421,75 · ES 7.408 | massimo di oggi (ora 12), bridge | posizionamento: fin dove e' arrivato il rimbalzo prima del 5% sul 10 anni |
| 10 anni 5,00% · massimo dell'anno 5,311% | Yahoo ^TNX | contesto: la soglia che i titoli di oggi legano al calo delle azioni |
| oggi 16:00 | ISM manifattura, JOLTS | dati di peso medio, dopo la raccolta |
| 2/12 22:00 | Salesforce | peso massimo non tech per ES |
| 4/12 14:30 | occupati, disoccupazione, salari | il dato di peso alto della settimana, ultimo prima della Fed |
| 9/12 20:00 · 22:00 | FOMC · Broadcom | la decisione scontata al 95% come rialzo; i chip, che guidano NQ |

## Cosa Non Sappiamo

- **lacuna del collettore**: VXN fermo al 27/11 22:00 (Yahoo non ha la chiusura del 30/11); VIX9D e VIX3M di oggi assenti: la struttura di oggi non e' misurata. 2YY=F fermo al 30/11 00:32.
- **lacuna del collettore**: `ampiezza` (Nasdaq-100) e' datata "Nov 30" ma da' GOOGL -0,46%, NVDA +3,62%, AAPL -0,59%, contro Yahoo del 30/11 GOOGL +7,35%, NVDA +1,37%, AAPL -1,27%. Le due fonti non concordano; non la uso, uso le variazioni a 5 e 20 giorni di Yahoo.
- **lacuna del collettore**: la probabilita' dai future fed funds supera il 100% (130,9%): il metodo non regge un passo gia' scontato.
- **lacuna del collettore**: il calendario non ha ADP (di solito il mercoledi') ne' i sussidi del giovedi': non so se mancano alla fonte o al filtro; manca la settimana del 7/12 (404).
- **lacuna del collettore**: la data del massimo dell'anno non e' in `quotazioni`; la chiusura del 27/11 non e' in `ore-*.json` (parte dal 30/11 00:00); le trimestrali di NQ cercano 14 nomi, Marvell (nelle notizie) non c'e'.
- `quotazioni` mescola il future di oggi (var_5g +1,5%) con ETF alla chiusura di ieri (QQQ +8,2%): le basi a 5 giorni non coincidono, non si confrontano fra loro.

## Per Il Quadro

1. Rialzo Fed al 95,3% e gennaio al 53,5%, 10 anni al 5%: il posizionamento (COT) e' coerente con un rimbalzo che va contro i tassi?
2. VIX da 31 a 20,9 e struttura quasi piatta, VXN fermo a 33,3 del 27/11: la gamma di NQ e di ES (fase 3) dice mercato che smorza o che amplifica?
3. Il rimbalzo e' dei grandi e dei chip (RSP meno SPY -1,3 a 5 giorni): l'order flow conferma che guida NQ, come nella discesa?
4. NQ ha ripreso un terzo della discesa (27.220,75 fra 25.027,5 e 31.483,25), ES il 45%: i livelli delle opzioni stanno vicino a 27.421,75 e 7.408?
