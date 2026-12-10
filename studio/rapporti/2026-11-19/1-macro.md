# Fase 1 · Macro · 2026-11-19 · NQZ6 ed ESZ6

**Stato**: parziale (manca il movimento ora per ora: la raccolta di stamattina e' solo macro, senza `ore-NQZ6.json` e `ore-ESZ6.json`; VXN, VIX9D, VIX3M e 10 anni fermi alla chiusura del 18/11)
**Dati**: `dati/macro.json` e `dati-ES/macro.json` (stesse fonti; ES aggiunge settori, `ampiezza_sp500`, trimestrali non
tech), `raccolta.json` di entrambi: raccolta alle 10:37, nessun errore. Freschezza: future, VIX, ZT=F, ZQ, dollaro, petrolio,
oro delle 10:21-10:27 di oggi; VXN, VIX9D, VIX3M alle 22:15 del 18/11, ^TNX alle 20:59; ETF, azioni e curva del Tesoro al
18/11; FRED giornalieri al 17/11. Scorte EIA del 18/11 dall'utente (EIA, `ir.eia.gov/wpsr/table1.csv` e `table4.csv`).

**In una riga**: tassi alti con i verbali che confermano rialzi gia' prezzati, paura alta ma in calo, dollaro vicino al
massimo, oro e credito al minimo dell'anno: un contesto di rischio, che l'IPO di Anthropic alleggerisce soprattutto su NQ.

## In Parole Semplici

**Il punto**: ieri sera i verbali della Fed hanno detto che quasi tutti vogliono alzare ancora i tassi. Il mercato lo
sapeva gia': i rendimenti lunghi sono perfino scesi. Stanotte la quotazione record di Anthropic ha spinto il Nasdaq: NQ e'
tornato sopra il massimo del dopo-Nvidia, ES no. Il mondo resta di rischio, con la paura in calo.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: i verbali confermano altri rialzi; quello del 9 dicembre e' dato per certo, il mezzo punto al 6%.
   → nessuna sorpresa: il denaro resta caro, ma i verbali non hanno aggiunto peso (10 anni dal 5,10 al 5,07%).
2. **La paura**: il VIX scende a 22,1 stamattina (24,6 ieri sera); quella a 9 giorni e' tornata sotto quella a 3 mesi.
   → cala ma resta alta (sopra l'87% dei giorni dell'anno): le opzioni si aspettano circa 575 punti su NQ, 105 su ES.
3. **Dollaro, oro, credito, petrolio**: dollaro vicino al massimo dell'anno, oro e obbligazioni fragili al minimo; petrolio giu'.
   → i soldi preferiscono il dollaro e il contante che rende: vento contrario per le azioni, senza segni di crisi.
4. **Chi guida**: ieri in borsa Nvidia -2,9% al minimo dell'anno, nonostante i conti; Amazon e Broadcom quasi +4%.
   → il Nasdaq (+0,4%) si regge sugli altri grandi; l'S&P (-0,3%) soffre per energia, salute e banche.
5. **La notte**: Anthropic raccoglie oltre 81 miliardi di dollari, la quotazione piu' grande di sempre; debutta oggi.
   → alle 10:27 NQ +1,7% (circa +457 punti), ES +0,9% (circa +68): l'entusiasmo per l'IA torna, la cassa dira' se regge.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa NQZ6 27.610 · ESZ6 7.435 | il massimo dopo Nvidia, 18/11 alle 00 | NQ e' gia' sopra, ES no: se anche ES lo supera, il rialzo si allarga all'S&P |
| circa NQZ6 27.190 · ESZ6 7.340 | la chiusura di ieri (Yahoo) | tornarci vuol dire cancellare il guadagno della notte |
| circa NQZ6 26.660 · ESZ6 7.310 | il minimo del 17/11 (studio di ieri) | un nuovo minimo della discesa |

**Quando**: 14:30 Philly Fed e sussidi · prima delle 15:30 Walmart · 15:30 debutto di Anthropic · 16:30 scorte di gas · 20/11 16:00 Michigan e scadenza mensile delle opzioni
**Cambia idea se**: Philly Fed o sussidi riaprono il mezzo punto a dicembre, o il debutto delude e NQ torna sotto la chiusura di ieri.
**Quanto e' provato**: i numeri sono misurati; il legame orario fra notizie e prezzo oggi non si misura (mancano le barre
orarie); che i tassi pesino piu' su NQ che su ES non e' provato nel repository; la giornata attesa e' un modello.

**Le parole**: **VIX / VXN** = quanto movimento si aspettano le opzioni su S&P e Nasdaq-100 nei 30 giorni, in % annua;
**verbali** = il resoconto della riunione Fed del 28 ottobre; **pb** = punti base, centesimi di punto percentuale.

## I Fatti

**Da ieri pomeriggio a stamattina** (studio del 18/11 alle 15:15 contro i dati delle 10:27; le chiusure sono ricavate
dalla variazione arrotondata di Yahoo, ultimo / (1 + var), circa +-2 punti, fonte diversa dal bridge)

| | ieri 15:00-15:15 | ieri sera | stamattina |
|---|---|---|---|
| NQZ6 (bridge ieri, Yahoo NQ=F poi) | 27.231,5 | circa 27.188 (chiusura) | 27.644,25 (+1,68%) |
| ESZ6 (idem, ES=F) | 7.375,5 | circa 7.340 (chiusura) | 7.408,75 (+0,93%) |
| 10 anni (^TNX) | 5,101% | 5,066% (20:59, dopo i verbali) | non aggiornato |
| VIX | 23,85 | 24,56 (chiusura) | 22,10 (10:21) |
| future ZQ, rialzo atteso al 9/12 | +32,7 pb | | +34,4 pb (10:26) |
| Polymarket dicembre +25 / +50 o piu' / fermi | 92,5 / 4,9 / 3,2% | | 91,5 / 6,0 / 2,1% |

**Tassi** (Tesoro, curva par)

| data | 3M | 2A | 5A | 10A | 30A | 10A-2A | 10A-3M |
|---|---|---|---|---|---|---|---|
| 18/11 | 4,34 | 4,80 | 4,89 | 5,07 | 5,41 | +0,27 | +0,73 |
| 17/11 | 4,33 | 4,80 | 4,90 | 5,10 | 5,46 | +0,30 | +0,77 |
| 20/10 (20 sedute) | 4,26 | 4,79 | 4,94 | 5,12 | 5,42 | +0,33 | +0,86 |

- Il giorno dei verbali: corti fermi, lunghi in calo (30A -5 pb), TLT +0,84%; la curva si appiattisce. ZT=F stamattina
  101,887 (-0,016; e' un prezzo: il 2 anni sale appena). Fed funds effettivo 3,88% (17/11). Breakeven a 10 anni 2,19%
  (18/11, percentile a 2 anni 1,4): reale circa 2,9% (5,07 - 2,19). Inflazione di ottobre (FRED): CPI 4,08% a/a, core 2,87.
- **FOMC 9/12**. ZQ: dicembre 4,075%, gennaio 4,175%, febbraio 4,33%; +34,4 pb = +25 certi e circa il 38% di un secondo
  passo (metodo CME FedWatch, `fomc_future`); con il DFF come base +29,5. Febbraio circa 50 pb sopra il tasso di prima
  (3,83): due rialzi entro gennaio (lettura del prezzo). Polymarket: gennaio +25 62,5%; nessun taglio nel 2026 98,3%.
- **Verbali** (solo titoli, il testo del feed Fed e' vuoto): "quasi tutti si aspettano altri rialzi" (Bloomberg 21:52),
  "timori sull'IA, un rialzo piu' grande resta sul tavolo" (Barron's 21:41); Barr alle 19:38 "rialzi probabili" (Reuters).

**Volatilita'** (Yahoo; percentile a 1 anno) VIX 22,10 alle 10:21 (24,56 alla chiusura del 18/11), percentile 87,0. Alla
chiusura del 18/11: VIX9D 23,95 (-10,3%), 90,0; VIX3M 24,29, 89,2; VXN 33,12 (-3,8%), 98,0. Struttura: VIX9D < VIX3M (non
piu' invertita), VIX appena sopra VIX3M (24,56 contro 24,29): quasi piatta. Realizzata a 20 sedute NQ=F 33,9%, ES=F 22,3%.
Giornata a una deviazione standard (VXN o VIX / 15,9): circa 577 punti NQZ6 (VXN di ieri sera), 103 ESZ6 (VIX di oggi). **Modello**.

**Dollaro, petrolio, oro, credito** (Yahoo; future alle 10:27, ETF al 18/11; 1g / 20 sedute in %, percentile a 1 anno)
DXY 103,70, -0,16 / +2,05, 99,6; WTI 82,59, -0,80 / -16,97, 42,5; oro 3.729,1, -0,34 / -8,16, 0,0 (nuovo minimo dell'anno);
TLT 80,22, +0,84 / -0,02, 9,2; HYG 76,65, +0,03 / -0,43, 0,4. Spread high yield 3,43 punti % (FRED, 17/11, +9 pb, percentile
93,9); stress St. Louis -0,87 (13/11, da -0,49: meno stress). **Scorte EIA** (settimana al 13/11, uscite il 18/11 alle 16:30):
greggio +3,38 M barili (attese +0,4), benzina +5,19 M, distillati +1,57 M, Cushing -1,21 M, riserva strategica -3,17 M.

**Chi guida** (Yahoo; ETF e azioni al 18/11, future alle 10:27; in %)

| | 1g | 5g | 20g | percentile 1a |
|---|---|---|---|---|
| NQ=F · ES=F | +1,68 · +0,93 (oggi) | -2,61 · -2,71 | -5,14 · -3,84 | 46,8 · 50,8 |
| QQQ · SPY | +0,39 · -0,31 | -4,47 · -3,90 | -9,06 · -5,55 | 43,8 · 46,6 |
| RSP (titolo medio) | -0,15 | -3,24 | -0,56 | 80,5 |
| SMH (chip) · IWM (piccole) | -0,12 · +0,40 | -9,35 · -4,58 | -17,45 · -2,30 | 40,6 · 41,0 |

Le grandi il 18/11: AMZN +3,82, AVGO +3,64, TSLA +0,95, GOOGL +0,80, MSFT +0,40, AAPL +0,15, META -0,40, NVDA -2,89 (150,96,
minimo dell'anno; 20g -32,0). **Ampiezza S&P**: RSP meno SPY +0,16 a 1 giorno, +0,66 a 5, +4,99 a 20; settori 5 su 11 in
salita, mediana -0,05%: migliore XLY +1,79, peggiori XLE -3,27, XLV -2,20, XLF -1,14 (KRE -0,47); a 5 sedute 0 su 11.
**Trimestrali**: WMT oggi prima dell'apertura (EPS atteso 0,64 $), CRM il 2/12; lista NQ vuota. **Sentiment**: Fear & Greed 26,5, "paura" (40,3 una settimana fa).

**Calendario** (Forex Factory, ore italiane)

| quando | evento | attesa | prec. | uscito |
|---|---|---|---|---|
| 18/11 16:30 | scorte EIA di greggio (non nel collettore) | +0,4 M | | +3,38 M (EIA) |
| 19/11 14:30 | Philly Fed · sussidi | 20,6 · 198 mila | 20,9 · 200 | |
| 19/11 16:30 | scorte di gas (non nel collettore; Forex Factory via utente) | +25 mld piedi cubi | +61 | |
| 20/11 16:00 | Michigan finale · attese d'inflazione | 51,7 | 51,0 · 4,3% | |
| 20/11 cassa | scadenza mensile delle opzioni (terzo venerdi') | | | |

**Le notizie** (ora italiana; nessun movimento orario: le barre non sono nei dati)

| ora | notizia (fonte) | movimento disponibile |
|---|---|---|
| 18/11 19:38-23:48 | Barr e i verbali: quasi tutti per altri rialzi (Reuters, Bloomberg, AP) | 10 anni 5,10 -> 5,07 a fine giornata |
| 18/11 cassa | NVDA -2,9% al minimo dell'anno dopo i conti; energia -3,3% dopo le scorte | QQQ +0,39, SPY -0,31 |
| 19/11 02:13 | IPO di Anthropic oltre 81 miliardi $, debutto oggi sul Nasdaq come ANT (CNBC; Reuters 10:09) | NQ=F +1,68, ES=F +0,93 |
| 19/11 10:02-10:34 | Trump, Xi e Putin a Shenzhen: armi nucleari, Ucraina (CNBC) | nessuno misurabile |

Rumore: Kress (CEO ad interim di Nvidia) ai dipendenti, 00:45; Musk su Zelensky e Huang; Takaichi in Cina. Titoli che non tornano: "Wall Street chiude mista dopo i verbali"
(Reuters) datato 18/11 11:28, prima dei verbali; "oro sotto 4.000" con l'oro gia' a 3.729; rendimenti "in calo" (WSJ 05:35) e "in salita" (09:33).

## Cosa Dicono Per NQ E ES

1. **I verbali hanno confermato, non sorpreso.** Future +32,7 -> +34,4 pb, il +50 su Polymarket da 4,9 a 6,0%; ma i lunghi
   scendono e il breakeven e' al minimo di due anni: il mercato crede che la Fed tenga l'inflazione. Stretta sui corti,
   sollievo sui lunghi, che in teoria pesa meno sui titoli di crescita: **osservazione**, non provata nel repository.
2. **La paura si sgonfia dal davanti.** VIX9D -10% e sotto il VIX3M: l'inversione di ieri si e' chiusa. Il VXN (33,1) e'
   pari alla realizzata di NQ=F (33,9): le opzioni non prezzano piu' del movimento gia' visto.
3. **Liquidita' stretta, senza crisi.** Dollaro e oro ai poli dell'anno, HYG a un passo dal minimo, spread in allargamento;
   lo stress di St. Louis scende. Le scorte EIA sopra le attese accompagnano il calo dell'energia: **coincidenza**, l'ora non si misura.
4. **Chi guida: NQ, ma non Nvidia.** Il giorno dopo i conti NVDA tocca il minimo dell'anno e il Nasdaq sale con AMZN, AVGO,
   GOOGL. Stanotte NQ +1,68% contro ES +0,93%: circa 2 a 1, come le volatilita' (33,9 contro 22,3). **Dove divergono**: ieri
   dalle 15:15 alla chiusura ES circa -35 punti (-0,5%), NQ circa -44 (-0,2%), con energia, salute e finanziari in calo;
   stamattina NQ e' sopra il massimo del dopo-Nvidia (27.610), ES ancora 26 punti sotto il suo (7.435).
5. **Il tema della notte e' l'IA, non i tassi.** I titoli legano il rialzo dei future all'IPO di Anthropic (Reuters,
   Investing, Moneycontrol). Il debutto alle 15:30 e' un evento per NQ prima che per ES: **osservazione**.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQZ6 27.609,75 · ESZ6 7.434,75 | massimo dopo Nvidia, 18/11 ora 00 (bridge, studio di ieri) | NQ sopra, ES sotto: la misura della divergenza |
| circa NQZ6 27.188 · ESZ6 7.340 | chiusura del 18/11 (Yahoo, ricavata) | sotto: il guadagno della notte cancellato |
| NQZ6 26.658,5 · ESZ6 7.308 | minimo del 17/11 ora 16 (bridge, studio di ieri) | sotto: nuovo minimo della sequenza |
| circa +-577 NQZ6 · +-103 ESZ6 | VXN e VIX divisi per 15,9 | la scala di una giornata normale per le opzioni (modello) |
| 19/11 14:30 e 15:30 · 20/11 16:00 · 9/12 | Philly Fed, sussidi, Anthropic · Michigan e scadenza · FOMC | conferma o smentita dei rialzi prezzati |

## Cosa Non Sappiamo

- **Lacuna del collettore**: le barre orarie (`ore-NQZ6.json`, `ore-ESZ6.json`) non ci sono: non si sa cosa hanno fatto NQ
  ed ES alle 20:00 dei verbali, alle 16:30 delle scorte e nella notte di Anthropic; ci sono solo variazioni giornaliere Yahoo.
- **Lacuna del collettore**: VXN, VIX9D, VIX3M e ^TNX di oggi (Yahoo non li aggiorna prima della cassa); 2YY=F fermo al 13/10.
- **Lacuna del collettore**: il calendario non porta gli eventi a basso impatto (scorte di gas oggi alle 16:30, attese +25
  miliardi di piedi cubi, prima +61, da Forex Factory via utente), ne' gli esiti EIA, ne' la scadenza mensile; settimana prossima 404.
- **Lacuna del collettore**: il testo dei verbali (titolo senza testo); gli esiti delle trimestrali (NVDA, WMT) e dell'IPO.
- **Lacuna del collettore**: l'ampiezza del Nasdaq-100 dice "Nov 18" ma non torna con quella seduta (NVDA +1,66 contro
  -2,89, media +1,52 contro QQQ +0,39): sembra il pre-mercato di oggi, senza l'ora. Terzo giorno di fila.
- Le chiusure di ieri sono ricavate (+-2 punti) e confrontate con il bridge. I ZQ superano il 100% con piu' di un passo e
  cambiano di 5 pb con la base (3,83 o 3,88). Nessuno studio del repository lega tassi, dollaro o IPO a NQ o ES in giornata.

## Per Il Quadro

- Verbali da falchi ma lunghi in calo e breakeven al minimo di due anni: il COT (fase 2) e' coerente?
- Struttura della volatilita' non piu' invertita, VIX 22,1, scadenza mensile domani: la gamma (fase 3) smorza o amplifica?
- NQ sopra il massimo del dopo-Nvidia (27.610), ES sotto (7.435): la fase 4 vede il rialzo della notte sostenuto o sottile?
  Scala della giornata circa 577 punti NQZ6 e 103 ESZ6: confrontarla con il range della notte e i livelli di gamma.
