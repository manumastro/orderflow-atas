# Fase 3 · La Gamma · 11 novembre 2026, prima della cassa (NQZ6 ed ESZ6 insieme)

**Stato**: parziale (la catena di NQ ha perso dicembre e altre undici scadenze; la GEX viva di NQ e' di ieri)
**Dati**: `in-breve.json` di NQ (15:10) e di ES (15:09); `gex-NQZ6.json` (15:08, future 28.357,5 alle 15:10, bridge M1
28.356, differenza 1,5); `xray.json` (15:08, lettore vivo, spot SPX fermo alla chiusura); `opzioni-vive.json` (15:08, GEX viva
di NQ delle 18:17 di ieri); `quattro-domande-*.json` (15:08); `macro.json` (VIX 14:53, VXN chiusura di ieri). Errori: nessuno.

**In una riga**: le due letture si sono separate; su NQ le opzioni supposte frenano su ogni scadenza, su ES quelle
stimate accelerano ancora; ma la catena di NQ oggi e' monca, e il freno viene quasi tutto dalle opzioni di oggi.

## In Parole Semplici

**Il punto**: sul Nasdaq, se i dealer sono posizionati come si suppone, oggi frenerebbero i movimenti; sull'S&P la
stima del fornitore dice il contrario, li asseconderebbero. Questo dice quanto si muove, non in che verso. E la
lettura del Nasdaq oggi e' meno solida di ieri: manca la scadenza piu' grande.

**Dal piu' ampio al piu' vicino**

1. **La paura**: il Nasdaq prezzava ieri sera circa 28 punti di volatilita', l'S&P oggi circa 17-18.
   → tutti e due nelle ultime venti sedute si sono mossi piu' di quanto le opzioni prezzano: fase agitata.
2. **Le opzioni di oggi su NQ**: prezzano circa 270 punti fino a stasera (volatilita' 34%).
   → piu' di quanto NQ si e' mosso nelle ultime quattro ore: dopo la salita della notte, il ritmo e' calato.
3. **I dealer su NQ** (supposti, catena del CME): frenano su tutte le scadenze lette, col prezzo circa 600 punti sopra il punto di svolta.
   → ma quasi tutto il freno viene dalle opzioni di oggi, e la scadenza di dicembre (ieri la piu' grande) non c'e'.
4. **I dealer su ES** (stima di OptionsDepth sull'S&P): accelerano su oggi, domani e la mensile del 20.
   → il punto di svolta e' circa 70 punti di ES sopra il prezzo (meno dell'1%).
5. **La misura**: per un movimento dell'1% su NQ la copertura vale circa 1.000 contratti, lo 0,2% di una giornata.
   → piu' di ieri, ma ancora piccola: contesto, non motore.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.400 | strike con molte call, a 3 punti dal bordo alto del valore della notte | un muro delle opzioni su un bordo del valore: da guardare con l'order flow |
| NQ circa 28.500 | lo strike con piu' gamma di tutta la catena letta | dove la copertura delle call pesa di piu' |
| NQ circa 27.740 | il punto di svolta delle opzioni di NQ | sotto, il regime supposto passerebbe ad acceleratore |
| ES circa 7.687 | il punto di svolta stimato da X-Ray, portato su ES | sopra, per la stima, i market maker passerebbero a frenare |

**Quando**: 15:30 apre la cassa, X-Ray riparte con il prezzo vero dell'S&P · 22:00 scadono le opzioni di oggi.
**Cambia idea se**: la catena di NQ torna completa con dicembre (il segno di "tutte" puo' cambiare); NQ sotto 27.740; ES sopra circa 7.687.
**Quanto e' provato**: i numeri sono misurati; il segno dei dealer no (supposto su NQ, stimato da un fornitore su ES);
che questi prezzi tengano o si rompano non lo prova nessuno studio, e su 42 sedute di ES "accelera" non ha allargato la giornata.

**Le parole**: **dealer** = chi vende le opzioni e si copre col future; **freno** / **acceleratore** = si coprono contro /
nel verso del movimento; **punto di svolta** (zero gamma, flip) = dove si passa dall'uno all'altro; **muro** = strike dove la copertura pesa di piu'.

## I Fatti

**NQZ6, catena CME via ATAS** (`gex-NQZ6.json`, 15:08). GEX (gamma exposure: milioni di $ di future che i dealer
comprano o vendono per un movimento dell'1%). Convenzione A (fornitori e ATAS): dealer lunghi le call, corti le put.
Convenzione B [GPP]: dealer corti di tutto. Distanze dal bridge (28.356).

| orizzonte | GEX A | GEX B | zero gamma A | prezzo contro lo zero | call wall | put wall | pesi B |
|---|---|---|---|---|---|---|---|
| tutte (lette) | +579,6 | -1.082,6 | 27.737,8 | sopra di 618 (2,2%) | 28.500 | 28.500 | 28.500, 28.400, 28.600 |
| entro 7 giorni | +562,9 | -1.005,5 | 27.741,1 | sopra di 615 (2,2%) | 28.500 | 28.500 | 28.500, 28.400, 28.600 |
| 0DTE (11/11) | +491,1 | -695,9 | 27.751,2 | sopra di 605 (2,1%) | 28.500 | 28.500 | 28.500, 28.400, 28.600 |

**Completezza** (quotate su opzioni; OI stabile ovunque): 11/11 469/480 · 12/11 474/480 · **13/11 90/480** · 4/12 265/282 ·
11/12 267/276. **Saltate, zero quotate**: dodici, dal 16/11 al 3/12 e **la trimestrale del 18/12** (ieri OI 69.999,
GEX A -289,1). `oi_cambiato` nullo (primo calcolo del giorno). Volume delle opzioni dalle 00:00 italiane, notte compresa.

**Per scadenza** (GEX A; vol ATM; mossa attesa in punti fino alla scadenza): 11/11 +491,1, 34,1%, 270,7 · 12/11 +38,6,
28,8%, 484,7 · 13/11 +33,1, 28,6%, 641,1 · 4/12 +15,9, 23,4% · 11/12 +0,9, 23,5%.

**Strike pesanti** (GEX netta A; OI call/put; volume di oggi call/put): 28.500 (+177,2; 1.297/254; 397/30) · 28.400 (+81,6;
371/22; 186/109) · 28.600 (+47,0) · 28.425 (+32,2) · 28.300 (+31,7; 540/46; 272/298) · 28.200 (+15,5) · 28.325 (+15,4) ·
28.000 (+13,6; 227/112; 170/334) · 28.850 (-12,5; put 205) · 28.100 (+11,0; volume put 230).

**La scala** (gia' calcolata): A = 1.022 future per un 1% (283,6 punti), 0,19% del volume medio di cassa (541.436, 20 sedute);
B = 1.909, 0,35%.

**Volatilita'**: realizzata di NQ a 5 minuti 4 ore 13,5 · 24 ore 28,3 · 48 ore 25,1 · 20 sedute 36,5. VXN ufficiale 28,57,
ricostruito 28,2 (chiusura di ieri); Cboe NDX 28,2, QQQ 26,6 (ieri). VIX ufficiale 18,3 (14:53), ricostruito 16,5 (15:04).
Skew, put piu' care delle call: NQ 7,3, ES 7,2.

**ESZ6, solo X-Ray** (OptionsDepth su SPX, letto alle 15:08). Prezzo ES 7.615,25; spot SPX 7.522,77 fermo alla chiusura;
base ES-SPX 22,15 (mediana della cassa del 10/11). Gamma al prezzo -178,9: **acceleratore**. GEX dei market maker:
0DTE -7,3 (entro l'1%: -6,8; alle 11:59), 12/11 -5,9 (-5,7; 10:59), 20/11 -32,2 (-43,1; 21:59 di ieri); nelle quattro
domande -10,6, -7,6, -32,1. VIX 18,32 contro realizzata di ES a 20 sedute 23,0: **-4,7**; movimento atteso del giorno 88 punti.

## Cosa E' Cambiato Da Ieri (16:10)

- **Il prezzo**: NQ da 28.035 a 28.356 (+320); dalla chiusura di ieri +533 (+1,9%), ES +72,5 (+1,0%).
- **La catena di NQ ha perso dicembre**: ieri nessuna saltata, oggi dodici. Per questo cambiano gli strike pesanti (28.000
  aveva 5.134 put di OI, oggi 112) e "tutte" va da -218,3 a +579,6. Quanto viene dalla scadenza mancante e quanto dal
  prezzo salito sulle call non si separa. **Lo 0DTE** (11/11): ieri, come scadenza di domani, +134,2 e vol 44,5%; oggi
  +491,1 e 34,1%: cambia il prezzo, non le posizioni (come-si-leggono-le-opzioni-dal-vivo, passo 4).
- **La scala** da 389 a 1.022 future (0,07% → 0,19%); in B da 4.700 a 1.909, per la catena piu' corta.
- **ES**: gamma al prezzo da -163,9 a -178,9; zeri SPX da 7.653,9 e 7.742,9 a 7.665,1 e 7.714,0. Il segno non cambia.
- **Volatilita'**: VIX da 19,98 a circa 18,3; realizzata 4 ore di NQ da 48,5 a 13,5.

## Il Regime

**NQ**: **freno, concorde su tutte le scadenze lette** (A, supposta), prezzo 2,1-2,2% sopra lo zero. Ma lo 0DTE fa
l'85% della GEX letta, e manca la trimestrale che ieri da sola era -289,1: il "tutte" di oggi e' quasi solo la settimana.
**Convenzione B** [GPP]: se i dealer fossero corti di tutto, la copertura pesa di piu' a 28.500, 28.400 e 28.600, e il
regime sarebbe acceleratore ovunque. Il segno vero non si conosce. Il regime **dice quanto, non dove**.

## X-Ray

Lettore vivo, nessuna famiglia ferma per il file; ma il flusso dei firm e' del 10/11 e il profilo gamma delle 21:39 di
ieri. Prima della cassa lo spot SPX e' fermo: i livelli `observed` si rileggono dopo le 15:30. Segno stimato:
**acceleratore** al prezzo e su 0DTE, domani e 20/11. Zeri di oggi SPX 7.665,1 e 7.714,0 (circa 7.687 e 7.736 su ES);
acceleratore piu' forte SPX 7.513,5 (circa 7.536); per domani SPX 7.508,5 e 7.606 (circa 7.531 e 7.628). Flusso su
tutte: retail +544,9 da inizio giornata (ha comprato delta), -89,4 in 30 minuti; clienti professionali +88,0; sullo 0DTE
retail -238,4. Pressione 0DTE -114,8 alle 14:53 (-17,1 trenta minuti prima), verso non documentato. Riserva: stima di un
fornitore, su SPX, non provata; nessun gruppo anticipa l'indice [ricerca 2026-11-09-flusso-delle-opzioni-per-gruppo].

## NQ Ed ES Insieme

- **Il regime diverge**: NQ freno (A) a 2,2% dallo zero; ES acceleratore col flip a meno dell'1%. Ma A e' una
  supposizione, X-Ray una stima: in B anche NQ accelera. La divergenza puo' essere della convenzione, non del mercato.
- **Lo 0DTE**: su NQ e' quasi tutta la GEX (+491,1); su ES e' piccolo (-7,3) contro la mensile (-32,2).
- **I flussi non si confrontano oggi**: la GEX viva di NQ e' ferma a ieri; su X-Ray il retail compra delta su tutte e vende sullo 0DTE.
- **La paura**: VXN circa 10 punti sopra il VIX; implicita meno realizzata sotto -2 su tutti e due (ES -4,7; NQ circa -8 col VXN di ieri).
- **Chi guida**: dalla chiusura di ieri NQ +1,9%, ES +1,0%. Le opzioni non lo dicono: nessun paper prova che la gamma di
  un indice spieghi l'altro, ne' chi guida (ricerca 2026-11-09-opzioni-fra-indici, "La risposta breve"). I livelli non si convertono.

## Le Quattro Domande

- **Regime**: NQ, il file dice acceleratore ma legge la GEX viva di ieri (27.685, 18:17): **non vale**; con `gex.py`
  delle 15:08 e' freno. ES acceleratore ovunque. Esito: dice quanto, non dove; ipotesi D, su 42 sedute di ES il regime
  0DTE delle 9:35 non ha allargato la giornata (0,55 contro 0,74, p 0,24). "Con l'acceleratore i livelli tendono a
  rompersi" e' un'ipotesi del video, e quell'esito va nel verso opposto.
- **Meteo**: ES -4,7, "si muove piu' del prezzato" (soglia ±2, convenzionale). NQ: il file non la da' (VXN nullo).
  Lo 0DTE di NQ (34,1%) sta sopra la realizzata delle 4 ore (13,5): il contrario di ieri.
- **Muri sul bordo**: il muro del file (put wall 0DTE 27.850 sul VAH di ieri) e' della scadenza di ieri: scartato. Da
  `gex.py`: strike 28.400 (+81,6) a 3 punti dal VAH della notte e della London (28.397); 28.300 sul VAL del 3/11
  (28.296). Regime supposto freno. ES: nessun muro nel file. Ipotesi E, non provata. Il grilletto e' l'order flow (fase 4).

## Cosa Dicono Per NQ

- **I dealer lunghi di gamma smorzano, quelli corti amplificano** [BB, BDLM] (opzioni-gamma-es, "Il perche'"); [BB]: gamma
  alta, giorno dopo piu' calmo. Su SPX i market maker misurati sono di solito lunghi [VAPG]; oggi X-Ray li stima corti.
- **[BDLM]**: l'ultima mezz'ora prosegue la giornata; sui future S&P solo con gamma negativa, su NQ incondizionato.
  Ipotesi da provare (A e B), non una regola. Lo 0DTE pesa di piu' verso la scadenza (passo 4): oggi e' l'85% della GEX letta.
- **La scala** (le-opzioni-in-atas, "La GEX calcolata da noi"): **osservazione**, 0,19% di una cassa in A: contesto, non motore.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.500 | call wall e put wall, strike piu' pesante (OI call 1.297) | posizionamento: dove pesa di piu' la copertura |
| NQ 28.400-28.425 | strike pesanti (+81,6 e +32,2); VAH notte e London 28.397 | strike sul bordo del valore, col freno supposto (ipotesi E) |
| NQ 28.300-28.325 | strike pesanti; VAL 28.296 e POC 28.314 del 3/11 (anche nel COT) | confluenza opzioni-valore, da leggere con l'order flow |
| NQ 27.738-27.751 | zero gamma A di tutte, settimana e 0DTE | sotto, il regime supposto passerebbe ad acceleratore |
| ES circa 7.687 e 7.736 | zeri di X-Ray (SPX + base 22,15) | sopra, per la stima, i market maker frenerebbero |
| ES circa 7.536 | acceleratore piu' forte di X-Ray | dove la stima dice che la copertura spinge di piu' |
| 11/11 15:30 · 22:00 · 20/11 | cassa (X-Ray vivo); scadenza 0DTE; mensile SPX (-32,2) | dopo le 15:30 si rileggono X-Ray e lo zero di NQ |

Nessun paper prova questi livelli come supporti o resistenze (opzioni-gamma-es, "Il finding", punto 6).

## Cosa Non Sappiamo

- Il **segno dei dealer**: supposto su NQ [GPP, SM], stimato da un fornitore su ES. L'**OI e' di ieri**.
- lacuna del collettore: `gex-NQZ6.json` ha dodici scadenze con zero quotate, compresa la trimestrale del 18/12 (ieri
  completa, OI 69.999), e la 13/11 con 90 su 480: "tutte" e gli strike pesanti non contano dicembre.
- lacuna del collettore: la GEX viva di NQ e' delle 18:17 di ieri (75.091 secondi): da li' regime e muri delle quattro
  domande di NQ, senza variazione dell'ultima ora; e il meteo di NQ e' senza VXN (solo quello della chiusura di ieri).
- lacuna del collettore: `in_prezzi_di_es` ha di nuovo `flip` vuoto e freno e acceleratore nulli, mentre `livelli` ha due
  zeri (prezzi di ES = SPX + base, "circa"). Il flusso dei firm e' del 10/11, ma la lista delle famiglie ferme e' vuota.

## Per Il Quadro

1. **NQ 28.387-28.425**: strike 28.400 e 28.425 sul VAH della notte, della London e del 3/11; regime supposto freno.
2. **NQ 28.296-28.325**: strike 28.300 e 28.325 su VAL e POC del 3/11, anche nel COT. 28.500 non ha valore vicino.
3. **Regimi opposti** fra NQ (freno, A, senza dicembre) ed ES (acceleratore, X-Ray): da rileggere dopo le 15:30.
4. **La volatilita' contro la macro**: implicita sotto la realizzata (ES -4,7); NQ fermo nelle ultime 4 ore (13,5) dopo +1,9%.
