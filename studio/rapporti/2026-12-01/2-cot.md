# Fase 2 · Il COT · 2026-12-01 (NQZ6 ed ESZ6, studio congiunto, prima della cassa)

**Stato**: fatto (report CFTC dei dati di martedi' 24/11; la data di uscita non e' nei dati)
**Dati**: `dati/cot.json` (principale NASDAQ-100 mini, prezzi NQZ6) e `dati-ES/cot.json` (principale S&P 500 e-mini, prezzi
ESZ6), CFTC alla fonte, Legacy futures only e TFF; `sedute-NQZ6.json`, `sedute-ESZ6.json`. Raccolta 14:18Z = **15:18 ora
italiana** (`raccolta-nq.log`, `raccolta-es.log`: cot "ok", errori nessuno). **Data verificata**: tutti i campi `data` dei due
file sono **2026-11-24**, numeri identici. **Eta': 7 giorni.** **Uscita**: il 27/11 alle 15:19 c'era ancora il report del 17/11:
uscito venerdi' 27/11 21:30 o lunedi' 30/11 (dopo il Ringraziamento), i dati non lo dicono. Prezzi (`prezzo_adesso`, 15:18):
**NQZ6 27.192,25**, **ESZ6 7.374,75**.

**In una riga**: dopo un mese e mezzo di vendite sul Nasdaq, nella settimana del crollo gli speculatori comprano su tutti e quattro gli indici.

## In Parole Semplici

**Il punto**: da inizio ottobre gli speculatori del Nasdaq hanno smontato quasi tutta la scommessa al rialzo, mentre il Nasdaq
scendeva di circa 3.800 punti. Nella settimana del crollo (fino al 24/11) hanno ricominciato a comprare, poco; sull'S&P
comprano forte da due settimane. Il prezzo di oggi sta sopra i prezzi a cui si sono mossi di piu' (17/11 e 24/11).

**Dal piu' ampio al piu' vicino**

1. **Da ottobre, Nasdaq**: il 6/10 gli speculatori erano al rialzo come mai in tre anni; il 17/11 erano quasi pari.
   → Il carico al rialzo di ottobre si e' svuotato vendendo mentre il prezzo scendeva.
2. **Da ottobre, S&P**: gli speculatori sono al ribasso per tutto il periodo, ma la scommessa si e' piu' che dimezzata in due settimane.
   → Chi scommetteva sul ribasso chiude; i compratori speculativi sono passati da quasi i piu' pochi in tre anni a tanti.
3. **L'ultima settimana (18-24/11)**: comprano su Nasdaq, S&P, Dow e Russell (le piccole aziende), tutti e quattro insieme.
   → E' la prima settimana da ottobre in cui i quattro indici concordano; il Nasdaq compra meno degli altri.
4. **Le banche**: sul Nasdaq hanno la scommessa al ribasso piu' grande di tre anni; sull'S&P vendono per la quarta settimana.
   → Le banche spesso coprono altre posizioni (opzioni, fondi): e' un dato, non una previsione.
5. **La data sul prezzo**: il 17/11 il Nasdaq si scambiava intorno a 26.975, l'S&P intorno a 7.350; il 24/11 a 26.270 e 7.215.
   → Oggi il Nasdaq sta circa 215 punti sopra il 17/11, l'S&P circa 25: chi ha venduto il Nasdaq il 17/11 non e' piu' in guadagno.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 26.975 sul Nasdaq (fascia 26.760-27.120) | il prezzo piu' scambiato del 17/11, la vendita speculativa piu' forte da ottobre | chi ha venduto quel giorno torna in pari; oggi il prezzo e' circa 75 punti sopra la fascia |
| circa 7.350 sull'S&P (fascia 7.320-7.375) | il prezzo piu' scambiato del 17/11, il primo dei due acquisti forti | oggi il prezzo e' sul bordo alto della fascia: chi ha comprato quel giorno e' in pari |
| circa 26.270 sul Nasdaq, circa 7.215 sull'S&P | il prezzo piu' scambiato del 24/11, l'acquisto nella settimana del crollo | oggi circa 920 e 160 punti sopra: tornarci rimette in pari chi ha comprato quel giorno |

**Quando**: 15:30 apre la cassa · venerdi' 4/12 21:30 il prossimo rapporto (dati di oggi) · dal rapporto dei dati dell'8/12
si entra nella finestra della scadenza di dicembre (18/12), e le variazioni si leggono con cautela.
**Cambia idea se**: il rapporto del 4/12 mostra di nuovo vendite speculative sul Nasdaq; o il prezzo torna sotto 26.760 e 7.320.
**Quanto e' provato**: numeri CFTC vecchi di 7 giorni; prevedere la direzione con questo rapporto non ha retto nelle nostre verifiche; la data che diventa un prezzo e' la procedura del corso, mai contata.

**Le parole**: **rapporto delle posizioni (COT)** = il rapporto settimanale della CFTC, l'autorita' dei futures americani;
**speculatori** = "Non-Commercial"; **banche** = "Dealer"; **valore** = la fascia del 70% del volume; **prezzo piu' scambiato (POC)** = il prezzo con piu' volume; **percentile a tre anni** = 100 il piu' alto, 0 il piu' basso di 160 settimane.

## I Fatti

**Passi 1-2: Legacy `[1 · 27:46]`, solo Non-Commercial `[1 · 34:51]`** (`indici`), futures only, report del 24/11, variazioni
sul 17/11, percentili a tre anni; tra parentesi il percentile del netto al 17/11. Nessun rollover nelle quattro settimane, in
tutte e due le regole (`regola_rollover`). Commercial netto: Nasdaq -41.354 (era -30.867), S&P -72.538 (era -33.512).

| indice | long | short | netto | var. long | var. short | var. netto | pct netto | pct long | pct short | open interest |
|---|---|---|---|---|---|---|---|---|---|---|
| NASDAQ-100 mini | 81.220 | 66.791 | 14.429 | +8.086 | -2.038 | **+10.124** | 41,9 (20,0) | 51,3 | 73,1 | 316.859 (+6,9%) |
| S&P 500 e-mini | 290.984 | 343.230 | -52.246 | **+49.317** | +7.597 | **+41.720** | **71,9** (49,4) | **76,3** | 44,2 | 2.177.354 (+3,8%) |
| Dow x5 | 13.829 | 6.273 | 7.556 | -2.297 | -5.425 | +3.128 | 58,8 (48,8) | 32,1 | **2,6** | 83.689 (+0,3%) |
| Russell 2000 mini | 119.236 | 116.191 | 3.045 | +10.575 | -8.174 | **+18.749** | **88,8** (61,9) | **100,0** | 77,6 | 466.294 (+1,4%) |

**La storia da ottobre** (netto Non-Commercial, percentile a tre anni calcolato alla sua data; POC di cassa; minimo-massimo a
tre anni del netto: Nasdaq -39.302 / 58.123, S&P -239.827 / 113.440):

| report | fonte | Nasdaq netto (pct) | S&P netto (pct) | POC NQ | POC ES |
|---|---|---|---|---|---|
| 6/10 | 2-cot 15/10 | **58.123 (100,0)**, massimo a tre anni | -154.070 (25,0) | n.d. | n.d. |
| 13/10 | 2-cot 21/10 | 48.523 (95,6) | -140.995 (30,0) | circa 30.775 | n.d. |
| 20/10 | 2-cot 27/10-ES | 50.726 (96,9) | -142.671 (29,4) | 29.757 | 7.754,5 |
| 27/10 | 2-cot 3/11 | 48.839 (95,0) | -134.368 (34,4) | 29.805 | 7.758 |
| 3/11 | 2-cot 9/11 | 42.873 (90,0) | -129.414 (36,2) | 28.314 | 7.597 |
| 10/11 | 2-cot 18/11 | 29.131 (71,2) | -138.634 (33,1) | 27.800 | 7.518 |
| 17/11 | 2-cot 27/11 | **4.305 (20,0)** | -93.966 (49,4) | 26.975 | 7.348,5 |
| 24/11 | `cot.json` | 14.429 (41,9) | **-52.246 (71,9)** | 26.271 | 7.215 |

**Passi 3-4.** Skew di fondo = (long - short) / (long + short); skew della variazione = (var. long - var. short) / (|var. long| +
|var. short|), soglia **0,30, convenzione nostra** dal "delta del 30%" `[1 · 33:12]`; satura a +-1 con variazioni di segno
opposto, e allora conta lo z a 52 settimane (|z| 1 come "notevole" e' convenzione nostra) `[1 · 30:01]`.

| indice | skew di fondo | skew var. | piede sull'acceleratore | z52 var. | pct var. 3a | le quattro z52 (3/11 → 24/11) |
|---|---|---|---|---|---|---|
| NASDAQ-100 mini | +0,097 (era +0,030) | +1,000 (satura) | compratori | +0,91 | 75,0 | -0,53, -1,19, **-2,11**, +0,91 |
| S&P 500 e-mini | -0,082 (era -0,163) | +0,733 | compratori | **+1,11** | 72,4 | +0,13, -0,27, **+1,22**, **+1,11** |
| Dow x5 | +0,376 | +0,405 | compratori | +0,73 | 62,2 | +0,62, -0,64, -1,20, +0,73 |
| Russell 2000 mini | +0,013 | +1,000 (satura) | compratori | **+1,47** | 85,9 | +1,02, +1,45, -0,90, +1,47 |

**Passo 5, cross-confirm** `[1 · 32:31]` (`cross_confirm`, uguale nei due file): segni tutti +, **4 su 4**. Al 17/11 3 su 4
(S&P solo contro), al 10/11 3 su 4 (Russell solo contro), al 3/11 Nasdaq solo contro gli altri tre.

**Passo 6, le date sul prezzo** `[1 · 31:53]` (`prezzo_alle_date`, `settimane_dei_report`). Cassa 09:30-16:00 New York per
data = 15:30-22:00 italiane; fasce da 1 punto (NQ) e 0,25 (ES). "Adesso" = prezzo delle 15:18 meno il POC (`dal_poc`).

| NQZ6 | var. netto NC | z52 | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso, POC seduta | adesso, POC sett. |
|---|---|---|---|---|---|---|---|---|---|
| 24/11 | +10.124 | +0,91 | 26.131-26.271-26.366 | dentro, 26.284,25 | -1.881 | 26.161-26.850-27.468 | -14.860 | +921,25 | +342,25 |
| 17/11 | **-24.826** | **-2,11** | 26.759-26.975-27.117 | dentro, 27.084,5 | -3.067 | 27.346-28.350-28.695 | -19.547 | **+217,25** | -1.157,75 |
| 10/11 | -13.742 | -1,19 | 27.613-27.800-27.861 | dentro, 27.836 | -3.379 | 26.798-27.160-27.947 | -13.555 | -607,75 | +32,25 |
| 3/11 | -5.966 | -0,53 | 28.296-28.314-28.387 | dentro, 28.301 | -5.843 | 28.102-28.314-29.494 | -7.691 | -1.121,75 | -1.121,75 |

| ESZ6 | var. netto NC | z52 | seduta VAL-POC-VAH | chiude | delta seduta | settimana VAL-POC-VAH | delta sett. | adesso, POC seduta | adesso, POC sett. |
|---|---|---|---|---|---|---|---|---|---|
| 24/11 | **+41.720** | **+1,11** | 7.181,75-7.215-7.228,5 | dentro, 7.220 | +20.755 | 7.171-7.340,5-7.375,75 | +13.794 | +159,75 | +34,25 |
| 17/11 | **+44.668** | **+1,22** | 7.322,25-7.348,5-7.372,5 | dentro, 7.363,5 | +16.645 | 7.440,25-7.615,5-7.674 | +43.265 | **+26,25** | -240,75 |
| 10/11 | -9.220 | -0,27 | 7.503,5-7.518-7.538 | sopra, 7.544,5 | +8.983 | 7.434,25-7.520-7.600 (senza il 4/11) | +12.804 | -143,25 | -145,25 |

ES 3/11 (+4.954, z +0,13): prezzo non raccolto. Settimana 18-24/11 con il crollo (minimi NQ 24.976,5, ES 6.898); dalla chiusura
del 24/11 NQ +3,45%, ES +2,14% (`ritardo_in_prezzo`); il valore sale il 27/11 e il 30/11 (POC 30/11: NQ 27.017, ES 7.357).

**TFF, complemento** (`tff_nasdaq`, `tff_sp500`, report del 24/11); non e' un sinonimo della Legacy (`analisi-istituzionale.md`).

| indice | categoria | netto | var. netto | z52 | pct var. | pct netto | pct long | pct short |
|---|---|---|---|---|---|---|---|---|
| Nasdaq | Dealer | -106.501 | **-16.823** (short +19.701) | -1,11 | 86,5 | **1,3** | 64,1 | **100,0** |
| Nasdaq | Asset Manager | 86.470 | +3.570 | +0,55 | 45,5 | 87,2 | **97,4** | 60,3 |
| Nasdaq | Leveraged Funds | -8.937 | +1.991 | +0,19 | 12,8 | 86,5 | 72,4 | 14,1 |
| S&P | Dealer | -842.630 | **-55.254** (quarta di fila, tutte fra -46.715 e -55.254) | -1,16 | 84,6 | 12,2 | 80,8 | 92,9 |
| S&P | Asset Manager | 916.550 | +21.501 | +0,79 | 60,9 | 40,4 | 54,5 | 73,1 |
| S&P | Leveraged Funds | -232.437 | +2.541 (prima +28.286, +69.258, +68.082) | 0,00 | 4,5 | **94,9** | 91,7 | 12,8 |

## Cosa Dicono Per NQ E ES

1. **Il lungo periodo, livello e flusso** (`il-framing-e-il-cot-si-leggono-insieme.md`: il campo estremo, non il netto per
   forza). Nasdaq: dal 6/10 al 17/11 il netto scende dal 100° al 20° percentile (z fino a -2,11) mentre il POC scende da circa
   30.775 a 26.975; il campo che si muove e' lo **short** (dal 3,2° il 20/10 al 73,1°); il 24/11 il flusso si gira (z +0,91).
   S&P: netto fra il 25° e il 36° fino al 10/11, poi due acquisti con z sopra 1, e il **long** dal 4,5° al 76,3°. Russell: long
   al massimo di tre anni. TFF Nasdaq: comprano tutti tranne le banche (**osservazione**, le tassonomie non si fondono).
2. **Chi guida**: da ottobre il Nasdaq ha guidato le vendite; nelle ultime due settimane l'S&P guida gli acquisti. Sul prezzo,
   dal 24/11 il Nasdaq recupera di piu'. **Concordano**: segno della variazione (4 su 4), nessun rollover, prezzo sopra il
   valore del 17/11 e del 24/11. **Divergono**: il delta di seduta e settimana del 24/11 (NQ -1.881 e -14.860, ES +20.755 e
   +13.794), come gia' il 10/11 e il 17/11.
3. **"We go back to price"** `[1 · 31:53]`. Da ottobre sul Nasdaq posizione e valore vanno nello stesso verso (vendite mentre il
   valore scende, come il 13 gennaio del corso); sull'S&P gli speculatori comprano due settimane mentre il valore scende, come
   l'oro dell'8 settembre. **Osservazione**; attribuire la variazione settimanale al martedi' e' la convenzione del corso.
4. **Comodo o scomodo**: sul Nasdaq gli short aggiunti fino al 17/11 hanno il valore del 17/11 sotto il prezzo (+217,25 dal
   POC), non piu' in guadagno; gli acquisti del 24/11 sono in guadagno su tutti e due; sull'S&P il netto ribassista di ottobre
   (POC circa 7.755) e' ancora in guadagno. Modello di lettura, non provato; il COT non dice quando `[1 · 30:58]`.
5. **Il livello del passo 6**: il movimento piu' grande delle quattro date resta il **17/11**: **NQ 26.759-27.117, POC 26.975**
   (primato netto, |z| 2,11 contro 1,19); **ES 7.322,25-7.372,5, POC 7.348,5** (primato stretto, z 1,22 contro 1,11: conta
   anche il 24/11, **ES 7.181,75-7.228,5, POC 7.215**).

**Confronto con il 27/11 e il 18/11.** Il "Cambia idea se" del 27/11 (Nasdaq di nuovo compratori, o prezzo sopra 26.975 e
7.350) si e' avverato per intero: i livelli del 17/11 erano sopra il prezzo (NQ -350,75, ES -54,5), oggi sono sotto. Il livello
del 18/11 (10/11: NQ 27.800, ES 7.518) e' ancora sopra.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 26.759-27.117, POC 26.975 | valore del 17/11, NC -24.826 (z -2,11) | posizionamento: il prezzo delle vendite speculative; alle 15:18 +217,25 dal POC, 75,25 sopra il VAH |
| ES 7.322,25-7.372,5, POC 7.348,5 | valore del 17/11, NC +44.668 (z +1,22) | posizionamento: il prezzo del primo acquisto; +26,25 dal POC, 2,25 sopra il VAH |
| NQ 26.131-26.366, POC 26.271; ES 7.181,75-7.228,5, POC 7.215 | valore del 24/11, NC +10.124 e +41.720 | posizionamento: gli acquisti nella settimana del crollo; +921,25 e +159,75 |
| NQ 27.613-27.861, POC 27.800; ES 7.503,5-7.538, POC 7.518 | valore del 10/11 (livello del 2-cot del 18/11) | scala delle settimane: -607,75 e -143,25 |
| venerdi' 4/12 21:30; poi i dati dell'8/12 | prossima pubblicazione; poi finestra di rollover 7/12-18/12 (lettura nostra di `regola_rollover`) | si rifa' la fase; in rollover le variazioni si leggono con cautela |

## Cosa Non Sappiamo

- **Quando e' uscito il report del 24/11**: fra venerdi' 27/11 dopo le 15:19 e oggi alle 15:18.
- **Nessuna soglia COT e' validata**: la data come livello e' osservata, non contata; 0,30 e |z| 1 sono convenzioni nostre;
  futures only; la metrica cross-index non ha retto (`analisi-istituzionale.md`). La variazione 17/11-24/11 contiene il crollo
  del 20/11. Lo short delle banche Nasdaq puo' essere copertura di opzioni o fondi: la TFF non lo dice.
- lacuna del collettore: `cot.py` non registra la data di uscita ne' le feste federali; serie del netto e percentili solo per
  quattro settimane (la storia da ottobre viene dai 2-cot precedenti); ES senza il 3/11, la settimana 28/10-3/11 e il 4/11.
- lacuna del collettore: TFF senza Other Reportables e Non-Reportables (Legacy non riconciliabile); nessuna distanza dal VAL e
  dal VAH (qui differenze semplici); nessun segnale di un POC settimanale che e' il picco di una seduta (NQ 11-17/11, 28.350).

## Per Il Quadro

1. **Posizionamento contro il regime**: Nasdaq dal 100° al 20° percentile e ora 41,9°; S&P dal 33° al 71,9° in due settimane;
   Russell long al massimo; banche Nasdaq short al massimo, banche S&P venditrici da quattro settimane. Coerente con la macro?
2. **I livelli del passo 6 contro muri e zero gamma** (ES in prezzi di ES, come X-Ray): NQ 26.975 (26.759-27.117), 26.271,
   27.800; ES 7.348,5 (7.322,25-7.372,5), 7.215, 7.518. Alle 15:18 tutti e due sopra il valore del 17/11, sotto quello del 10/11.
3. **La forza relativa**: dal 24/11 NQ +3,45%, ES +2,14%; flusso speculativo piu' forte sull'S&P, delta di segno opposto.
4. **Il prossimo report** (4/12, 21:30) ha i dati di oggi; quello dopo cade nella finestra della scadenza di dicembre.
