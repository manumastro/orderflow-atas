# Fase 3 · La Gamma · NQZ6 ed ESZ6 · 2026-11-17

**Stato**: parziale (le quattro domande del collettore mancano; la GEX viva di NQ nei dati e' di ieri).
**Dati**: `dati/` e `dati-ES/in-breve.json` (raccolta delle 15:09 italiane), `dati/macro.json` (15:03). GEX di NQZ6 da `gex.py`
delle 15:01, future 27.398,5 e M1 del bridge 27.400,25 alle 15:03, open interest (OI, opzioni aperte) di ieri. X-Ray
(OptionsDepth su SPX): lettore vivo, nessuna famiglia ferma, profilo delle 15:07; spento da ieri 18:10 alle 15:09; spot SPX
7.421,34 fermo alla chiusura fino alle 15:30. GEX viva di NQ: ultimo minuto del 16/11 alle 18:09, **non si legge come adesso**.

**In una riga**: su NQ e su ES chi vende le opzioni sembra dalla parte che accelera i movimenti; il peso e' piccolo, la paura e' su domani (Nvidia).

## In Parole Semplici

**Il punto**: su tutti e due gli indici i dealer (chi vende le opzioni e poi si copre sul future) sembrano nella posizione
che **insegue il prezzo** invece di frenarlo. Dice quanto puo' allargarsi la giornata, non dove va; e sui nostri dati non ha ancora retto.

**Dal piu' ampio al piu' vicino**

1. **La paura**: le opzioni che scadono domani costano molto piu' di quelle a fine mese; stasera dopo le 22:00 escono i conti di Nvidia.
   → Il mercato paga per un movimento grande nella notte e domani, piu' che per oggi.
2. **NQ, tutte le scadenze**: con la supposizione solita sul segno, i dealer accelerano; il punto dove frenerebbero e' lontano, circa il 7% sopra.
   → Nessun freno vicino; ma le scadenze lontane sono quotate male e quel punto e' incerto.
3. **NQ, oggi**: anche le opzioni che scadono stasera accelerano; il loro punto di cambio e' vicino, circa 135 punti sopra il prezzo.
   → Sopra circa 27.535 le opzioni di oggi cambierebbero comportamento, in teoria.
4. **ES, dalla stima di X-Ray**: la gamma e' negativa a ogni prezzo fra -4% e +3%; nessun punto di cambio oggi.
   → Su ES il segno e' stimato da un fornitore, non supposto, e dice la stessa cosa di NQ.
5. **Quanto pesa**: per un movimento dell'1% la copertura su NQ vale circa 700 future, contro mezzo milione scambiati al giorno.
   → E' una spinta piccola: conta come contesto, non come motore.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 27.600 NQ | lo strike delle opzioni di oggi con piu' call | e' il muro alto di oggi; nessuno studio lo prova come resistenza |
| circa 27.535 NQ | dove le opzioni di oggi passerebbero da acceleratore a freno | il regime di oggi cambierebbe, in teoria |
| circa 27.250-27.300 NQ | lo strike di oggi con piu' put, vicino al bordo basso del valore di ieri | un muro sul bordo del valore, con l'acceleratore: si guarda se tiene |
| circa 7.484 ES | dove X-Ray stima l'acceleratore piu' forte | la zona dove la copertura spinge di piu', secondo il fornitore |

**Quando**: 15:30 apre la cassa (X-Ray riparte con lo spot vero) · 22:00 scadono le opzioni di oggi · dopo le 22:00 Nvidia
**Cambia idea se**: X-Ray dopo le 15:30 mostra un punto di cambio vicino o una gamma positiva al prezzo; NQ sale sopra circa 27.535.
**Quanto e' provato**: il segno su NQ e' una supposizione, su ES una stima non pubblicata; nessun paper prova questi prezzi come supporti o resistenze; su 42 sedute di ES l'acceleratore del mattino non ha allargato la giornata.

**Le parole**: **dealer** = chi vende opzioni e si copre sul future; **gamma** = quanto cambia la copertura quando il prezzo si muove; **acceleratore** = dealer che comprano quando sale e vendono quando scende; **freno** = il contrario; **muro** = lo strike con piu' opzioni dello stesso tipo.

## I Fatti

**NQZ6, `gex.py`, 15:01 italiane, GEX in milioni di $ per 1%, prezzo 27.400 (bridge)**

| orizzonte | GEX A | GEX B | zero gamma A | distanza | call wall | put wall |
|---|---|---|---|---|---|---|
| tutte | -392 | -1.642 | 29.352 | +1.952 (+7,1%) | 28.000 | 28.000 |
| entro 7 giorni | -270 | -1.360 | 27.949 (e 28.765) | +549 (+2,0%) | 28.000 | 28.000 |
| 0DTE (scade oggi alle 22:00) | -63,6 | -606 | 27.535 | +135 (+0,5%) | 27.600 | 27.300 |

Peso B: 28.000, 27.500, 27.300 su tutte; 27.300, 27.500, 27.600 sullo 0DTE. **Strike pesanti** (GEX netta A): 28.000
(OI put 4.330, call 1.686; -71,3), 27.000 (-43,0), 27.250 (-34,5), 27.300 (-29,3), 27.600 (+25,2, l'unico positivo),
27.200 (-24,0), 27.100 (-19,2). Volume di oggi forte sulle put 27.100 (327) e 27.000 (316) e sulle call 28.000 (554).

| scadenza | OI | vol ATM | mossa attesa | quotate | OI stabile | GEX A |
|---|---|---|---|---|---|---|
| 17/11 (0DTE) | 6.710 | 53% | 410 punti | 478/480 | si' | -63,6 |
| 18/11 (dopo Nvidia) | 2.767 | 48% | 781 | 480/480 | si' | -41,3 |
| 19/11 | 2.297 | 45% | 978 | 478/480 | si' | -21,7 |
| 20/11 (la piu' pesante della settimana) | 9.734 | 42,8% | 1.112 | 480/480 | si' | -140,3 |
| 30/11 (fine mese) | 6.448 | 29% | 1.513 | **50/480** | no | -35,8 |
| 18/12 (trimestrale) | 10.199 | 26,2% | 2.095 | **62/428** | no | -88,0 |

Le altre lontane quotate a pezzi (da 15 su 378 a 53 su 348); saltate 02/12 e 07/12; `oi_cambiato` vuoto. **Scala** (`gamma.scala`,
volume medio di cassa 542.515 lotti, 20 sedute): A 716 future per 1% (274 punti), 0,13%; B 2.996, 0,55%.

**Volatilita'**: realizzata di NQ a 5 minuti 23,9% (4 ore), 27,5% (24), 27,9% (48); a 20 sedute NQ=F 34,6%, ES=F 22,2%
(`macro.json`). VXN 32,9 (chiusura 16/11), VIX 23,1 (Yahoo, 14:48 di oggi), VIX9D 23,2 e VIX3M 23,0 (16/11). Ricostruiti
dalla catena: VXN 30,9, VIX 21,2 (16/11 18:09). Cboe al 16/11 22:14: NDX IV30 28,4 e vol30 32,4.

**X-Ray, SPX, 15:07-15:08 italiane** (unita' di OptionsDepth: conta il segno)

| scadenza | netto market maker | entro 1% | strike piu' pesanti |
|---|---|---|---|
| 0DTE (22:00) | -7,1 (call -15,9, put +8,8) | -11,5 | 7.400 +10,3; 7.360 +7,1; 7.355 -5,5 |
| 18/11 | -1,4 | -0,8 | quasi vuota |
| opex 20/11 (15:30) | -47,6 (call +46,0, put -93,6) | -2,6 | 7.500 -43,6; 7.475 -19,4 |

Profilo: gamma allo spot -170,8, negativa su tutti i 201 strike da 7.146 a 7.646, nessuno zero; picco negativo 7.463,5;
flip di domani 7.637,3. In prezzi di ES (base 20,22, mediana del 16/11): ES 7.428,75, gamma al prezzo -161,9, nessun flip
oggi, acceleratore piu' forte 7.483,7, flip di domani 7.657,5. Delta scambiato da inizio giornata (flusso, non posizione),
tutte / 0DTE: retail +1.822 / -511; clienti pro -265 / +126; firm -433 / -80; broker +89 / +30. Pressione 0DTE 452,6 (503,5 mezz'ora prima; verso non dichiarato).

## Cosa Dicono Per NQ

**Il regime** ([le-opzioni-in-atas](../../../quant/metodo/le-opzioni-in-atas.md), "La GEX calcolata da noi"). In
convenzione A (dealer lunghi di call e corti di put, quella dei fornitori) la GEX e' negativa su tutti e tre gli
orizzonti e il prezzo sta sotto ogni zero gamma: **acceleratore**, senza segnali opposti. Lo zero di tutte (+7,1%) e'
vicino al bordo della griglia di +-8% e poggia su scadenze quotate al 10-15%: e' una **zona incerta**. Quello della
settimana (+2,0%) poggia su scadenze complete; quello dello 0DTE (+0,5%) e' il solo vicino. **Convenzione B** [GPP]:
dealer corti di tutto, la copertura peserebbe di piu' a 28.000, 27.500 e 27.300. Il segno vero su NQ non si conosce.

**X-Ray** (stima di un fornitore, su SPX, metodo non pubblicato, non provata). Fresco dalle 15:09, nessuna famiglia
ferma; ma fino alle 15:30 lo spot e' della chiusura e la gamma "allo spot" e' su un prezzo vecchio. Il segno stimato dei
market maker e' negativo su ogni scadenza e su tutto il profilo; il primo freno e' il flip di domani, circa +3%. Il peso
sta sull'opex del 20/11 (put 7.500); lo 0DTE e' debole e ha i soli strike positivi vicini (7.400, 7.360). X-Ray non
sposta i livelli di NQ e non si porta in prezzi di NQ.

**NQ ed ES insieme** (regimi, segni e tempi, mai livelli convertiti):
- **Regimi**: concordano, acceleratore; NQ per supposizione, ES per stima. La zona del freno sta a +2-3% su tutti e due
  (settimana di NQ +2,0%, flip di domani di SPX +3%); su NQ c'e' in piu' lo zero dello 0DTE a +0,5%. Lo 0DTE ha lo stesso segno e poco peso da tutte e due le parti.
- **Flussi**: non confrontabili oggi (la GEX viva di NQ e' di ieri). Su SPX, nel pre-mercato, il retail ha comprato
  delta su tutte e venduto sugli 0DTE, firm e clienti pro hanno venduto. Il flusso del retail e' quasi lo specchio del
  prezzo e **nessun gruppo anticipa l'indice** ([flusso per gruppo](../../../quant/paper/ricerche/2026-11-09-flusso-delle-opzioni-per-gruppo.md)).
- **Volatilita'**: VXN circa 10 punti sopra il VIX. Implicita meno realizzata (soglie +-2 convenzionali, non provate):
  ES +0,9 (23,1 contro 22,2), assicurazione al prezzo giusto; NQ -1,7 con l'ufficiale di ieri (32,9 contro 34,6), -3,7
  col ricostruito di ieri: NQ si e' mosso quanto o piu' di quanto le opzioni prezzano.
- **Chi guida**: non misurato. **Osservazione**: l'evento di stasera e' Nvidia, pesa di piu' sul Nasdaq, e la paura in
  piu' sta su NQ. Per la ricerca [opzioni fra indici](../../../quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md)
  nessun paper prova che la gamma di un indice spieghi l'altro: il legame e' comune e contemporaneo.

**La mossa attesa e la scala**. Lo 0DTE prezza circa 410 punti (1,5%) fino alle 22:00; il 18/11 781 fino a domani sera,
al 48% contro il 29% di fine mese: **il mercato paga per Nvidia**, che cade dentro il 18/11. Il 53% dello 0DTE non si
confronta col 48%: a poche ore dalla scadenza la volatilita' annua perde senso ([come-si-leggono](../../../quant/metodo/come-si-leggono-le-opzioni-dal-vivo.md),
i momenti della seduta). La realizzata recente (24-28%) sta sotto l'implicita delle scadenze vicine. 716 future NQ per
l'1% in A (0,13% del volume medio di cassa), 2.996 in B (0,55%): la gamma e' contesto, non una forza. Su ES la scala non
si fa: le unita' di X-Ray non sono dichiarate.

**Le quattro domande** (il collettore non le ha: risposte dai dati qui sopra, non dal server).
- **Regime**: acceleratore su NQ (tutte, settimana, 0DTE) e su ES (al prezzo, 0DTE, tutte). Ipotesi D, "con
  l'acceleratore la giornata si allarga": **non ha retto** su 42 sedute di ES (0,55 contro 0,74 del movimento atteso,
  p 0,24, verso opposto); la prova in avanti e' aperta e oggi e' una seduta da registrare.
- **Meteo**: implicita meno realizzata ES +0,9, NQ -1,7 (ufficiale di ieri); la paura e' sul breve (18/11).
- **Muri sul bordo del valore**: NQ 27.250 a 10 punti dal VAL di ieri 27.240, put wall 0DTE 27.300 a 23 dal VAL della
  notte 27.277, con l'acceleratore. Ipotesi E: un caso solo (3/11, ha tenuto in gamma negativa). ES: 7.483,7 sta a 11
  punti dal VAH di ieri 7.494,75, oltre la soglia di 6. **Grilletto**: e' l'order flow (fase 4).

**I paper, come ipotesi** ([opzioni-gamma-es](../../../quant/studi/opzioni-gamma-es/1-idea.md)). [BDLM]: il momento dell'ultima
mezz'ora sui future S&P c'e' nei giorni di gamma negativa (ipotesi B, si registra soltanto). [BB]: gamma bassa, giorno dopo
piu' mosso, segno assunto. [VAPG]: su SPX la gamma dei market maker e' di solito positiva; negativa ovunque e' il caso meno
comune. [GPP]: il segno e' fragile. Il 20/11 e' il terzo venerdi' [BTW, GJ]. Nessun paper prova zero gamma o muri.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.000 | call e put wall di tutte e della settimana, OI put 4.330 | posizionamento: lo strike piu' carico |
| NQ 27.949 | zero gamma A entro 7 giorni | sopra, la settimana passerebbe a freno, in teoria |
| NQ 27.600 | call wall 0DTE, unica GEX netta positiva | il muro alto di oggi |
| NQ 27.535 | zero gamma A dello 0DTE | invalidazione del regime di oggi: sopra, lo 0DTE frena, in teoria |
| NQ 27.250-27.300 | strike pesanti, put wall 0DTE, vicino al VAL di ieri 27.240 | muro sul bordo del valore, con l'acceleratore (ipotesi E) |
| ES 7.483,7 | acceleratore piu' forte di X-Ray (SPX 7.463,5 + base 20,22) | dove la copertura stimata spinge di piu' |
| ES 7.657,5 | flip di X-Ray per domani (SPX 7.637,3) | primo freno stimato, a circa +3% |
| 17/11 22:00, poi Nvidia | scadenza 0DTE NQ e SPX; conti di Nvidia | la scadenza del 18/11 diventa la vicina |
| 20/11 15:30 e 22:00 | opex mensile SPX (mattina), settimanale NQ (sera) | la scadenza piu' pesante della settimana su tutti e due |

Nessun paper prova questi livelli come supporti o resistenze.

## Cosa Non Sappiamo

- **Il segno**: su NQ supposto (A) o tutto corto (B), su ES stimato da OptionsDepth su SPX; niente e' provato su NQ.
  **L'OI e' di ieri**: gli 0DTE aperti e chiusi oggi non si vedono; il volume delle put 27.000-27.100 non dice chi.
- **Le scadenze lontane** sono quotate al 10-15%; **X-Ray** fino alle 15:30 ha lo spot della chiusura e la base del 16/11;
  **il VXN ufficiale** e' di ieri, il VIX di oggi.
- lacuna del collettore: le quattro domande (`quattro-domande-*.json`) raccolte alle 15:03 col server spento, non rifatte alle 15:09.
- lacuna del collettore: `opzioni-vive.json` delle 15:09 porta GEX viva di NQ e VIX e VXN ricostruiti del 16/11 alle 18:09.
- lacuna del collettore: la volatilita' a termine fra il 17/11 e il 18/11 (la mossa della sola notte di Nvidia).
- lacuna del collettore: flusso "a quest'ora" e "oltre il prezzo" (`/api/flusso`), copertura del delta accumulato; scalini in errore.

## Per Il Quadro

- **Strike pesanti contro COT e valore**: NQ 27.250-27.300 sul VAL di ieri (27.240) e della notte (27.277); 27.600 sul
  VAL del 10/11 e del report COT (27.613); 27.949 sul VAH della settimana COT (27.947) e sul POC del 9/11 (27.940).
- **Muri sul bordo del valore, col regime**: NQ 27.250-27.300 sul bordo basso, acceleratore (ipotesi E, un caso).
- **Regime comune**: acceleratore su NQ e su ES; va riletto dopo le 15:30 con X-Ray vivo.
- **Volatilita'**: VXN circa 10 punti sopra il VIX, NQ con implicita sotto la realizzata: coerente con la macro (Nvidia, chip)?
