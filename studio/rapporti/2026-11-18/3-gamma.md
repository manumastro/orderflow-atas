# Fase 3 · La Gamma · 2026-11-18

**Stato**: parziale (la GEX viva di NQ, il VIX e il VXN ricostruiti e meta' delle famiglie di X-Ray sono fermi a ieri sera; vedi Cosa Non Sappiamo)
**Dati**: `dati/in-breve.json` e `dati-ES/in-breve.json` (sezione `gamma`), raccolta delle 15:21-15:22 italiane (`raccolta.json`). GEX di NQ da `gex-NQZ6.json`, calcolata alle 15:14, future letto alle 15:17 (27.221,25; bridge M1 27.222). X-Ray: lettore vivo (ultimo giro 3 secondi prima, 0 errori), profilo gamma delle 15:20, GEX 0DTE dei market maker delle 15:18; spot SPX fermo alla chiusura (cassa non ancora aperta). GEX viva di NQ ferma alle 18:20 del 17/11 (21 ore). VXN ufficiale alla chiusura del 17/11, VIX ufficiale delle 14:59 di oggi (`macro.json`). Le versioni in `dati/precedenti/1521/` non sono usate. Errori della raccolta: nessuno.

**In una riga**: su NQ e su ES i dealer stanno, per tutte le scadenze, dalla parte che accelera; lo 0DTE (le opzioni che scadono oggi) di NQ invece frena, e NQ e' molto piu' teso di ES sulla paura.

## In Parole Semplici

**Il punto**: chi vende le opzioni, coprendosi, oggi tende ad amplificare i movimenti sia su NQ sia su ES. Fa eccezione solo lo 0DTE di NQ, che vicino a 27.000-27.100 farebbe da freno. E' un modello, non una prova: dice quanto si puo' muovere il mercato, non dove.

**Dal piu' ampio al piu' vicino**

1. **La paura**: il Nasdaq ha una paura a 30 giorni (VXN 34) molto piu' alta dell'S&P (VIX 24), e sul Nasdaq il mercato si e' mosso piu' di quanto le opzioni prezzassero.
   → NQ e' il piu' agitato dei due; su ES le opzioni prezzano quello che si e' visto.
2. **Tutte le scadenze, NQ**: NQ (circa 27.220) sta circa 540 punti sotto il prezzo dove i dealer passerebbero dal rincorrere al frenare (circa 27.760).
   → in teoria i dealer inseguono il prezzo; ma in volume pesano poco (meno dell'1% del volume di un giorno).
3. **ES, dalla stima di X-Ray**: i market maker su SPX sono stimati corti di gamma a ogni prezzo vicino, senza un punto di cambio.
   → stesso quadro di NQ: acceleratore; il prezzo dove l'effetto sarebbe piu' forte, circa 7.435 di ES, e' il massimo della notte.
4. **Le opzioni di oggi, NQ**: lo 0DTE di NQ ha il suo punto di cambio a circa 27.090, e il prezzo sta circa 130 punti sopra.
   → sopra quel punto lo 0DTE frenerebbe (se i dealer sono lunghi di call e corti di put, come si suppone); sotto, anche lui accelera. Su ES lo 0DTE accelera gia'.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 27.500 NQ | il prezzo con piu' gamma su tutte le scadenze | e' dove la copertura dei dealer pesa di piu'; resta sotto il punto di cambio, quindi acceleratore |
| circa 27.000-27.100 NQ | il punto di cambio e i muri dello 0DTE, accanto al prezzo piu' scambiato di ieri (26.975) | sotto, anche lo 0DTE passa dalla parte che accelera: tutte le scadenze direbbero la stessa cosa |
| circa 7.435 ES | l'acceleratore piu' forte di X-Ray, gia' toccato stanotte | e' il prezzo dove, nella stima, i market maker inseguirebbero di piu' |

**Quando**: 15:30 apre la cassa (X-Ray riparte con lo spot vero) · 20:00 i verbali della Fed · 22:00 scade lo 0DTE · venerdi' 20 la scadenza mensile, la piu' pesante della settimana
**Cambia idea se**: NQ sale sopra circa 27.760 (tutte le scadenze diventerebbero freno), o X-Ray in cassa mostra un punto di cambio vicino al prezzo di ES.
**Quanto e' provato**: la gamma di NQ e' un modello con il segno dei dealer supposto; quella di ES e' una stima di un fornitore su SPX; nessuno studio prova che questi prezzi facciano da supporto o resistenza, ne' che le opzioni di un indice spieghino l'altro.

**Le parole**: **dealer / market maker** = chi vende le opzioni e si copre col future; **gamma** = quanto deve ricoprirsi quando il prezzo si muove; **freno** = si copre contro il movimento; **acceleratore** = si copre nel verso del movimento; **0DTE** = opzioni che scadono oggi; **punto di cambio (zero gamma, flip)** = il prezzo dove si passa da freno ad acceleratore; **muro** = lo strike con piu' gamma di call o di put.

## I Fatti

**NQ, la catena CME (gex.py, 15:14-15:17, open interest di ieri; GEX in milioni di $ per 1%)**

| orizzonte | GEX A | GEX B | zero gamma A | prezzo dallo zero | muri A (call / put) | dove pesa B |
|---|---|---|---|---|---|---|
| tutte | -240 | -1.584 | 27.764 | -542 punti (-2,0%) | 27.500 / 27.500 | 27.500, 28.000, 27.000 |
| entro 7 giorni | -106 | -1.274 | 27.451 (e 29.266) | -229 (-0,8%) | 27.500 / 27.000 | 28.000, 27.500, 27.000 |
| 0DTE 18/11 | +47 | -533 | 27.092 | +130 (+0,5%) | 27.000 / 27.000 | 27.000, 27.500, 27.100 |

- Scadenze: 19/11 GEX A -14, zero 27.375, mossa attesa 788; **20/11 (la mensile) OI 10.390, GEX A -130, nessuno zero entro +-8%, muri 28.000**, mossa attesa 990; 18/12 (trimestrale) OI 20.340, GEX A -133, zero 29.025, quotate 77 su 428.
- Strike pesanti (GEX netta A, tutti dominati dalle put): 26.000 (OI put 2.618), 26.500 (1.579), 27.000 (680 put, 286 call; 522 put scambiate oggi), 26.750 (510 put oggi), 27.250 e 27.200 (le sole con call e put scambiate alla pari oggi).
- Scala (`in-breve.gamma.scala`): A 441 future per 1% (272 punti), 0,08% del volume medio di cassa (553.613, 20 sedute); B 2.910 future, 0,53%.
- Volatilita': 0DTE ATM 58%, mossa attesa fino alle 22:00 442 punti; realizzata del future 17,7 (4 ore), 40,1 (24 ore), 36,2 (48 ore).

**ES, X-Ray (OptionsDepth su SPX; unita' del fornitore, conta il segno)**

| misura | valore | ora | freschezza |
|---|---|---|---|
| gamma allo spot SPX 7.340,5 | -169,8 | 15:20 | fresco; spot = chiusura di ieri |
| zeri nel profilo 7.128-7.628 | nessuno (tutto negativo) | 15:20 | fresco |
| picchi negativi osservati | 7.415,5 (-236), 7.485,5 (-190) | 15:20 | fresco |
| picchi della prossima seduta | 7.483 (-235), 7.130,5 (-164) | outlook | previsione |
| in prezzi di ES (base 19,25 del 17/11) | prezzo 7.372,75, gamma -181, acceleratore, nessun flip, acceleratore piu' forte 7.434,75 | 15:20 | base di ieri |
| GEX market maker 0DTE | -6,0 (call -4,2, put -1,8; entro 1% -5,8) | 15:18 | fresco (quattro domande: -4,3, istante diverso) |
| GEX MM prossima scadenza / opex 20/11 | -2,3 / -25,3 (entro 1% +6,5) | 18:12 del 17/11 | **fermo da 21 ore** |
| delta scambiato oggi, tutte le scadenze | retail -3.682 (-2.044 in 30 min), clienti pro +1.027 (+724), firm +719 (+460), broker -118 | 15:20 | fresco, prima della cassa |
| delta 0DTE per gruppo, pressione 0DTE | del 17/11 | 18:12 del 17/11 | **fermi** |

**Le quattro domande** (`quattro-domande-*.json`)

| | NQ | ES |
|---|---|---|
| regime al prezzo / 0DTE | acceleratore / acceleratore (dalla GEX viva **di ieri 18:20**, prezzo 27.064,5) | acceleratore / acceleratore (X-Ray, fresco) |
| meteo | VXN 34,4 "tesa"; realizzata 20 sedute 36,7; **implicita meno realizzata -2,3**; struttura inversa (+11,3); skew 8,2, put care | VIX 23,9 "tesa"; realizzata 23,7; **+0,2, in linea**; skew 10,1, put care |
| muri sul bordo del valore | put wall e put wall 0DTE 27.000, 25 punti dal POC di cassa del 17/11 (26.975) | nessuno entro 6 punti |

## Cosa Dicono Per NQ

**Il regime, convenzione A** (quella di ATAS e dei fornitori: dealer lunghi di call, corti di put). Su tutte le scadenze e entro sette giorni la GEX e' negativa e il prezzo sta sotto lo zero gamma (il prezzo dove la gamma totale cambia segno): i dealer, in teoria, comprano quando sale e vendono quando scende. Lo 0DTE dice il contrario: +47, prezzo 130 punti sopra il suo zero. **Segnali opposti** fra tutte le scadenze e lo 0DTE (come-si-leggono-le-opzioni-dal-vivo, passo 3). Lo 0DTE cambia col prezzo e col tempo, non con posizioni nuove: sotto 27.092 tornerebbe acceleratore anche lui.

**La convenzione B** [GPP]: se i dealer fossero corti di tutto, la gamma sarebbe negativa ovunque e la copertura peserebbe di piu' a 27.500, 28.000 e 27.000. Il segno vero non si conosce: GPP trova su SPX dealer corti di gamma quasi ovunque sommando call e put.

**La scala**: anche nel caso piu' forte (B) la copertura per un movimento dell'1% vale circa lo 0,5% del volume di un giorno di cassa; in A lo 0,08%. **Osservazione**: la gamma di NQ oggi pesa poco rispetto al flusso del future.

**NQ ed ES insieme.**
- *Concordano* sul regime di fondo: acceleratore su tutte le scadenze, su NQ per modello (2% sotto lo zero), su ES per la stima di X-Ray (nessun flip fra -2,9% e +3,9% dallo spot).
- *Divergono* sullo 0DTE: NQ freno in A (in B acceleratore), ES acceleratore. I due segni vengono da metodi diversi (supposto contro stimato): non e' una contraddizione misurata.
- *Divergono* sulla paura: VXN 34 contro VIX 24; su NQ il mercato si muove piu' del prezzato (sotto -2), su ES no. La struttura di NQ e' inversa: la paura vicina costa piu' di quella a un mese (i verbali della Fed stasera, la scadenza mensile venerdi').
- *I flussi* non si confrontano oggi: la variazione della GEX viva di NQ e' di ieri. Su SPX, prima della cassa, il retail ha venduto delta e clienti professionali e firm ne hanno comprato (un flusso, non una posizione).
- *Chi guida*: sulla paura, NQ. Sul prezzo nessun dato di questa fase lo dice; la letteratura (HAS, LMCB) trova che il prezzo nasce sul future piu' liquido e gli altri seguono in secondi, e nessun paper prova che la gamma di un indice spieghi l'altro (ricerca del 9 novembre, "opzioni fra indici"). Si leggono insieme come contesto.

**La mossa attesa**: lo 0DTE prezza circa 442 punti fino alle 22:00 (volatilita' ATM 58%); il VXN da' circa 590 punti per un giorno pieno; la realizzata delle ultime 24 ore (40) sta sopra il VXN, quella delle ultime 4 ore (18) molto sotto. Ieri la cassa ha fatto circa 690 punti, la notte circa 520.

**Le quattro domande**.
- Regime: NQ "acceleratore" nel file viene dalla GEX viva ferma a ieri; con la GEX fresca delle 15:14 tutte le scadenze dicono acceleratore e lo 0DTE freno. ES acceleratore, fresco.
- La frase del video ("con l'acceleratore i livelli tendono a rompersi") e' un'**ipotesi**: su 42 sedute di ES il regime delle 9:35 non ha allargato la giornata (0,55 contro 0,74 del movimento atteso, p 0,24; ipotesi D, non provata).
- Meteo: NQ sotto -2 (si muove piu' del prezzato), ES in linea; soglie convenzionali, non provate.
- Muri sul bordo: il muro 0DTE di 27.000 sta 25 punti dal POC di ieri anche con la GEX fresca, con regime misto (ipotesi E, un caso solo, non provata).

**I paper, come ipotesi.** BDLM: su NQ il rendimento fino alle 15:30 di New York predice l'ultima mezz'ora, e sui future S&P solo nei giorni di gamma negativa dei dealer; oggi la gamma e' negativa su tutte le scadenze in A. BB: gamma alta il giorno prima, giorno dopo piu' calmo; oggi e' bassa e negativa. BTW misura un comportamento proprio della scadenza del terzo venerdi' su ES: e' venerdi' 20. Nessuno prova i livelli [1-idea, finding 6].

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| 28.000 NQ | call wall e put wall della mensile 20/11; secondo peso in B | posizionamento: la scadenza piu' pesante della settimana |
| 27.764 NQ | zero gamma, tutte le scadenze (A) | permesso del regime: sopra, il modello passa a freno |
| 27.500 NQ | call e put wall di tutte; call wall entro 7 giorni; primo peso in B | dove la copertura pesa di piu', ancora in acceleratore |
| 27.451 NQ | zero gamma entro 7 giorni (A) | sopra, la settimana passa a freno: segnali opposti con tutte |
| 27.250-27.200 NQ | strike con call e put scambiate oggi; confluenza con il VAL di cassa del 16/11 (27.240) | posizionamento vicino al prezzo |
| 27.092 NQ | zero gamma 0DTE (A) | invalidazione del freno di oggi: sotto, tutte le scadenze in acceleratore |
| 27.000 NQ | muri 0DTE e put wall entro 7 giorni; 25 punti dal POC del 17/11 | muro sul bordo del valore, regime misto (ipotesi E) |
| 26.750 / 26.500 / 26.000 NQ | strike di put pesanti; 26.750 accanto al VAL del 17/11 (26.759) | posizionamento in caso di discesa ampia |
| 7.504,75 ES (7.485,5 SPX) | secondo picco negativo di X-Ray, base 19,25 | posizionamento, stima del fornitore |
| 7.434,75 ES (7.415,5 SPX) | acceleratore piu' forte di X-Ray; massimo della notte di ES | dove l'acceleratore stimato e' piu' forte |
| 7.149,75 ES (7.130,5 SPX) | picco negativo della prossima seduta (outlook) | previsione per domani, da rileggere |
| oggi 15:30 / 20:00 / 22:00 | apertura della cassa; verbali FOMC; scadenza 0DTE | X-Ray in cassa; evento; lo 0DTE diventa la scadenza di domani |
| venerdi' 20/11 | scadenza mensile (NQ OI 10.390; X-Ray opex) | la scadenza piu' pesante della settimana |

Nessun paper prova questi prezzi come supporti o resistenze.

## Cosa Non Sappiamo

- Il segno dei dealer su NQ e' supposto (A); la stima di ES e' di OptionsDepth, su SPX, con un metodo non pubblicato.
- Prima della cassa lo spot SPX e' la chiusura di ieri e la base ES-SPX e' quella del 17/11: i livelli di ES vanno riletti dopo le 15:30.
- La catena di NQ e' completa solo vicino: 19 e 20/11 480 opzioni quotate su 480, ma 23/11 18 su 480, 30/11 14 su 480, 18/12 77 su 428; scadenze saltate 2/12 e 10/12; open interest non stabile su 24/11, 27/11, 3/12, 4/12, 11/12. "Tutte" pesa soprattutto le scadenze vicine e la trimestrale poco quotata.
- La GEX viva (-1.140, zero 28.731, alle 18:20 di ieri) e quella di gex.py (-240, zero 27.764, oggi) non si confrontano: istanti, prezzi e open interest diversi.
- **lacuna del collettore**: GEX viva di NQ ferma alle 18:20 del 17/11 (75.705 secondi); il regime di `quattro-domande-NQZ6.json` e la variazione dell'ultima ora sono di ieri.
- **lacuna del collettore**: VIX e VXN ricostruiti dalla catena fermi a ieri (18:17 circa del 17/11); VXN ufficiale alla chiusura del 17/11.
- **lacuna del collettore**: X-Ray, nove famiglie ferme da 1.268 minuti (GEX e VEX dei market maker della prossima scadenza e dell'opex, delta 0DTE per gruppo, pressione 0DTE).
- **lacuna del collettore**: nessuna scala per ES (le unita' di X-Ray non sono in future per 1%).
- **lacuna del collettore**: `oi_cambiato` vuoto: non si sa se l'open interest di stamattina e' cambiato rispetto all'ultimo calcolo.

## Per Il Quadro

- Gli strike pesanti 27.500, 27.000, 26.750 e 27.250-27.200 di NQ contro i livelli del COT e il valore dell'order flow (VAH del 17/11 27.117, POC 26.975, VAL 26.759; VAL del 16/11 27.240).
- Il muro 0DTE di 27.000 a 25 punti dal POC del 17/11, con regime misto (tutte acceleratore, 0DTE freno in A): ipotesi E, non provata.
- La paura divisa (VXN 34 con implicita sotto realizzata, VIX 24 in linea, struttura di NQ inversa): coerente con la macro e con i verbali della Fed delle 20:00?
- ES: prezzo 7.371,75 sul VAH di cassa del 17/11 (7.372,5); l'acceleratore piu' forte di X-Ray 7.434,75 coincide con il massimo della notte: da confrontare con l'order flow di ES in cassa.
