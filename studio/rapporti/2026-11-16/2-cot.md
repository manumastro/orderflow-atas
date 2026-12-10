# Fase 2 · Il COT · 2026-11-16 (NQZ6 ed ESZ6, studio congiunto, prima della cassa)

**Stato**: parziale (il report CFTC con i dati di martedi' 10/11 **non e' nei dati**: `cot.json` di NQ e di ES porta
ancora il report del 3/11, lo stesso dello studio dell'11/11; cambiano solo i prezzi e le sedute 11-13/11)
**Dati**: `dati/cot.json` (principale NASDAQ-100 mini, prezzi NQZ6), `dati-ES/cot.json` (principale S&P 500 e-mini,
prezzi ESZ6), CFTC alla fonte, Legacy futures only e TFF; `sedute-NQZ6.json`, `sedute-ESZ6.json`. `raccolto_utc` 14:24Z
= **15:24 ora italiana** (`raccolta.json`). Report: dati di **martedi' 3/11**, **eta' 13 giorni**. `prossima_pubblicazione`
dice "2026-11-13", data gia' passata. Prezzi (`prezzo_adesso`, 15:24, prima della cassa delle 15:30): **NQZ6 27.689**,
**ESZ6 7.538** (l'11/11 alle 15:08: 28.369,75 e 7.617). Errori della raccolta: nessuno dichiarato ("cot ok").

**In una riga**: la fotografia delle posizioni e' ancora quella del 3 novembre; il prezzo e' sceso sotto il prezzo di
quel giorno, il Nasdaq quasi tre volte piu' dell'S&P, ed e' tornato sul prezzo di martedi' 10/11, la data del report che manca.

## In Parole Semplici

**Il punto**: il rapporto nuovo sulle posizioni non e' arrivato nei nostri dati, quindi leggiamo ancora quello del
3 novembre, vecchio di 13 giorni. Da allora il Nasdaq e' sceso di circa 625 punti, l'S&P di circa 60: chi e' carico
al rialzo sul Nasdaq (gli speculatori, carichi come quasi mai in tre anni) sta sotto; chi ha venduto quella settimana sta sopra.

**Dal piu' ampio al piu' vicino**

1. **Le posizioni di fondo** (al 3/11): sul Nasdaq gli speculatori hanno quasi il doppio di contratti al rialzo che al ribasso; sull'S&P sono piu' al ribasso.
   → Due lati carichi opposti: la discesa pesa sui primi e premia i secondi.
2. **L'ultima settimana misurata** (fino al 3/11): sul Nasdaq spingono i venditori, con forza normale; sull'S&P nessuno spinge. Le banche vendono su tutti e due.
   → Nessuna novita' da venerdi': il dato nuovo manca.
3. **La data sul prezzo**: il 3/11 il Nasdaq si scambiava intorno a 28.300, l'S&P intorno a 7.600.
   → Adesso il Nasdaq e' circa 625 punti sotto, l'S&P circa 60 sotto: -2,2% contro -0,8%.
4. **La data del report che manca**: martedi' 10/11 il Nasdaq si scambiava intorno a 27.800, l'S&P intorno a 7.520.
   → Adesso ci siamo sopra: Nasdaq circa 110 punti sotto quel prezzo, S&P circa 20 sopra.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 27.800 sul Nasdaq, circa 7.520 sull'S&P | dove si e' scambiato di piu' martedi' 10/11, il giorno del rapporto che deve uscire | ci siamo adesso: e' il prezzo su cui si leggeranno le posizioni nuove |
| circa 28.300 sul Nasdaq, circa 7.600 sull'S&P | dove si e' scambiato di piu' il 3/11, il giorno dell'ultimo rapporto | chi ha preso posizione quella settimana torna in pari; oggi circa 625 e 60 punti sopra |
| circa 30.775 sul Nasdaq, circa 7.850 sull'S&P | il 13 ottobre, il movimento piu' grande degli speculatori in quattro settimane | riferimento per le settimane: circa 3.100 e 310 punti sopra |

**Quando**: il rapporto con i dati del 10/11 non e' nei dati; se esce oggi, alle 21:30 ora italiana (ipotesi, vedi sotto).
**Cambia idea se**: il rapporto nuovo mostra che gli speculatori sul Nasdaq hanno tolto molto rialzo, o che le banche hanno ricomprato.
**Quanto e' provato**: i numeri sono misurati dalla CFTC, ma vecchi di 13 giorni. Prevedere la direzione con questo
rapporto non ha retto nelle nostre verifiche; la data che diventa un prezzo e' la procedura del corso, mai contata.

**Le parole**: **rapporto delle posizioni (COT)** = il rapporto settimanale della CFTC, l'autorita' dei futures americani;
**speculatori** = i "Non-Commercial"; **banche** = i "Dealer", chi fa mercato; **valore** = la fascia del 70% del volume
di una seduta; **prezzo piu' scambiato (POC)** = il prezzo con piu' volume.

## I Fatti

**Il report che manca.** Tutti i campi `data` dei due `cot.json` (Legacy, TFF, `ultime_4`) sono **2026-11-03**; nessuna
riga del 10/11. Il collettore risponde "ok" (`raccolta.log`: cot 11,0 s NQ, 10,4 s ES) e la `prossima_pubblicazione`
indica venerdi' 13/11 alle 21:30, gia' passata. Dai dati non si sa se la CFTC non ha pubblicato o se il collettore non
l'ha preso. Tutto cio' che segue sui passi 1-5 e' **identico allo studio dell'11/11** (`studio/rapporti/2026-11-11/2-cot.md`).

**Passi 1-2: Legacy `[1 · 27:46]`, solo Non-Commercial `[1 · 34:51]`**, futures only, report del 3/11, variazioni sul
27/10 (`indici`). Percentili su tre anni (160 settimane). Nessun rollover nelle quattro settimane, in tutte e due le regole
(`regola_rollover`: open interest -10% nel mese di scadenza; calendario trimestrale). Commercial netto: Nasdaq -63.270, S&P +5.195.

| indice | long | short | netto | var. long | var. short | var. netto | pct netto | pct long | pct short | open interest |
|---|---|---|---|---|---|---|---|---|---|---|
| NASDAQ-100 mini | 88.899 | 46.026 | 42.873 | +4.332 | +10.298 | -5.966 | 90,0 | 78,8 | 14,7 | 292.587 (+9,0%) |
| S&P 500 e-mini | 229.322 | 358.736 | -129.414 | +13.398 | +8.444 | +4.954 | 36,2 | 22,4 | 57,1 | 1.986.532 (+1,6%) |
| Dow x5 | 20.024 | 9.670 | 10.354 | +197 | -2.413 | +2.610 | 69,4 | 56,4 | 16,0 | 87.410 (-4,6%) |
| Russell 2000 mini | 109.685 | 133.339 | -23.654 | -2.678 | -15.103 | +12.425 | 51,2 | 98,1 | 89,7 | 449.399 (-2,1%) |

**Passi 3-5.** Skew di fondo = (long - short) / (long + short); skew della variazione = (var. long - var. short) /
(|var. long| + |var. short|), soglia **0,30, convenzione nostra** dal "delta del 30%" `[1 · 33:12]`; satura a +-1 con
variazioni di segno opposto, e allora conta lo z a 52 settimane (z52) `[1 · 30:01]`.

| indice | skew di fondo | skew var. | piede sull'acceleratore | z52 var. | pct var. 3a |
|---|---|---|---|---|---|
| NASDAQ-100 mini | +0,318 | -0,408 | venditori | -0,53 | 53,2 |
| S&P 500 e-mini | -0,220 | +0,227 | nessuno (sotto 0,30) | +0,13 | 12,2 |
| Dow x5 | +0,349 | +1,000 (satura) | compratori | +0,62 | 58,3 |
| Russell 2000 mini | -0,097 | +0,699 | compratori | **+1,02** | 75,0 |

Cross-confirm `[1 · 32:31]` (`cross_confirm`): rispetto al Nasdaq **1 su 4** concordi, rispetto all'S&P **3 su 4**.

**Passo 6, le quattro date sul prezzo** `[1 · 31:53]` (`prezzo_alle_date`, `settimane_dei_report`). Cassa 09:30-16:00
New York per data (15:30-22:00 italiane il 13/10, 20/10 e 3/11; 14:30-21:00 il 27/10); fasce da 1 punto (NQ) e 0,25 (ES);
settimana dal mercoledi' dopo il report precedente al martedi', nessuna seduta mancante. "Adesso" = `ritardo_in_prezzo.dal_poc`
(prezzo delle 15:24 meno il POC della seduta); tra parentesi l'11/11 alle 15:08.

| NQZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso (11/11) |
|---|---|---|---|---|---|---|---|---|---|
| 3/11 | -5.966 | -0,53 | 53,2 | 28.296-28.314-28.387 | dentro, 28.301 | -5.843 | 28.102-28.314-29.494 | -7.691 | **-625** (+55,75) |
| 27/10 | -1.887 | -0,17 | 21,2 | 29.637-29.805-29.880 | dentro, 29.813,25 | -565 | 29.026-29.500-29.679 | -5.567 | -2.116 (-1.435,25) |
| 20/10 | +2.203 | +0,20 | 23,1 | 29.599-29.757-29.842 | dentro, 29.688 | -982 | 29.584-29.770-30.178 | -524 | -2.068 (-1.387,25) |
| 13/10 | **-9.600** | -0,86 | **71,2** | 30.712-30.775-30.800 | dentro, 30.788,75 | -270 | 30.846-30.890-31.315 | +14.648 | -3.086 (-2.405,25) |

| ESZ6 | var. netto NC | z52 | pct var. | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso (11/11) |
|---|---|---|---|---|---|---|---|---|---|
| 3/11 | +4.954 | +0,13 | 12,2 | 7.589,75-7.597-7.609,25 | dentro, 7.596,25 | -3.521 | 7.610,25-7.753,75-7.794,25 | +36.602 | **-59** (+20) |
| 27/10 | +8.303 | +0,23 | 21,8 | 7.740,75-7.758-7.772,25 | dentro, 7.758,25 | +18.413 | 7.649,75-7.690-7.750 | +45.650 | -220 (-141) |
| 20/10 | -1.676 | -0,06 | 3,2 | 7.743,25-7.754,5-7.774,5 | dentro, 7.759 | +3.910 | 7.733-7.754,5-7.790,5 | +30.233 | -216,5 (-137,5) |
| 13/10 | **+13.075** | +0,36 | **32,1** | 7.843,5-7.851,25-7.856,75 | dentro, 7.856 | -502 | 7.826,75-7.855-7.863 | -31.195 | -313,25 (-234,25) |

**Dalla chiusura del 3/11** (`ritardo_in_prezzo`): **NQ -612 (-2,16%), ES -58,25 (-0,77%)**; l'11/11 +0,24% e +0,27%.
Dal POC della settimana del 3/11: NQ -625, ES -215,75.

**Le sedute dopo l'ultimo report** (`sedute-*.json`, cassa 15:30-22:00 italiane, ora solare in tutti e due i paesi):

| seduta | NQ VAL-POC-VAH | NQ chiude, delta | ES VAL-POC-VAH | ES chiude, delta |
|---|---|---|---|---|
| 10/11 (data del report che manca) | 27.613-27.800-27.861 | dentro 27.836, -3.379 | 7.503,5-7.518-7.538 | sopra 7.544,5, +8.983 |
| 11/11 | 28.370-28.526-28.695 | dentro 28.484, -6.961 | 7.614-7.648,25-7.661 | dentro 7.642,5, -7.482 |
| 12/11 | 28.213-28.350-28.491 | dentro 28.387,75, -3.689 | 7.603,25-7.615,5-7.649,75 | dentro 7.616,25, +16.346 |
| 13/11 | 27.714-27.803-28.022 | sopra 28.038, +987 | 7.526-7.541,25-7.575,75 | sopra 7.584,75, +9.689 |

**La notte di oggi** (`oggi_notte`): NQ 28.062,5 -> 27.688,25, minimo 27.554, valore 27.612-27.955, POC 27.780, delta -3.295;
ES 7.577,25 -> 7.537,75, minimo 7.520, valore 7.529,25-7.569,5, POC 7.557, delta -2.010. Dalla chiusura del 13/11
(`rendimento_dalla_chiusura_di_ieri`): NQ -349,75 (-1,25%), ES -47 (-0,62%). Composito di cassa a 20 sedute dal 19/10: NQ
valore 28.227-30.113, POC 29.840; ES valore 7.590-7.807,25, POC 7.754; **tutti e due "discount"** (l'11/11 ES era "fair value").

**TFF, complemento** (`tff_nasdaq`, `tff_sp500`, report del 3/11), invariata; non e' un sinonimo della Legacy
(`analisi-istituzionale.md`). S&P Asset Manager netto 928.584, var. +5.135, z +0,17; S&P Leveraged Funds -372.318, +28.286, z +0,55.

| indice | categoria | netto | var. netto | z52 | pct var. | pct netto | pct short |
|---|---|---|---|---|---|---|---|
| Nasdaq | Dealer | -112.529 | **-27.015** | **-1,84** | **95,5** | **0,6** | **100,0** |
| Nasdaq | Asset Manager | 73.137 | +7.756 | **+1,29** | 82,7 | 44,2 | 76,3 |
| Nasdaq | Leveraged Funds | 10.073 | +7.772 | +0,63 | 54,5 | 98,1 | 3,2 |
| S&P | Dealer | -688.574 | **-48.981** | **-1,05** | 82,7 | 52,6 | 56,4 |

## Cosa Dicono Per NQ E ES

1. **Livello e flusso** (`il-framing-e-il-cot-si-leggono-insieme.md`: il campo estremo, non il netto per forza;
   `[1 · 30:01]`), invariati dall'11/11: Nasdaq netto al 90°, lato affollato il rialzo, piede dei **venditori** (ordinario);
   S&P nessun campo estremo, nessuno sull'acceleratore. Il cross-confirm `[1 · 32:31]` vede i due principali **divergere in
   segno**; la metrica cross-index **non ha retto** alla verifica (`analisi-istituzionale.md`), e si scrive com'e'.
2. **Chi guida**: nel posizionamento il Nasdaq (campi estremi, il solo flusso sopra soglia, banche al minimo di tre anni).
   Sul prezzo, dal 3/11, il Nasdaq perde quasi tre volte l'S&P (-2,16% contro -0,77%); stanotte il doppio (-1,25% contro
   -0,62%). **Concordano**: nessun rollover, banche che vendono, prezzo sotto tutte e quattro le date e sul valore del 10/11,
   composito a 20 sedute "discount". **Divergono**: segno degli speculatori; il 13/11 il delta di cassa ES +9.689 contro NQ +987.
3. **Comodo o scomodo** (la domanda finale del framing): il netto speculativo Nasdaq (rialzo, 90°) sta **sotto** tutte e
   quattro le date (da 625 a 3.086 punti) e sotto il POC del composito (29.840): il lato affollato e' sotto il volume. Chi ha
   aperto nella settimana del 3/11 (corti speculativi Nasdaq, vendite delle banche su tutti e due) e' in guadagno. Il netto
   S&P (ribasso) e' in guadagno su tutte le date. Modello di lettura, non provato; il COT non dice quando `[1 · 30:58]`.
4. **Il livello del passo 6, Legacy**: il movimento piu' grande delle quattro date resta il **13/10**, di segno opposto
   (Nasdaq -9.600, S&P +13.075): **NQ 30.712-30.800, POC 30.775; ES 7.843,5-7.856,75, POC 7.851,25**. La data del report
   piu' recente, **3/11**, e' ora sopra il prezzo: NQ 28.296-28.387, ES 7.589,75-7.609,25.
5. **La data del report che manca, 10/11, e' il prezzo di adesso**: NQ 27.689 dentro il valore del 10/11 (27.613-27.861),
   circa 111 punti sotto il POC; ES 7.538 sul VAH del 10/11 (7.538), circa 20 sopra il POC (differenze semplici).
   **Osservazione**: il POC NQ della notte (27.780) e quello del 13/11 (27.803) cadono a ridosso del POC del 10/11 (27.800).
   Quando il report uscira', questo sara' il prezzo del passo 6 per la data piu' recente.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 27.613-27.861, POC 27.800; ES 7.503,5-7.538, POC 7.518 | valore del 10/11, data di rilevazione del report che manca | il prezzo su cui leggere le posizioni nuove; alle 15:24 NQ dentro (-111 dal POC), ES sul VAH (+20) |
| NQ 28.296-28.387, POC 28.314 | valore del 3/11: NC -5.966, Dealer TFF -27.015 (z -1,84); = POC della settimana | il prezzo delle posizioni di quella settimana: alle 15:24 -625 dal POC |
| ES 7.589,75-7.609,25, POC 7.597 | valore del 3/11: Dealer TFF -48.981 (z -1,05) | il prezzo delle vendite delle banche: alle 15:24 -59 dal POC; = VAL del composito a 20 sedute (7.590) |
| NQ 30.712-30.800, POC 30.775 | valore del 13/10, Legacy, NC -9.600, il movimento piu' grande dei quattro | scala delle settimane: dove gli speculatori hanno ridotto; -3.086 |
| ES 7.843,5-7.856,75, POC 7.851,25 | valore del 13/10, Legacy, NC +13.075, il movimento piu' grande dei quattro | ritorno sul prezzo dei long aggiunti quella settimana; -313,25 |
| report con i dati del 10/11 | non nei dati alle 15:24; data di uscita non nota al collettore | aggiorna i passi 4-6; quando c'e', la fase 2 si rifa' |

## Cosa Non Sappiamo

- **Il report del 10/11**: assente. Ipotesi **non verificata** dai dati: mercoledi' 11/11 e' il Veterans Day, festa federale
  americana, e in settimane con una festa la CFTC puo' spostare l'uscita al lunedi' dopo (oggi, 15:30 New York = 21:30
  italiane). Il collettore non lo sa; se l'ipotesi e' giusta il rapporto va rifatto stasera.
- **L'eta'**: 13 giorni; le sedute dal 4/11 a oggi non sono in nessun report che abbiamo. Distanze alle 15:24, prima della cassa.
- **Nessuna soglia COT e' validata**: la data come livello e' osservata, non contata; 0,30 e |z| 1 sono convenzioni nostre;
  il netto e' un saldo; Legacy e TFF non si fondono; futures only.
- lacuna del collettore: `cot.py` dice "ok" su un report vecchio; manca un controllo dell'eta' (data attesa contro data trovata).
- lacuna del collettore: `prossima_pubblicazione` e' calcolata senza calendario CFTC (festivita' federali) e resta nel passato.
- lacuna del collettore: manca il profilo della settimana 4-10/11 e la distanza dal valore del 10/11 in `prezzo_alle_date`
  (qui differenze semplici); `prima_del_rollover` assente in `settimane_dei_report`; percentili a tre anni solo per l'ultimo
  report; manca lo z52 del livello del netto; `oggi_notte` non dichiara la finestra.

## Per Il Quadro

1. **Posizionamento contro il regime**: speculatori Nasdaq netti al rialzo (90°) con il prezzo sotto tutte le date; S&P netti
   al ribasso (36,2°); banche al ribasso sul Nasdaq come mai in tre anni. Dati al 3/11: coerente con il regime della macro?
2. **I livelli del passo 6 contro muri e zero gamma** (ES in prezzi di ES, come X-Ray): NQ 27.800, 28.314, 30.775; ES 7.518,
   7.597, 7.851,25. Sul prezzo adesso: il valore del 10/11 (NQ 27.613-27.861, ES VAH 7.538).
3. **La forza relativa**: dal 3/11 NQ -2,16%, ES -0,77%; stanotte NQ -1,25%, ES -0,62%, delta della notte -3.295 e -2.010.
   Da confrontare con la correlazione NQ-ES e l'order flow.
4. **Il report che manca**: se esce oggi alle 21:30, il quadro di stasera lo deve dichiarare superato.
