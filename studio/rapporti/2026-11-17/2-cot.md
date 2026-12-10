# Fase 2 · Il COT · 2026-11-17 (NQZ6 ed ESZ6, studio congiunto, prima della cassa)

**Stato**: fatto (report CFTC nuovo, dati di martedi' 10/11; la data di uscita non e' nei dati)
**Dati**: `dati/cot.json` (principale NASDAQ-100 mini, prezzi NQZ6), `dati-ES/cot.json` (principale S&P 500 e-mini, prezzi
ESZ6), CFTC alla fonte, Legacy futures only e TFF; `sedute-NQZ6.json`, `sedute-ESZ6.json`. Raccolta 14:03Z = **15:03 ora
italiana** (`raccolta.json`: cot "ok"). **Data verificata**: tutti i campi `data` dei due file (Legacy, TFF, prima riga di
`ultime_4`) sono **2026-11-10**, numeri identici nei due file. **Eta': 7 giorni**; fino al 16/11 si leggeva il report del 3/11
(`studio/rapporti/2026-11-16/2-cot.md`). Prezzi (`prezzo_adesso`, 15:03, prima della cassa): **NQZ6 27.394,75**, **ESZ6 7.432**.

**In una riga**: nella settimana fino al 10/11 gli speculatori hanno tolto rialzo su Nasdaq, S&P e Dow, sul Nasdaq con forza;
il prezzo di quel martedi' sta ora sopra il prezzo, per tutti e due gli indici, della stessa misura in percentuale.

## In Parole Semplici

**Il punto**: e' arrivato il rapporto nuovo sulle posizioni, con i dati di martedi' 10 novembre. Quella settimana gli
speculatori hanno ridotto le scommesse al rialzo, molto sul Nasdaq e poco sull'S&P. Il prezzo di quel martedi' (Nasdaq circa
27.800, S&P circa 7.520) e' ora sopra il prezzo: chi ha venduto quel giorno e' in guadagno, chi e' rimasto al rialzo e' sotto.

**Dal piu' ampio al piu' vicino**

1. **Le posizioni di fondo**: sul Nasdaq gli speculatori sono ancora piu' al rialzo che al ribasso, ma non piu' all'estremo di una settimana fa. Sull'S&P sono al ribasso, e quelli al rialzo sono quasi i meno numerosi in tre anni.
   → Il carico estremo del Nasdaq non c'e' piu'; l'estremo ora e' la scarsita' di compratori speculativi sull'S&P.
2. **L'ultima settimana (4-10/11)**: vendono gli speculatori su Nasdaq, S&P e Dow; comprano solo sul Russell (le piccole aziende), per la quarta settimana di fila.
   → Il Nasdaq guida il cambio di posizioni, con un movimento che capita circa una settimana su otto; i grandi indici concordano.
3. **Le altre categorie**: sul Nasdaq le banche restano al ribasso quasi come mai in tre anni, ma hanno ricomprato un po'; sull'S&P i fondi speculativi a leva hanno chiuso molte vendite.
   → La vista per tipo di operatore non ripete la prima: le due classificazioni non sono la stessa cosa.
4. **La data sul prezzo**: martedi' 10/11 il Nasdaq si scambiava intorno a 27.800, l'S&P intorno a 7.520.
   → Adesso tutti e due sono sotto, circa 400 e 85 punti: circa l'1,5% per entrambi.
5. **La settimana del rapporto**: sul Nasdaq il volume si e' concentrato in basso (circa 27.160) e il prezzo ci sta sopra; sull'S&P il prezzo sta sotto tutta la fascia di valore della settimana.
   → Qui i due indici divergono, ma il dato dell'S&P e' fragile (vedi I Fatti).

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 27.800 sul Nasdaq, circa 7.520 sull'S&P | il prezzo piu' scambiato del 10/11, data del rapporto e giorno del movimento piu' grande delle ultime quattro settimane | chi ha ridotto il rialzo quel giorno torna in pari; oggi circa 405 e 86 punti sopra |
| circa 27.160 sul Nasdaq | il prezzo piu' scambiato della settimana del rapporto | sotto, il Nasdaq lascia il centro della settimana in cui gli speculatori hanno venduto; oggi circa 235 punti sotto il prezzo |
| circa 28.300 sul Nasdaq, circa 7.600 sull'S&P | il prezzo piu' scambiato del 3/11, il rapporto precedente | riferimento delle settimane: oggi circa 920 e 165 punti sopra |

**Quando**: 15:30 apre la cassa di oggi, la seduta che il prossimo rapporto fotografa · venerdi' 20/11 21:30 il rapporto nuovo.
**Cambia idea se**: il rapporto del 20/11 mostra che gli speculatori del Nasdaq hanno ricomprato; o il prezzo torna sopra 27.800 e 7.520 e ci resta.
**Quanto e' provato**: i numeri sono della CFTC, vecchi di 7 giorni. Prevedere la direzione con questo rapporto non ha retto
nelle nostre verifiche; la data che diventa un prezzo e' la procedura del corso, mai contata.

**Le parole**: **rapporto delle posizioni (COT)** = il rapporto settimanale della CFTC, l'autorita' dei futures americani;
**speculatori** = i "Non-Commercial"; **banche** = i "Dealer", chi fa mercato; **valore** = la fascia del 70% del volume;
**prezzo piu' scambiato (POC)** = il prezzo con piu' volume.

## I Fatti

**Passi 1-2: Legacy `[1 · 27:46]`, solo Non-Commercial `[1 · 34:51]`** (`indici`), futures only, report del 10/11, variazioni
sul 3/11, percentili su tre anni (160 settimane); tra parentesi il percentile del netto al 3/11. Nessun rollover nelle quattro
settimane, in tutte e due le regole (`regola_rollover`). Commercial netto: Nasdaq -49.815 (era -63.270), S&P +14.694 (era +5.195).

| indice | long | short | netto | var. long | var. short | var. netto | pct netto | pct long | pct short | open interest |
|---|---|---|---|---|---|---|---|---|---|---|
| NASDAQ-100 mini | 79.072 | 49.941 | 29.131 | -9.827 | +3.915 | **-13.742** | 71,2 (90,0) | 48,7 | 24,4 | 288.717 (-1,3%) |
| S&P 500 e-mini | 211.412 | 350.046 | -138.634 | -17.910 | -8.690 | -9.220 | 33,1 (36,2) | **4,5** | 50,0 | 2.017.687 (+1,6%) |
| Dow x5 | 16.855 | 8.434 | 8.421 | -3.169 | -1.236 | -1.933 | 64,4 (69,4) | 43,6 | 9,6 | 83.148 (-4,9%) |
| Russell 2000 mini | 107.866 | 113.621 | -5.755 | -1.819 | -19.718 | +17.899 | 75,6 (51,2) | **97,4** | 75,0 | 440.576 (-2,0%) |

**Passi 3-4.** Skew di fondo = (long - short) / (long + short); skew della variazione = (var. long - var. short) /
(|var. long| + |var. short|), soglia **0,30, convenzione nostra** dal "delta del 30%" `[1 · 33:12]`; satura a +-1 con
variazioni di segno opposto, e allora conta lo z a 52 settimane (z52; |z| 1 come "notevole" e' convenzione nostra) `[1 · 30:01]`.

| indice | skew di fondo | skew var. | piede sull'acceleratore | z52 var. | pct var. 3a |
|---|---|---|---|---|---|
| NASDAQ-100 mini | +0,226 (era +0,318) | -1,000 (satura) | venditori | **-1,19** | **87,2** |
| S&P 500 e-mini | -0,247 | -0,347 | venditori (appena sopra 0,30) | -0,27 | 23,1 |
| Dow x5 | +0,333 | -0,439 | venditori | -0,64 | 47,4 |
| Russell 2000 mini | -0,026 | +0,831 | compratori | **+1,45** | 85,3 |

**Passo 5, cross-confirm** `[1 · 32:31]` (`cross_confirm`): segni Nasdaq -, S&P -, Dow -, Russell +; **3 su 4** rispetto a tutti e
due i principali (al 3/11 avevano segno opposto). Russell: quarta variazione positiva di fila, sempre con riduzione dello short.

**Passo 6, le quattro date sul prezzo** `[1 · 31:53]` (`prezzo_alle_date`, `settimane_dei_report`). Cassa 09:30-16:00 New York
per data: 15:30-22:00 italiane il 10/11, 3/11 e 20/10; 14:30-21:00 il 27/10. Fasce da 1 punto (NQ) e 0,25 (ES); settimana dal
mercoledi' dopo il report precedente al martedi', nessuna seduta mancante. "Adesso" = prezzo delle 15:03 meno il POC.

| NQZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso, POC seduta | adesso, POC sett. |
|---|---|---|---|---|---|---|---|---|---|---|
| 10/11 | **-13.742** | **-1,19** | **87,2** | 27.613-27.800-27.861 | dentro, 27.836 | -3.379 | 26.798-27.160-27.947 | -13.555 | **-405,25** | +234,75 |
| 3/11 | -5.966 | -0,53 | 53,2 | 28.296-28.314-28.387 | dentro, 28.301 | -5.843 | 28.102-28.314-29.494 | -7.691 | -919,25 | -919,25 |
| 27/10 | -1.887 | -0,17 | 21,2 | 29.637-29.805-29.880 | dentro, 29.813,25 | -565 | 29.026-29.500-29.679 | -5.567 | -2.410,25 | -2.105,25 |
| 20/10 | +2.203 | +0,20 | 23,1 | 29.599-29.757-29.842 | dentro, 29.688 | -982 | 29.584-29.770-30.178 | -524 | -2.362,25 | -2.375,25 |

| ESZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso, POC seduta | adesso, POC sett. |
|---|---|---|---|---|---|---|---|---|---|---|
| 10/11 | **-9.220** | -0,27 | 23,1 | 7.503,5-7.518-7.538 | **sopra**, 7.544,5 | **+8.983** | 7.459,25-7.729,25-7.746,25 | +15.191 | **-86** | -297,25 |
| 3/11 | +4.954 | +0,13 | 12,2 | 7.589,75-7.597-7.609,25 | dentro, 7.596,25 | -3.521 | 7.610,25-7.753,75-7.794,25 | +36.602 | -165 | -321,75 |
| 27/10 | +8.303 | +0,23 | 21,8 | 7.740,75-7.758-7.772,25 | dentro, 7.758,25 | +18.413 | 7.649,75-7.690-7.750 | +45.650 | -326 | -258 |
| 20/10 | -1.676 | -0,06 | 3,2 | 7.743,25-7.754,5-7.774,5 | dentro, 7.759 | +3.910 | 7.733-7.754,5-7.790,5 | +30.233 | -322,5 | -322,5 |

**Dalla chiusura** (`ritardo_in_prezzo`): dal 10/11 **NQ -441,25 (-1,59%), ES -112,5 (-1,49%)**; dal 3/11 NQ -906,25 (-3,20%),
ES -164,25 (-2,16%); dal 27/10 NQ -8,11%, ES -4,21%. Sotto il VAL del 10/11 (differenza semplice): NQ 218,25, ES 71,5.
**La settimana ES 4-10/11 ha il POC (7.729,25) uguale al POC del 4/11 e il VAH uguale al massimo**; le altre quattro sedute
hanno il POC fra 7.406 e 7.569,5 (`sedute-ESZ6.json`): il POC settimanale ES e' il picco di una seduta sola.
**Dopo il report** (`sedute-*.json`, cassa): il 13/11 i POC (NQ 27.803, ES 7.541,25) tornano sul valore del 10/11; il 16/11 il
valore scende sotto (NQ 27.240-27.270-27.530, delta -6.817; ES 7.424,25-7.434-7.494,75, delta +7.374), e alle 15:03 ci siamo dentro.

**TFF, complemento** (`tff_nasdaq`, `tff_sp500`, report del 10/11); non e' un sinonimo della Legacy (`analisi-istituzionale.md`).

| indice | categoria | netto | var. netto | z52 | pct var. | pct netto | pct long | pct short |
|---|---|---|---|---|---|---|---|---|
| Nasdaq | Dealer | -100.099 | +12.430 | +0,83 | 67,3 | **3,8** | 41,0 | **96,2** |
| Nasdaq | Asset Manager | 72.785 | -352 | -0,04 | 7,7 | 43,6 | 58,3 | 67,9 |
| Nasdaq | Leveraged Funds | 13.967 | +3.894 | +0,31 | 29,5 | **99,4** | 78,2 | **0,6** |
| S&P | Dealer | -735.289 | **-46.715** (3/11: -48.981) | **-1,00** | 78,8 | 33,3 | 69,9 | 70,5 |
| S&P | Asset Manager | 914.130 | -14.454 | -0,54 | 40,4 | 37,8 | 26,3 | 42,9 |
| S&P | Leveraged Funds | -303.060 | **+69.258** (short -48.772) | **+1,39** | 87,2 | 71,8 | 28,8 | 14,7 |

## Cosa Dicono Per NQ E ES

1. **Livello e flusso** (`il-framing-e-il-cot-si-leggono-insieme.md`: il campo estremo, non il netto per forza; `[1 · 30:01]`).
   Nasdaq: il fatto e' il flusso (87,2° percentile, z -1,19, long tolti e short aggiunti); il livello si e' normalizzato
   (netto da 90,0 a 71,2). S&P: flusso ordinario (23,1°); il campo estremo e' il **long al 4,5° percentile**, non il netto.
   Legacy e TFF divergono sul Nasdaq: speculatori -13.742, ma Asset Manager -352 e Leveraged Funds +3.894.
2. **Chi guida**: nel posizionamento il Nasdaq (il solo flusso fuori dall'ordinario fra i principali). Sul prezzo, dal 10/11
   **nessuno** (-1,59% contro -1,49%); dal 3/11 il Nasdaq perde di piu' (-3,20% contro -2,16%). **Concordano**: segno della
   variazione speculativa, nessun rollover, prezzo sotto il valore di tutte e quattro le date. **Divergono**: la seduta del
   10/11 (NQ chiude dentro, delta -3.379; ES chiude sopra il valore, delta +8.983) e il delta della settimana (-13.555 e +15.191).
3. **"We go back to price"** `[1 · 31:53]`. Nasdaq: speculatori che vendono in una seduta che sposta il valore in basso
   (`shift` "giu" sul 9/11) e chiude dentro: posizione e seduta nello stesso verso, come l'esempio del 13 gennaio del corso.
   S&P: speculatori che riducono in una seduta che chiude **sopra** il valore con delta positivo: verso opposto, come l'esempio
   dell'oro dell'8 settembre (`il-framing-e-il-cot-si-leggono-insieme.md`). **Osservazione.**
4. **Comodo o scomodo** (la domanda finale del framing): il netto speculativo Nasdaq (rialzo, 71°) sta sopra il prezzo su
   tutte e quattro le date, ma il volume della settimana del report e' sotto (+234,75 dal POC). Il netto S&P (ribasso) e' in
   guadagno su tutte le date e sulla settimana; le vendite delle banche S&P (3/11, 10/11) sono sopra il prezzo. Modello di
   lettura, non provato; il COT non dice quando `[1 · 30:58]`.
5. **Il livello del passo 6**: per tutti e due il movimento piu' grande delle quattro date e' il **10/11**: **NQ 27.613-27.861,
   POC 27.800; ES 7.503,5-7.538, POC 7.518.** Sul Nasdaq il primato e' netto (|z| 1,19 contro al massimo 0,53); sull'S&P no
   (-9.220 contro +8.303 del 27/10, tutti e due ordinari).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 27.613-27.861, POC 27.800 | valore del 10/11, Legacy NC -13.742 (z -1,19), il movimento piu' grande dei quattro | posizionamento: il prezzo a cui gli speculatori hanno venduto; alle 15:03 -405,25 dal POC, 218,25 sotto il VAL |
| ES 7.503,5-7.538, POC 7.518 | valore del 10/11, NC -9.220, Dealer TFF -46.715, Leveraged Funds +69.258 | posizionamento: il prezzo della riduzione e delle vendite delle banche; -86 dal POC, 71,5 sotto il VAL |
| NQ 26.798-27.947, POC 27.160 | valore della settimana 4-10/11 (delta -13.555) | il centro della settimana del report: alle 15:03 il prezzo ci sta dentro, +234,75 sopra il POC |
| ES 7.459,25-7.746,25 | valore della settimana 4-10/11 (POC 7.729,25 = picco del 4/11) | il bordo basso, 7.459,25, e' 27,25 sopra il prezzo; il POC non si usa da solo (picco di una seduta) |
| NQ 28.296-28.387, POC 28.314; ES 7.589,75-7.609,25, POC 7.597 | valore del 3/11, il report precedente | scala delle settimane: -919,25 e -165; NQ 28.314 e' anche il POC del composito a 20 sedute |
| oggi 17/11, cassa 15:30-22:00 | data dei dati del prossimo report | la seduta di oggi sara' il prezzo del passo 6 del report del 20/11 |
| venerdi' 20/11, 21:30 | prossima pubblicazione CFTC | aggiorna i passi 1-6; la fase 2 si rifa' |

## Cosa Non Sappiamo

- **Quando e' uscito il report del 10/11**: dopo venerdi' 13/11, ma la data di uscita non e' nei dati; l'ipotesi del Veterans
  Day (mercoledi' 11/11, festa federale) non e' verificata. Le distanze sono alle 15:03, prima della cassa.
- **Nessuna soglia COT e' validata**: la data come livello e' osservata, non contata; 0,30 e |z| 1 sono convenzioni nostre;
  Legacy e TFF non si fondono; futures only; la metrica cross-index non ha retto (`analisi-istituzionale.md`). La variazione e'
  settimanale (3/11-10/11): attribuirla alla seduta del 10/11 e' la convenzione del corso, non un fatto.
- lacuna del collettore: `cot.py` non registra data e ora di pubblicazione del report, ne' ne controlla l'eta'.
- lacuna del collettore: la TFF manca di Other Reportables e Non-Reportables; la differenza fra Legacy (-13.742) e
  Asset Manager + Leveraged Funds sul Nasdaq non si riconcilia.
- lacuna del collettore: `prezzo_alle_date` non da' la distanza dal VAL e dal VAH (qui differenze semplici);
  `settimane_dei_report` non ha `prima_del_rollover`, ne' un POC su fasce piu' larghe per riconoscere un picco di una seduta
  (il caso ES); percentili a tre anni solo per l'ultimo report; manca lo z52 del livello del netto.

## Per Il Quadro

1. **Posizionamento contro il regime**: speculatori che riducono il rialzo su Nasdaq, S&P e Dow; long speculativi S&P al 4,5°
   percentile; Russell in controtendenza; banche Nasdaq con lo short al 96° percentile. Coerente con il regime della macro?
2. **I livelli del passo 6 contro muri e zero gamma** (ES in prezzi di ES, come X-Ray): NQ 27.800 (27.613-27.861), 27.160,
   28.314; ES 7.518 (7.503,5-7.538), 7.459,25, 7.597. Alle 15:03 tutti e due sono sotto il valore del 10/11.
3. **La forza relativa**: dal 10/11 NQ -1,59%, ES -1,49% (insieme); dal 3/11 NQ -3,20%, ES -2,16%; seduta del 10/11 e
   settimana con delta di segno opposto fra i due. Da confrontare con la correlazione NQ-ES e l'order flow di oggi.
4. **Il prossimo report** ha i dati di oggi: la cassa di oggi e' la seduta che si leggera' venerdi' 20/11 alle 21:30.
