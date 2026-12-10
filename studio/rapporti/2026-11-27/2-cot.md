# Fase 2 · Il COT · 2026-11-27 (NQZ6 ed ESZ6, studio congiunto, prima della cassa)

**Stato**: parziale (report CFTC di martedi' 17/11 letto per intero; per ES manca il passo 6 raccolto dal collettore, vedi Cosa Non Sappiamo)
**Dati**: `dati-cot/cot.json` (= `dati/cot.json`; principale NASDAQ-100 mini, prezzi NQZ6), CFTC alla fonte, Legacy futures only e
TFF; `dati/sedute-NQZ6.json`, `dati-ES/sedute-ESZ6.json`. Raccolta **15:19 ora italiana** (`dati-cot/raccolta.json`: cot "ok",
errori nessuno). **Data verificata**: tutti i campi `data` (Legacy dei quattro indici, TFF Nasdaq e S&P, prima riga di `ultime_4`)
sono **2026-11-17**. **Eta': 10 giorni.** L'ultimo 2-cot (`studio/rapporti/2026-11-18/2-cot.md`) leggeva il report del 10/11.
Prezzi: NQZ6 **26.624,25** (`prezzo_adesso`, 14:18Z = 15:18 italiane); ESZ6 **7.294** (`sedute-ESZ6.json`, ultimo della notte, 15:18).
**Non esiste `dati-ES/cot.json`**: i prezzi ES alle date vengono da `sedute-ESZ6.json` (solo dal 5/11) e dal 2-cot del 18/11.

**In una riga**: nella settimana fino al 17/11 gli speculatori del Nasdaq hanno tolto rialzo come quasi mai in tre anni, quelli
dell'S&P hanno ricomprato; il prezzo di quel martedi' sta ora sopra il prezzo, per tutti e due gli indici.

## In Parole Semplici

**Il punto**: il rapporto piu' recente sulle posizioni ha i dati di martedi' 17 novembre, dieci giorni fa. Quella settimana gli
speculatori del Nasdaq hanno venduto con una forza che si vede circa una settimana su cento; sull'S&P hanno fatto il contrario.
Il prezzo di quel martedi' (Nasdaq circa 26.975, S&P circa 7.350) e' ora sopra il prezzo: chi ha venduto il Nasdaq quel giorno e'
in guadagno, chi ha comprato l'S&P e' sotto.

**Dal piu' ampio al piu' vicino**

1. **Le posizioni di fondo**: sul Nasdaq gli speculatori sono passati in quattro settimane da molto al rialzo a quasi pari.
   → Il carico al rialzo del Nasdaq, estremo a inizio novembre, non c'e' piu'.
2. **Le ultime settimane**: sul Nasdaq ogni settimana hanno venduto piu' della precedente; sull'S&P la scommessa al ribasso si e' ridotta di molto.
   → I due grandi indici vanno in direzioni opposte; Dow e Russell (le piccole aziende) stanno con il Nasdaq.
3. **Le altre categorie**: sul Nasdaq vendono i fondi a leva e comprano i gestori di fondi; sull'S&P comprano i fondi a leva e vendono le banche, per la terza settimana.
   → La vendita del Nasdaq e' dei fondi a leva, non di tutti.
4. **La data sul prezzo**: martedi' 17/11 il Nasdaq si scambiava intorno a 26.975, l'S&P intorno a 7.350.
   → Adesso tutti e due sono sotto: circa 350 punti il Nasdaq, circa 55 l'S&P.
5. **Dopo il rapporto**: il 19 e 20 novembre il prezzo e' sceso molto (Nasdaq fino a circa 25.000), poi e' risalito.
   → Quei giorni li vedra' solo il prossimo rapporto.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 26.975 sul Nasdaq (fascia 26.760-27.120) | il prezzo piu' scambiato del 17/11, il giorno del movimento piu' grande delle ultime quattro settimane | chi ha venduto quel giorno torna in pari; oggi circa 350 punti sopra |
| circa 7.350 sull'S&P (fascia 7.320-7.375) | il prezzo piu' scambiato del 17/11, il giorno in cui gli speculatori S&P hanno ricomprato | chi ha comprato quel giorno torna in pari; oggi circa 55 punti sopra |
| circa 27.800 sul Nasdaq, circa 7.520 sull'S&P | il prezzo piu' scambiato del 10/11, il rapporto precedente | riferimento delle settimane: oggi circa 1.175 e 225 punti sopra |

**Quando**: 15:30 apre la cassa (oggi e' il venerdi' dopo il Ringraziamento: di solito chiude prima, alle 19:00 italiane, non nei dati)
· il prossimo rapporto, dati di martedi' 24/11: il collettore dice oggi 21:30, ma dopo una festa americana di giovedi' di solito
esce lunedi' (non verificato).
**Cambia idea se**: il rapporto dei dati del 24/11 mostra gli speculatori del Nasdaq di nuovo compratori, o quelli dell'S&P di
nuovo venditori; o il prezzo torna sopra 26.975 e 7.350 e ci resta.
**Quanto e' provato**: i numeri sono della CFTC, vecchi di 10 giorni, e non contengono il crollo del 19-20/11. Prevedere la
direzione con questo rapporto non ha retto nelle nostre verifiche; la data che diventa un prezzo e' la procedura del corso, mai contata.

**Le parole**: **rapporto delle posizioni (COT)** = il rapporto settimanale della CFTC, l'autorita' dei futures americani;
**speculatori** = i "Non-Commercial"; **banche** = i "Dealer"; **fondi a leva** = "Leveraged Funds"; **gestori** = "Asset Manager";
**valore** = la fascia del 70% del volume; **prezzo piu' scambiato (POC)** = il prezzo con piu' volume.

## I Fatti

**Passi 1-2: Legacy `[1 · 27:46]`, solo Non-Commercial `[1 · 34:51]`** (`indici`), futures only, report del 17/11, variazioni
sul 10/11, percentili su tre anni (160 settimane); tra parentesi il percentile del netto al 10/11 (2-cot del 18/11). Nessun
rollover nelle quattro settimane, in tutte e due le regole (`regola_rollover`). Commercial netto: Nasdaq -30.867 (era -49.815),
S&P -33.512 (era +14.694).

| indice | long | short | netto | var. long | var. short | var. netto | pct netto | pct long | pct short | open interest |
|---|---|---|---|---|---|---|---|---|---|---|
| NASDAQ-100 mini | 73.134 | 68.829 | 4.305 | -5.938 | **+18.888** | **-24.826** | **20,0** (71,2) | 33,3 | 78,2 | 296.423 (+2,7%) |
| S&P 500 e-mini | 241.667 | 335.633 | -93.966 | **+30.255** | -14.413 | **+44.668** | 49,4 (33,1) | 32,1 (4,5) | 38,5 | 2.096.958 (+3,9%) |
| Dow x5 | 16.126 | 11.698 | 4.428 | -729 | +3.264 | -3.993 | 48,8 (64,4) | 40,4 | 34,6 | 83.431 (+0,3%) |
| Russell 2000 mini | 108.661 | 124.365 | -15.704 | +795 | +10.744 | -9.949 | 61,9 (75,6) | **97,4** | 84,0 | 459.730 (+4,3%) |

Netto Nasdaq nelle quattro date: 48.839 (27/10), 42.873 (3/11), 29.131 (10/11), **4.305** (17/11); minimo-massimo a tre anni
-39.302 / 58.123. Netto S&P: -134.368, -129.414, -138.634, **-93.966**.

**Passi 3-4.** Skew di fondo = (long - short) / (long + short); skew della variazione = (var. long - var. short) /
(|var. long| + |var. short|), soglia **0,30, convenzione nostra** dal "delta del 30%" `[1 · 33:12]`; satura a +-1 con variazioni
di segno opposto, e allora conta lo z a 52 settimane (|z| 1 come "notevole" e' convenzione nostra) `[1 · 30:01]`.

| indice | skew di fondo | skew var. | piede sull'acceleratore | z52 var. | pct var. 3a | le quattro z52 (27/10 → 17/11) |
|---|---|---|---|---|---|---|
| NASDAQ-100 mini | +0,030 (era +0,226) | -1,000 (satura) | venditori | **-2,11** | **99,4** | -0,17, -0,53, -1,19, -2,11 |
| S&P 500 e-mini | -0,163 (era -0,247) | +1,000 (satura) | compratori | **+1,22** | 75,6 | +0,23, +0,13, -0,27, +1,22 |
| Dow x5 | +0,159 | -1,000 (satura) | venditori | -1,20 | 75,6 | +0,18, +0,62, -0,64, -1,20 |
| Russell 2000 mini | -0,067 | -0,862 | venditori | -0,90 | 67,3 | +0,46, +1,02, +1,45, -0,90 |

**Passo 5, cross-confirm** `[1 · 32:31]` (`cross_confirm`): segni Nasdaq -, S&P +, Dow -, Russell -; **3 su 4** rispetto al
Nasdaq; l'S&P e' solo contro gli altri tre. Il Russell interrompe quattro settimane di acquisti. Al 10/11 erano 3 su 4 con S&P venditore.

**Passo 6, le date sul prezzo** `[1 · 31:53]`. NQ: `prezzo_alle_date`, `settimane_dei_report`; ES: `sedute-ESZ6.json` (17/11, 10/11)
e 2-cot del 18/11 (3/11, 27/10). Cassa 09:30-16:00 New York per data: 15:30-22:00 italiane dal 3/11, 14:30-21:00 il 27/10. Fasce
da 1 punto (NQ) e 0,25 (ES). "Adesso" = prezzo delle 15:18 meno il POC; per ES differenza semplice nostra (lacuna del collettore).

| NQZ6 | var. netto NC | z52 | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso, POC seduta | adesso, POC sett. |
|---|---|---|---|---|---|---|---|---|---|
| 17/11 | **-24.826** | **-2,11** | 26.759-26.975-27.117 | dentro, 27.084,5 | -3.067 | 27.346-28.350-28.695 | -19.547 | **-350,75** | -1.725,75 |
| 10/11 | -13.742 | -1,19 | 27.613-27.800-27.861 | dentro, 27.836 | -3.379 | 26.798-27.160-27.947 | -13.555 | -1.175,75 | -535,75 |
| 3/11 | -5.966 | -0,53 | 28.296-28.314-28.387 | dentro, 28.301 | -5.843 | 28.102-28.314-29.494 | -7.691 | -1.689,75 | -1.689,75 |
| 27/10 | -1.887 | -0,17 | 29.637-29.805-29.880 | dentro, 29.813,25 | -565 | 29.026-29.500-29.679 | -5.567 | -3.180,75 | -2.875,75 |

| ESZ6 | var. netto NC | z52 | seduta VAL-POC-VAH | chiude | delta seduta | adesso, POC seduta |
|---|---|---|---|---|---|---|
| 17/11 | **+44.668** | **+1,22** | 7.322,25-7.348,5-7.372,5 | dentro, 7.363,5 | **+16.645** | **-54,5** |
| 10/11 | -9.220 | -0,27 | 7.503,5-7.518-7.538 | sopra, 7.544,5 | +8.983 | -224 |
| 3/11 | +4.954 | +0,13 | 7.589,75-7.597-7.609,25 | dentro | -3.521 | -303 |
| 27/10 | +8.303 | +0,23 | 7.740,75-7.758-7.772,25 | dentro | +18.413 | -464 |

**Dalla chiusura del 17/11**: NQ -460,25 (-1,7%, `ritardo_in_prezzo`); ES -69,5 (circa -0,9%, differenza nostra). Sotto il VAL
del 17/11: NQ 134,75, ES 28,25 (differenze semplici). Il 17/11 il valore scende rispetto al 16/11 in tutti e due (`GIU`).
**La settimana NQ 11-17/11 ha il POC (28.350) uguale al POC del 12/11**: e' il picco di una seduta, non il centro della settimana.
**Dopo il report** (`sedute-*.json`, cassa): 19/11 NQ chiude 26.588,5; 20/11 minimo NQ 24.976,5, ES 6.898, chiude sotto il valore;
23/11 risale (POC NQ 26.810, ES 7.272,75); 25/11 nuovo minimo NQ 25.027,5, chiusura 26.104,25; 26/11 festa, volume minimo.

**TFF, complemento** (`tff_nasdaq`, `tff_sp500`, report del 17/11); non e' un sinonimo della Legacy (`analisi-istituzionale.md`).

| indice | categoria | netto | var. netto | z52 | pct var. | pct netto | pct long | pct short |
|---|---|---|---|---|---|---|---|---|
| Nasdaq | Dealer | -89.678 | +10.421 | +0,67 | 60,3 | **9,0** | 50,6 | **92,9** |
| Nasdaq | Asset Manager | 82.900 | **+10.115** | **+1,64** | **93,6** | 76,9 | 82,7 | 39,1 |
| Nasdaq | Leveraged Funds | -10.928 | **-24.895** (short +19.568) | **-1,98** | **94,9** | 85,3 | 56,4 | 11,5 |
| S&P | Dealer | -787.376 | **-52.087** (10/11 -46.715, 3/11 -48.981) | -1,09 | 84,6 | 18,6 | 76,9 | 87,8 |
| S&P | Asset Manager | 895.049 | -19.081 (10/11 -14.454) | -0,70 | 53,2 | 25,6 | 32,7 | 70,5 |
| S&P | Leveraged Funds | -234.978 | **+68.082** (10/11 +69.258) | **+1,31** | 85,9 | **93,6** | **87,2** | 11,5 |

## Cosa Dicono Per NQ E ES

1. **Livello e flusso** (`il-framing-e-il-cot-si-leggono-insieme.md`: il campo estremo, non il netto per forza). Nasdaq: il
   fatto e' il flusso (99,4° percentile, z -2,11), il quarto in crescita di fila; il livello scende al 20° (era 90° il 3/11). Il
   campo che si muove e' lo **short**, salito al 78°. S&P: flusso notevole al rialzo (z +1,22) e il **long** esce dal 4,5° al 32°.
2. **Legacy e TFF sul Nasdaq**: la vendita speculativa (-24.826) ha la stessa misura dei Leveraged Funds (-24.895), mentre gli
   Asset Manager comprano (+10.115, 93,6°). Fabio segue "non-commercial and asset managers" (righe 955-1070 della fonte): qui i
   due vanno in versi opposti. **Osservazione**; le tassonomie non si fondono.
3. **Chi guida**: nel posizionamento il Nasdaq (z -2,11, il flusso piu' raro dei quattro indici). Sul prezzo, dal 17/11 il Nasdaq
   perde di piu' (-1,7% contro circa -0,9%); dal 10/11 NQ -4,35%, ES circa -3,3%. **Concordano**: nessun rollover, prezzo sotto
   il valore di tutte le date, seduta del 17/11 con valore in discesa. **Divergono**: il segno della variazione speculativa e il
   delta della seduta del 17/11 (NQ -3.067, ES +16.645).
4. **"We go back to price"** `[1 · 31:53]`. Nasdaq: speculatori che vendono in una seduta che sposta il valore in basso e chiude
   dentro con delta negativo: posizione e seduta nello stesso verso, come l'esempio del 13 gennaio del corso. S&P: speculatori che
   comprano in una seduta che scende, con delta positivo: comprano mentre il valore cala, come l'oro dell'8 settembre
   (`il-framing-e-il-cot-si-leggono-insieme.md`). **Osservazione.**
5. **Comodo o scomodo** (la domanda finale del framing): chi ha venduto il Nasdaq il 17/11 sta sopra il prezzo, in guadagno; il
   netto Nasdaq e' quasi pari e non ha un lato carico. Sull'S&P il netto ribassista e' in guadagno su tutte le date, ma gli
   acquisti del 17/11 (speculatori, fondi a leva) sono sopra il prezzo, scomodi. Modello di lettura, non provato; il COT non dice
   quando `[1 · 30:58]`.
6. **Il livello del passo 6**: per tutti e due il movimento piu' grande delle quattro date e' il **17/11**: **NQ 26.759-27.117,
   POC 26.975; ES 7.322,25-7.372,5, POC 7.348,5.** Primato netto su entrambi (NQ |z| 2,11 contro 1,19; ES 1,22 contro 0,27).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 26.759-27.117, POC 26.975 | valore del 17/11, Legacy NC -24.826 (z -2,11), Leveraged Funds -24.895 | posizionamento: il prezzo a cui gli speculatori hanno venduto; alle 15:18 -350,75 dal POC, 134,75 sotto il VAL |
| ES 7.322,25-7.372,5, POC 7.348,5 | valore del 17/11, NC +44.668 (z +1,22), Leveraged Funds +68.082, Dealer -52.087 | posizionamento: il prezzo degli acquisti speculativi; -54,5 dal POC, 28,25 sotto il VAL |
| NQ 27.613-27.861, POC 27.800; ES 7.503,5-7.538, POC 7.518 | valore del 10/11, il report precedente | scala delle settimane: -1.175,75 e -224 |
| NQ 27.346-28.695 (POC 28.350 = picco del 12/11) | valore della settimana 11-17/11, delta -19.547 | il bordo basso, 27.346, e' circa 720 punti sopra; il POC non si usa da solo |
| martedi' 24/11 | data dei dati del prossimo report | conterra' il crollo del 19-20/11 e il rimbalzo del 23/11 |
| oggi 21:30 italiane, o lunedi' 30/11 | prossima pubblicazione: `prossima_pubblicazione` dice oggi; dopo il Ringraziamento la CFTC di solito slitta (non verificato) | aggiorna i passi 1-6; la fase 2 si rifa' |

## Cosa Non Sappiamo

- **Quando esce il prossimo report**: il collettore dice venerdi' 27/11 21:30, ma con la festa di giovedi' 26/11 lo slittamento a
  lunedi' e' probabile e non verificato. Le distanze sono alle 15:18, prima della cassa.
- **Nessuna soglia COT e' validata**: la data come livello e' osservata, non contata; 0,30 e |z| 1 sono convenzioni nostre;
  Legacy e TFF non si fondono; futures only; la metrica cross-index non ha retto (`analisi-istituzionale.md`). La variazione e'
  settimanale (10/11-17/11): attribuirla alla seduta del 17/11 e' la convenzione del corso, non un fatto.
- lacuna del collettore: manca `dati-ES/cot.json`; per ESZ6 non ci sono `prezzo_alle_date`, `ritardo_in_prezzo` ne'
  `settimane_dei_report`; `sedute-ESZ6.json` parte dal 5/11, quindi 3/11 e 27/10 vengono dal 2-cot del 18/11 e le distanze ES
  sono differenze nostre.
- lacuna del collettore: `cot.py` non conosce il calendario delle feste federali per la prossima pubblicazione, ne' registra la
  data di uscita del report usato.
- lacuna del collettore: la TFF manca di Other Reportables e Non-Reportables; la Legacy NC Nasdaq (-24.826) e la somma Asset
  Manager + Leveraged Funds (-14.780) non si riconciliano.
- lacuna del collettore: `prezzo_alle_date` non da' la distanza dal VAL e dal VAH; `settimane_dei_report` non segnala un POC
  settimanale che e' il picco di una seduta sola (NQ 11-17/11); percentili a tre anni solo per l'ultimo report.

## Per Il Quadro

1. **Posizionamento contro il regime**: speculatori Nasdaq da 90° a 20° percentile in tre settimane, vendita a z -2,11; S&P in
   ricopertura (long da 4,5° a 32°); banche S&P venditrici per la terza settimana. Coerente con il regime della macro?
2. **I livelli del passo 6 contro muri e zero gamma** (ES in prezzi di ES, come X-Ray): NQ 26.975 (26.759-27.117), 27.800;
   ES 7.348,5 (7.322,25-7.372,5), 7.518. Alle 15:18 tutti e due sono sotto il valore del 17/11.
3. **La forza relativa**: dal 17/11 NQ -1,7%, ES circa -0,9%; posizionamento speculativo di segno opposto fra i due. Da
   confrontare con la correlazione NQ-ES e l'order flow di oggi.
4. **Il report vecchio non vede il 19-20/11**: il prossimo (dati del 24/11) dira' chi ha comprato o venduto nel crollo.
