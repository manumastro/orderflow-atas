# Fase 2 · Il COT · 2026-11-11 (NQZ6 ed ESZ6, studio congiunto, prima della cassa)

**Stato**: fatto (stesso report CFTC di ieri; cambiano il prezzo, tornato sulla data del report, e la seduta di ieri, data del prossimo)
**Dati**: `dati/cot.json` (principale NASDAQ-100 mini, prezzi NQZ6), `dati-ES/cot.json` (principale S&P 500 e-mini,
prezzi ESZ6), CFTC alla fonte, Legacy futures only e TFF; `sedute-NQZ6.json`, `sedute-ESZ6.json`. `raccolto_utc` 14:08Z
= **15:08 ora italiana** (`raccolta.json`: 15:10 NQ, 15:09 ES). Report: dati di **martedi' 3/11**, pubblicato il 6/11
alle 21:30 italiane, **eta' 8 giorni**. Prezzi (`prezzo_adesso`, 15:08, prima della cassa delle 15:30): **NQZ6
28.369,75**, **ESZ6 7.617** (ieri alle 14:19: 27.880,5 e 7.569,5). Errori della raccolta: nessuno.

**In una riga**: la fotografia delle posizioni e' quella di ieri; il prezzo no: stanotte tutti e due gli indici
sono tornati sul prezzo del giorno del report, e il ritardo del Nasdaq sull'S&P si e' chiuso.

## In Parole Semplici

**Il punto**: il rapporto sulle posizioni e' lo stesso di ieri (fotografia di martedi' 3 novembre). E' cambiato il
prezzo: stanotte Nasdaq e S&P sono risaliti, e adesso stanno tutti e due sul prezzo di quel martedi'. Chi ha preso
posizione quella settimana e' circa in pari; chi e' carico al rialzo sul Nasdaq da ottobre resta sotto.

**Dal piu' ampio al piu' vicino**

1. **Le posizioni di fondo**: sul Nasdaq gli speculatori hanno quasi il doppio di contratti al rialzo che al ribasso; sull'S&P circa 359 mila al ribasso contro 229 mila al rialzo.
   → Due lati carichi opposti: lo stesso movimento del prezzo pesa sugli uni e premia gli altri.
2. **L'ultima settimana misurata** (fino al 3/11): sul Nasdaq gli speculatori aprono circa 10 mila contratti al ribasso; sull'S&P aggiungono un po' da entrambi i lati.
   → Sul Nasdaq chi spinge e' chi vende, con forza normale; sull'S&P nessuno spinge.
3. **Le banche** (un'altra classificazione dello stesso rapporto): vendono su tutti e due; sul Nasdaq sono al ribasso come mai in tre anni.
   → Qui i due indici concordano; dall'altra parte ci sono i fondi, che comprano.
4. **La data sul prezzo**: martedi' 3/11 il Nasdaq si scambiava intorno a 28.300, l'S&P intorno a 7.600.
   → Sono i prezzi dove si sono prese le posizioni nuove, dopo una settimana di discesa.
5. **Adesso** (15:08): Nasdaq circa 28.370, circa 55 punti sopra quel prezzo; S&P circa 7.617, circa 20 punti sopra. Ieri il Nasdaq era 430 punti sotto.
   → In percentuale ora sono pari (+0,2% e +0,3% dal 3/11). Stanotte il Nasdaq e' salito circa il doppio dell'S&P.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 28.300 sul Nasdaq, circa 7.600 sull'S&P | dove si e' scambiato di piu' martedi' 3/11, la data del rapporto e della vendita piu' grande delle banche | ci siamo adesso: il Nasdaq e' dentro quella fascia, l'S&P appena sopra |
| circa 27.800 sul Nasdaq, circa 7.520 sull'S&P | dove si e' scambiato di piu' ieri, martedi' 10/11: la data del prossimo rapporto | e' il prezzo su cui si leggeranno le posizioni di venerdi'; oggi circa 570 e 100 punti sopra |
| circa 30.775 sul Nasdaq, circa 7.850 sull'S&P | il 13 ottobre, il movimento piu' grande degli speculatori in quattro settimane | riferimento per le settimane: oggi circa 2.400 e 235 punti sopra |

**Quando**: venerdi' 13/11 alle 21:30 ora italiana, il rapporto con i dati di ieri (vedra' il crollo del 5/11 e il rimbalzo del 9/11).
**Cambia idea se**: venerdi' gli speculatori sul Nasdaq risultano aver tolto molto rialzo, o le banche ricomprano su tutti e due.
**Quanto e' provato**: i numeri sono misurati dalla CFTC. Prevedere la direzione con il rapporto non ha retto nelle
nostre verifiche; la data che diventa un prezzo e' la procedura del corso, vista su pochi casi e mai contata.

**Le parole**: **rapporto delle posizioni (COT)** = il rapporto settimanale della CFTC, l'autorita' dei futures americani;
**speculatori** = i "Non-Commercial"; **banche** = i "Dealer", chi fa mercato; **fondi** = gestori ("Asset Manager") e
fondi speculativi ("Leveraged Funds"); **valore** = la fascia del 70% del volume di una seduta; **POC** = il prezzo con piu' volume.

## I Fatti

**Passi 1-2: Legacy `[1 · 27:46]`, solo Non-Commercial `[1 · 34:51]`**, futures only, report del 3/11, variazioni sul
27/10 (`indici`, identico nei due file e a ieri). Percentili su tre anni (160 settimane). Nessun rollover nelle
quattro settimane, in tutte e due le regole (`regola_rollover`). Commercial netto: Nasdaq -63.270, S&P +5.195.

| indice | long | short | netto | var. long | var. short | var. netto | pct netto | pct long | pct short | open interest |
|---|---|---|---|---|---|---|---|---|---|---|
| NASDAQ-100 mini | 88.899 | 46.026 | 42.873 | +4.332 | +10.298 | -5.966 | 90,0 | 78,8 | 14,7 | 292.587 (+9,0%) |
| S&P 500 e-mini | 229.322 | 358.736 | -129.414 | +13.398 | +8.444 | +4.954 | 36,2 | 22,4 | 57,1 | 1.986.532 (+1,6%) |
| Dow x5 | 20.024 | 9.670 | 10.354 | +197 | -2.413 | +2.610 | 69,4 | 56,4 | 16,0 | 87.410 (-4,6%) |
| Russell 2000 mini | 109.685 | 133.339 | -23.654 | -2.678 | -15.103 | +12.425 | 51,2 | 98,1 | 89,7 | 449.399 (-2,1%) |

**Passi 3-5.** Skew di fondo = (long - short) / (long + short); skew della variazione = (var. long - var. short) /
(|var. long| + |var. short|), soglia **0,30, convenzione nostra** dal "delta del 30%" `[1 · 33:12]`; satura a +-1 con
variazioni di segno opposto, e allora conta lo z a 52 settimane `[1 · 30:01]`.

| indice | skew di fondo | skew var. | piede sull'acceleratore | z52 var. | pct var. 3a |
|---|---|---|---|---|---|
| NASDAQ-100 mini | +0,318 | -0,408 | venditori | -0,53 | 53,2 |
| S&P 500 e-mini | -0,220 | +0,227 | nessuno (sotto 0,30) | +0,13 | 12,2 |
| Dow x5 | +0,349 | +1,000 (satura) | compratori | +0,62 | 58,3 |
| Russell 2000 mini | -0,097 | +0,699 | compratori | **+1,02** | 75,0 |

Cross-confirm `[1 · 32:31]` (`cross_confirm`): rispetto al Nasdaq **1 su 4** concordi, rispetto all'S&P **3 su 4**.

**Passo 6, le quattro date sul prezzo** `[1 · 31:53]` (`prezzo_alle_date`, `settimane_dei_report`). Cassa 09:30-16:00
New York per data (15:30-22:00 italiane il 13 e 20/10 e il 3/11, 14:30-21:00 il 27/10); fasce da 1 punto (NQ) e 0,25 (ES);
settimana dal mercoledi' dopo il report precedente al martedi', nessuna seduta mancante. "Adesso" = `ritardo_in_prezzo.dal_poc`
(prezzo delle 15:08 meno il POC della seduta); tra parentesi ieri alle 14:19.

| NQZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso (ieri) |
|---|---|---|---|---|---|---|---|---|---|
| 3/11 | -5.966 | -0,53 | 53,2 | 28.296-28.314-28.387 | dentro, 28.301 | -5.843 | 28.102-28.314-29.494 | -7.691 | **+55,75** (-433,5) |
| 27/10 | -1.887 | -0,17 | 21,2 | 29.637-29.805-29.880 | dentro, 29.813,25 | -565 | 29.026-29.500-29.679 | -5.567 | -1.435,25 (-1.924,5) |
| 20/10 | +2.203 | +0,20 | 23,1 | 29.599-29.757-29.842 | dentro, 29.688 | -982 | 29.584-29.770-30.178 | -524 | -1.387,25 (-1.876,5) |
| 13/10 | **-9.600** | -0,86 | **71,2** | 30.712-30.775-30.800 | dentro, 30.788,75 | -270 | 30.846-30.890-31.315 | +14.648 | -2.405,25 (-2.894,5) |

| ESZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso (ieri) |
|---|---|---|---|---|---|---|---|---|---|
| 3/11 | +4.954 | +0,13 | 12,2 | 7.589,75-7.597-7.609,25 | dentro, 7.596,25 | -3.521 | 7.610,25-7.753,75-7.794,25 | +36.602 | **+20** (-27,5) |
| 27/10 | +8.303 | +0,23 | 21,8 | 7.740,75-7.758-7.772,25 | dentro, 7.758,25 | +18.413 | 7.649,75-7.690-7.750 | +45.650 | -141 (-188,5) |
| 20/10 | -1.676 | -0,06 | 3,2 | 7.743,25-7.754,5-7.774,5 | dentro, 7.759 | +3.910 | 7.733-7.754,5-7.790,5 | +30.233 | -137,5 (-185) |
| 13/10 | **+13.075** | +0,36 | **32,1** | 7.843,5-7.851,25-7.856,75 | dentro, 7.856 | -502 | 7.826,75-7.855-7.863 | -31.195 | -234,25 (-281,75) |

**Cosa e' cambiato sul prezzo dalla data del report** (`ritardo_in_prezzo`, dalla chiusura del 3/11): **NQ +68,75
(+0,24%), ES +20,75 (+0,27%)**; ieri alle 14:19 -1,49% e -0,35%, il 9/11 -3,38% e -1,66%. Dal POC della settimana del
3/11 (`prezzo_adesso_dal_poc`): NQ +55,75, ES -136,75. **Ieri, 10/11** (`sedute-*.json`, cassa): NQ valore
27.613-27.861, POC 27.800, chiude 27.836 dentro, delta -3.379; ES valore 7.503,5-7.538, POC 7.518, chiude 7.544,5
sopra, delta +8.983; tutti e due con il valore sotto quello del 9/11 (POC 27.940 e 7.569,5). **La notte di oggi**
(`oggi_notte`): NQ 27.899,5 -> 28.368,75, valore 28.169-28.397, POC 28.364, delta +3.083; ES 7.554,25 -> 7.617, valore
7.589-7.619, POC 7.612,5, delta +3.910. Dalla chiusura del 10/11, differenza semplice: NQ circa +534 (+1,9%), ES circa
+72,5 (+1,0%). Composito di cassa a 20 sedute dal 14/10: NQ valore 28.383-30.660, POC 29.840, "discount"; ES valore
7.610-7.811,25, POC 7.754, **"fair value"** (`zona_nel_composito_di_cassa`).

**TFF, complemento** (`tff_nasdaq`, `tff_sp500`, report del 3/11, pct su tre anni), invariata da ieri; non e' un
sinonimo della Legacy (`analisi-istituzionale.md`). S&P Asset Manager: netto 928.584, var. +5.135, z +0,17; S&P
Leveraged Funds: netto -372.318, var. +28.286, z +0,55.

| indice | categoria | netto | var. long | var. short | var. netto | z52 | pct var. | pct netto | pct long | pct short |
|---|---|---|---|---|---|---|---|---|---|---|
| Nasdaq | Dealer | -112.529 | -1.822 | +25.193 | **-27.015** | **-1,84** | **95,5** | **0,6** | 31,4 | **100,0** |
| Nasdaq | Asset Manager | 73.137 | +3.450 | -4.306 | +7.756 | **+1,29** | 82,7 | 44,2 | 69,2 | 76,3 |
| Nasdaq | Leveraged Funds | 10.073 | +11.527 | +3.755 | +7.772 | +0,63 | 54,5 | 98,1 | 87,2 | 3,2 |
| S&P | Dealer | -688.574 | -11.429 | +37.552 | **-48.981** | **-1,05** | 82,7 | 52,6 | 73,1 | 56,4 |

## Cosa Dicono Per NQ E ES

1. **Livello e flusso** (`il-framing-e-il-cot-si-leggono-insieme.md`: il campo estremo, non il netto per forza;
   `[1 · 30:01]`). Nasdaq: netto al 90°, long al 78,8°, lato affollato il rialzo; piede dei **venditori** (skew -0,41,
   z -0,53, ordinario; open interest +9,0%, posizioni aperte). S&P: nessun campo estremo, **nessuno** sull'acceleratore.
   Il cross-confirm `[1 · 32:31]` vede i due principali **divergere in segno**; la metrica cross-index **non ha retto**
   alla verifica (`analisi-istituzionale.md`), e si scrive com'e'.
2. **Chi guida**: nel posizionamento il Nasdaq (campi estremi, il solo flusso sopra soglia); sul prezzo, da ieri il
   Nasdaq ha recuperato circa il doppio e ha chiuso il ritardo. **Concordano**: nessun rollover, banche che vendono
   (TFF Dealer, il movimento piu' grande delle quattro date in tutti e due), prezzo tornato sul valore del 3/11.
   **Divergono**: segno degli speculatori; nel composito a 20 sedute l'S&P e' rientrato nel valore, il Nasdaq no.
3. **Il livello del passo 6, Legacy**: il movimento piu' grande delle quattro date resta il **13/10**, di segno opposto
   (Nasdaq -9.600, S&P +13.075), in tutti e due contro il delta della settimana: **NQ 30.712-30.800, POC 30.775; ES
   7.843,5-7.856,75, POC 7.851,25**, sui nodi del composito lungo NQ 30.770-30.775 ed ES 7.854-7.855.
4. **La data del report, 3/11, e' il prezzo di adesso**: NQ 28.369,75 dentro il valore del 3/11 (28.296-28.387), ES
   7.617 a 7,75 punti sopra il VAH (7.609,25). **Osservazione**: in tutti e due il VAH del 3/11 coincide con il VAL del
   composito a 20 sedute (NQ 28.387 e 28.383; ES 7.609,25 e 7.610), e il valore della notte si e' costruito sopra quello
   del 3/11. Il POC NQ del 3/11 cade ancora sul nodo 28.315-28.320 del composito a 20 sedute.
5. **Comodo o scomodo** (la domanda finale del framing): chi ha aperto nella settimana del 3/11 (corti speculativi sul
   Nasdaq, vendite delle banche su tutti e due) e' circa in pari. Il netto Nasdaq (rialzo) resta sotto le tre date di
   ottobre (da 1.387 a 2.405 punti) e il POC del composito (29.840); il netto S&P (ribasso) resta in guadagno su
   quelle date e sul POC del composito (7.754). Modello di lettura, non provato; il COT non dice quando `[1 · 30:58]`.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.296-28.387, POC 28.314 | valore del 3/11: NC -5.966, Dealer TFF -27.015 (z -1,84); = POC della settimana; VAH = VAL del composito | il prezzo delle posizioni di quella settimana: alle 15:08 dentro, +55,75 dal POC |
| ES 7.589,75-7.609,25, POC 7.597 | valore del 3/11: Dealer TFF -48.981 (z -1,05), il piu' grande dei quattro; VAH = VAL del composito | il prezzo delle vendite delle banche: alle 15:08 sopra il VAH, +20 dal POC |
| NQ 27.613-27.861, POC 27.800; ES 7.503,5-7.538, POC 7.518 | valore del 10/11, data di rilevazione del prossimo report | sara' il prezzo alla data del report di venerdi'; alle 15:08 circa +570 e +99 dal POC |
| NQ 30.712-30.800, POC 30.775 | valore del 13/10, Legacy, NC -9.600, il movimento piu' grande dei quattro | scala delle settimane: dove gli speculatori hanno ridotto; alle 15:08 +2.405,25 |
| ES 7.843,5-7.856,75, POC 7.851,25 | valore del 13/10, Legacy, NC +13.075, il movimento piu' grande dei quattro | ritorno sul prezzo dei long aggiunti quella settimana; alle 15:08 +234,25 |
| venerdi' 13/11, 21:30 italiane | report CFTC con i dati di martedi' 10/11 (15:30 di New York, ora solare in tutti e due i paesi) | aggiorna i passi 4-6; da li' questo rapporto e' superato e la fase 2 si rifa |

## Cosa Non Sappiamo

- **L'eta'**: 8 giorni; il 5/11, il 9/11 e la notte di oggi non sono in nessun report. Distanze alle 15:08, prima della cassa.
- **Nessuna soglia COT e' validata**: la data come livello e' osservata, non contata; 0,30 e |z| 1 sono convenzioni
  nostre; il netto e' un saldo; Legacy e TFF non si fondono; futures only. La coincidenza VAH del 3/11 = VAL del
  composito e' vista un giorno, su due strumenti correlati.
- lacune del collettore: `prima_del_rollover` assente in `settimane_dei_report`; percentili a tre anni di netto, long
  e short solo per l'ultimo report; manca lo z52 del livello del netto; manca l'ora effettiva di pubblicazione; manca
  il profilo della settimana 4-10/11 (quella del prossimo report) e la distanza dal valore del 10/11 (qui differenze
  semplici); `oggi_notte` non dichiara la finestra; in `sedute-ESZ6.json` il `composito_di_cassa_90` ha 28 sedute (dal
  2/10) e i `nodi_da_5_punti` di ES sono larghi 1 punto: etichette da correggere o storia da allungare.

## Per Il Quadro

1. **Posizionamento contro il regime**: speculatori Nasdaq netti al rialzo (90°), S&P netti al ribasso (36,2°),
   banche al ribasso sul Nasdaq come mai in tre anni. Coerente con il regime della macro?
2. **I livelli del passo 6 contro muri e zero gamma** (ES in prezzi di ES, come X-Ray): NQ 28.314, 27.800, 30.775; ES
   7.597, 7.518, 7.851,25. Il bordo NQ 28.383-28.387 ed ES 7.609,25-7.610 (VAH del 3/11 = VAL del composito) e' sul prezzo.
3. **La forza relativa**: dal 3/11 NQ +0,24%, ES +0,27% alle 15:08 (ieri -1,49% e -0,35%); stanotte NQ circa +1,9%,
   ES circa +1,0%, delta della notte +3.083 e +3.910. Da confrontare con la correlazione NQ-ES e l'order flow.
