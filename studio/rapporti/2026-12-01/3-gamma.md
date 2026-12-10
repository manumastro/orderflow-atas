# Fase 3 · La Gamma · 2026-12-01

**Stato**: parziale (NQ fresco; X-Ray vivo ma senza conversione in ES e senza lo 0DTE di oggi; mancano quattro domande, GEX viva, scalini e nodi sul chart; vedi Cosa Non Sappiamo)
**Dati**: NQ da `dati/in-breve.json` e `dati/gex-NQZ6.json`: calcolo delle 15:17 italiane, future letto alle 15:19 (27.190,25 dalla catena ATAS). Prezzo del bridge 27.190,75 (M1 delle 15:19, differenza -0,5): le distanze sono dal bridge. ES da `dati-ES/in-breve.json` e `dati-ES/xray.json`, riraccolto alle 15:26 dopo la riaccensione di X-Ray alle 15:24. Lettore vivo, ultimo giro 58 secondi prima, 0 errori. Eta' delle famiglie, in ora italiana: profilo gamma 15:02 (23 minuti), GEX dei market maker opex 15:04 e prossima scadenza 15:16, DEX 15:07-15:22. **La famiglia 0DTE e' di ieri** (30/11, 18:59), e la pressione 0DTE e' del 18/11: non le uso. Lo spot SPX (7.362,32) e' la chiusura di ieri (la cassa apre alle 15:30). `in_prezzi_di_es` e' nullo: niente livelli in prezzi di ES. VIX (oggi 15:03) e VXN (27/11) vengono da `1-macro.md`. `precedenti/1525/` non e' usato.

**In una riga**: NQ resta dalla parte del freno per il secondo rapporto di fila, ma il punto di cambio e' salito di circa 730 punti in due sedute e il margine si e' ristretto (da +1,7% a +1,0%). ES, nella stima di X-Ray, resta acceleratore come da tre settimane. I regimi dei due indici divergono ancora.

## In Parole Semplici

**Il punto**: chi vende le opzioni (il dealer) si copre comprando o vendendo il future. Se e' "lungo di gamma" si copre contro il movimento e lo **frena**; se e' "corto di gamma" si copre nel verso del movimento e lo **accelera**. Su NQ oggi il modello dice freno; su ES la stima del fornitore dice acceleratore. In tutti e due i casi il peso di queste coperture e' piccolo rispetto agli scambi di un giorno.

**Dal piu' ampio al piu' vicino**

1. **Le settimane, NQ**: il 18/11 e il 24/11 NQ stava circa 500 punti sotto il suo punto di cambio (circa 27.750), dalla parte che accelera. Il 27/11 era 440 punti sopra un punto di cambio sceso a 26.180. Oggi e' 284 punti sopra un punto di cambio risalito a 26.907.
   → il freno regge, ma il punto di cambio insegue il prezzo: il cuscinetto e' piu' sottile.
2. **Perche' si e' mosso**: la scadenza di fine mese (30/11), che da sola accelerava, e' uscita dal conto. I muri si sono allargati: quello delle call da 27.000 a 27.500, quello delle put da 27.000 a 26.000.
   → il prezzo ora sta in mezzo a due muri lontani, non sopra uno solo.
3. **La trimestrale del 18/12 su NQ**: e' la scadenza con piu' contratti aperti, e da sola accelera, con il suo punto di cambio a 27.838, sopra il prezzo. Ma e' quotata solo al 7%.
   → piu' si avvicina il 18/12, piu' pesa: e' il rischio di lungo periodo per il freno, con un dato fragile.
4. **ES, dalla stima di X-Ray**: i market maker su SPX sono stimati corti di gamma a ogni prezzo vicino. Il primo punto di cambio e' a circa 7.545 di SPX, circa 180 punti sopra la chiusura di ieri.
   → acceleratore, come il 18/11, il 24/11 e il 27/11. La risalita non ha ancora portato ES dalla parte del freno.
5. **La seduta**: alle 16:00 escono ISM manifattura e posti vacanti (JOLTS). Le opzioni di NQ che scadono oggi prezzano circa 327 punti di movimento da qui alla chiusura.
   → un dato alle 16:00 arriva su NQ col freno (nel modello) e su ES con l'acceleratore (nella stima).

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| 27.500 NQ | muro delle call di tutte le scadenze e di oggi | dove la copertura pesa di piu' sopra il prezzo (+309 punti); nessuno studio lo prova come resistenza |
| 27.100 NQ | muro delle put delle opzioni di oggi | il piu' vicino sotto (-91 punti); nessuno studio lo prova come supporto |
| 26.907 NQ | punto di cambio di tutte le scadenze | sotto, NQ tornerebbe dalla parte che accelera, come a meta' novembre |
| 27.838 NQ | punto di cambio della trimestrale del 18/12 | solo sopra anche la scadenza piu' pesante passerebbe a freno |
| circa 7.545 SPX | primo punto di cambio di X-Ray | solo sopra ES passerebbe a freno nella stima; in ES non convertito oggi |

**Quando**: 15:30 apre la cassa (lo spot SPX diventa vero) · 16:00 ISM e JOLTS · 22:00 chiude la cassa e scadono le opzioni di oggi · 2/12 22:00 scade la prossima SPX · 18/12 trimestrale.
**Cambia idea se**: NQ scende sotto 26.907 (tutte le scadenze in acceleratore). Oppure X-Ray in cassa mostra un punto di cambio vicino al prezzo.
**Quanto e' provato**: la gamma di NQ e' un modello con il segno dei dealer supposto; nel caso opposto sarebbe acceleratore ovunque. Quella di ES e' una stima di un fornitore con metodo non pubblicato. Nessuno studio prova che questi prezzi facciano da supporto o resistenza, ne' che un indice guidi l'altro.

**Le parole**: **gamma** = quanto il dealer deve ricoprirsi quando il prezzo si muove; **punto di cambio (zero gamma, flip)** = il prezzo dove si passa da freno ad acceleratore; **muro** = lo strike con piu' gamma di call o di put; **strike** = il prezzo scritto nel contratto; **0DTE** = opzioni che scadono oggi; **open interest (OI)** = i contratti aperti.

## I Fatti

**NQ, catena CME** (`gex-NQZ6.json`, 15:17-15:19). OI di ieri. GEX in milioni di $ per 1% di movimento. Distanze dal bridge (27.190,75).

| orizzonte | GEX A | GEX B | zero gamma A | prezzo dallo zero | muri A (call / put) | dove pesa B |
|---|---|---|---|---|---|---|
| tutte | +240 | -1.036 | 26.907 | +284 (+1,0%) | 27.500 / 26.000 | 27.500, 26.500, 27.000 |
| entro 7 giorni | +297 | -777 | 26.779 | +412 (+1,5%) | 27.000 / 26.800 | 27.000, 27.500, 27.150 |
| 0DTE 1/12 | +205 | -485 | 26.843 | +347 (+1,3%) | 27.500 / 27.100 | 27.000, 27.500, 27.100 |

- Convenzione A = dealer lunghi di call e corti di put (fornitori e ATAS). Convenzione B = dealer corti di tutto [GPP]. Il segno vero non si conosce.
- Scadenze e completezza (`scadenze`):
  - 1/12: OI 5.438 (la piu' pesante della settimana), 396 quotate su 480, mossa attesa 327 punti (ATM 43,5%).
  - 2/12: OI 2.681, 377 su 462, GEX A +45, zero 26.823. 3/12: OI 1.623, 275 su 480.
  - 4/12, 7/12, 8/12, 9/12, 10/12, 14/12: sotto l'8% quotato. 11/12: OI 1.926, 43 su 350, **OI instabile**. Saltate 15/12 e 16/12.
  - **18/12 trimestrale: OI 14.779 (la piu' pesante in assoluto), GEX A -57, zero 27.838, quotate 33 su 468.**
  - `oi_cambiato`: nullo (nessun calcolo precedente oggi).
- Strike pesanti (GEX netta A): 26.000 -39 (OI put 1.826); 27.500 +28 (233 call scambiate); 27.000 +28 (200 put scambiate); 26.500 -22; 27.300 +21; 27.350 +20; 27.600 +15 (221 call); 27.150 +15; 26.800 -14; 27.475 +13.
- **Scala** (`in-breve.gamma.scala`): in A 441 future per 1% (272 punti), **0,07%** del volume medio di cassa (603.975 contratti, 20 sedute). In B 1.905 future, **0,32%**.
- Realizzata del future (bridge, log a 5 minuti, 276x252): 18,6% (4 ore), 25,5% (24 ore), 23,6% (48 ore).

**ES, X-Ray** (OptionsDepth su SPX). Unita' del fornitore: conta il segno.

| misura | valore |
|---|---|
| gamma allo spot (SPX 7.363, profilo delle 15:02) | **-142,3**: acceleratore |
| profilo letto | SPX 7.068-7.670,5: negativo su tutto il tratto, nessun freno |
| zeri osservati oggi | SPX 7.544 e 7.549 (+2,5% dalla chiusura di ieri) |
| acceleratore piu' forte oggi | SPX 7.383 (-142,8), circa 20 punti sopra la chiusura |
| outlook per il 2/12 | nessuno zero; picchi negativi a SPX 7.275,5 (-188) e 7.473 (-154) |
| GEX market maker, prossima scadenza 2/12 (15:16) | +1,3 (entro 1%: +3,4); quasi nulla |
| GEX market maker, opex 18/12 (15:04) | -2,6 (entro 1%: **-13,4**); 7.250 +18,7, 7.300 -15,4, 7.600 -10,2 |
| GEX 0DTE di oggi | **non disponibile** (famiglia di ieri) |
| DEX accumulato oggi, tutte le scadenze | firm +347; broker +15; clienti pro -7; retail fermo a ieri |
| DEX accumulato oggi, 0DTE | retail -517 (+120 negli ultimi 30 minuti); broker +101; firm +13 |

**Volatilita'** (`1-macro.md`): VIX 20,9 (oggi 15:03, da 31 il 25/11); VXN 33,3 (27/11). Realizzata di ES: non nei dati.

**Le settimane** (rapporti del 18/11, 24/11, 27/11):

| data | NQ GEX A tutte | zero A | NQ dallo zero | muri A tutte | ES X-Ray gamma al prezzo |
|---|---|---|---|---|---|
| 18/11 | -240 | 27.764 | circa -2,0% | 27.500 / 27.500 (mensile 28.000) | -181, nessun flip |
| 24/11 | -439 (GEX viva) | 27.754 | circa -500 punti | call 27.000 | negativa, nessun flip |
| 27/11 | +189 | 26.181 | +1,7% | 27.000 / 27.000 | -298, nessun flip |
| 1/12 | +240 | 26.907 | +1,0% | 27.500 / 26.000 | -142, flip a SPX 7.544 |

## Cosa Dicono Per NQ

**Il lungo periodo.** Tre fatti in fila.
- Fra il 18 e il 24/11 lo zero stava fermo intorno a 27.750, e NQ scendeva sotto: acceleratore. Il 25/11 la GEX viva era -818, senza zero, con NQ a 25.148.
- Fra il 24 e il 27/11 lo zero e' crollato di 1.570 punti, perche' la mensile del 20/11 (GEX A -130) e' uscita, e il prezzo e' risalito: freno.
- Fra il 27/11 e oggi il prezzo e' salito di circa 566 punti, ma lo zero di 726. Il margine e' sceso da +1,7% a +1,0%.

**Osservazione**: e' uscita la fine mese del 30/11 (OI 19.165, GEX A -18, zero 26.797), e le opzioni nuove sono state aperte piu' in alto. Lo zero "segue" il prezzo: e' un effetto di composizione delle scadenze, non una prova di cosa fara' il prezzo.

**Cosa vuol dire ora che il prezzo e' risalito.** Il modello A dice freno su tutti gli orizzonti, senza segnali opposti. Un regime dice **quanto, non dove**: con dealer lunghi di gamma le coperture vanno contro il movimento (`le-opzioni-in-atas.md`, "La GEX calcolata da noi"). Due riserve. La trimestrale del 18/12, la piu' pesante, da sola accelera, ma e' quotata al 7%: il totale e lo zero di "tutte" ne dipendono. E la scala e' piccola: 0,07% del volume di cassa in A, 0,32% in B.

**La convenzione B** [GPP]: se i dealer fossero corti di tutto, la GEX sarebbe negativa ovunque (-1.036). La copertura peserebbe di piu' a 27.500, 26.500 e 27.000; per lo 0DTE a 27.000, 27.500 e 27.100. Con A e' freno, con B acceleratore.

**La mossa attesa.** Lo 0DTE prezza 327 punti fino alla chiusura (ATM 43,5%), contro una realizzata di 18,6% nelle ultime 4 ore. Le opzioni di oggi prezzano piu' movimento di quello visto in mattinata, e dentro c'e' il dato delle 16:00.

**ES con X-Ray** (stima di un fornitore, su SPX, non provata). Acceleratore su tutto il profilo letto, come da tre settimane; il primo zero e' a +2,5%. Il numero allo spot (-142) e' piu' piccolo del 27/11 (-298), ma sono unita' del fornitore e lo spot e' di ieri. Sull'opex del 18/12, vicino al prezzo, il segno e' passato da +21 (27/11) a -13 entro l'1%. DEX (un flusso, non una posizione): dalle 10:00 italiane le firm hanno comprato delta su tutte le scadenze; sullo 0DTE il retail ne ha venduto, ma nell'ultima mezz'ora ne ricompra. E' un conto di pre-apertura.

**NQ ed ES letti insieme.**
- **I regimi divergono**, per il secondo rapporto di fila: NQ freno (A, segno supposto, +1,0% sopra lo zero); ES acceleratore (X-Ray, segno stimato, zero a +2,5%). Il 18 e il 24/11 concordavano sull'acceleratore.
- **Concorda la trimestrale del 18/12**: acceleratore su NQ (A -57, zero sopra il prezzo) e vicino al prezzo su ES (-13,4 entro 1%).
- In B anche NQ sarebbe acceleratore: la divergenza dipende dal segno supposto, e quello stimato su ES pende verso B.
- Lo 0DTE non si confronta (manca quello di ES). I flussi neppure: la GEX viva di NQ e' ferma al 27/11.
- Volatilita': VXN-VIX circa 12 punti (VXN del 27/11). Tutti e due salgono dello 0,39% dalla chiusura di ieri (15:18).
- **Chi guida**: nessuno, per prova. Il legame misurato fra indici e' comune e contemporaneo (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`, La Sintesi).

**I paper, come ipotesi.**
- [BB]: con gamma dei dealer alta il giorno prima, il giorno dopo e' piu' calmo. Su NQ, in A, la gamma e' positiva da due rapporti; il segno e' assunto.
- [BDLM]: il momento dell'ultima mezz'ora sui future S&P c'e' solo con gamma netta negativa. Oggi ES, nella stima, e' negativo; NQ in A positivo.
- [GJ]: pinning sugli strike nei venerdi' di scadenza; oggi e' martedi', non si applica.
- Ipotesi D: su 42 sedute di ES il regime delle 9:35 non ha allargato la giornata. La frase "con l'acceleratore i livelli si rompono" resta un'ipotesi.

## Le Quattro Domande

- **Regime**: non calcolato dal collettore ("server senza /api/quattro-domande"). Dalla GEX: NQ freno su tutti gli orizzonti (A); ES acceleratore (X-Ray). Esito: ipotesi D, nessun allargamento su 42 sedute di ES.
- **Meteo, implicita meno realizzata**: NQ, VXN 33,3 (27/11) meno 23,6 (48 ore) = **+9,7**, sopra +2: l'assicurazione e' cara, con un VXN vecchio di due sedute. ES: realizzata non nei dati, non calcolabile.
- **Muri sul bordo del valore**: NQ 27.150 (strike pesante, +15 A, e POC del composito a 20 sedute) a 24 punti dal VAH di cassa di ieri (27.126), con il freno. Il muro put 0DTE 27.100 e' a 31 punti dal VAL della notte (27.069): fuori soglia. ES: non valutabile senza conversione. Ipotesi E, non provata.
- **Grilletto**: non calcolato (lacuna del collettore).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| 27.838 NQ | zero della trimestrale 18/12 (quotata al 7%) | sopra, anche la scadenza piu' pesante passa a freno |
| 27.500 NQ | muro call di tutte e dello 0DTE; peso B; strike +28 | posizionamento: dove pesa di piu' la copertura sopra (+309) |
| 27.300-27.350 NQ | strike pesanti (+21, +20); 27.350 a 13 punti dal POC London (27.337) | posizionamento, gia' confluenza con COT e valore |
| 27.150 NQ | strike +15, POC composito 20 sedute, vicino al VAH di ieri | muro sul bordo del valore, con il freno (ipotesi E) |
| 27.100 NQ | muro put 0DTE | il muro piu' vicino sotto (-91) |
| 27.000 NQ | muro della settimana; strike +28; peso B | posizionamento (-191) |
| 26.907 NQ | zero di tutte le scadenze | invalidazione del freno |
| 26.000 NQ | muro put di tutte (OI put 1.826) | posizionamento delle put, lontano (-1.191) |
| SPX 7.383 / 7.544 | acceleratore piu' forte / primo zero di X-Ray | in prezzi di ES non convertiti oggi |
| oggi 16:00 | ISM manifattura e JOLTS | il dato arriva con regimi opposti sui due indici |
| oggi 22:00 | chiusura e scadenza 0DTE | fine delle coperture di giornata |
| 18/12 | trimestrale NQ ed ES | la scadenza che oggi accelera su tutti e due |

Nessun paper prova questi livelli come supporti o resistenze. Gli strike di SPX non si convertono in NQ.

## Cosa Non Sappiamo

- Il segno dei dealer su NQ e' supposto (A); su ES e' stimato da un fornitore con metodo non pubblicato.
- La trimestrale di NQ e' quotata al 7%: totale e zero di "tutte" sono fragili.
- I nodi sul workspace Skylit (indicatore di gamma su NQ ed ES) **non sono verificati**: nessuna foto e nessuna lettura delle impostazioni. Non si nomina nessun nodo visibile.
- lacuna del collettore: `in_prezzi_di_es` nullo (nessuna base ES-SPX di oggi); famiglia 0DTE di X-Ray ferma al 30/11 e pressione 0DTE al 18/11; DEX retail (tutte) e clienti pro (0DTE) fermi a ieri.
- lacuna del collettore: `quattro_domande` di NQ ed ES vuote; scalini assenti (server 8790 in avvio).
- lacuna del collettore: GEX viva di NQ ferma al 27/11 (13:04 New York); VIX e VXN ricostruiti fermi al 17-18/11; VXN ufficiale del 27/11; realizzata di ES assente.
- lacuna del collettore: `oi_cambiato` nullo.

## Per Il Quadro

1. **Lungo periodo**: NQ freno (A) per il secondo rapporto, ma lo zero e' salito di 726 punti in due sedute e il margine e' +1,0%. ES acceleratore (X-Ray) da tre settimane. Da leggere con la macro: VIX da 31 a 20,9, credito e dollaro ancora tesi.
2. **Strike pesanti da confrontare con COT e valore**: NQ 27.150 (POC composito, POC COT del 10/11 a 27.160), 27.300-27.350 (VAH cassa 6/11, VAL settimana COT 17/11), 27.600 (VAL cassa 10/11 e COT), 27.500, 27.000, 26.000.
3. **Muri sul bordo del valore, con il regime**: NQ 27.150 vicino al VAH di ieri (27.126), con il freno. Ipotesi E, non provata. ES non valutabile.
4. **Lo zero di NQ, 26.907**, a 37 punti dal VAL di cassa del 30/11 (26.944) e dentro la confluenza 26.900-26.910: sotto, tutti gli orizzonti tornano acceleratore. La scala resta piccola (0,07-0,32%).
