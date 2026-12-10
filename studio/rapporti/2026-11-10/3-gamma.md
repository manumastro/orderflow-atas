# Fase 3 · La Gamma · 10 novembre 2026, dopo il CPI (NQZ6 ed ESZ6 insieme)

**Stato**: fatto (con le lacune in fondo: i livelli di X-Ray in prezzi di ES sono vuoti nel file)
**Dati**: `in-breve.json` di NQ e di ES (raccolta 16:17-16:18); `gex-NQZ6.json` (16:10, future 28.035,5, bridge M1
28.035,75, differenza -0,25); `xray.json` (16:16, lettore e spot SPX vivi); `opzioni-vive.json` (16:17);
`quattro-domande-*.json` (16:17); `macro.json` (14:19, prima del CPI); Cboe verso le 16:00 (15 minuti di ritardo). Errori: nessuno.

**In una riga**: dopo il CPI su ES le opzioni stimate accelerano ancora; su NQ il quadro si e' diviso, con il prezzo
seduto sul punto di svolta delle opzioni di oggi; la catena di NQ ora e' completa, la gamma resta piccola contro il future.

## In Parole Semplici

**Il punto**: sull'S&P chi vende le opzioni, coprendosi, asseconderebbe i movimenti. Sul Nasdaq il segnale non e' piu'
netto: il prezzo sta proprio dove le opzioni di oggi cambiano comportamento. Questo dice quanto, non in che verso.

**Dal piu' ampio al piu' vicino**

1. **La paura**: il Nasdaq prezza circa 28 punti di volatilita', l'S&P circa 20, un po' meno di stamattina.
   → tutti e due si sono mossi negli ultimi venti giorni piu' di quanto le opzioni prezzano: fase agitata, non calma.
2. **Le opzioni di oggi su NQ**: dopo il CPI costano molto meno (volatilita' da 53% a 38%), circa 275 punti fino a stasera.
   → il premio per il dato si e' sgonfiato; ma nelle ultime quattro ore NQ si e' mosso piu' di quanto prezzano ora.
3. **I dealer su NQ** (supposti, catena del CME): le scadenze lontane accelerano, quelle della settimana frenano.
   → segnali opposti: il regime di NQ oggi dice poco, e cambia a ogni passaggio di circa 28.026-28.028.
4. **I dealer su ES** (stima di OptionsDepth su SPX): dalla parte che accelera su tutte e tre le scadenze lette.
   → il punto di svolta e' lontano, circa 128 punti di ES sopra il prezzo (1,7%).
5. **La misura**: per un movimento dell'1% su NQ la copertura vale circa 390 contratti, lo 0,07% di una giornata.
   → su NQ la gamma conta come contesto, non come motore.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.100 | lo strike con piu' gamma di call di oggi, a 5-10 punti dal bordo alto del valore di ieri e di oggi | un muro su un bordo del valore: da guardare con l'order flow |
| NQ circa 28.000-28.030 | lo strike piu' pesante di tutta la catena e il punto di svolta di oggi, accanto al prezzo piu' scambiato della cassa | ogni passaggio cambia il regime supposto delle opzioni di oggi |
| NQ circa 27.930 | il punto di svolta delle opzioni della settimana | sotto, anche la settimana passerebbe ad accelerare |
| ES circa 7.676 | il punto di svolta di X-Ray portato su ES | sopra, per la stima del fornitore, i market maker passerebbero a frenare |

**Quando**: 22:00 scadono le opzioni di oggi (16:00 di New York); nelle ultime due ore pesano sempre di piu'
**Cambia idea se**: NQ scende sotto 27.930 (tutte le scadenze direbbero accelera) o resta sopra 28.170 (frena); ES sopra 7.676.
**Quanto e' provato**: i numeri sono misurati; il segno dei dealer no (supposto su NQ, stimato da un fornitore su ES); che
questi prezzi facciano da supporto o resistenza non lo prova nessuno studio, e su 42 sedute di ES "accelera" non ha allargato la giornata.

**Le parole**: **dealer** = chi vende le opzioni e si copre col future; **acceleratore** / **freno** = si coprono nel verso
del movimento / contro; **punto di svolta** (zero gamma, flip) = dove si passa dall'uno all'altro; **muro** = lo strike dove la copertura pesa di piu'.

## I Fatti

**NQZ6, catena CME via ATAS** (`gex-NQZ6.json`, 16:10). GEX in milioni di $ per un movimento dell'1%. Convenzione A
(fornitori e ATAS): dealer lunghi le call, corti le put. B [GPP]: dealer corti di tutto. Distanze dal bridge.

| orizzonte | GEX A | GEX B | zero gamma A | prezzo contro lo zero | call wall | put wall | pesi B |
|---|---|---|---|---|---|---|---|
| tutte | -218,3 | -2.635,5 | 28.170,4 | sotto di 135 (0,48%) | 28.500 | 28.000 | 28.000, 28.500, 27.500 |
| entro 7 giorni | +143,9 | -1.312,8 | 27.929,3 | sopra di 106 (0,38%) | 28.500 | 27.850 | 28.500, 28.000, 28.100 |
| 0DTE (10/11) | +6,8 | -712,3 | 28.028,2 | sopra di 8 (0,03%) | 28.100 | 27.850 | 27.850, 28.000, 28.100 |

**GEX viva** (16:17, OI di ieri, A): future 27.994,75; tutte -270,8, zero 28.151,05 (sotto di 156); 0DTE -31,7, zero
28.026,03 (sotto di 31). Ultima ora: future +237,5, zero -86,2, GEX +286,7; 0DTE zero -11,3, GEX +133,9. Call wall 0DTE
alternato fra 28.000 e 28.100. Il pannello delle 16:17 dava 27.970,25: il prezzo si muove di decine di punti al minuto.

**Per scadenza** (vol ATM, mossa attesa in punti, quotate): 10/11 38,1%, 275, 480/480 · 11/11 GEX A +134,2, 44,5%, 728,
410/480 · 12/11 410/480 · 13/11 153/480 · dal 16/11 al 30/11 fra 146 e 237 quotate (25/11 senza OI) · 4/12 e 11/12
complete · **18/12 trimestrale**: OI 69.999 (la piu' grande), GEX A -289,1, 395/426. OI stabile ovunque, nessuna saltata.

**Strike pesanti** (GEX A; OI; volume di oggi, notte compresa): 28.000 (-116,3; put 5.134, call 1.368; 828 call, 401 put) ·
27.850 (-59,4; 230 put) · 27.500 (-57,0; put 1.848; 660 put) · 28.500 (+56,8; call 1.804) · 28.400 (+46,4) · 27.000 (-40,9).

**La scala** (gia' calcolata): A = 389 future per un 1% (280,4 punti), 0,07% del volume medio di cassa (535.134); B = 4.700, 0,88%.

**ESZ6, solo X-Ray** (OptionsDepth su SPX, 16:16; spot SPX 7.526,1; base ES-SPX 21,9, mediana di oggi; ES 7.548). Gamma
al prezzo -163,9: **acceleratore**. GEX dei market maker: 0DTE -17,6 (entro l'1%: -13,6), domani -5,7 (+0,6), 20/11 -30,1
(-43,8). Zeri di oggi SPX 7.653,9 e 7.742,9 (circa 7.676 e 7.765 su ES); per domani 7.685,6 e 7.769,7 su ES.

**Volatilita'** (16:17): VXN 27,7 ("tesa"), realizzata di NQ a 20 sedute 36,5 → implicita meno realizzata **-8,8**; VIX
19,98, realizzata di ES 23,0 → **-3,0**. Skew put care (7,4 NQ, 8,5 ES); struttura inversa (pendenza 4,9 e 8,2). Cboe:
volatilita' 30 giorni di NDX 28,5, QQQ 27,7, entro un punto dal VXN ricostruito. NQ a 5 minuti: 4 ore 48,5, 24 ore 31,7.

## Cosa E' Cambiato Dalle 14:16

- **Il prezzo**: dopo il CPI NQ e' sceso fino a 27.590, poi in cassa e' salito a 28.090; alle 16:10, 178 punti sopra.
- **La catena e' completa**: nessuna saltata (erano quattro); dicembre da 70 a 395 quotate, OI da 18.772 a 69.999. Per
  questo "tutte" va da -150 a -218 in A e da -1.365 a -2.636 in B: e' la lettura, non posizioni nuove (`oi_cambiato`, -0,2%).
- **Settimana** da -22,3 a +143,9, **0DTE** da -87,9 a +6,8: il prezzo e' salito sugli strike delle call (cambia il prezzo,
  non le posizioni; come-si-leggono-le-opzioni-dal-vivo, passo 4). Volatilita' 0DTE da 52,6% a 38,1%.
- **X-Ray** legge lo spot vero e la base di oggi (21,9 contro 23,25): flip su ES da circa 7.691 a 7.676, gamma da -146,6 a
  -163,9. La GEX viva di NQ, alle 14:25 ferma a ieri, ora e' fresca.

## Il Regime

**NQ**: **segnali opposti**. Tutte negative (prezzo 135 punti sotto lo zero), ma dicembre da solo fa -289: senza, il
resto e' positivo. Entro sette giorni +143,9 (quasi tutto dall'11/11), prezzo 106 sopra lo zero: freno. Lo 0DTE sta sul
suo zero e cambia segno a ogni passaggio (+6,8 alle 16:10 con NQ sopra, -31,7 alle 16:17 con NQ sotto): **una zona, non
un prezzo**. Lo zero di tutte e' sceso di 86 punti in un'ora mentre il prezzo saliva di 238: la zona dell'acceleratore
si stringe (passo 7, effetto del modello). **Convenzione B** [GPP]: se i dealer fossero corti di tutto, la copertura pesa
di piu' a 28.000 e 28.500 su tutte, a 27.850, 28.000 e 28.100 sullo 0DTE. Il segno vero non si conosce.

## X-Ray

Lettore vivo, nessuna famiglia ferma da piu' di 30 minuti: dato fresco. Segno stimato: **acceleratore** al prezzo e su
0DTE, domani e 20/11. Picchi di acceleratore a SPX 7.505,5 e 7.565,5 (circa 7.527 e 7.587 su ES) e 7.415,5; freno piu'
forte a SPX 7.698 (circa 7.720 su ES). Flusso, tutte le scadenze: retail +1.148,7 da inizio giornata (ha comprato delta),
ma -671,7 negli ultimi 30 minuti; firm -370,3 (+374,4 in 30 minuti). Sullo 0DTE retail -1.320,4, clienti professionali
+337,8 in 30 minuti. Pressione 0DTE 1.307,3 (alle 14:23 -71,6), verso non documentato. Il retail va contro il prezzo in
33 sedute su 35, nessun gruppo anticipa l'indice [ricerca 2026-11-09-flusso-delle-opzioni-per-gruppo]. Riserva: stima di un fornitore, su SPX, non provata.

## NQ Ed ES Insieme

- **Il netto diverge, il prezzo concorda a tratti**: ES acceleratore su ogni scadenza, flip a 1,7%; NQ acceleratore solo
  su tutte (per dicembre) e a tratti sullo 0DTE, freno sulla settimana. NQ e' molto piu' vicino al cambio (0,03-0,11%).
- **I flussi non si confrontano**: la GEX viva di NQ sale col prezzo (+286,7, il modello, non un flusso); su X-Ray i gruppi vanno in versi diversi.
- **La paura**: VXN circa 8 punti sopra il VIX; implicita meno realizzata sotto -2 su tutti e due, molto di piu' su NQ.
- **Chi guida**: dalla chiusura di ieri NQ -0,12%, ES -0,28% (alle 14:25 il contrario). Le opzioni non lo dicono: nessun
  paper prova che gamma o livelli di un indice spieghino l'altro, ne' chi guida fra ES e NQ (ricerca
  2026-11-09-opzioni-fra-indici, "La risposta breve"). I livelli non si convertono fra NQ ed ES.

## Le Quattro Domande

- **Regime**: NQ, per il file (GEX viva 16:17) acceleratore su tutte e sullo 0DTE; con `gex.py` e la settimana, segnali
  opposti. ES acceleratore ovunque. Esito: dice quanto, non dove; ipotesi D, su 42 sedute di ES il regime 0DTE delle 9:35
  non ha allargato la giornata (0,55 contro 0,74 del movimento atteso, p 0,24). "Con l'acceleratore i livelli tendono a
  rompersi" e' un'ipotesi del video, e quell'esito va nel verso opposto.
- **Meteo**: -8,8 su NQ e -3,0 su ES, "si muove piu' del prezzato" (soglia ±2, convenzionale). Lo 0DTE di NQ (38,1%) sta
  sotto la realizzata delle ultime 4 ore (48,5).
- **Muri sul bordo**: NQ, call wall 0DTE 28.100 a 5 punti dal VAH di ieri (28.095) e a 10 da quello di oggi (28.090); put
  wall 28.000 e zero 0DTE 28.026 a 11 e 15 punti dal POC di oggi (28.011). ES: nessun muro nel file (lacuna). Ipotesi E,
  non provata. Il grilletto e' l'order flow della fase 4, senza segnali.

## Cosa Dicono Per NQ

- **I dealer corti di gamma amplificano** [BB, BDLM] (opzioni-gamma-es, "Il perche'"). Su SPX i market maker misurati sono
  di solito lunghi [VAPG]: oggi X-Ray li stima corti. [BB]: gamma alta, giorno dopo piu' calmo; su NQ oggi e' mista e piccola.
- **[BDLM]**: l'ultima mezz'ora prosegue la giornata; sui future S&P solo con gamma negativa, su NQ incondizionato (t
  7,97). Ipotesi da provare (A e B), non una regola.
- **La scala** (le-opzioni-in-atas, "La GEX calcolata da noi"): **osservazione**, anche con la catena completa la copertura
  e' lo 0,07% di una cassa in A, lo 0,88% in B: contesto, non motore.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.500 | call wall di tutte e della settimana (OI call 1.804) | posizionamento: dove pesa la gamma delle call |
| NQ 28.151-28.170 | zero gamma A di tutte (viva e `gex.py`) | oltre, il regime supposto di tutte passerebbe a freno |
| NQ 28.100 | call wall dello 0DTE, a 5-10 punti dai VAH di ieri e di oggi | muro sul bordo del valore (ipotesi E) |
| NQ 28.000-28.028 | strike piu' pesante, put wall di tutte, zero dello 0DTE; POC cassa 28.011 | ogni passaggio cambia il regime supposto dello 0DTE |
| NQ 27.929 | zero gamma A della settimana | sotto, anche la settimana passerebbe ad acceleratore |
| NQ 27.850 / 27.500 | put wall 0DTE e settimana / strike pesante di put | dove pesa la copertura delle put |
| ES circa 7.676 e 7.765 | zeri di X-Ray (SPX + base 21,9) | sopra, per la stima, i market maker frenerebbero |
| 10/11 22:00 · 20/11 | scadenza 0DTE; mensile SPX (-30,1) | nelle ultime due ore lo 0DTE pesa di piu' |

Nessun paper prova questi livelli come supporti o resistenze (opzioni-gamma-es, "Il finding", punto 6).

## Cosa Non Sappiamo

- Il **segno dei dealer**: supposto su NQ [GPP, SM], stimato da un fornitore su ES. L'**OI e' di ieri**. La volatilita'
  dell'11/11 (44,5%) sopra quella di oggi non ha un evento a calendario: non spiegata.
- lacuna del collettore: `gamma.xray.in_prezzi_di_es` ha `flip` vuoto e freno e acceleratore nulli, mentre `livelli` e
  `profilo_gamma` hanno due zeri; per questo i muri di ES sono vuoti. I prezzi di ES qui sono SPX + base: "circa".
- lacuna del collettore: manca il flusso di X-Ray contro lo storico ("a quest'ora"); la GEX viva non ha la settimana;
  `macro.json` e' delle 14:19, prima del CPI.

## Per Il Quadro

1. **NQ 28.000-28.028**: strike piu' pesante, zero dello 0DTE, POC della cassa (28.011) e della notte (28.015): il regime
   supposto cambia qui, e il prezzo ci gira intorno. Da leggere con l'order flow.
2. **NQ 28.090-28.102**: call wall 0DTE, VAH di ieri e di oggi, VAL della settimana del COT. Muro sul bordo, segnali opposti.
3. **Strike pesanti contro COT e valore**: NQ 28.400 (VAH del 3/11, 28.387), 28.500, 27.850, 27.500. ES: zeri circa 7.676
   e 7.765; picco di acceleratore circa 7.527 accanto al POC della cassa di ES (7.526,25).
4. **La volatilita' contro la macro**: premio del CPI sgonfiato, implicita sotto la realizzata (-8,8 NQ, -3,0 ES); regime da rileggere.
