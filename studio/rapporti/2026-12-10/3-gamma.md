# Fase 3 · La Gamma · 2026-12-10

**Stato**: parziale (prima dell'apertura della cassa: SPX fermo alla chiusura di ieri; manca la volatilita' ricostruita; la base ES-SPX delle mappe e' sbagliata, vedi Cosa Non Sappiamo)
**Dati**: `dati/` e `dati-ES/` (in-breve, mappe, raccolta, macro), raccolti alle 15:25 ora italiana. GEX di NQZ6 (`gex.py`) delle 15:18; GEX viva di NQ delle 15:24; X-Ray (OptionsDepth su SPX) delle 15:22, lettore vivo, nessuna famiglia ferma; mappe SPX dalle 10:00 alle 15:22, mappe CME di NQ ed ES dalle 15:03 alle 15:24. VXN di Yahoo alla chiusura del 9/12 (vecchio di un giorno); VIX di Yahoo delle 15:09. Nessun errore di raccolta.

**In una riga**: NQ ed ES sono tutti e due nella zona in cui le coperture dei dealer, in teoria, amplificano i movimenti; sotto il prezzo di NQ c'e' un blocco forte di put a 26.000, su ES le mappe si ammassano a 7.200 e a 7.140-7.150 di SPX.

## In Parole Semplici

Chi vende le opzioni (i **dealer**) si copre comprando o vendendo il future. Se e' "lungo di gamma" compra quando il prezzo scende e vende quando sale: fa da **freno**. Se e' "corto di gamma" fa il contrario: fa da **acceleratore**. Oggi, per i modelli, entrambi gli indici sono in acceleratore.

**Il punto**: le mappe dicono che sotto il prezzo i nodi sono forti e negativi (accelerano), sopra sono deboli. Su NQ il nodo piu' forte (il **king**) e' la put a 26.000, circa 520 punti sotto, ed e' cresciuto molto nell'ultima mezz'ora; su ES la mappa di oggi di SPX ha il king positivo a 7.140 di SPX (circa 7.147 di ES), 40 punti sotto, e un nodo negativo forte a 7.200 di SPX (circa 7.207 di ES), appena sopra.

**Dal piu' ampio al piu' vicino**

1. **Le scadenze tutte**: NQ e' circa l'1,6% sotto il punto in cui il modello passa da acceleratore a freno; per SPX il fornitore non trova nessun punto di passaggio fra 6.905 e 7.508.
   → Il regime dice quanto il mercato puo' muoversi, non dove; su 42 sedute di ES non ha allargato la giornata.
2. **La settimana**: la scadenza piu' pesante e' quella mensile del 18 dicembre, ma e' quotata solo per il 62%.
   → Il dato piu' grosso e' anche il meno completo.
3. **Oggi (0DTE, le opzioni che scadono stasera)**: anche qui acceleratore, su NQ e su SPX.
   → Nessun segnale opposto fra lungo e corto periodo.
4. **Adesso**: in 21 minuti NQ e' sceso di circa 50 punti e la sua gamma e' diventata piu' negativa; le posizioni sono quelle di ieri, quindi la cambia il prezzo, non operatori nuovi.
   → Piu' il prezzo si avvicina a 26.000, piu' quel blocco di put pesa (modello).

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 26.500 | il muro delle call, dove sta anche il prezzo piu' scambiato del 7/12 | si vede se il prezzo resta sopra o sotto il muro piu' vicino |
| NQ circa 26.000 | il king: il blocco di put piu' grande | e' il nodo che per il modello conta di piu' |
| ES circa 7.207 (SPX 7.200) | nodo negativo forte su tre mappe | la zona dove le mappe di ES sono d'accordo |
| ES circa 7.142-7.147 (SPX 7.135-7.140) | il king positivo della mappa di oggi, attaccato a un negativo forte | un freno e un acceleratore vicinissimi: zona confusa |

**Cambia idea se**: dopo le 15:30 lo spot di SPX si muove e le mappe si ridisegnano; o NQ torna sopra circa 26.950 (il passaggio a freno di tutte le scadenze).
**Quanto e' provato**: i segni sono modelli (le catene CME supposte, SPX stimato da un fornitore); nessun paper prova questi livelli come supporti o resistenze, e nessun paper prova che un indice guidi l'altro.

**Le parole**: **gamma** = quanto cambia la copertura dei dealer se il prezzo si muove; **0DTE** = opzioni che scadono oggi; **king** = lo strike con la gamma piu' grande; **muro delle call/put** = lo strike con piu' gamma di call o di put; **zero gamma** = il prezzo dove il modello passa da freno ad acceleratore.

## Le Mappe

SPX (X-Ray). **Lo spot di SPX e' fermo a 7.258,27 (chiusura di ieri)**: "sopra" e "sotto" qui sono riferiti a ES 7.186,75, cioe' circa 7.180 di SPX. ES = SPX + 6,65 (base mediana ES-SPX della cassa del 9/12, `xray.in_prezzi_di_es`). Ultimo passo 15:22. Forza = % del king della stessa mappa.

| SPX | ES | mappa | segno | forza | in 10 minuti |
|---|---|---|---|---|---|
| 7.300 | 7.306,65 | SPX tutte, **king** | − | 100% | 0 |
| 7.285 | 7.291,65 | SPX tutte | + | 56% | −6 |
| 7.250 | 7.256,65 | SPXW − / SPX tutte + | segni opposti | 32% / 58% | −5 / +2 |
| 7.200 | 7.206,65 | SPXW / SPX tutte | − / − | 49% / 83% | −4 / −2 |
| 7.190 | 7.196,65 | SPXW / SPX tutte | + / + | 37% / 29% | +1 / +1 |
| *prezzo* | *7.186,75* | | | | |
| 7.175 | 7.181,65 | SPXW, nuovo | + | 15% (vuoto) | nuovo |
| 7.145 | 7.151,65 | SPXW | − | 28% | +2 |
| **7.140** | **7.146,65** | **SPXW, king** / SPX tutte | **+** / + | **100%** / 66% | +2 / +3 |
| 7.135 | 7.141,65 | SPXW / SPX tutte | − / − | 63% / 45% | +2 / +2 |

**NQ (catena CME, convenzione A, OI di ieri)**, 15:24, prezzo 26.522,5: king **26.000 −173,9** (nelle ore: −31,8 alle 15:03, si sposta da 26.400 a 26.000 alle 15:08); sotto 26.400 −65,7 (38%), 25.750 −57,5 (33%), 26.200 −54,2 (31%); sopra solo nodi sotto il 20% (26.750 −35,3, 27.000 +22,4, 27.750 +22,7): vuoto. **NQ 0DTE**: king 26.000 −83,7, poi 26.400 −46,4 (55%), 26.200 −32,5 (39%); sopra 26.875-27.000 positivi al 14%.
**ES (catena CME, convenzione A)**, 15:24, prezzo 7.188,25: king **7.200 −407,5**, appena sopra; sotto 7.150 −274,6 (67%), 7.100 −170,2 (42%); sopra 7.275 +143,4 (35%), 7.325 +156,2 (38%). ES 0DTE: king 7.325 +152,4, 7.275 +137,8 (90%), 7.200 −81,3 (53%), 7.150 −88,5 (58%).

**Le mappe sono d'accordo?** Su ES, **3 su 3** per un nodo negativo intorno a 7.200 (SPX 7.200 in SPXW e SPX tutte = ES circa 7.207; ES CME 7.200). Sotto, 2 su 3 per un nodo forte a 7.140-7.150 ma con segni diversi (SPXW positivo a 7.140 e negativo a 7.135; ES CME negativo a 7.150): in dubbio vale SPX. Su NQ, tutte le scadenze e 0DTE d'accordo: king 26.000, forma negativa sotto, vuoto sopra. La forma (negativa sotto, debole sopra) e' la stessa su NQ ed ES; **il segno non dice la direzione**.
**Cosa e' cambiato**: SPXW king 7.140 da +9,8 (13:45) a +14,8 (15:22), salto alle 14:45; 7.135 da −6,8 a −9,3; 7.320 e 7.300 spenti. NQ 26.000 da −31,8 a −173,9 in 20 minuti, con il prezzo sceso da 26.575 a 26.522: l'OI e' di ieri, la crescita viene da prezzo e tempo. ES CME: 7.325 e 7.275 in calo, 7.000 e 6.975 nuovi negativi.
**Cosa farebbe cambiare la lettura**: le prime colonne di cassa (dopo le 15:30), con SPX vivo; un nodo sopra che passa il 30% del king; il king di NQ che si sposta da 26.000.

## I Fatti

| NQZ6, GEX di `gex.py` (15:18, future 26.479,5, bridge 26.480,5) | tutte | entro 7 giorni | 0DTE |
|---|---|---|---|
| GEX convenzione A (mln $ per 1%) | −662,8 | −437,1 | −267,1 |
| GEX convenzione B (dealer corti di tutto) | −2.013,1 | −1.246,6 | −640,2 |
| zero gamma A | 26.999,9 (+2,0%) | 26.895,2 (+1,6%) | 26.822,8 (+1,3%) |
| muro call / put | 26.500 / 26.000 | 26.500 / 26.000 | 26.900 / 26.000 |
| dove pesa B | 26.000, 26.500, 26.400 | idem | 26.000, 26.400, 26.200 |

GEX viva (15:24, 26.522,5): totale −593,3, zero 26.948,6 (1,6% sopra); 0DTE −236,8, zero 26.814,2 (1,1% sopra). In 21 minuti: future −52,5, zero −182,2, totale −337,3. Nella finestra il muro put e' stato sia 26.000 sia 26.500, il muro call 0DTE sia 26.700 sia 26.900 (due muri quasi alla pari).

**Completezza della catena NQ**: 10/12 464 su 480 quotate, 11/12 464/480, 14/12 462/480; 15/12 54/480, 16/12 54/354, 17/12 57/352 (OI piccolo: 44, 384, 537); **18/12 mensile 299/480 (62%) con l'OI piu' grande, 44.540**. OI stabile in tutte, nessuna scadenza saltata, nessun calcolo precedente da confrontare (`oi_cambiato` nullo).

**Strike pesanti NQ** (OI put / call, volume del giorno): 26.000 3.626 / 273, 650 put scambiate; 26.500 1.524 / 1.038, volume 326 / 357; 26.600 call 392 scambiate su 113 di OI; 25.750 put 1.483; 25.000 put 1.452.

**Mossa attesa NQ** (volatilita' ATM): 10/12 58,3%, 427 punti; 11/12 36,6%, 573; 18/12 31,5%, 1.235. Realizzata (rendimenti a 5 minuti, annualizzati 276 x 252): 4 ore 33,3%, 24 ore 36,8%, 48 ore 31,4%. Il range della notte e' gia' 734 punti (27.058-26.323,75).

**Scala NQ**: convenzione A 1.251 future per 1% (264,8 punti), lo 0,22% del volume medio di cassa (572.928, 20 sedute); B 3.801, lo 0,66%. Per ES la scala non c'e': la GEX di ES e' solo X-Ray, in unita' del fornitore.

## X-Ray

Lettore vivo (giro 6 secondi fa), nessuna famiglia ferma; **ma alle 15:22 la cassa non e' aperta e lo spot SPX 7.258,27 e' la chiusura di ieri**. Profilo della gamma: negativo su tutto l'intervallo 6.905,5-7.508, nessuno zero; gamma al prezzo di ES −282,2, regime **acceleratore**; acceleratore piu' forte a SPX 7.250,5 = ES 7.257,15; nessun freno. GEX dei market maker: 0DTE −17,2, prossima scadenza −27,2, mensile del 18/12 −23,0, tutte negative. Il flusso (delta scambiato, sommato da stamattina, non una posizione): retail −3.420,8 su tutte le scadenze (ha venduto delta), clienti professionali +1.332,2 (ha comprato), firm −289,3, broker −57,2; sullo 0DTE professionali −240,2, firm +147,0. Pressione 0DTE 139,1 contro 134,1 di mezz'ora prima. Riserva: e' la stima di un fornitore su SPX, con metodo non pubblicato, non provata.

## Cosa Dicono Per NQ

**Il regime** (convenzione A, quella dei fornitori e di ATAS): tutte le scadenze, la settimana e lo 0DTE dicono acceleratore, con il prezzo fra l'1,1% e il 2,0% sotto lo zero gamma. Nessun segnale opposto. **Il regime dice quanto, non dove**: la frase del video "con l'acceleratore i livelli tendono a rompersi" e' un'ipotesi, e su 42 sedute di ES il regime 0DTE delle 9:35 non ha allargato la giornata (0,55 contro 0,74 del movimento atteso, p 0,24; ipotesi D, `opzioni-gamma-es`).
**La convenzione B** [GPP]: se i dealer fossero corti di tutto, la copertura peserebbe a 26.000, 26.500 e 26.400. Il segno vero non si conosce: su SPX sommando call e put i dealer risultano corti quasi ovunque [GPP, SM], quindi B qui va nello stesso verso di A.
**NQ ed ES insieme**: i regimi concordano (acceleratore, nessuno zero vicino su SPX, NQ l'1,6% sotto il suo), lo 0DTE concorda, la forma delle mappe concorda (negativi forti sotto, vuoto o positivi deboli sopra). Il flusso: la GEX viva di NQ diventa piu' negativa con la discesa; su X-Ray la pressione 0DTE sale appena e i gruppi vanno in versi opposti (retail vende delta, i professionali comprano): **non c'e' un verso comune**. Volatilita': VIX 21,84 (+5,35% sul giorno, fascia "tesa") e VXN 28,87 ma di ieri sera: non confrontabili in tempo. **Chi guida**: non si sa. La ricerca sulle opzioni fra indici (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`) trova un legame comune e contemporaneo, non una guida, e nessun paper sulla gamma di un indice che spieghi l'altro.
**La scala**: 1.251 future per 1% sono lo 0,22% del volume medio di cassa (B: 0,66%). **Osservazione**: e' poco; la copertura della catena CME da sola non muove NQ.
**La mossa attesa**: lo 0DTE prezza circa 427 punti con il 58% di volatilita'; la realizzata delle ultime 24 ore (36,8%) sta sopra il VXN di ieri sera (28,9). Implicita meno realizzata non calcolata dal collettore: il confronto grezzo dice che il mercato si muove piu' di quanto il VXN di ieri prezzava (sotto −2), ma con indice vecchio e convenzioni diverse.
**I paper, come ipotesi**: [BDLM] trova il momento dell'ultima mezz'ora sui future S&P solo nei giorni di gamma netta negativa dei dealer (t 4,78), e su NQ in generale (t 7,97); oggi la gamma stimata e' negativa, quindi e' il caso in cui [BDLM] trova l'effetto, non una prova per oggi. [BB]: gamma alta il giorno prima, giorno dopo piu' calmo; qui la gamma e' negativa, cioe' l'opposto, e il segno dei dealer sugli indici e' assunto. Nessun paper prova zero gamma, muri o king come livelli.

## Le Quattro Domande

- **Regime**: NQ acceleratore su tutte e su 0DTE (GEX viva); ES acceleratore su X-Ray (gamma al prezzo −282,2, GEX dei market maker negativa in tre scadenze). Esito: non provato (ipotesi D, sopra).
- **Meteo**: NQ movimento di oggi 422 punti, realizzata 20 giorni 23,9 (meteo) o 35,4 (scalini, convenzione diversa); ES movimento di oggi 78 punti, del giorno 99, VIX 21,84 "tesa". Implicita meno realizzata **nulla** per tutti e due: lacuna.
- **Muri sul bordo del valore**: NQ, muro call 0DTE 26.900 a 11 punti dalla VAH (bordo alto del valore) di cassa del 9/12, 26.911, in regime acceleratore (ipotesi E, non provata). ES: nessun bordo (mancano i chart M30 e Daily di ES nel bridge).
- **Grilletto**: e' l'order flow, non le opzioni.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 26.950-27.000 | zero gamma tutte (viva 26.948,6; `gex.py` 26.999,9) | posizionamento: sopra, il modello passa a freno |
| NQ 26.815-26.823 | zero gamma 0DTE | posizionamento: passaggio a freno di oggi |
| NQ 26.900 | muro call 0DTE, vicino alla VAH 26.911 del 9/12 | aggancio con il valore |
| NQ 26.500 | muro call tutte; POC (prezzo piu' scambiato) del 7/12 26.493 | il muro piu' vicino, 22 punti sotto il prezzo |
| NQ 26.400 / 26.200 | nodi negativi 38% / 31% | posizionamento lungo la via verso il king |
| NQ 26.000 | king, muro put di tutti gli orizzonti, OI put 3.626; COT VAL 26.004 | il nodo piu' forte del modello |
| ES circa 7.207 | SPX 7.200 negativo (3 mappe su 3) | la zona dove le mappe concordano |
| ES circa 7.257 | SPX 7.250,5, acceleratore piu' forte di X-Ray | posizionamento |
| ES circa 7.142-7.147 | SPX 7.135 − / 7.140 king + | posizionamento: freno e acceleratore attaccati |
| 15:30 di oggi | apertura della cassa | rileggere mappe e X-Ray con SPX vivo |
| 18/12, 15:30 | scadenza mensile SPX (e NQ il 18/12) | la scadenza piu' pesante della settimana |

Riserva per ogni riga: nessun paper prova questi livelli come supporti o resistenze.

## Cosa Non Sappiamo

- **La base ES-SPX delle mappe e' sbagliata**: `mappe.json` scrive −67,77, cioe' ES di adesso meno lo SPX fermo di ieri; qui si usa +6,65 (mediana di cassa del 9/12, `xray.in_prezzi_di_es`). Lacuna del collettore: la base delle mappe va presa dall'ultima cassa quando SPX non e' vivo.
- Le mappe di SPX sono pre-apertura (finestra "tutta la giornata", nessuna colonna di cassa) e i loro "sopra/sotto" sono calcolati sullo spot fermo: li ho riletti contro ES convertito.
- Lacuna del collettore: `opzioni-vive.volatilita` vuoto (niente VIX e VXN ricostruiti, niente Cboe); VXN di Yahoo vecchio di un giorno.
- Lacuna del collettore: implicita meno realizzata nulla nelle quattro domande di NQ e di ES; realizzata di ES assente.
- Lacuna del collettore: niente GEX viva di ES in `gamma.vive` (solo NQ); per regola su ES vale X-Ray.
- Lacuna del collettore: i nodi dell'indicatore sul workspace Skylit (OVNH/OVNL, VWAP, sigma, massimi e minimi delle sessioni) non sono nei dati: non ho potuto confrontarli. Pagina e chart leggono lo stesso dato: non contano come conferme indipendenti.
- Due realizzate a 20 giorni diverse per NQ (23,9 nel meteo, 35,4 negli scalini): convenzioni non dichiarate nel meteo.
- Catena NQ: la mensile del 18/12 e' quotata al 62%; le settimanali dal 15 al 17/12 all'11-16%.
- Il segno dei dealer non e' misurato da nessuna fonte: A e' supposto, X-Ray e' stimato.

## Per Il Quadro

- **NQ 26.000** (king, muro put, OI put 3.626) coincide con la VAL (bordo basso del valore) della settimana del COT a 26.004: due misure diverse, non lo stesso dato. Da confrontare con l'order flow.
- **NQ 26.493-26.500**: muro call e POC di cassa del 7/12 e VAL della notte, con il prezzo 22 punti sopra; regime acceleratore.
- **NQ 26.900** muro call 0DTE a 11 punti dalla VAH del 9/12 (26.911), regime acceleratore (ipotesi E).
- **ES circa 7.207** (SPX 7.200, 3 mappe su 3, negativo) e **ES circa 7.142-7.147** (SPX king 7.140): da confrontare con il valore di ES dell'order flow e con i livelli del COT di ES (7.197,5 VAL della settimana del 1/12).
