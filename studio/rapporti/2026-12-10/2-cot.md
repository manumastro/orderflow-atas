# Fase 2 · Il COT · 2026-12-10

**Stato**: fatto (NQZ6 ed ESZ6 insieme)
**Dati**: `dati/cot.json` e `dati-ES/cot.json` (CFTC alla fonte, Legacy futures only e TFF), `dati/sedute-NQZ6.json`, `dati-ES/sedute-ESZ6.json`; raccolta 10 dicembre, 15:24-15:25 ora italiana (`raccolta.json`, nessun errore). COT al **martedi' 1 dicembre** (pubblicato venerdi' 4): **9 giorni** di eta'. Prezzi di adesso: NQZ6 26.520,75 alle 15:24, ESZ6 7.187,25 alle 15:25 (bridge, prima della cassa).

**In una riga**: gli speculatori non sono sbilanciati su nessuno dei due indici; l'ultima settimana hanno solo alleggerito, e i due movimenti grossi del mese vanno in versi opposti, vendite sul Nasdaq e acquisti sull'S&P 500.

## In Parole Semplici

**Il punto**: chi specula sui futures di Nasdaq e S&P 500 non ha una scommessa estrema in nessuna direzione. Il fatto forte e' di tre settimane fa: il 17 novembre ha venduto molto il Nasdaq e comprato l'S&P 500. Oggi chi ha venduto il Nasdaq e' in guadagno, chi ha comprato l'S&P 500 e' in perdita.

**Dal piu' ampio al piu' vicino**

1. **Il quadro di fondo**: lunghi e corti si equivalgono su tutti e quattro gli indici americani.
   → Nessuno e' "tutto da una parte": il posizionamento non spinge da solo il prezzo.
2. **Il mese**: sul Nasdaq una vendita da record di tre anni il 17 novembre; sull'S&P 500 tre settimane di fila di ricoperture e acquisti.
   → I due indici si leggono in modo diverso: il Nasdaq ha avuto la mossa piu' violenta, l'S&P 500 quella piu' costante.
3. **L'ultima settimana (fino al 1 dicembre)**: su entrambi si sono chiuse posizioni da tutte e due le parti.
   → E' pulizia prima della scadenza di dicembre, non una nuova scommessa.
4. **Adesso**: il Nasdaq e' circa 240 punti sotto la zona dove si e' venduto il 17 novembre; l'S&P 500 sta proprio nella zona dove si e' comprato il 24 novembre.
   → Sull'S&P 500 il prezzo e' tornato dove i compratori di fine novembre sono in pari.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 26.760-26.975 (Nasdaq) | la zona di scambio del 17 novembre, giorno delle vendite forti | chi ha venduto li' torna in pari |
| circa 7.180-7.230 (S&P 500) | la zona di scambio del 24 novembre, giorno di acquisti forti | e' dove sta il prezzo adesso: sotto 7.180 quei compratori vanno in perdita |
| circa 7.320-7.350 (S&P 500) | la zona di scambio del 17 novembre, l'altro giorno di acquisti | chi ha comprato li' torna in pari |

**Quando**: venerdi' 11 dicembre, 21:30 ora italiana, il nuovo rapporto (dati di martedi' 8 dicembre, nella settimana della scadenza).
**Quanto e' provato**: i numeri sono misurati dalla fonte ufficiale. Che una zona del passato "attiri" il prezzo e' la lettura del corso, non provata su NQ; il rapporto non dice **quando**, e quale giorno della settimana si sono mosse le posizioni lo stimiamo noi.

**Le parole**: **COT** = il rapporto settimanale dell'ente americano dei futures su chi e' lungo e chi e' corto; **speculatori** = i grandi operatori non commerciali (fondi); **zona di scambio** (valore) = i prezzi dove passa il 70% del volume della seduta; **prezzo piu' scambiato** (POC) = il prezzo con piu' volume; **ricopertura** = chi era corto chiude comprando.

## I Fatti

**Passi 1-2: Legacy, solo Non-Commercial** `[1 · 27:46]` `[1 · 34:51]`. Report 1 dicembre; variazioni contro il 24 novembre; percentili su 3 anni (160 settimane).

| indice | long | short | netto | var. long | var. short | var. netto | pct netto | pct long | pct short |
|---|---|---|---|---|---|---|---|---|---|
| NASDAQ-100 mini | 75.815 | 60.054 | +15.761 | -5.405 | -6.737 | +1.332 | 45,6 | 39,7 | 55,1 |
| S&P 500 e-mini | 284.238 | 325.648 | -41.410 | -6.746 | -17.582 | +10.836 | 75,0 | 71,2 | 28,2 |
| Dow x5 | 14.345 | 10.248 | +4.097 | +516 | +3.975 | -3.459 | 46,2 | 34,6 | 20,5 |
| Russell 2000 mini | 107.864 | 125.545 | -17.681 | -11.372 | +9.354 | -20.726 | 57,5 | 95,5 | 87,2 |

Open interest (contratti aperti): NQ 311.327 (-1,7%), ES 2.093.279 (-3,9%). Nessuno dei quattro e' in settimana di rollover, ne' per l'OI ne' per il calendario.

**Passo 3, skew di fondo** (long contro short assoluti, da -1 a +1): NQ +0,116, ES -0,068, Dow +0,167, Russell -0,076.

**Passo 4, l'ultima variazione** `[1 · 30:01]`. Skew della variazione con soglia **0,30** (convenzione nostra che traduce il "30%" di `[1 · 33:12]`); z a 52 settimane della variazione del netto; percentile della variazione assoluta su 3 anni.

| report | NQ var. netto | skew | z52 | pct | ES var. netto | skew | z52 | pct |
|---|---|---|---|---|---|---|---|---|
| 1 dic | +1.332 | +0,11 | +0,18 | 15,4 | +10.836 | +0,445 | +0,24 | 28,2 |
| 24 nov | +10.124 | +1,00 | +0,91 | 75,0 | +41.720 | +0,733 | +1,11 | 72,4 |
| 17 nov | **-24.826** | -1,00 | **-2,11** | **99,4** | **+44.668** | +1,00 | **+1,22** | 75,6 |
| 10 nov | -13.742 | -1,00 | -1,19 | 87,2 | -9.220 | -0,347 | -0,27 | 23,1 |

Netto NQ: 29.131, 4.305, 14.429, 15.761. Netto ES: -138.634, -93.966, -52.246, -41.410.

**Passo 5, cross-confirm** `[1 · 32:31]`, segno della variazione del netto al 1 dicembre: NQ +, ES +, Dow -, Russell - (**2 su 4**, uguale rispetto a entrambi i principali). Il movimento piu' forte della settimana e' sul Russell (z -1,82, pct 91,7).

**Passo 6, la data sul prezzo** `[1 · 31:53]`. Seduta di cassa 09:30-16:00 New York (15:30-22:00 italiane), fasce da 1 punto (NQ) e 0,25 (ES), valore al 70%. Distanza = prezzo di adesso meno il livello.

| giorno | NQ POC | NQ valore | chiude | adesso dal POC | ES POC | ES valore | chiude | adesso dal POC |
|---|---|---|---|---|---|---|---|---|
| 1 dic | 27.473 | 27.207-27.523 | sopra | -952,25 | 7.415 | 7.399-7.423,25 | dentro | -227,75 |
| 24 nov | 26.271 | 26.131-26.366 | dentro | +249,75 | 7.215 | 7.181,75-7.228,5 | dentro | -27,75 |
| 17 nov | 26.975 | 26.759-27.117 | dentro | -454,25 | 7.348,5 | 7.322,25-7.372,5 | dentro | -161,25 |
| 10 nov | 27.800 | 27.613-27.861 | dentro | -1.279,25 | 7.518 | 7.503,5-7.538 | sopra | -330,75 |

Delta della seduta (aggressori a mercato, compratori meno venditori) il 17 novembre: NQ -3.067, ES +16.645; il 24: NQ -1.881, ES +20.755.

La settimana coperta dal report del 17 novembre (11-17 nov): NQ POC 28.350, valore 27.346-28.695, adesso 1.829,25 sotto il POC; ES POC 7.615,5, valore 7.440,25-7.674, adesso 428,25 sotto. La settimana del report del 1 dicembre (25 nov-1 dic): NQ valore 26.004-27.613, adesso dentro; ES valore 7.197,5-7.428,25, adesso 10,25 sotto il VAL.

**TFF, complemento** (Traders in Financial Futures: dealer, asset manager, leveraged funds; categorie **diverse** dalla Legacy).

| categoria, 1 dic | NQ netto | var. | z52 | pct netto | ES netto | var. | z52 | pct netto |
|---|---|---|---|---|---|---|---|---|
| dealer | -82.631 | +23.870 | +1,54 | 16,0 | -816.099 | +26.531 | +0,64 | 14,1 |
| asset manager | +82.414 | -4.056 | -0,67 | 76,3 | +931.356 | +14.806 | +0,52 | 48,7 |
| leveraged funds | -18.061 | -9.124 | -0,68 | 76,3 | -248.360 | -15.923 | -0,38 | 91,0 |

Il 17 novembre i leveraged funds: NQ -24.895 (z -1,98), ES +68.082 (z +1,31; e +69.258 il 10 novembre). Asset manager NQ: long al 96,8 percentile di 3 anni.

## Cosa Dicono Per NQ (E Per ES)

- **Lo skew di fondo e' neutro su tutti e quattro** (entro +-0,17): nessun lato tiene il libro. Il netto NQ al 45,6 percentile e' ordinario; ES al 75 e' "meno corto del solito", non un estremo.
- **Il 1 dicembre nessuno ha il piede sull'acceleratore su NQ** (skew 0,11 sotto 0,30, z 0,18). Su ES lo skew 0,445 dice "compratori", ma e' una riduzione dei corti piu' grande di quella dei lunghi, con OI in calo del 3,9%: **liquidazione**, e lo z (0,24) la dice ordinaria. Lo skew satura a +-1 quando i due lati vanno in versi opposti: per questo il confronto fra settimane si fa sullo z.
- **Chi guida**: la mossa piu' grande delle quattro settimane, sui due strumenti, e' **la vendita NQ del 17 novembre** (z -2,11, 99,4 percentile), fatta dai leveraged funds (TFF -24.895, stesso ordine di grandezza della Legacy). La mossa **piu' costante** e' su ES: tre settimane di netto che sale (da -138.634 a -41.410), con leveraged funds in ricopertura il 10 e il 17. **Osservazione**: nella stessa settimana i leveraged funds vendono NQ e ricomprano ES. Coerente con uno spread fra i due indici, ma il COT non lo puo' dire.
- **Dove concordano**: il 1 dicembre entrambi alleggeriscono i due lati (OI giu'); entrambi i prezzi sono sotto le sedute del 1 dicembre (NQ -3,81%, ES -3,11%) e del 10 novembre (circa -4,7% tutti e due).
- **Dove divergono, sul prezzo** (il passo "si torna sul prezzo", [il-framing-e-il-cot](../../../docs/research/metodo/il-framing-e-il-cot-si-leggono-insieme.md)): su NQ chi ha venduto il 17 novembre sta **sopra** il prezzo, cioe' in guadagno: il prezzo e' 238 punti sotto il VAL di quel giorno e 1.829 sotto il POC della settimana. Su ES chi ha comprato il 17 sta sopra il prezzo (in perdita, 161 punti dal POC), e il prezzo e' **dentro il valore del 24 novembre**, il secondo giorno di acquisti (5,5 punti sopra il VAL 7.181,75). Il 24 su NQ il prezzo e' 155 sopra il VAH: i compratori NQ di quel giorno sono in guadagno, quelli ES in pari.
- Sul 24 e il 17 il delta di seduta ha lo stesso segno del flusso COT su ES (positivo) e su NQ (negativo): **osservazione** di coincidenza, non un nesso misurato.
- **Il cross-confirm** (2 su 4) e' riportato com'e': la metrica cross-index **non ha retto** alla verifica ([analisi-istituzionale](../../../docs/research/metodo/analisi-istituzionale.md)). La TFF non e' un sinonimo della Legacy: "Non-Commercial" esiste solo in Legacy.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| **NQ 26.759 / 26.975** (VAL / POC, valore fino a 27.117) | seduta del 17 nov, la variazione piu' grande (z -2,11) | posizionamento: rientro nel valore dove i Non-Commercial hanno aggiunto corti; li' tornano in pari. Ora 238,25 sopra il prezzo |
| NQ 26.366 / 26.271 (VAH / POC) | seduta del 24 nov (z +0,91) | posizionamento: sotto il VAH i compratori del 24 perdono il guadagno. Ora 154,75 sotto il prezzo |
| **ES 7.322,25 / 7.348,5** (VAL / POC, valore fino a 7.372,5) | seduta del 17 nov, la variazione piu' grande su ES (z +1,22) | posizionamento: i compratori del 17 tornano in pari. Ora 135 sopra il prezzo |
| **ES 7.181,75-7.228,5** (POC 7.215) | seduta del 24 nov (z +1,11) | posizionamento: il prezzo e' qui ora; sotto 7.181,75 i compratori del 24 sono sotto il loro valore |
| ven 11 dic, 21:30 | prossimo COT (dati dell'8 dic) | dice se la vendita NQ e la ricopertura ES continuano; cade nella settimana prima della scadenza del 18 dic |
| ven 18 dic | scadenza di NQZ6 ed ESZ6 | dopo il roll i livelli in punti Z6 vanno riportati sul marzo |

## Cosa Non Sappiamo

- **Il COT non dice quando.** Il report misura le posizioni al martedi': quale seduta della settimana le abbia mosse e' una stima. Il livello usa il giorno del report, come nel live; la settimana intera e' accanto.
- **Eta'**: 9 giorni. Il report dell'8 dicembre, venerdi' sera, ricade nella finestra di rollover per calendario (dal lunedi' 7, regola del collettore in `regola_rollover`, applicata da me alla data): sara' da leggere con la riserva.
- Le soglie (0,30 sullo skew, percentili, z) sono convenzioni: **nessuna soglia COT e' validata** in questo repository.
- La settimana NQ 25 nov-1 dic include il 26 novembre (Thanksgiving, 24.925 contratti): il profilo della settimana lo pesa poco, ma c'e'.
- **lacuna del collettore**: `dati/sedute-NQZ6.json` non contiene la seduta del **4 dicembre** (c'e' in `sedute-ESZ6.json`), con `sedute_non_in_cache: 0`; la scala dei POC NQ fra il 3 e il 7 dicembre e' incompleta.
- **lacuna del collettore**: nessun percentile storico dello skew di fondo e nessuna serie Legacy del **combinato futures e opzioni**: tutti i numeri sono futures only.
- **lacuna del collettore**: il composito a 90 sedute di ES copre 25 sedute (dal 5 novembre), non 90.

## Per Il Quadro

1. **Posizionamento contro la macro**: speculatori neutri su NQ (45,6 pct) e meno corti del solito su ES (75 pct) dopo tre settimane di ricoperture; asset manager NQ con long al 96,8 pct. Coerente col regime della fase 1?
2. **I livelli del passo 6 contro le opzioni**: NQ 26.759-26.975 (17 nov) e ES 7.181,75-7.228,5 (24 nov, dove sta il prezzo) e 7.322,25-7.348,5 (17 nov): confrontarli con muri e zero gamma di X-Ray in prezzi ES e con la GEX di NQ.
3. **Chi guida**: la vendita NQ del 17 novembre (leveraged funds, z -1,98) contro la ricopertura ES degli stessi fondi: il NQ piu' debole dal 1 dicembre (-3,81% contro -3,11%) va nella stessa direzione; da confrontare con la forza relativa nell'order flow.
4. **Scadenza**: COT dell'11 dicembre e scadenza del 18 nella stessa finestra: la fase 3 dica quanto pesa l'open interest di dicembre.
