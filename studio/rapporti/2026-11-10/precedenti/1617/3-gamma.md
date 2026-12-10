# Fase 3 · La Gamma · 10 novembre 2026 (NQZ6 ed ESZ6 insieme)

**Stato**: parziale (la GEX viva di NQ e' ferma a ieri sera; tutto e' prima del CPI delle 14:30)
**Dati**: `in-breve.json` di NQ e di ES (raccolta 14:25); `gex-NQZ6.json` (calcolo 14:16-14:18, riusato); `xray.json` (14:23,
08:23 di New York, lettore vivo); `opzioni-vive.json` (GEX viva di NQ ferma a ieri 21:37); `quattro-domande-*.json`;
`1-macro.md` (VIX 20,06 alle 14:04, VXN 28,97 alla chiusura di ieri). Errori della raccolta: nessuno.

**In una riga**: su NQ e su ES le opzioni dicono la stessa cosa, i dealer stimati dalla parte che accelera, con NQ piu'
vicino al punto dove cambierebbe; la catena di NQ e' completa vicino al prezzo e povera lontano, e tutto precede il CPI.

## In Parole Semplici

**Il punto**: su tutti e due gli indici chi vende le opzioni, coprendosi, tenderebbe ad assecondare i movimenti invece
di frenarli. Questo dice quanto ci si puo' muovere, non in che verso; e il dato delle 14:30 puo' cambiare tutto.

**Dal piu' ampio al piu' vicino**

1. **La paura**: il Nasdaq prezza circa 29 punti di volatilita', l'S&P circa 20; tutti e due si sono mossi negli
   ultimi venti giorni piu' di quanto le opzioni prezzano oggi.
   → il mercato viene da giorni agitati (il crollo del 5 novembre e' dentro la finestra), non da una calma.
2. **Le opzioni di oggi su NQ**: quelle che scadono stasera prezzano circa 435 punti fino alla chiusura, molto piu'
   di quanto NQ si e' mosso nelle ultime 24 ore.
   → si paga per il CPI: e' un evento atteso, non un'anomalia.
3. **I dealer su NQ** (stima dalla catena del CME): sotto il punto di svolta, circa 180 punti sopra il prezzo delle 14:16.
   → in teoria inseguono il prezzo; ma la settimana e' quasi in pareggio, quindi l'effetto e' debole.
4. **I dealer su ES** (stima di OptionsDepth su SPX): dalla parte che accelera, con il punto di svolta circa 115 punti
   di ES sopra il prezzo.
   → stessa lettura di NQ, piu' lontano dal cambio.
5. **La misura**: per un movimento dell'1% su NQ la copertura vale circa 270 contratti, lo 0,05% di una giornata.
   → su NQ la gamma e' piccola rispetto al future: conta come contesto, non come motore.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.100 | lo strike con piu' gamma di call delle opzioni di oggi, a 5 punti dal bordo alto del valore di ieri | e' un muro su un bordo del valore, con i dealer che accelerano: da confrontare con l'order flow |
| NQ circa 28.040 | punto di svolta di NQ (tutte le scadenze e quelle di oggi), insieme al bordo alto della notte | sopra, in teoria, i dealer smetterebbero di inseguire il prezzo |
| NQ circa 27.850 | lo strike con piu' gamma di put di oggi e della settimana | e' dove la copertura pesa di piu' se i dealer fossero corti di tutto |
| ES circa 7.690 | il punto di svolta di X-Ray portato su ES | sopra, per la stima del fornitore, i market maker passerebbero a frenare |

**Quando**: 14:30 CPI di ottobre · 15:30 apertura della cassa (lo spot di SPX in X-Ray riparte) · 22:00 scadono le opzioni di oggi
**Cambia idea se**: dopo il CPI NQ passa sopra 28.040 e ci resta, o ES sopra 7.690 (il regime supposto cambierebbe); o il ricalcolo dopo le 15:30 sposta i punti di svolta di centinaia di punti.
**Quanto e' provato**: i numeri sono misurati, il segno dei dealer no (supposto su NQ, stimato da un fornitore su ES); che questi prezzi facciano da supporto o resistenza non lo prova nessuno studio, e sulle nostre 42 sedute di ES il regime "accelera" non ha allargato la giornata.

**Le parole**: **dealer** = chi vende le opzioni e si copre comprando o vendendo il future; **acceleratore** = dealer che si coprono nel verso del movimento; **freno** = il contrario; **punto di svolta** (zero gamma, flip) = il prezzo dove si passa dall'uno all'altro; **muro** = lo strike dove la copertura pesa di piu'.

## I Fatti

**NQZ6, catena CME via ATAS** (`gex-NQZ6.json`, calcolo 14:16; future 27.857,5 alle 14:18, bridge M1 27.855,75,
differenza 1,75). GEX in milioni di $ per 1%. Convenzione A: dealer lunghi le call, corti le put. B: corti di tutto.

| orizzonte | GEX A | GEX B | zero gamma A | prezzo contro lo zero | call wall | put wall | pesi B |
|---|---|---|---|---|---|---|---|
| tutte | -150,2 | -1.364,6 | 28.038,7 | sotto di 183 (0,66%) | 28.500 | 27.500 | 27.500, 27.850, 28.500 |
| entro 7 giorni | -22,3 | -1.023,2 | 27.888,3 | sotto di 33 (0,12%) | 28.500 | 27.850 | 27.850, 28.500, 27.500 |
| 0DTE (10/11) | -87,9 | -620,3 | 28.042,0 | sotto di 186 (0,67%) | 28.100 | 27.850 | 27.850, 28.000, 27.900 |

**Per scadenza** (mossa attesa in punti, completezza): 10/11 vol ATM 52,6%, mossa 435, 438/480 quotate, OI stabile ·
11/11 GEX A +85,0, vol 36,8%, mossa 617, 438/480 · 12/11 -9,2, mossa 757, 405/480 · 13/11 59/480 · dal 16/11 da 7 a 41
quotate · **18/12 trimestrale**: OI 18.772 (la piu' grande), GEX A -108,3, solo 70/426 quotate, OI instabile (da 11.469 a
18.772 in 7 letture). Instabili anche 19/11, 20/11, 27/11, 30/11, 4/12. Saltate: 18/11, 23/11, 25/11, 11/12. 120 strike per lato.

**Strike pesanti** (GEX netta A): 27.500 (OI put 1.465, -56,7) · 27.850 (put, -49,5, 182 put scambiate oggi) · 28.500
(OI call 847, +43,8) · 28.400 (+26,0) · 27.900 (-18,9, 62 call e 173 put scambiate) · 28.100 (call 215, 131 scambiate, +17,7).

**La scala** (`in-breve.json`, gia' calcolata): A = 270 future per un 1% (278,6 punti), 0,05% del volume medio di cassa
(535.134 contratti, 20 sedute); B = 2.449 future, 0,46%.

**ESZ6, solo X-Ray** (OptionsDepth su SPX, 14:23; spot SPX 7.548,43 fermo alla chiusura di ieri; base ES-SPX 23,25 del
9/11; ES 7.574,5). Gamma al prezzo -146,6: **acceleratore**. Flip 7.691,34 e 7.760,57 (ES), 116,8 punti sopra (1,54%).
Acceleratore piu' forte 7.496,25 (ES). GEX dei market maker: 0DTE -16,3 (entro l'1%: -13,1), domani -4,0, scadenza
del 20/11 -32,4. Per la prossima seduta (outlook) nessuno zero. Unita' di OptionsDepth: conta il segno.

**Volatilita'** (quattro domande e macro): VXN 28,97 (ieri 22:00), realizzata 20 sedute di NQ 36,5 → implicita meno
realizzata **-7,5**; VIX 20,15, realizzata di ES 23,0 → **-2,9**. Realizzata di NQ, 5 minuti: 4 ore 20,6, 24 ore 23,8, 48
ore 26,0. Skew: put care su tutti e due (7,4 NQ, 8,1 ES). NQ: struttura inversa (breve sopra il mese, pendenza 9,6).

## Il Regime

**NQ**: GEX A negativa su tutti e tre gli orizzonti, prezzo sotto i due zeri principali: **acceleratore**, nella
convenzione supposta. Ma non e' netto: i -150 di "tutte" vengono per -108 dalla trimestrale di dicembre, quotata al 16%;
entro sette giorni lo 0DTE (-88) e domani (+85) quasi si annullano (-22). Lo zero della settimana e' piatto, quindi **una
zona, non un prezzo** (come-si-leggono-le-opzioni-dal-vivo, passo 7), e alle 14:25 NQ (27.910,75, pannello) l'aveva gia' passato.
**Convenzione B** [GPP]: se i dealer fossero corti di tutto, la copertura pesa di piu' a 27.850, 28.000 e 27.900 sullo
0DTE, a 27.500 e 28.500 su tutte le scadenze. Il segno vero non si conosce: e' scritto ogni volta.

## X-Ray

Lettore vivo, nessuna famiglia ferma da piu' di 30 minuti: dato fresco. Lo spot di SPX resta quello di ieri fino alle 15:30.
Segno stimato dei market maker: **acceleratore** al prezzo e su tutte e tre le scadenze. Zeri 7.691 e 7.761 (ES); freno
piu' forte sopra i due zeri (SPX 7.698, circa 7.721 su ES); acceleratori piu' forti a SPX 7.473 e 7.505,5 (circa 7.496 e
7.529 su ES, base dichiarata). Flusso da inizio giornata: il retail ha comprato delta (+452,6, +255,9 negli ultimi 30
minuti), i firm ne hanno venduto (-93,8), clienti professionali e broker poco (+12,2, +29,4); pressione dello 0DTE da -40,2
a -71,6 in 30 minuti, verso non documentato. Il retail va contro il prezzo in 33 sedute su 35 e nessun gruppo anticipa
l'indice [ricerca 2026-11-09-flusso-delle-opzioni-per-gruppo]. Riserva: stima di un fornitore, su SPX, non provata.

## NQ Ed ES Insieme

- **I regimi concordano, la forza no**: acceleratore su tutti e due, anche sullo 0DTE; NQ piu' vicino al cambio (0,66%
  contro 1,54%), ma con la settimana quasi piatta, mentre su ES ogni scadenza e' negativa. I flussi non si confrontano.
- **La paura**: il VXN sta circa 9 punti sopra il VIX; implicita meno realizzata sotto -2 su tutti e due, molto di piu' su NQ.
- **Chi guida**: dalla chiusura di ieri NQ -0,33%, ES +0,04%, ma le opzioni non dicono chi guida. Nessun paper prova che la
  gamma o i livelli di un indice spieghino l'altro, e nessuno misura chi guida fra ES e NQ (ricerca
  2026-11-09-opzioni-fra-indici, "Dove convergono", "Dove si contraddicono"). I livelli non si convertono fra indici.

## Le Quattro Domande

- **Regime**: NQ acceleratore su tutte e sullo 0DTE (gex.py delle 14:16), con la settimana quasi piatta; ES acceleratore
  ovunque (X-Ray). Il file `quattro-domande-NQZ6.json` dice "segnali opposti", ma e' fatto sulla GEX viva di ieri, con lo
  0DTE di ieri gia' scaduto: qui non vale. Esito: dice quanto, non dove; ipotesi D, su 42 sedute di ES il regime dello 0DTE
  delle 9:35 non ha allargato la giornata (0,55 contro 0,74 del movimento atteso, p 0,24). La frase del video "con
  l'acceleratore i livelli tendono a rompersi" e' un'ipotesi, e quell'esito va nel verso opposto.
- **Meteo**: implicita meno realizzata -7,5 su NQ e -2,9 su ES, "si muove piu' del prezzato" (soglia ±2, convenzionale).
  Sullo 0DTE di NQ invece l'implicita (52,6%) sta molto sopra la realizzata di 24 ore (23,8): e' il premio del CPI.
- **Muri sul bordo del valore**: NQ, call wall dello 0DTE 28.100 a 5 punti dal bordo alto della cassa di ieri (28.095),
  con l'acceleratore (il file delle quattro domande lo chiama "put wall 0DTE" dalla GEX viva di ieri: vale gex.py). ES:
  nessun muro entro 6 punti dai bordi di ieri (7.541,75-7.600). Esito: ipotesi E, un caso solo, non provata. Il grilletto
  non sono le opzioni: e' l'order flow della fase 4, senza segnali.

## Cosa Dicono Per NQ

- **I dealer corti di gamma amplificano** [BB, BDLM]: e' la meccanica della copertura (opzioni-gamma-es, "Il perche'").
  Su SPX i market maker misurati sono di solito lunghi di gamma [VAPG]: oggi X-Ray li stima corti, il caso meno frequente.
- **[BB]**: con gamma alta il giorno dopo e' piu' calmo; oggi la gamma stimata e' negativa, quindi nessuna calma attesa da
  qui. Sugli indici il segno nel paper e' assunto, e su NQ nessuno l'ha misurato.
- **[BDLM]**: l'ultima mezz'ora prosegue la giornata; sui future S&P solo con gamma negativa, su NQ incondizionato (t 7,97).
  E' un'ipotesi da provare (ipotesi A e B), non una regola. Pinning e terzo venerdi' [GJ, BTW] oggi non c'entrano.
- **La scala**, come il 15 ottobre (le-opzioni-in-atas, "La GEX calcolata da noi"): **osservazione**, su NQ la gamma
  delle opzioni CME e' piccola contro il volume del future, quindi contesto e non motore.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.500 | call wall di tutte le scadenze, strike pesante (OI call 847) | posizionamento: dove pesa la gamma delle call lontane |
| NQ 28.100 | call wall dello 0DTE, a 5 punti dal VAH di ieri (28.095) e vicino al VAL della settimana del COT (28.102) | muro sul bordo del valore, con acceleratore (ipotesi E) |
| NQ 28.039-28.042 | zero gamma A di tutte e dello 0DTE, con il VAH della notte (28.041) | il regime supposto cambierebbe oltre questa zona |
| NQ 27.850 (27.888) | put wall dello 0DTE e della settimana, primo peso B; vicino lo zero piatto della settimana | dove pesa di piu' la copertura delle put di oggi; lo zero e' una zona |
| NQ 27.500 | put wall di tutte, strike piu' pesante (OI put 1.465) | posizionamento lontano, circa l'1,3% sotto |
| ES 7.691 e 7.761 | flip di X-Ray in prezzi di ES | sopra, per la stima del fornitore, i market maker frenerebbero |
| ES 7.496 | acceleratore piu' forte di X-Ray | dove la stima mette la copertura piu' forte nel verso del movimento |
| 10/11 14:30 · 15:30 · 22:00 | CPI · apertura cassa · scadenza dello 0DTE (16:00 New York); 20/11 scadenza mensile SPX (-32,4) | dopo il CPI GEX e volatilita' dello 0DTE vanno rilette |

Nessun paper prova questi livelli come supporti o resistenze (opzioni-gamma-es, "Il finding", punto 6).

## Cosa Non Sappiamo

- Il **segno dei dealer**: supposto su NQ [GPP, SM], stimato da un fornitore su ES. Su NQ nessuna fonte lo misura.
- La **catena lontana di NQ** e' povera: la trimestrale di dicembre, che fa i due terzi di "tutte", ha il 16% delle opzioni
  quotate e l'OI ancora in crescita; quattro scadenze saltate, sei instabili. Il regime di "tutte" e' il meno affidabile.
- L'**open interest e' di ieri** e non vede lo 0DTE aperto oggi; X-Ray legge sullo spot di ieri, con la base ES-SPX di ieri.
  Tutto e' **prima del CPI**: volatilita' dello 0DTE e zeri cambiano col prezzo e col tempo.
- lacuna del collettore: la GEX viva di NQ (`opzioni-vive.json`) e' ferma a ieri 21:37 (60.445 secondi), e con lei la
  variazione dell'ultima ora e il regime e i muri di `quattro-domande-NQZ6.json`; manca il confronto fra flussi.
- lacuna del collettore: VIX e VXN ricostruiti dalla catena e IV30 del Cboe sono di ieri sera; per ES mancano movimento
  atteso fino alla chiusura e struttura a termine (`movimentoOggi`, `pendenza` nulli).
- lacuna del collettore: manca il flusso di X-Ray contro lo storico ("a quest'ora"); `oi_cambiato_...` di NQ e' nullo.

## Per Il Quadro

1. **NQ 28.095-28.102**: call wall dello 0DTE, VAH della cassa di ieri e VAL della settimana del COT (confluenze, fonti
   diverse). Da leggere con il regime acceleratore e con l'order flow; nessuno prova che tenga.
2. **NQ 28.039-28.042**: zero gamma e VAH della notte coincidono; confine dei regimi supposti, accanto al valore della
   notte e della London (27.885-27.976) della fase 4.
3. **Strike pesanti contro COT e valore**: NQ 27.500 e 27.850 (put), 28.400-28.500 (call). Su ES il flip 7.691 cade sul POC
   della settimana del COT del 27/10 (7.690).
4. **La volatilita' contro la macro**: implicita sotto la realizzata su tutti e due, VXN 9 punti sopra il VIX, 0DTE di NQ
   al 52,6% per il CPI, la "prova piu' grossa della settimana" della fase 1. Regime da rileggere dopo le 15:30.
