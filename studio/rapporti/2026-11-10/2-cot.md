# Fase 2 · Il COT · 2026-11-10 (NQZ6 ed ESZ6, studio congiunto, pre-apertura)

**Stato**: fatto (stesso report CFTC del 9/11, cambiano le distanze dal prezzo e le sedute dopo il report)
**Dati**: `dati/cot.json` (principale NASDAQ-100 mini, prezzi di NQZ6) e `dati-ES/cot.json` (principale S&P 500
e-mini, prezzi di ESZ6): CFTC alla fonte, Legacy futures only e TFF; poi `sedute-NQZ6.json` e `sedute-ESZ6.json`.
`raccolto_utc` 13:19Z in tutti e due, cioe' **14:19 ora italiana**. Report in uso: dati di **martedi' 3 novembre**,
pubblicato venerdi' 6/11 alle 21:30 ora italiana, eta' 7 giorni. Prezzi di adesso (`prezzo_adesso`, 14:19, prima
della cassa delle 15:30): **NQZ6 27.880,5**, **ESZ6 7.569,5** (ieri alle 14:52: 27.344,25 e 7.470,25). Errori: solo `scalini` (X-Ray spento), non serve qui.

**In una riga**: stessa fotografia di ieri (speculatori carichi al rialzo sul Nasdaq e al ribasso sull'S&P, banche
che vendono su tutti e due); dopo il rimbalzo l'S&P e' quasi tornato sul prezzo del report, il Nasdaq no.

## In Parole Semplici

**Il punto**: il rapporto sulle posizioni e' lo stesso di ieri (fotografia di martedi' 3 novembre). E' cambiato il
prezzo: l'S&P e' tornato quasi dove si erano prese quelle posizioni, il Nasdaq resta circa 430 punti sotto. Chi e'
carico al rialzo sul Nasdaq e' ancora sotto; sull'S&P le posizioni nuove di quella settimana sono circa in pari.

**Dal piu' ampio al piu' vicino**

1. **Le posizioni di fondo**: sul Nasdaq gli speculatori hanno quasi il doppio di contratti al rialzo che al ribasso; sull'S&P circa 359 mila al ribasso contro 229 mila al rialzo.
   → Due lati carichi opposti: lo stesso movimento del prezzo pesa sugli uni e premia gli altri.
2. **L'ultima settimana misurata** (fino al 3/11): sul Nasdaq gli speculatori aprono circa 10 mila contratti al ribasso; sull'S&P aggiungono un po' da entrambi i lati.
   → Sul Nasdaq chi spinge e' chi vende, con forza normale; sull'S&P nessuno spinge.
3. **Le banche** (un'altra classificazione dello stesso rapporto): vendono su tutti e due; sul Nasdaq sono al ribasso come mai in tre anni.
   → Qui i due indici concordano; dall'altra parte ci sono i fondi, che comprano.
4. **La data sul prezzo**: martedi' 3/11 il Nasdaq si scambiava intorno a 28.300, l'S&P intorno a 7.600.
   → Le posizioni nuove sono state prese in basso, dopo una settimana di discesa.
5. **Adesso**: Nasdaq circa 27.880, circa 430 punti sotto quel prezzo (-1,5%); S&P circa 7.570, circa 27 punti sotto (-0,35%).
   → In percentuale il Nasdaq resta indietro circa quattro volte l'S&P. Oggi e' martedi': la chiusura di oggi e' la fotografia del prossimo rapporto.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 28.300 sul Nasdaq, circa 7.600 sull'S&P | dove si e' scambiato di piu' martedi' 3/11, la data del rapporto e della vendita piu' grande delle banche | torna sul prezzo delle posizioni di quella settimana: oggi circa 430 e 28 punti sopra |
| circa 30.775 sul Nasdaq, circa 7.850 sull'S&P | il 13 ottobre, il movimento piu' grande degli speculatori in quattro settimane (Nasdaq: riducono; S&P: comprano) | riferimento per le settimane: oggi circa 2.900 e 280 punti sopra |

**Quando**: venerdi' 13/11 alle 21:30 ora italiana, il rapporto con i dati di oggi (vedra' il 5/11 e il 9/11).
**Cambia idea se**: venerdi' gli speculatori sul Nasdaq risultano aver tolto molto rialzo, o le banche ricomprano su tutti e due.
**Quanto e' provato**: i numeri sono misurati dalla CFTC. Prevedere la direzione con il rapporto non ha retto nelle
nostre verifiche; la data che diventa un prezzo e' la procedura del corso, vista su pochi casi e mai contata.

**Le parole**: **rapporto delle posizioni (COT)** = il rapporto settimanale della CFTC, l'autorita' dei futures
americani, su chi tiene i contratti; **speculatori** = i "Non-Commercial"; **banche** = i "Dealer", chi fa mercato;
**fondi** = gestori ("Asset Manager") e fondi speculativi ("Leveraged Funds"); **valore** = la fascia dove passa il
70% del volume di una seduta; **POC** = il prezzo con piu' volume.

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

**Passi 3-5.** Skew di fondo = (long - short) / (long + short). Skew della variazione = (var. long - var. short) /
(|var. long| + |var. short|), soglia **0,30, convenzione nostra** dal "delta del 30%" `[1 · 33:12]`; satura a +-1 con
variazioni di segno opposto, e allora conta lo z a 52 settimane `[1 · 30:01]`.

| indice | skew di fondo | skew var. | piede sull'acceleratore | z52 var. | pct var. 3a | segno var. netto |
|---|---|---|---|---|---|---|
| NASDAQ-100 mini | +0,318 | -0,408 | venditori | -0,53 | 53,2 | -1 |
| S&P 500 e-mini | -0,220 | +0,227 | nessuno (sotto 0,30) | +0,13 | 12,2 | +1 |
| Dow x5 | +0,349 | +1,000 (satura) | compratori | +0,62 | 58,3 | +1 |
| Russell 2000 mini | -0,097 | +0,699 | compratori | **+1,02** | 75,0 | +1 |

Cross-confirm `[1 · 32:31]` (`cross_confirm`): rispetto al Nasdaq **1 su 4** concordi, rispetto all'S&P **3 su 4**.

**Passo 6, le quattro date sul prezzo** `[1 · 31:53]` (`prezzo_alle_date`, `settimane_dei_report`). Cassa 09:30-16:00
New York convertita per data: 15:30-22:00 ora italiana il 13 e 20/10 e il 3/11, 14:30-21:00 il 27/10. Fasce da 1
punto (NQ) e 0,25 (ES). Settimana = dal mercoledi' dopo il report precedente al martedi'; nessuna seduta mancante.
"Adesso" = `ritardo_in_prezzo.dal_poc`, prezzo delle 14:19 meno il POC della seduta.

| NQZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso |
|---|---|---|---|---|---|---|---|---|---|
| 3/11 | -5.966 | -0,53 | 53,2 | 28.296-28.314-28.387 | dentro, 28.301 | -5.843 | 28.102-28.314-29.494 | -7.691 | **-433,5** |
| 27/10 | -1.887 | -0,17 | 21,2 | 29.637-29.805-29.880 | dentro, 29.813,25 | -565 | 29.026-29.500-29.679 | -5.567 | -1.924,5 |
| 20/10 | +2.203 | +0,20 | 23,1 | 29.599-29.757-29.842 | dentro, 29.688 | -982 | 29.584-29.770-30.178 | -524 | -1.876,5 |
| 13/10 | **-9.600** | -0,86 | **71,2** | 30.712-30.775-30.800 | dentro, 30.788,75 | -270 | 30.846-30.890-31.315 | +14.648 | -2.894,5 |

| ESZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso |
|---|---|---|---|---|---|---|---|---|---|
| 3/11 | +4.954 | +0,13 | 12,2 | 7.589,75-7.597-7.609,25 | dentro, 7.596,25 | -3.521 | 7.610,25-7.753,75-7.794,25 | +36.602 | **-27,5** |
| 27/10 | +8.303 | +0,23 | 21,8 | 7.740,75-7.758-7.772,25 | dentro, 7.758,25 | +18.413 | 7.649,75-7.690-7.750 | +45.650 | -188,5 |
| 20/10 | -1.676 | -0,06 | 3,2 | 7.743,25-7.754,5-7.774,5 | dentro, 7.759 | +3.910 | 7.733-7.754,5-7.790,5 | +30.233 | -185 |
| 13/10 | **+13.075** | +0,36 | **32,1** | 7.843,5-7.851,25-7.856,75 | dentro, 7.856 | -502 | 7.826,75-7.855-7.863 | -31.195 | -281,75 |

Ritardo dalla chiusura del 3/11 (`ritardo_in_prezzo`, 14:19): **NQ -420,5 punti (-1,49%), ES -26,75 (-0,35%)**; ieri
alle 14:52 erano -3,38% e -1,66%. Dal POC della settimana del 3/11 (`prezzo_adesso_dal_poc`): NQ -433,5, ES -184,25.
**Dopo il report** (`sedute-*.json`, POC di cassa): NQ 4/11 28.632, 5/11 26.900, 6/11 27.175, **9/11 27.940** (valore
27.800-28.095, chiude 28.004,75, valore staccato sopra quello del 6/11); ES 4/11 7.729,25, 5/11 7.406, 6/11 7.426,
**9/11 7.569,5** (valore 7.541,75-7.600, chiude 7.572, staccato sopra). Composito di cassa a 20 sedute dal 13/10
(`composito_di_cassa`): NQ valore 28.567-30.814, POC 29.840; ES 7.614,5-7.811,25, POC 7.754; tutti e due "discount".

**TFF, complemento** (`tff_nasdaq`, `tff_sp500`, report del 3/11; pct su tre anni):

| indice | categoria | netto | var. long | var. short | var. netto | z52 | pct var. | pct netto | pct long | pct short |
|---|---|---|---|---|---|---|---|---|---|---|
| Nasdaq | Dealer | -112.529 | -1.822 | +25.193 | **-27.015** | **-1,84** | **95,5** | **0,6** | 31,4 | **100,0** |
| Nasdaq | Asset Manager | 73.137 | +3.450 | -4.306 | +7.756 | **+1,29** | 82,7 | 44,2 | 69,2 | 76,3 |
| Nasdaq | Leveraged Funds | 10.073 | +11.527 | +3.755 | +7.772 | +0,63 | 54,5 | 98,1 | 87,2 | 3,2 |
| S&P | Dealer | -688.574 | -11.429 | +37.552 | **-48.981** | **-1,05** | 82,7 | 52,6 | 73,1 | 56,4 |
| S&P | Asset Manager | 928.584 | +666 | -4.469 | +5.135 | +0,17 | 12,8 | 47,4 | 23,7 | 22,4 |
| S&P | Leveraged Funds | -372.318 | +23.190 | -5.096 | +28.286 | +0,55 | 48,7 | 35,9 | 13,5 | 44,9 |

## Cosa Dicono Per NQ E ES

1. **Il livello** (`il-framing-e-il-cot-si-leggono-insieme.md`: si guarda il campo estremo, non il netto per forza).
   Nasdaq: netto al 90°, long al 78,8°; il lato affollato e' il rialzo. S&P: nessun campo agli estremi.
2. **Il flusso** `[1 · 30:01]`: Nasdaq, piede dei **venditori** (skew -0,41, z -0,53: ordinario; open interest +9,0%,
   posizioni aperte, non chiuse). S&P: skew +0,23 sotto soglia, z +0,13: **nessuno** sull'acceleratore.
3. **Il cross-confirm** `[1 · 32:31]`: nella Legacy i due principali **divergono in segno**, seconda settimana di fila.
   La metrica cross-index **non ha retto** alla verifica (`analisi-istituzionale.md`): si scrive com'e'.
4. **Chi guida, nel posizionamento**: il Nasdaq (campi estremi, il solo flusso sopra soglia dei due, il ritardo piu'
   grande); l'S&P e' neutro su tutti e tre. **Concordano**: nessun rollover, date in basso nella settimana, banche che
   vendono, prezzo sotto il valore a 20 sedute. **Divergono**: segno del netto e della variazione degli speculatori.
5. **Il livello del passo 6, Legacy**: il movimento piu' grande delle quattro date e' il **13/10** in tutti e due, di
   segno opposto (Nasdaq riduce -9.600, S&P aggiunge +13.075), in tutti e due contro il delta della settimana.
   Livelli: **NQ 30.712-30.800, POC 30.775; ES 7.843,5-7.856,75, POC 7.851,25.** **Osservazione**: il POC NQ del 13/10
   cade sul nodo 30.770-30.775 del composito lungo (`composito_di_cassa_90`); quello ES vicino al nodo 7.854-7.855.
6. **La data nuova, il 3/11**: NQ, POC della seduta = POC della settimana (28.314), e cade sul nodo 28.315-28.320 del
   composito a 20 sedute. ES: il valore della seduta sta sotto il VAL della settimana (delta settimanale +36.602) e
   sotto il VAL del composito a 20 sedute (7.614,5). **Osservazione**: il bordo alto del valore ES di ieri (7.600) sta
   a 3 punti dal POC del 3/11; per NQ il VAH di ieri (28.095) resta 219 punti sotto il POC del 3/11.
7. **Comodo o scomodo** (la domanda finale del framing): i valori delle quattro date stanno tutti sopra il prezzo, NQ
   da 433,5 a 2.894,5 punti, ES da 27,5 a 281,75. Il netto Nasdaq (rialzo) e' ancora sotto; il netto S&P (ribasso) e'
   in guadagno sulle date vecchie, circa in pari sulla settimana del 3/11. Modello di lettura, non provato.
8. **La TFF, che non e' un sinonimo** (`analisi-istituzionale.md`): sul Nasdaq Legacy "speculatori in riduzione", TFF
   gestori +7.756 e fondi speculativi +7.772, segni opposti nello stesso report. Il movimento notevole e' delle
   **banche**, concorde nei due indici e il piu' grande delle quattro date in tutti e due, il 3/11 (Nasdaq z -1,84,
   S&P z -1,05). Il perche' il rapporto non lo dice; e il COT non dice quando `[1 · 30:58]`.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.296-28.387, POC 28.314 | valore del 3/11: NC -5.966, Dealer TFF -27.015 (z -1,84); = POC della settimana | ritorno dove si sono aperti i corti speculativi e le vendite delle banche; alle 14:19 +433,5 |
| ES 7.589,75-7.609,25, POC 7.597 | valore del 3/11: Dealer TFF -48.981 (z -1,05), il piu' grande dei quattro; sotto il VAL della settimana | ritorno sul prezzo delle vendite delle banche; alle 14:19 +27,5, a ridosso del VAH di ieri |
| NQ 30.712-30.800, POC 30.775 | valore del 13/10, Legacy, NC -9.600, il movimento piu' grande dei quattro | scala delle settimane: dove gli speculatori hanno ridotto; alle 14:19 +2.894,5 |
| ES 7.843,5-7.856,75, POC 7.851,25 | valore del 13/10, Legacy, NC +13.075, il movimento piu' grande dei quattro | ritorno sul prezzo dei long aggiunti quella settimana; alle 14:19 +281,75 |
| oggi, martedi' 10/11, chiusura | data di rilevazione del prossimo report | le posizioni alla chiusura di oggi sono quelle che si leggeranno venerdi'; la seduta di oggi sara' il "prezzo alla data" |
| venerdi' 13/11, 21:30 ora italiana | report CFTC con i dati di martedi' 10/11 (15:30 di New York, ora solare in tutti e due i paesi) | aggiorna i passi 4-6; da li' questo rapporto e' superato e la fase 2 si rifa |

## Cosa Non Sappiamo

- **L'eta'**: 7 giorni; il crollo del 5/11 e il rimbalzo del 9/11 non sono in nessun report. Distanze al prezzo delle
  14:19, prima della cassa, non all'apertura.
- **Nessuna soglia COT e' validata**: la data come livello e' osservata, non contata; 0,30 e |z| 1 sono convenzioni
  nostre; il netto e' un saldo. Legacy e TFF non si fondono. Percentili su tre anni. Futures only, senza opzioni.
- lacune del collettore: `prima_del_rollover` assente in `settimane_dei_report` (tutti e due i file); percentili a tre
  anni di netto, long e short solo per l'ultimo report; manca lo z52 del livello del netto; manca l'ora effettiva di
  pubblicazione del report; in `sedute-ESZ6.json` il `composito_di_cassa_90` ha solo 27 sedute (dal 2/10) e i
  `nodi_da_5_punti` di ES sono larghi 1 punto (es. 7.754-7.755): etichette da correggere o storia da allungare.

## Per Il Quadro

1. **Posizionamento contro il regime**: speculatori Nasdaq netti al rialzo (90°), speculatori S&P netti al ribasso
   (36,2°), banche al ribasso sul Nasdaq come mai in tre anni. Coerente con il regime della macro, o il calo del 5/11
   ha scaricato una parte del lato affollato del Nasdaq (lo dira' solo il report del 13/11)?
2. **I livelli del passo 6 contro muri e zero gamma**: NQ 28.314 (3/11) e 30.775 (13/10); ES 7.597 (3/11) e 7.851,25
   (13/10), in prezzi di ES come X-Ray. ES 7.597 sta a ridosso del VAH di ieri (7.600) e del prezzo di adesso.
3. **La forza relativa**: dal 3/11 NQ -1,49%, ES -0,35% alle 14:19 (ieri -3,38% e -1,66%): il rimbalzo ha chiuso
   quasi tutto il ritardo dell'S&P e circa meta' di quello del Nasdaq. Da confrontare con la correlazione NQ-ES.
