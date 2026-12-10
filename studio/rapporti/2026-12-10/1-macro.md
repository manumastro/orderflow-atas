# Fase 1 · La Macro · 10 dicembre 2026 (NQZ6 ed ESZ6)

**Stato**: parziale (manca l'esito di Broadcom, mancano le probabilita' dai future sui fed funds e la volatilita' di oggi a 9 giorni, 3 mesi e del Nasdaq)
**Dati**: `dati/macro.json` e `dati-ES/macro.json` (letti per intero; ES per settori, RSP-SPY e trimestrali non tech), `dati/ore-NQZ6.json`, `dati-ES/ore-ESZ6.json`, `raccolta.json` di entrambi. Raccolta 10/12 alle 15:25 ora italiana. Curva Treasury al 9/12; FRED giornalieri all'8/12 (breakeven al 9/12); CPI di novembre uscito oggi; VIX e 10 anni di oggi alle 15:09; VIX9D, VIX3M e VXN fermi al 9/12 22:15. Errori: `fomc_future` vuoto; in ES `scalini` in errore (manca il chart Daily, non tocca questa fase). Due ricerche web su Broadcom, senza esito.

**In una riga**: la Fed ha appena alzato i tassi e ne promette altri, il dollaro e' al massimo dell'anno, la paura e' alta ma non in panico, il credito e' debole; il Nasdaq guida la discesa per i dubbi sul finanziamento dell'intelligenza artificiale, e lo S&P segue con meno forza: un contesto di rischio.

## In Parole Semplici

**Il punto**: ieri sera la Fed ha alzato i tassi di un quarto di punto e ha detto che ne arriveranno altri. Il mercato l'aveva gia' messo nel prezzo e dopo un primo scossone si era ripreso. Stanotte e' tornato a scendere per i timori sui soldi che servono all'intelligenza artificiale, e l'inflazione di oggi, uscita come attesa, non ha cambiato niente.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: la Fed ha alzato i tassi per la seconda volta nel 2026, all'unanimita', e vede altri rialzi nel 2027; per gennaio le scommesse danno un altro rialzo al 70%.
   → Il denaro costa di piu' e costera' ancora di piu': e' un vento contrario per le azioni care, come quelle tecnologiche.
2. **La paura**: l'indice della paura sullo S&P (VIX) e' a quasi 22, piu' alto dell'84% dei giorni dell'ultimo anno; quello sul Nasdaq (VXN) a quasi 29.
   → Il mercato si aspetta movimenti ampi, ma la paura a breve non supera quella a tre mesi: non e' panico.
3. **Dollaro e credito**: il dollaro e' al massimo dell'anno; le obbligazioni delle aziende piu' rischiose sono vicine al minimo dell'anno.
   → Soldi che cercano riparo e prestiti piu' cari: entrambi pesano sulle azioni.
4. **Chi guida**: il Nasdaq scende piu' dello S&P (oggi -1,3% contro -1,0%, in un mese -6,8% contro -5,9%). Nell'ultimo mese l'azione media dello S&P ha fatto meglio dei colossi di oltre 2 punti.
   → Il problema sono i grandi titoli dell'intelligenza artificiale (Nvidia -21% in un mese), non tutto il mercato.
5. **Oggi**: alle 14:30 l'inflazione di novembre e' uscita in linea (3,7% in un anno), con quella di fondo appena sopra l'attesa. Il Nasdaq e' salito di circa 180 punti in pochi minuti e poi e' sceso sotto il punto di partenza.
   → Il dato non ha dato una direzione; pesa di piu' il tema dell'intelligenza artificiale della notte.

**Quando**: oggi dopo le 22:00 Costco · domani 11/12 alle 20:00 parla Waller (Fed) · lunedi' 14/12 dopo le 22:00 Oracle
**Quanto e' provato**: i numeri sono misurati (fonti accanto, sotto); il legame fra una notizia e il movimento di un'ora e' un'osservazione, non una prova. Di Broadcom non sappiamo i numeri: vediamo solo il movimento.

**Le parole**: **Fed** = la banca centrale americana; **VIX / VXN** = quanto il mercato delle opzioni si aspetta che S&P e Nasdaq si muovano nel prossimo mese, in % l'anno; **credito ad alto rendimento** = i prestiti alle aziende piu' fragili; **inflazione di fondo (core)** = senza cibo ed energia.

## I Fatti

**Il FOMC del 9/12 alle 20:00 (riunione della Fed sui tassi)**

| cosa | valore | fonte |
|---|---|---|
| decisione | +25 punti base (pb, centesimi di punto), unanime | CNBC 09/12 23:10, Reuters/Yahoo 22:07-23:21 |
| livello | limite alto 4,25% (prima 4,00%) | Forex Factory in `calendario`; DFF (tasso effettivo) 3,89% all'8/12, prima del rialzo |
| messaggio | altri rialzi nel 2027; Warsh: "l'inflazione e' troppo alta" | Reuters 10/12 11:43, BBC 09/12 22:02, AP 23:52 |
| rialzi nel 2026 | 2 (50 pb) al 99,9% | Polymarket |
| gennaio 2027 | +25 pb 69,5%, fermi 27,5%, taglio 1,8% | Polymarket, "Fed Decision in January?" |
| primo taglio | luglio 2027 al 51% (giugno 32,5%) | Polymarket |

**La reazione, barre orarie del bridge (ora italiana; la barra "20:00" va dalle 20:00 alle 21:00)**

| momento | NQZ6 (punti) | ESZ6 (punti) |
|---|---|---|
| prima del FOMC (chiusura 19:00-20:00) | 26.803,5 | 7.252,75 |
| minimo dopo FOMC (barre 20 e 21) | 26.370,5 (-433, -1,6%) | 7.163,25 (-89,5, -1,2%) |
| chiusura della cassa (barra 21, 22:00) | 26.885,75 (+82 sul pre-FOMC) | 7.264,5 (+11,75) |
| dopo la chiusura, barra 22 (Broadcom) | min 26.310, max 27.049,5, chiude 26.928 | min 7.136,5, max 7.295,25, chiude 7.275 |
| massimo della notte (barra 00) | 27.058 | 7.302 |
| minimo della notte (barra 02) | 26.323,75 (-734 dal massimo, -2,7%) | 7.169 (-133, -1,8%) |
| CPI, barra 14 | 26.662 -> max 26.840 -> min 26.496,5 -> 26.543,5 | 7.225,5 -> 7.259 -> 7.186,5 -> 7.192 |
| ultimo (15:25) | 26.521,25 | 7.188,5 |

Delta della barra 21 del 9/12 (contratti a mercato in acquisto meno in vendita): NQ -1.851, ES -2.570. Volatilita' realizzata sulle 24 ore (rendimenti a 5 minuti, annualizzata): NQ 36,8%, ES 24,6%.

**Broadcom (AVGO)**: risultati del trimestre non presenti in `macro.json` e non trovati con due ricerche (l'indice di ricerca arriva al trimestre di settembre). AVGO alla chiusura del 9/12: 316,37 $ (+1,39%, Yahoo, prima dei conti). Nel listino Nasdaq-100 letto alle 15:25: AVGO +0,27% (vedi la nota sull'ampiezza).

**Il CPI di novembre, 10/12 alle 14:30 (FRED, calcolato dall'indice)**

| | uscito | atteso | precedente |
|---|---|---|---|
| CPI m/m | -0,08% | -0,1% | +0,35% (FF 0,4%) |
| CPI a/a | 3,73% | 3,7% | 3,7% |
| core m/m | +0,24% | 0,2% | +0,30% |
| core a/a | 2,93% (da `fred.serie`, non in `esiti`) | 2,9% | FF 2,6% |

Altri dati FRED: sussidi 193 mila (settimana al 5/12; prima 181 mila); PPI ottobre +0,35% m/m, 6,5% a/a; vendite al dettaglio ottobre +0,21% m/m; Philly Fed novembre 6,3 (da 20,9).

**Tassi** (curva par Treasury, %)

| data | 3M | 2A | 10A | 30A | 10A-2A | 10A-3M |
|---|---|---|---|---|---|---|
| 9/12 | 4,38 | 4,78 | 4,92 | 5,31 | +0,14 | +0,54 |
| 8/12 | 4,37 | 4,83 | 5,01 | 5,38 | +0,18 | +0,64 |
| 9/11 (20 sedute fa) | 4,24 | 4,56 | 4,88 | 5,26 | +0,32 | +0,64 |

Oggi: 10 anni 4,961% alle 15:09 (+2,4 pb, Yahoo ^TNX); future sul 2 anni ZT=F -0,08 (prezzo giu' = rendimento su). Breakeven a 10 anni 2,11% (inflazione attesa; percentile a due anni 0,4). Spread high yield 3,60 punti (percentile a due anni 94,5). Stress St. Louis Fed -0,45 al 4/12. Bilancio Fed 6.738 mld $.

**Volatilita', dollaro, materie prime, credito** (Yahoo; pct = percentile a un anno)

| | ultimo | quando | 1g | 20g | pct |
|---|---|---|---|---|---|
| VIX | 21,84 | 10/12 15:09 | +1,11 punti | +16,8% | 84 |
| VIX9D / VIX3M | 21,69 / 22,08 | 9/12 22:15 | | | 82 / 81 |
| VXN | 28,87 | 9/12 22:15 | -1,63 punti | +1,1% | 85 |
| DXY | 105,13 | 10/12 15:14 | +0,46% | +2,16% | 100 |
| WTI | 82,73 | 10/12 15:14 | +0,88% | -4,39% | 39 |
| oro | 3.793,8 | 10/12 15:14 | -0,21% | -5,17% | 5 |
| HYG | 76,34 | 9/12 | +0,17% | -1,09% | 3 |
| TLT | 81,07 | 9/12 | +0,86% | +0,23% | 17 |

**Chi guida** (Yahoo; i future a oggi 15:14, il resto alla chiusura del 9/12)

| | 1g | 5g | 20g | pct |
|---|---|---|---|---|
| NQ=F | -1,31% | -4,06% | -6,81% | 37 |
| ES=F | -1,03% | -3,04% | -5,90% | 38 |
| QQQ / SPY / RSP (9/12) | +0,61 / +0,05 / +0,22% | -1,89 / -1,91 / -0,62% | -3,12 / -3,36 / -1,19% | 40 / 43 / 85 |
| SMH (9/12) | +3,04% | -4,32% | -9,90% | 35 |
| NVDA / MSFT / TSLA (9/12) | +2,28 / -3,98 / -4,30% | -12,5 / -3,9 / -17,8% | -21,4 / -14,1 / -8,1% | 1 / 52 / 12 |

RSP meno SPY: +0,17 (1g), +1,29 (5g), +2,17 punti (20g). Settori il 9/12: 5 su, 5 giu' (XLB migliore, XLV peggiore); in 20 giorni 3 su 11 salgono, XLK peggiore, XLC migliore. KRE (banche regionali) -10,9% in 20 giorni, pct 7. IWM +0,72% il 9/12.
Ampiezza Nasdaq-100 (api.nasdaq.com, letta alle 15:25, etichetta "Dec 9"): 5 salgono, 96 scendono, media -1,52%, pesata -1,09%; dei dieci grandi salgono solo META +0,75, TSLA +0,3, AVGO +0,3.

**Sentiment**: Fear & Greed 28 ("paura"), una settimana fa 41,9, un mese fa 37,4 (CNN).

**Le notizie, con il movimento accanto**

| ora | notizia | movimento |
|---|---|---|
| 9/12 20:00 | Fed +25 pb, unanime, altri rialzi (Fed, CNBC) | NQ -433 e ES -89,5 in un'ora e mezza, poi recupero sopra il pre-FOMC alla chiusura |
| 9/12 22:00 | trimestrale Broadcom (non nel feed) | barra 22: NQ escursione di 740 punti, ES 159; chiude sopra la cassa |
| 10/12 notte; titoli dalle 09:06 | Nscale sospende un data center per Anthropic: dubbi sul finanziamento dell'IA (Yahoo 09:06, Barchart 12:41, Quartz 13:33, Bloomberg 13:42) | barra 02: NQ -734 dal massimo della notte, ES -133. **Osservazione**: il feed non dice l'ora della prima notizia |
| 10/12 12:50-13:02 | Nvidia deposita in ritardo i conti, "esclusi gli esiti peggiori"; recupero dei chip (CNBC, Nasdaq) | barra 12: NQ max 26.768,75 (+134 dall'apertura dell'ora), ES 7.240,75 |
| 10/12 14:30 | CPI in linea, core appena sopra (CNBC 15:16, FRED) | barra 14: NQ +178 poi -344, chiude -119; ES +33,5 poi -72,5, chiude -33,5 |

Rumore (nessun movimento attribuibile): Putin, Banca nazionale svizzera a 0%, legge su Amazon a New York, guasto di Principal, bitcoin.

## Cosa Dicono Per NQ (ed ES)

1. **Il rialzo era atteso, la reazione si e' esaurita in cassa.** Polymarket dava +25 pb al 95,1% gia' il 3/12 (`eventi.json`). Il 2 anni e' sceso di 5 pb e il 10 anni di 9 pb nel giorno del FOMC: il mercato obbligazionario ha letto la Fed come credibile contro l'inflazione, non come una sorpresa. Coerente: breakeven al minimo di due anni (2,11%). **Osservazione**.
2. **La curva si appiattisce dal basso.** In 20 sedute il 2 anni +22 pb, il 10 anni +4: 10A-2A da +0,32 a +0,14. E' la forma tipica di una stretta in corso: i tassi brevi salgono con la Fed, quelli lunghi meno perche' il mercato si aspetta meno crescita. Per le azioni di crescita conta il livello dei tassi reali, che resta alto (10 anni vicino al 5%).
3. **NQ guida, ES segue.** In ogni tratto delle ultime 24 ore NQ si muove piu' di ES in percentuale (FOMC -1,6% contro -1,2%; notte -2,7% contro -1,8%). RSP batte SPY di 2,2 punti in un mese e solo 3 settori su 11 salgono in 20 giorni, con la tecnologia ultima: la debolezza e' concentrata nei grandi titoli dell'IA e nei semiconduttori (SMH -9,9%, NVDA al percentile 1). **Divergenza da tenere**: l'S&P medio regge meglio dell'S&P pesato, quindi ES dipende dagli stessi colossi che pesano su NQ.
4. **La paura e' alta ma non invertita.** VIX9D 21,69 sotto VIX3M 22,08 (al 9/12): struttura appena in contango (la paura a breve non supera quella a tre mesi). La volatilita' realizzata supera quella implicita su entrambi (NQ 36,8% contro VXN 28,9%; ES 24,6% contro VIX 21,8%): il mercato si muove piu' di quanto le opzioni prezzavano. Il VXN di oggi manca.
5. **Dollaro al massimo, credito al minimo.** DXY al percentile 100, HYG al 3, spread high yield al percentile 94,5 su due anni: condizioni finanziarie che si stringono. Lo stress St. Louis Fed resta sotto zero (sotto la media storica): stretta, non crisi.
6. **Il CPI non ha dato una direzione.** Headline e core in linea a un decimale; la barra delle 14 ha fatto avanti e indietro su NQ e ES e il prezzo e' tornato sotto i livelli della mattina. Il tema della giornata resta l'IA (Nscale, Nvidia), non l'inflazione.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 27.058 / ES 7.302 | massimo della notte (barra 00 del 10/12) | sopra, il calo della notte e' riassorbito: il tema IA perde peso |
| NQ 26.885,75 / ES 7.264,5 | chiusura della cassa del 9/12, dopo il FOMC | il riferimento della reazione al FOMC |
| NQ 26.370,5 / ES 7.163,25 | minimo della reazione al FOMC | sotto, il mercato rimangia il recupero post-FOMC |
| NQ 26.310-26.324 / ES 7.136,5-7.169 | minimi della barra 22 del 9/12 e della notte | posizionamento: i minimi di due shock diversi (Broadcom e Nscale) |
| 10/12 dopo le 22:00 | Costco (nel Nasdaq-100 e nello S&P) | trimestrale |
| 11/12 20:00 | Waller (Fed) | primo commento di un membro dopo il rialzo |
| 14/12 dopo le 22:00 | Oracle | trimestrale, tema IA e finanziamento dei data center |
| fine gennaio 2027 | prossimo FOMC (data non nel collettore; Polymarket scade il 28/1) | +25 pb al 69,5% |

## Cosa Non Sappiamo

- **I numeri di Broadcom**: lacuna del collettore: `trimestrali` non riporta gli esiti dei conti gia' usciti ne' il movimento del titolo dopo la chiusura. Due ricerche web senza risultato.
- lacuna del collettore: `fomc_future` vuoto (errore senza messaggio): manca la probabilita' dai future sui fed funds, resta solo Polymarket.
- lacuna del collettore: `calendario.prossimo_fomc` e' `null`; il calendario della settimana prossima non e' pubblicato (404).
- lacuna del collettore: VIX9D, VIX3M e VXN fermi al 9/12 22:15, 2YY=F al 9/12 16:07: la struttura della volatilita' di oggi non e' misurata.
- lacuna del collettore: il core CPI a/a non e' in `esiti` (preso da `fred.serie`, 2,93%).
- lacuna del collettore: l'ampiezza Nasdaq-100 porta l'etichetta "Dec 9" ma i numeri (96 su 101 in calo) contraddicono il +0,61% di QQQ del 9/12: sono quasi certamente le variazioni di oggi prima dell'apertura. Serve l'ora della fonte.
- lacuna del collettore: COST e' nel Nasdaq-100 ma compare solo nelle trimestrali di ES; ORCL e' etichettato "S&P 500 non tech".
- lacuna del collettore: i sussidi (193 mila) non sono nel calendario Forex Factory e l'ora d'uscita non e' nota.
- L'ora della prima notizia su Nscale: il calo delle 02:00 e' attribuito per **osservazione**, non per orario.
- Le barre orarie non dicono se il minimo della barra 22 del 9/12 venga prima o dopo la pubblicazione di Broadcom.

## Per Il Quadro

1. **NQ guida, ES segue con meno forza** (rapporto delle percentuali circa 1,3-1,5): le posizioni (COT) e le opzioni dicono lo stesso, o ES ha un sostegno suo?
2. **Volatilita' realizzata sopra l'implicita** (NQ 36,8 contro 28,9; ES 24,6 contro 21,8): coerente con un regime di gamma negativa nella fase 3?
3. **I minimi di tre shock** (FOMC 26.370,5 / 7.163,25; Broadcom 26.310 / 7.136,5; notte 26.323,75 / 7.169) stanno vicini: confrontarli con i livelli delle opzioni e con i profili delle sedute.
4. **Tassi in stretta e dollaro al massimo** con l'S&P medio che batte i colossi: compatibile con il netto degli speculatori sul Nasdaq nel COT?
