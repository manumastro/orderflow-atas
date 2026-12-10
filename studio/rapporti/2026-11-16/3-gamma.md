# Fase 3 · La Gamma · 2026-11-16 (NQZ6 ed ESZ6 insieme)

**Stato**: parziale (X-Ray appena riacceso e prima della cassa: spot di SPX alla chiusura di venerdi'; GEX viva di NQ non usata per il regime; catena NQ completa solo vicino al prezzo)
**Dati**: `dati/in-breve.json` (gamma), `dati-ES/in-breve.json` (gamma), raccolta delle 15:24 italiane (`raccolta.json`: nessun errore). GEX di `gex.py` su NQZ6: future 27.690,25 alle 15:24, M1 del bridge 27.689,75 (differenza 0,5). X-Ray (OptionsDepth su SPX): lettore vivo, 0 errori, nessuna famiglia ferma, numeri delle 15:22 (2 minuti), ma riacceso alle 15:23 dopo tre giorni fermo e **prima della cassa**: lo spot SPX 7.564,8 e' la chiusura di venerdi'. GEX viva di NQ: l'orchestratore la da' ferma da venerdi'; `in-breve` ne mostra 5 punti dalle 15:14 alle 15:22 (finestra di 9 minuti): non entra nel regime. VXN ricostruito delle 15:20 (31,7); VIX ricostruito fermo a venerdi' 18:19; VIX ufficiale delle 15:09 (20,5, Yahoo); VXN ufficiale e Cboe QQQ/NDX alla chiusura di venerdi'.

**In una riga**: su NQ e su ES le opzioni dicono la stessa cosa, chi le vende amplificherebbe i movimenti, con il prezzo circa il 2% sotto il punto dove il comportamento cambierebbe; e' un modello, non provato, e la gamma pesa poco rispetto al volume del future di NQ.

## In Parole Semplici

**Il punto**: su tutti e due i mercati chi vende le opzioni (i dealer) e', secondo le stime, nella posizione in cui per coprirsi insegue il prezzo: in teoria la giornata tende ad allargarsi. Le due fonti concordano, ma nessuno studio prova l'effetto, e sui nostri dati di ES non si e' visto.

**Dal piu' ampio al piu' vicino**

1. **La paura**: VXN (la paura sul Nasdaq) circa 32, VIX (sull'S&P) circa 20,5, tutti e due in salita da venerdi'.
   → Il mercato si e' mosso piu' di quanto le opzioni facevano pagare, su tutti e due: l'assicurazione non e' cara.
2. **Tutte le scadenze**: NQ circa 610 punti (2,2%) sotto lo zero gamma; ES circa 140 punti (1,8%) sotto il suo.
   → Sotto quel punto i dealer, in teoria, vendono quando scende e comprano quando sale: acceleratore su tutti e due.
3. **Le opzioni che scadono oggi**: acceleratore anche li', su NQ e su ES; NQ e' circa 270 punti (1%) sotto il suo zero di oggi.
   → Nessun segnale opposto: tutte le scadenze e oggi dicono la stessa cosa.
4. **Quanto pesa**: su NQ la copertura vale circa 1.100 future per un movimento dell'1%, lo 0,2% del volume di un giorno.
   → Su NQ la gamma e' piccola rispetto al future: e' contesto, non il motore.
5. **Adesso**: ES e' a 8 punti dal prezzo dove l'acceleratore e' piu' forte (7.548); NQ sta sotto il valore di venerdi', con il muro delle put a 28.000.
   → Sono i posti dove si guarda se il prezzo accetta oltre; il regime dice quanto, non dove.

**I prezzi da guardare** (ognuno nei punti del suo strumento)

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.960-28.000 | zero delle opzioni di oggi e muro delle put, sul bordo alto del valore di venerdi' (28.022) | sopra, lo 0DTE di NQ passerebbe in teoria dalla parte del freno |
| NQ circa 28.300 | zero gamma di tutte le scadenze | sopra, tutto il regime supposto di NQ cambierebbe segno |
| NQ 27.500 | muro delle put della settimana e di oggi | la copertura pesa di piu' li'; nessuno studio lo prova come supporto |
| ES 7.548 | acceleratore piu' forte (stima X-Ray) | e' gia' qui: si legge l'accettazione con l'order flow |
| ES circa 7.679 | flip di X-Ray (il cambio di segno) | sopra, i market maker di SPX farebbero da freno |

**Quanto e' provato**: il segno dei dealer su NQ e' supposto, su ES e' la stima di un fornitore su SPX; su 42 sedute di ES l'acceleratore delle 9:35 non ha allargato la giornata (0,55 contro 0,74, p 0,24), e nessun paper prova muri o zero gamma come supporti.

**Le parole**: **gamma** = quanto cambia la copertura di chi ha venduto opzioni quando il prezzo si muove; **zero gamma / flip** = il prezzo dove il comportamento supposto dei dealer cambia; **freno / acceleratore** = dealer che vanno contro il prezzo o lo inseguono; **muro** = lo strike con piu' copertura di call o di put; **0DTE** = opzioni che scadono oggi; **VXN, VIX** = la paura a 30 giorni su Nasdaq e S&P.

## I Fatti

**NQZ6, GEX della catena CME** (`gex.py`, 15:24; milioni di $ per 1%; A = dealer lunghi call e corti put, la convenzione dei fornitori; B = dealer corti di tutto [GPP])

| orizzonte | GEX A | GEX B | zero gamma A | distanza | call wall | put wall | peso B (primi tre) |
|---|---|---|---|---|---|---|---|
| tutte | −601,9 | −2.009,3 | 28.303,7 | +614 (2,2%) | 30.000 | 28.000 | 28.000, 27.000, 27.500 |
| entro 7 giorni | −315,1 | −942,0 | 28.106,3 (secondo 29.523) | +416 (1,5%) | 28.200 | 27.500 | 27.500, 28.200, 28.350 |
| 0DTE (16/11) | −179,2 | −565,0 | 27.959,7 | +270 (1,0%) | 28.500 | 27.500 | 27.500, 27.700, 28.000 |

Distanze dal prezzo del bridge 27.689,75. GEX viva (non usata): −588,9, zero 28.298,6, stessi muri; coincide con `gex.py`.

**La completezza della catena NQ** (quotate su opzioni, 120 strike per lato):
- Vicine e complete: 16/11 474/480, 17/11 472/480, 18/11 470/480, 18/12 trimestrale 346/428.
- A pezzi: 19/11 247/480, **20/11 163/480** (il terzo venerdi', zero non trovato, call e put wall sullo stesso 28.350), 23-30/11 fra 41 e 176, 11/12 77/276 **instabile** (OI ancora in crescita).
- Saltata: 07/12.
- L'OI totale e' **+162%** rispetto al calcolo delle 14:48 (99.497 contro 37.989): 18/12 +53.136, 04/12 +5.814, 20/11 +2.030; lo strike 28.000 da 421 a 4.600. Per il metodo e' la catena arrivata a pezzi alle 14:48, non posizioni nuove (`le-opzioni-in-atas.md`).

**NQ, gli strike pesanti** (OI call/put, GEX A netta): 28.000 (924/3.676, −85,4); 27.000 (581/2.953, −69,1); 27.500 (229/1.518, −64,2); 26.500 (26/1.486, −32,4); 27.700 (66/326, −22,9); 28.300 (811/290, **+20,1**, l'unico dominato dalle call). La scadenza piu' pesante della settimana e' lo 0DTE (OI 7.452, GEX A −179); quella piu' pesante in assoluto e' la trimestrale del 18/12 (OI 72.804, GEX A −318, zero 29.322).

**La scala** (`in-breve`, gia' calcolata): A, 1.087 future per 1% (276,9 punti), **0,2%** del volume medio di cassa di 20 sedute (532.209); B, 3.628 future, 0,68%.

**La mossa attesa contro la realizzata** (NQ): 0DTE volatilita' al prezzo 55,0%, mossa fino alle 22:00 italiane 418 punti; 17/11 40,6% (664 punti, cumulata); 18/12 26,3%. Realizzata (rendimenti a 5 minuti): 25,0% nelle ultime 4 ore, 27,1% in 24 e 48 ore; 36 sulle 20 sedute. Le due scale di tempo non sono identiche (calendario contro minuti di borsa).

**ESZ6, X-Ray** (OptionsDepth su SPX, in prezzi di ES con la base ES-SPX 20,03, mediana della cassa del 13/11; unita' del fornitore)

| misura | valore |
|---|---|
| prezzo ES | 7.539,75; gamma al prezzo −177,3: acceleratore |
| flip (oggi) | 7.678,8 (+139, 1,8%); prossima seduta 7.749,3 |
| freno piu' forte | 7.748,0 (+208) |
| acceleratore piu' forte | 7.548,0 (+8) |
| GEX dei market maker | 0DTE −23,9; scadenza di domani −9,5; scadenza del 20/11 −54,5 (call +28,2, put −82,7) |
| strike piu' pesante del 20/11 | 7.500 di SPX (netto −49,6, put −63,3), circa 7.520 di ES con la base di venerdi' |

**Il flusso di X-Ray** (delta accumulato da oggi, unita' del fornitore; positivo = il gruppo ha comprato delta): clienti non professionali −3.534 (0DTE −382), ultimi 30 minuti +576; firm +1.283, ultimi 30 −248; clienti professionali −101; broker +122. Pressione 0DTE 421 contro 505 di 30 minuti prima (verso non documentato).

**La volatilita'**: VXN ricostruito 31,7 (15:20), ufficiale 29,4 a venerdi'; VIX ufficiale 20,5 (15:09, da 19,3 di venerdi'). Implicita meno realizzata: NQ −4,3, ES −2,4. Breve contro mese di NQ +11,3 (struttura inversa); skew NQ 7,5 ed ES 8,8, put care. Rendimento da venerdi': NQ −349,75 (−1,25%), ES −47 (−0,62%).

## Cosa Dicono Per NQ E Per ES

**1. Il regime di NQ** (convenzione A). Tutte le scadenze, la settimana e lo 0DTE sono negativi, e il prezzo sta sotto tutti e tre gli zeri. In teoria i dealer inseguono il prezzo: acceleratore (`come-si-leggono-le-opzioni-dal-vivo.md`, passo 3). Il regime **dice quanto, non dove**.

**2. La convenzione B**: se i dealer fossero corti di tutto, la copertura peserebbe di piu' a 28.000, 27.000 e 27.500, e oggi a 27.500 e 27.700. **Il segno vero non si conosce** [GPP: su SPX 1996-2001, sommando call e put, i dealer risultavano corti di gamma quasi ovunque].

**3. X-Ray su ES.** Fresco nei numeri (15:22, nessuna famiglia ferma), ma con due riserve. E' stato riacceso alle 15:23 dopo tre giorni, quindi la superficie di oggi (dalle 10:00 italiane) e' arrivata con la riaccensione e il nostro archivio non ha il percorso. E prima delle 15:30 lo spot e' quello di venerdi': il regime al prezzo usa ES meno la base di venerdi'. Il segno stimato e' acceleratore al prezzo e su tutte e tre le scadenze. ES e' a 8 punti dall'acceleratore piu' forte e a 139 dal flip. **Riserva**: stima di un fornitore su SPX, metodo non pubblicato, non provata.

**3bis. Letti insieme.**
- *Dove concordano*: tutto. Regime acceleratore su tutte le scadenze e sullo 0DTE, distanza dal punto di cambio simile (NQ 2,2%, ES 1,8%). Implicita meno realizzata sotto −2 su tutti e due: si muovono piu' del prezzato. Skew alle put su tutti e due, paura in salita da venerdi'.
- *L'indizio*: dove X-Ray stima il segno, oggi da' lo stesso verso della convenzione A supposta su NQ. Per `le-opzioni-in-atas.md` (come si potrebbe conoscere il segno, punto 2) e' un indizio in piu' per la convenzione, non una prova: chi tratta le opzioni su NQ non e' chi tratta SPX.
- *Dove divergono*: nell'intensita'. NQ ha perso il doppio in percentuale (−1,25% contro −0,62%), con una paura piu' alta (VXN circa 1,5 volte il VIX) e la struttura inversa, che ES non ha nei dati.
- *I flussi*: non si confrontano oggi. La GEX viva di NQ ha solo 9 minuti, e la sua variazione la fanno prezzo e tempo, non posizioni. Il DEX di X-Ray e' prima della cassa, mentre lo storico che lo rende leggibile parte dalle 15:30.
- *Chi guida*: nel prezzo, NQ si muove di piu'; nelle opzioni nessuno. La ricerca del 9 novembre (`2026-11-09-opzioni-fra-indici.md`) non trova paper che provino la gamma o i livelli di un indice come guida dell'altro: il legame e' comune e contemporaneo (CKMS, HAS, LMCB).

**4. Gli strike pesanti di NQ** sono quasi tutti di put, sotto o intorno al prezzo: 27.000, 27.500, 28.000. E' protezione comprata. Anche su SPX la scadenza del 20/11 e' dominata dalle put (7.500). L'unico peso di call vicino e' 28.300, accanto allo zero gamma di tutte.

**5. La mossa attesa.** Lo 0DTE prezza circa 418 punti fino alla chiusura, in linea con il movimento atteso del giorno dalle quattro domande (419). Ma la notte ha gia' fatto 725 punti (28.279-27.554), e la realizzata a 20 sedute (36) sta sopra il VXN.

**6. La scala.** 1.087 future di NQ per un movimento dell'1%, lo 0,2% del volume medio (0,68% in B). La gamma delle opzioni CME su NQ e' piccola rispetto al future: lo dice anche `le-opzioni-in-atas.md` del 15 ottobre. Per ES la scala non si puo' fare: le unita' di X-Ray non sono dichiarate.

**7. Le quattro domande.**
- *Regime*: acceleratore su NQ e su ES, nessun segnale opposto. Per il video la giornata si allarga e i livelli tendono a rompersi: **ipotesi D, non confermata**. Su 42 sedute di ES le giornate con acceleratore alle 9:35 sono state piu' strette (0,55 contro 0,74 del movimento atteso, p 0,24).
- *Meteo*: VXN teso, movimento atteso del giorno 554 punti su NQ e 97 su ES. Implicita meno realizzata −4,3 su NQ e −2,4 su ES, tutte e due sotto −2 (soglia convenzionale, non provata). Put care.
- *Muri sul bordo del valore*: su NQ il put wall 28.000 sta 22 punti sotto il bordo alto del valore di venerdi' (28.022), con acceleratore: **ipotesi E, un caso solo**. Su ES nessun muro di X-Ray entro 6 punti da un bordo.
- *Grilletto*: e' l'order flow, non le opzioni.

**8. I paper, come ipotesi.**
- [BDLM]: sui future S&P il momento dell'ultima mezz'ora (21:30-22:00 italiane) c'e' solo nei giorni di gamma negativa dei dealer (coefficiente 6,63 contro 0,82). Oggi la condizione stimata c'e' su tutti e due, ma e' l'ipotesi B di `opzioni-gamma-es`, mai provata qui.
- [BB]: con gamma dei dealer bassa i giorni dopo sono piu' mossi. [VAPG]: l'effetto mediano e' piccolo, e il segno su SPX e' di solito positivo.
- [BTW, GJ]: venerdi' 20 e' il terzo venerdi', cioe' la scadenza mensile; pinning e scadenza restano non provati sul nostro campione.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 30.000 | call wall di tutte (A) | posizionamento lontano (+2.310); nessun paper lo prova come resistenza |
| NQ 28.300-28.304 | zero gamma di tutte (A) e strike pesante di call (+20,1) | dove il regime supposto di NQ cambierebbe; vicino al VAL della cassa del 03/11 (28.296) e al livello COT |
| NQ 28.106 | zero gamma entro 7 giorni (A) | cambio di regime della settimana; vicino al VAH del 09/11 (28.095) e al VAL della settimana del COT (28.102) |
| NQ 27.960-28.000 | zero dello 0DTE e put wall di tutte, 22 sotto il VAH di venerdi' 28.022 | sopra, lo 0DTE passerebbe dalla parte del freno (in teoria); muro sul bordo del valore, ipotesi E |
| NQ 27.700 | strike pesante (put), 14 sotto il VAL di venerdi' 27.714 | confluenza gamma e valore; nessun paper la prova |
| NQ 27.500 | put wall della settimana e dello 0DTE, primo peso B | dove la copertura pesa di piu' sotto il prezzo (−190); non provato come supporto |
| NQ 27.000 | secondo strike pesante (put) | posizionamento: protezione accumulata |
| ES 7.748 / 7.749 | freno piu' forte oggi / flip della prossima seduta (X-Ray) | sopra, i market maker di SPX frenerebbero; stima del fornitore |
| ES 7.679 | flip di X-Ray (oggi) | cambio di segno stimato; vicino al VAH della cassa del 23/10 (7.681) |
| ES 7.548 | acceleratore piu' forte (X-Ray) | e' al prezzo: dove la stima dice che la copertura spinge di piu' |
| ES circa 7.520 | 7.500 di SPX, strike piu' pesante del 20/11, con la base di venerdi' | circa 6 punti sotto il VAL di venerdi' (7.526): da confrontare con il valore |
| oggi 15:30-22:00 | cassa di New York; lo 0DTE scade alle 22:00 | X-Ray riparte con lo spot vero alle 15:30; nelle ultime due ore (dalle 20:00) lo 0DTE pesa di piu' |
| oggi 21:30-22:00 | l'ultima mezz'ora [BDLM] | da descrivere, non da usare |
| ven 20/11, 15:30 | scadenza mensile di SPX (regolata all'apertura) e 20/11 di NQ (22:00) | la scadenza piu' pesante della settimana su SPX per X-Ray (−54,5) |
| ven 18/12, 15:30 | trimestrale di NQ (OI 72.804) | la scadenza che domina l'OI di NQ |

## Cosa Non Sappiamo

- **Il segno dei dealer** su NQ (supposto, convenzione A) e su ES (stima di OptionsDepth su SPX, non le opzioni CME su ES). Nessun paper prova zero gamma, muri o flip come supporti o resistenze.
- **X-Ray dopo tre giorni fermo**: non sappiamo cosa sia mancato fra venerdi' e le 15:23. Prima delle 15:30 il regime al prezzo usa la base di venerdi'. Il primo minuto della giornata nel delta accumulato puo' essere anomalo (`x-ray-in-vivo.md`, i minuti anomali).
- **La catena NQ oltre il 19/11 e' a pezzi**: la GEX entro 7 giorni include un 20/11 con 163 opzioni quotate su 480, quindi e' probabilmente sottostimata. Il +162% di OI rispetto alle 14:48 dice che anche il calcolo precedente era incompleto.
- **La GEX viva di NQ**: l'orchestratore la da' ferma da venerdi', `in-breve` la mostra viva da 9 minuti. Non e' usata per il regime; coincide con `gex.py`.
- lacuna del collettore: il flusso per gruppo di X-Ray letto "a quest'ora" e "oltre il prezzo" (`/api/flusso`) non e' in `dati/`. Il DEX grezzo da solo dice soprattutto il prezzo (ricerca del 9/11).
- lacuna del collettore: `quattro-domande-ESZ6.json` non ha la struttura a termine di ES (pendenza nulla) ne' il movimento atteso di oggi.
- lacuna del collettore: il VIX ricostruito e' fermo a venerdi' 18:19, e la raccolta non lo segnala come vecchio. Cboe QQQ e NDX sono alla chiusura di venerdi'.
- lacuna del collettore: la raccolta non registra quando X-Ray e la GEX viva sono ripartiti, ne' quanto e' durato il buco: lo si sa solo dall'orchestratore.
- lacuna del collettore: nessuna scala per ES (unita' di X-Ray non dichiarate) e nessun confronto fra la base ES-SPX di venerdi' e quella di oggi.

## Per Il Quadro

- **Strike pesanti di NQ da confrontare con il COT e con il valore**: 28.000 (put wall, 22 sotto il VAH di venerdi'), 27.700 (14 sotto il VAL di venerdi'), 27.500 (put wall della settimana), 28.300 (zero gamma di tutte, con VAL del 03/11 e COT). Il regime accanto e' acceleratore, supposto.
- **Il muro sul bordo del valore**: NQ put wall 28.000 contro VAH 28.022, con acceleratore (ipotesi E, un caso solo). Su ES, lo strike 7.500 di SPX del 20/11 (circa 7.520 di ES) contro il VAL 7.526: da verificare con la base di oggi dopo le 15:30.
- **Concordanza fra i due**: acceleratore su NQ (supposto) e su ES (stimato), a circa il 2% dal punto di cambio. E' coerente con la paura in salita della macro? Un ES che passa sopra 7.679 mentre NQ resta sotto 28.300 sarebbe la prima divergenza da nominare.
- **La scala**: 0,2% del volume del future NQ per 1%. Nel quadro la gamma di NQ pesa come contesto, non come motore; l'ipotesi D (non confermata) va scritta accanto a ogni "giornata larga".
