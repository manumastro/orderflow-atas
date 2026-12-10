# Fase 3 · La Gamma · 2026-11-19 · NQZ6 ed ESZ6

**Stato**: parziale (manca `quattro-domande-*.json`, la realizzata di breve del future, il volume medio di cassa e l'order flow di oggi; meta' delle famiglie di X-Ray ferme dal 17/11; vedi Cosa Non Sappiamo)
**Dati**: `dati/in-breve.json` e `dati-ES/in-breve.json` (sezione `gamma`), `dati/gex-NQZ6.json` (solo completezza), `dati/macro.json` (`tempo_reale`, `quotazioni`); raccolta delle 15:31-15:32 italiane (`raccolta.json`, nessun errore), subito dopo l'apertura della cassa. GEX di NQ calcolata alle 15:31, future letto alle 15:32:49 (27.782,25; bridge M1 27.786,25). GEX viva di NQ delle 15:30:47 (22 secondi prima, 2 punti oggi, finestra 13 minuti). X-Ray: lettore vivo (ultimo giro 11 s, 0 errori), profilo e GEX 0DTE delle 15:24, spot SPX alla chiusura del 18/11. Volatilita': VIX ufficiale delle 15:16 di oggi; VXN, VIX9D, VIX3M ufficiali alla chiusura del 18/11 (22:15); VXN ricostruito dalla catena del 18/11 15:28; VIX ricostruito del 17/11 18:17. `dati/precedenti/` non usati.

**In una riga**: da ieri a oggi NQ e' passato dalla parte che accelera a quella che frena (prezzo salito di quasi 600 punti, zero gamma sceso di 500); ES, nella stima di X-Ray, resta dalla parte che accelera: oggi i due indici divergono.

## In Parole Semplici

**Il punto**: su NQ chi vende le opzioni oggi, coprendosi, tenderebbe a smorzare i movimenti; su ES tenderebbe ad amplificarli. Ieri accelerava tutto. E' un modello con un segno supposto (NQ) e una stima di un fornitore (ES): dice quanto si puo' muovere il prezzo, non dove.

**Dal piu' ampio al piu' vicino**

1. **La paura**: il VIX (S&P) scende a 22,4 oggi; il VXN (Nasdaq) era 33,1 ieri sera, in calo da 34,4. Le opzioni prezzano circa quanto il mercato si e' mosso nell'ultimo mese.
   → l'agitazione resta alta, soprattutto sul Nasdaq, ma l'assicurazione non e' ne' cara ne' a sconto.
2. **Tutte le scadenze, NQ**: NQ (circa 27.785) sta circa 530 punti sopra il prezzo dove i dealer passano da freno ad acceleratore (circa 27.260). Ieri stava 540 punti sotto.
   → in teoria i dealer ora vendono quando sale e comprano quando scende; ma pesano poco rispetto al volume del future.
3. **ES, dalla stima di X-Ray**: i market maker su SPX sono stimati corti di gamma a ogni prezzo vicino, senza punto di cambio; l'acceleratore piu' forte e' a circa 7.410 di ES, sotto il prezzo.
   → per ES niente e' cambiato da ieri: acceleratore. NQ ed ES oggi non dicono la stessa cosa.
4. **Le opzioni di oggi, NQ**: lo 0DTE di NQ frena, con il punto di cambio lontano (circa 27.000); tutte le scadenze ora dicono la stessa cosa.
   → i grossi strike di call a 28.000 (circa 215 punti sopra) sono il muro di tutte le scadenze e dello 0DTE.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 28.000 NQ | il muro di call e di put di tutte le scadenze e dello 0DTE; molte call scambiate stanotte | e' il prezzo dove la copertura dei dealer pesa di piu' |
| circa 27.260 NQ | il punto di cambio di tutte le scadenze | sotto, NQ tornerebbe dalla parte che accelera, come ieri |
| circa 7.410 ES | l'acceleratore piu' forte di X-Ray, accanto al prezzo | e' il prezzo dove, nella stima, i market maker inseguirebbero di piu' |

**Quando**: 22:00 scade lo 0DTE · venerdi' 20/11 15:30 scadenza mensile di SPX (X-Ray "opex"), e la scadenza di NQ piu' pesante della settimana
**Cambia idea se**: NQ scende sotto circa 27.260 (il freno di tutte le scadenze cade), o X-Ray, letto in cassa con lo spot vero, mostra un punto di cambio vicino al prezzo di ES.
**Quanto e' provato**: il regime di NQ e' un modello con il segno dei dealer supposto; quello di ES e' una stima di un fornitore su SPX; nessuno studio prova questi prezzi come supporti o resistenze, ne' che le opzioni di un indice spieghino l'altro.

**Le parole**: **dealer / market maker** = chi vende le opzioni e si copre col future; **gamma** = quanto deve ricoprirsi quando il prezzo si muove; **freno** = si copre contro il movimento (vende sui rialzi); **acceleratore** = si copre nel verso del movimento; **punto di cambio (zero gamma, flip)** = il prezzo dove si passa dall'uno all'altro; **muro** = lo strike (prezzo d'esercizio) con piu' gamma; **0DTE** = opzioni che scadono oggi; **VIX / VXN** = il movimento che le opzioni si aspettano in 30 giorni su S&P e Nasdaq-100, in % annua.

## I Fatti

**NQ, la catena CME** (`gex.py`, 15:31-15:32, open interest di ieri; GEX in milioni di $ per 1%; distanze dal bridge 27.786,25)

| orizzonte | GEX A | GEX B | zero gamma A | prezzo dallo zero | muri A (call / put) | dove pesa B |
|---|---|---|---|---|---|---|
| tutte | +430 | -2.320 | 27.258 | +528 (+1,9%) | 28.000 / 28.000 | 28.000, 27.500, 30.000 |
| entro 7 giorni | +524 | -1.685 | 26.954 | +832 (+3,0%) | 28.000 / 28.000 | 28.000, 28.500, 27.500 |
| 0DTE 19/11 | +299 | -522 | 27.007 | +779 (+2,8%) | 28.000 / 26.750 | 28.000, 28.500, 27.800 |

- GEX viva (15:30:47, A, OI di ieri): totale +396,5, zero 27.155,95, muri 28.000 / 28.000; 0DTE +269,2, zero 26.994,61, muri 28.000 / 26.750; nell'ultima ora (13 minuti) future +29,25, GEX +25,7, zero -4,3.
- Scadenze: 19/11 OI 6.742, ATM 61%, mossa attesa 460 punti; **20/11 OI 15.190 (la piu' pesante della settimana), GEX A +175, zero 26.837, muri 28.000**, ATM 43%, mossa 707; 23/11 ATM 31%; 30/11 ATM 28%; 18/12 (trimestrale) OI 35.066, GEX A -103, zero 28.704, ATM 26%.
- Strike pesanti (GEX netta A; OI call / put; volume da mezzanotte): 28.000 (1.680 / 844; 1.467 call scambiate), 28.500 (1.277 / 365), 28.400 (812 / 290), 27.900 e 27.800 (call scambiate 290 e 329); dal lato put 27.000 (730 put, 553 scambiate), 27.250 (890), 26.750 (802), 26.500 (1.062).
- Scala (`gamma.scala`): A 773 future per 1% (278 punti), B 4.175. La quota del volume medio di cassa manca (lacuna); con il volume medio di ieri (553.613, rapporto del 18/11) sarebbe, come ordine di grandezza, circa 0,14% e 0,75%.
- Volatilita' (`macro.json`): VIX 22,44 (15:16, ieri 24,56); VXN 33,12 (chiusura 18/11, prima 34,44); VIX9D 23,95 e VIX3M 24,29 (chiusura 18/11); realizzata 20 sedute (Yahoo, chiusure) NQ 34,0, ES 22,3. Cboe alla chiusura del 18/11: VXN da NDX 32,9, IV30 NDX 28,7 (al prezzo, senza ali: 3-4 punti sotto per costruzione).

**ES, X-Ray** (OptionsDepth su SPX; unita' del fornitore, conta il segno)

| misura | valore | ora | freschezza |
|---|---|---|---|
| gamma allo spot SPX 7.320,5 | -142,5 | 15:24 | fresco; spot = chiusura del 18/11 |
| zeri nel profilo 6.600-7.703 | nessuno (tutto negativo) | 15:24 | fresco |
| picco negativo osservato oggi | 7.390,5 (-171) | 15:24 | fresco |
| prossima seduta (outlook) | zeri 6.753 e 7.673; picchi 7.373, 7.160,5, 7.583 | previsione | da rileggere |
| in prezzi di ES (base 18,85 del 18/11) | prezzo 7.417,5, gamma -170,6, acceleratore, nessun flip, acceleratore piu' forte 7.409,35; flip di domani 6.772 e 7.691,5 | 15:21-15:24 | SPX non vivo |
| GEX MM 0DTE | +12,1 (call +4,3, put +7,8); **entro l'1% -9,6**; strike 7.400 +9,4, 7.500 +8,3, 7.480 -6,4 | 15:24 | fresco |
| GEX MM prossima scadenza / opex 20/11 | -2,3 / -25,3 | 18:12 del 17/11 | **ferme da 45 ore** |
| delta scambiato oggi, tutte le scadenze | retail -716 (+502 in 30 min), clienti pro +208 (-69), firm -67 (-88), broker -214 (+3) | 15:24 | fresco, prima della cassa |
| delta 0DTE per gruppo, pressione 0DTE | del 17/11 | 18:12 del 17/11 | **ferme** |

**Cosa e' cambiato da ieri** (3-gamma del 18/11, 15:14-15:22)

| | ieri | oggi |
|---|---|---|
| prezzo NQ | 27.221 | 27.786 (+565) |
| regime NQ, tutte / 7 giorni / 0DTE | acceleratore / acceleratore / freno | freno / freno / freno |
| zero gamma NQ, tutte | 27.764 (prezzo -542) | 27.258 (prezzo +528) |
| muri NQ, tutte | 27.500 / 27.500 | 28.000 / 28.000 |
| strike pesanti NQ | dominati dalle put (26.000, 26.500, 27.000) | dominati dalle call (28.000, 28.500, 28.400) |
| OI NQ 20/11 / 18/12 | 10.390 / 20.340 | 15.190 / 35.066 |
| mossa attesa 0DTE NQ | 442 (ATM 58%) | 460 (ATM 61%) |
| ES, X-Ray | gamma -170, nessun flip, acceleratore piu' forte 7.434,75 | gamma -171, nessun flip, acceleratore piu' forte 7.409,35 |
| GEX MM 0DTE SPX | -6,0 | +12,1 (entro 1% -9,6) |
| VIX / VXN | 23,9 / 34,4 | 22,4 / 33,1 (VXN di ieri sera) |
| implicita meno realizzata NQ / ES | -2,3 / +0,2 | -0,9 / +0,1 (fonte della realizzata diversa) |
| struttura | NQ inversa (+11,3) | VIX9D sotto VIX3M; NQ 20/11 a 43% contro 28% a un mese: inversa sul vicino |

## Cosa Dicono Per NQ

**Il regime, convenzione A** (quella di ATAS e dei fornitori: dealer lunghi di call, corti di put). Tutte le scadenze, la settimana e lo 0DTE hanno GEX positiva e il prezzo sta sopra il loro zero gamma: in teoria i dealer vendono sui rialzi e comprano sui ribassi. **Nessun segnale opposto**, a differenza di ieri. La GEX viva conferma il segno (+396,5, zero 27.156) con un istante e un prezzo diversi: non si sommano. Il cambio viene da due cose insieme: il prezzo salito di circa 565 punti e l'open interest nuovo (20/11 +4.800, 18/12 piu' quotata). Quanto pesa ciascuna non si sa: `oi_cambiato` e' vuoto.

**La convenzione B** [GPP]: se i dealer fossero corti di tutto, la gamma sarebbe negativa ovunque (-2.320) e la copertura peserebbe di piu' a 28.000, 27.500 e 30.000. Il segno vero non si conosce; GPP trova su SPX dealer corti di gamma quasi ovunque sommando call e put.

**La scala**: la copertura per un movimento dell'1% vale 773 future in A e 4.175 in B, contro 441 e 2.910 ieri. Anche raddoppiata resta, come ordine di grandezza, sotto l'1% del volume di un giorno di cassa. **Osservazione**: la gamma di NQ pesa poco rispetto al flusso del future.

**NQ ed ES insieme.**
- *Divergono* sul regime: NQ freno (A, segno supposto, 1,9% sopra lo zero), ES acceleratore (X-Ray, nessun flip fra -9,8% e +5,2% dallo spot). Ieri concordavano sull'acceleratore. Metodi diversi: non e' una contraddizione misurata.
- *Lo 0DTE*: NQ freno; SPX positivo in totale (+12,1) ma negativo entro l'1% dal prezzo (-9,6): vicino al prezzo, acceleratore. Segnali opposti fra i due.
- *I flussi*: la GEX viva di NQ sale con il prezzo (+25,7 in 13 minuti, il freno si rafforza). Su SPX, prima della cassa, il retail ha venduto delta da mezzanotte ma ne ha comprato negli ultimi 30 minuti; clienti professionali in acquisto, broker e firm in vendita. E' un flusso, non una posizione; misto, non dice un verso.
- *La paura*: VXN circa 11 punti sopra il VIX, come ieri (dato del VXN di ieri sera). Su tutti e due l'implicita sta vicino alla realizzata.
- *Chi guida*: sulla paura, NQ. Sul prezzo la letteratura (HAS, LMCB) trova che il prezzo nasce sul future piu' liquido; nessun paper prova che la gamma di un indice spieghi l'altro (ricerca del 9 novembre, "opzioni fra indici"). Si leggono insieme come contesto.

**La mossa attesa**: lo 0DTE prezza circa 460 punti fino alle 22:00 (ATM 61%, alta anche per l'evento del giorno, il debutto di Anthropic); il VXN da' circa 575 punti per un giorno pieno, il VIX circa 105 su ES (1-macro). La realizzata di breve del future (4 e 24 ore) manca oggi; quella a 20 sedute (34,0) sta sul VXN.

**Le quattro domande** (il file manca: dai dati qui sopra, senza il calcolo del collettore).
- Regime: NQ freno su tutto e sullo 0DTE; ES acceleratore. Il regime dice quanto, non dove.
- La frase del video ("con l'acceleratore i livelli tendono a rompersi") vale su ES oggi solo come **ipotesi**: su 42 sedute di ES il regime delle 9:35 non ha allargato la giornata (0,55 contro 0,74 del movimento atteso, p 0,24; ipotesi D, non provata).
- Meteo: implicita meno realizzata NQ -0,9, ES +0,1: in linea (soglie +-2 convenzionali, non provate); skew non disponibile.
- Muri sul bordo del valore: non misurabili, manca l'order flow di oggi (ipotesi E, non provata).

**I paper, come ipotesi.** BDLM: sui future S&P il momento dell'ultima mezz'ora c'e' solo nei giorni di gamma negativa dei dealer; oggi NQ e' positivo in A, ES negativo nella stima di X-Ray. BB: gamma alta il giorno prima, giorno dopo piu' calmo; vale per domani su NQ, se il segno A e' giusto. BTW: comportamento proprio della scadenza del terzo venerdi', che e' domani. Nessuno prova i livelli [1-idea, finding 6].

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| 28.500 / 28.400 NQ | strike di call pesanti; secondo peso in B entro 7 giorni | posizionamento sopra il muro |
| 28.000 NQ | call e put wall di tutte, della settimana, dello 0DTE e della 20/11; primo peso in B | posizionamento: dove la copertura pesa di piu' |
| 27.900-27.800 NQ | call scambiate oggi accanto al prezzo | posizionamento vicino al prezzo |
| 27.258 NQ | zero gamma di tutte le scadenze (A) | invalidazione del freno: sotto, tutte le scadenze tornano acceleratore |
| 27.000 / 27.007 NQ | strike di put con 553 scambiate oggi; zero gamma 0DTE | sotto, anche lo 0DTE passa ad acceleratore |
| 26.954 / 26.750 NQ | zero gamma entro 7 giorni; put wall 0DTE | posizionamento in caso di discesa ampia |
| 7.409,35 ES (7.390,5 SPX) | acceleratore piu' forte di X-Ray, base 18,85 | dove l'acceleratore stimato e' piu' forte, accanto al prezzo |
| 7.691,5 / 6.772 ES | flip della prossima seduta (outlook) | previsione per domani, da rileggere |
| oggi 22:00 | scadenza 0DTE | lo 0DTE diventa la 20/11 |
| venerdi' 20/11 15:30 | opex mensile di SPX; NQ 20/11 OI 15.190 | la scadenza piu' pesante della settimana |

Nessun paper prova questi prezzi come supporti o resistenze.

## Cosa Non Sappiamo

- Il segno dei dealer su NQ e' supposto (A); la stima di ES e' di OptionsDepth, su SPX, con un metodo non pubblicato.
- X-Ray e' delle 15:24: spot SPX alla chiusura del 18/11 e base ES-SPX del 18/11; la lettura con lo spot vero (passo 6 della guida) va fatta dopo le 15:30.
- Il prezzo si muoveva veloce all'apertura: future 27.697 alle 15:31, 27.782 alle 15:32:49; lo 0DTE e' calcolato sul primo.
- La catena di NQ e' completa solo vicino: 19 e 20/11 476 e 474 quotate su 480; 23/11 301/436, 30/11 101/478, 18/12 180/428, 2/12 5/218; saltata 10/12; open interest instabile su 23/11, 25/11, 27/11, 4/12. Gli strike entro +-6% escludono ora 26.000 (ieri il piu' pesante).
- **lacuna del collettore**: `quattro-domande-NQZ6.json` e `quattro-domande-ESZ6.json` assenti (regime provato, skew, muri sul profilo).
- **lacuna del collettore**: `realizzata` vuota (4/24/48 ore del future) e `volume_medio_di_cassa_20_sedute` vuoto (manca `sedute-NQZ6.json`): la scala non ha la quota del volume.
- **lacuna del collettore**: `oi_cambiato` vuoto: non si separa l'effetto del prezzo da quello delle posizioni nuove.
- **lacuna del collettore**: VIX ricostruito fermo al 17/11 18:17; VXN ricostruito al 18/11 15:28; VXN, VIX9D, VIX3M ufficiali alla chiusura del 18/11 (la struttura VIX9D-VIX3M e' di ieri sera).
- **lacuna del collettore**: X-Ray, nove famiglie ferme da 2.717 minuti (GEX e VEX dei market maker della prossima scadenza e dell'opex, delta 0DTE per gruppo, pressione 0DTE): la GEX opex di domani e' quella del 17/11.
- **lacuna del collettore**: nessun order flow di oggi (nessun `4-orderflow`): i muri non si confrontano con il valore.
- **lacuna del collettore**: nessuna scala per ES (le unita' di X-Ray non sono in future per 1%).

## Per Il Quadro

- Il cambio di regime di NQ (freno su tutto, zero 27.258) contro la notte guidata dal debutto di Anthropic (1-macro): regge in cassa? Lo zero sta circa 350 punti sotto il massimo dopo Nvidia (27.610) di 1-macro, gia' superato.
- Gli strike pesanti di NQ 28.000 (muro di tutto), 28.500-28.400, 27.000 contro i livelli del COT e il valore dell'order flow, quando ci sara'.
- NQ freno, ES acceleratore: la divergenza e' coerente con NQ sopra il massimo dopo Nvidia ed ES ancora sotto (7.435, 1-macro)?
- La paura in linea con la realizzata su tutti e due, VXN di ieri sera: da rileggere con il VXN di oggi e prima della scadenza mensile di domani.
