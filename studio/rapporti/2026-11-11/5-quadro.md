# Fase 5 · Il Quadro · mercoledi' 11 novembre 2026, prima della cassa · NQZ6 ed ESZ6 insieme

**Stato**: parziale. La catena delle opzioni di NQ e' senza dicembre (12 scadenze vuote) e la GEX viva di NQ e' ferma alle 18:17 di ieri: il regime NQ delle "quattro domande" e di `confluenze.json` non vale. X-Ray in prezzi di ES ha il flip vuoto. Manca la tab 4 Range su tutti e due; il pannello di ES non ha livelli; i livelli "cash" del pannello di NQ usano la finestra 13:30Z e qui non si usano. La cassa non e' ancora aperta.
**Dati**: i quattro rapporti di oggi, tutti nuovi: `1-macro.md` (macro alle 15:08), `2-cot.md` (report CFTC del 3/11, pubblicato il 6/11, 8 giorni), `3-gamma.md` (parziale: `gex.py` 15:08, X-Ray 15:08 con lo spot SPX fermo alla chiusura), `4-orderflow.md` (parziale, pannello 15:08). Raccolta finita alle 15:10 ora italiana, nessun errore (`dati/raccolta.json`). Ho controllato `dati/confluenze.json` (soglia 15 punti), `dati-ES/confluenze.json` (soglia 4) e `dati/in-breve.json` (`gamma.strike_pesanti`). Il quadro di ieri: `../2026-11-10/5-quadro.md`.
**Prezzi di riferimento**: **NQZ6 28.369,25, ESZ6 7.617 alle 15:08** (pannello). Bridge M1 di NQ alle 15:10: 28.356.

**In una riga**: dopo il CPI caldo di ieri, la notte ha riportato NQ ed ES (NQ circa il doppio) sul valore del 3/11 e sul bordo basso del valore delle ultime venti casse; prima della cassa sono in rotazione, il nastro e' quasi fermo, e le opzioni dei due indici danno regimi opposti, con quello di NQ letto su una catena monca.

## In Parole Semplici

**Il punto**: ieri l'inflazione e' uscita piu' alta del previsto e la cassa ha chiuso in basso. Stanotte NQ ed ES sono risaliti insieme, NQ circa il doppio, spinto da una notizia sull'intelligenza artificiale. Tutti e due sono tornati ai prezzi della settimana del 3 novembre, proprio sul bordo basso della fascia delle ultime quattro settimane. Prima della cassa vanno avanti e indietro: dove si sta e' chiaro, il verso no.

**Dal piu' ampio al piu' vicino**

1. **Il mondo**: il rialzo dei tassi a dicembre e' dato per certo, e un rialzo doppio e' salito a una possibilita' su dieci; dollaro al massimo di un anno, ma la paura scende (VIX 18).
   → I tassi pesano allo stesso modo su NQ ed ES; oggi a separarli e' il settore AI, che spinge NQ, non la macro.
2. **Le posizioni** (fotografia di martedi' 3): sul Nasdaq gli speculatori sono carichi al rialzo, sull'S&P al ribasso; le banche vendono su tutti e due.
   → Adesso NQ ed ES sono tornati sul prezzo di quel martedi': chi ha preso posizione quella settimana e' circa in pari su tutti e due.
3. **Le opzioni**: su NQ chi vende le opzioni (segno supposto) frenerebbe i movimenti; su ES, per la stima di un fornitore, li asseconderebbe.
   → Divergono, ma su NQ manca la scadenza piu' grande e il freno viene quasi tutto dalle opzioni di oggi. Dicono quanto si muove, non dove.
4. **Le settimane**: tutti e due sono sul bordo basso della fascia delle ultime venti casse, NQ 14 punti sotto, ES 7 sopra; sui mesi restano a sconto.
   → E' lo stesso punto della struttura sui due. ES e' quasi rientrato nel valore lungo, NQ no (circa 630 punti sotto).
5. **I giorni**: ieri la fascia di cassa e' scesa su tutti e due; stanotte il prezzo l'ha lasciata sotto e ha superato il massimo di ieri.
   → L'ha superato solo la notte. Se viene accettato lo dice la cassa.
6. **Adesso** (15:08): tutti e due vanno avanti e indietro con il nastro lento. Nell'ultima ora su NQ prevalgono gli acquisti aggressivi; su ES le vendite aggressive, che pero' non fanno scendere il prezzo.
   → Nel movimento guida NQ; nell'ultima ora i flussi si separano. Nessun segnale.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.383-28.406 · ES circa 7.609-7.620 | bordo basso delle venti casse, bordo alto e massimo della notte; su NQ anche lo strike 28.400, pieno di call | restarci sopra in cassa con scambi vuol dire che il recupero viene accettato |
| NQ circa 28.296-28.325 · ES circa 7.589-7.600 | la fascia del 3 novembre (il giorno del rapporto sulle posizioni); su NQ due strike con molte call | il fondo del blocco ritrovato. Su ES ci sta anche il massimo di ieri (7.598,75) |
| NQ circa 28.095-28.109 | il massimo di ieri e il bordo alto di lunedi', con lo strike 28.100 | tornarci sotto in cassa vuol dire che la notte non e' stata accettata |
| ES circa 7.687 | il punto di svolta delle opzioni stimato dal fornitore, convertito "circa" | sopra, per la stima, ES passerebbe a "freno", come NQ |

**Quando**: 15:30 apre la cassa (le opzioni di ES si rileggono con il prezzo vero) · 22:00 chiude e scadono le opzioni di oggi · giovedi' 14:30 sussidi · venerdi' 14:30 prezzi alla produzione, 21:30 il nuovo rapporto sulle posizioni.
**Cambia idea se**: in cassa NQ ed ES costruiscono scambi sotto il massimo di ieri (NQ sotto 28.095, ES sotto 7.598,75); NQ ed ES si separano, uno sopra il bordo delle venti casse e l'altro sotto; la catena di NQ torna completa e il segno cambia; ES sale sopra circa 7.687.
**Quanto e' provato**: prezzi, volumi, posizioni e tassi sono misurati. Cosa fanno i venditori di opzioni e' un modello: supposto su NQ, stimato da un fornitore su ES, e oggi su NQ letto senza dicembre. Che i bordi tengano, e che la notizia AI spieghi il divario, sono osservazioni: nessuno studio lo prova su NQ o ES.

**Le parole**: **cassa** = la seduta di Wall Street, 15:30-22:00 italiane; **fascia / valore** = dove passa il 70% degli scambi; **a sconto** = sotto il valore dei mesi; **freno / acceleratore** = chi vende le opzioni contrasta / insegue il prezzo; **punto di svolta** = dove si passa dall'uno all'altro; **strike** = il prezzo di esercizio di un'opzione; **acquisti / vendite aggressive** = ordini a mercato, che prendono il prezzo; **speculatori / banche** = i fondi che scommettono e chi fa mercato, nel rapporto settimanale della CFTC.

## Cosa E' Cambiato Dal Quadro Di Ieri (16:17)

- **Il prezzo**: NQ 27.970,25 → 28.369,25 (+399); ES 7.551 → 7.617 (+66). Dopo il quadro la cassa e' scesa ancora: minimi alle 18 NQ 27.516, ES 7.493 (fase 1).
- **Il valore di ieri, chiuso**: NQ 27.613-27.861, POC 27.800 (alle 16:17 era 27.792-28.090); ES 7.503,5-7.538, POC 7.518. Shift giu' su tutti e due (fase 4).
- **Il CPI ora e' noto**: 0,35% m/m, core 0,30% (attese 0,3 e 0,2; FRED). Il mezzo punto a dicembre da 4,5% a 11,4% (Polymarket); 2 anni +17 pb a 4,73% (fase 1).
- **La gamma di NQ**: zero di tutte da 28.170,4 a 27.737,8; tutte da -218,3 a +579,6; regime da segnali opposti a freno ovunque. Ma la catena ha perso dicembre (ieri, da solo, -289,1): il cambio non si separa dal prezzo salito (fase 3).
- **X-Ray**: gamma al prezzo da -163,9 a -178,9; flip su ES da circa 7.676 a circa 7.687. Il segno non cambia (fase 3).
- **Chi e' il piu' debole**: ieri alle 16:17 ES nella struttura. Oggi NQ guida il movimento, ma resta sotto il bordo delle venti casse e ES sopra.

**I "cambia idea se" di ieri, uno per uno**

| condizione del 10/11 16:17 | esito alle 15:08 dell'11/11 |
|---|---|
| NQ accetta sopra circa 28.100 o sotto 27.792 e ci costruisce scambi | **avverata, tutte e due**: la cassa ha chiuso con il valore in 27.613-27.861 (sotto); la notte ha costruito valore in 28.169-28.397 (sopra). La bilancia con lunedi' e' finita |
| ES torna a costruire dentro 7.541,75-7.600 | **non in cassa** (VAH 7.538); **di notte si', e oltre**: valore 7.589-7.619. La divergenza sul valore e' sparita, perche' anche NQ ha chiuso con lo shift giu' |
| NQ sotto 27.929 (tutto acceleratore) o sopra 28.170 (freno) | **avverata la seconda, con riserva**: NQ 28.356, `gex.py` dice freno ovunque, ma senza dicembre |
| ES sopra circa 7.676 (freno per il fornitore) | **no**: ES 7.617, X-Ray acceleratore, flip ora circa 7.687 |
| il delta di cassa che gira (NQ positivo mentre sale, ES negativo) | **non in cassa** (10/11: NQ -3.379, ES +8.983); **nella notte si'**: NQ +3.083 con il CVD che segue il prezzo, ES -1.215 nell'ultima ora |
| ES sotto 7.510 con NQ nel blocco (divergenza di verso) | **no**: tutti e due sotto insieme (27.516, 7.493) |
| venerdi' COT con meno rialzo sul Nasdaq | non ancora: 13/11 21:30 |

## Il Quadro In Cinque Righe

1. **Macro** (15:08; fase 1): CPI ottobre 0,35% m/m, core 0,30%, sopra attese. Rialzo FOMC 9/12 prezzato per +32,7 pb (future ZQ, 131% di un passo), +50 pb all'11,4% (Polymarket). 2 anni 4,73%, 10 anni 4,98% (10/11). DXY 102,77, 100° percentile a un anno. VIX 18,30 (14:53), VXN 28,57 (10/11), contango. Obbligazioni chiuse (Veterans Day).
2. **Posizionamento** (COT 3/11, 8 giorni; fase 2): Nasdaq NC netto +42.873 (90° pct a tre anni), piede dei venditori (skew -0,41); S&P NC -129.414, nessuno sopra soglia 0,30; Dealer TFF corti su tutti e due (Nasdaq z -1,84, pct netto 0,6). Dal POC del 3/11: NQ +55,75, ES +20.
3. **Gamma** (fase 3): NQ, convenzione A, `gex.py` 15:08, senza dicembre: tutte +579,6 M$ per 1%, zero 27.737,8; 0DTE +491,1 (85% del totale), zero 27.751,2; call e put wall 28.500; scala 1.022 future per 1% (0,19% della cassa). ES, X-Ray: gamma al prezzo -178,9, acceleratore; zeri circa 7.687 e 7.736 (SPX + base 22,15).
4. **Valore** (fase 4): sola cassa 90 a sconto (NQ circa 630 sotto il VAL 28.998, ES circa 35 sotto 7.652); cassa 20: NQ 14 sotto il VAL 28.383, ES 7 sopra 7.610. Notte NQ 28.169-28.397, POC 28.364; ES 7.589-7.619, POC 7.612,5. Vuoto di cassa NQ 28.095-28.296.
5. **Adesso** (15:08; fase 4): NQ 28.369,25, ES 7.617; CHOPPY (efficienza 0,03 e 0,09), velocita' proxy morta. Ultima ora NQ delta +403, ES -1.215 con il prezzo in 10 punti. Realizzata 4 ore 13,5 e 7,9.

## Gli Agganci, Uno Per Uno

| fase | aggancio | esito |
|---|---|---|
| 1 | Mezzo punto all'11%: il COT lo contiene? | **niente da dire con misura**: il COT si ferma al 3/11, prima del CPI |
| 1 | VXN circa uguale alla realizzata, VIX in contango: la gamma conferma una volatilita' che si comprime? | **in parte**: si comprime il prezzo (0DTE NQ 34,1% contro 44,5% di ieri per la stessa scadenza; VIX 19,46 → 18,30) e il movimento delle ultime 4 ore (13,5). Non il regime di ES (acceleratore) ne' i 20 giorni: implicita sotto la realizzata (ES -4,7, NQ circa -8) |
| 1 | La forza di NQ si vede nel delta anche in cassa? | **nella notte si'** (NQ CVD al 95% del range, prezzo al 94%; delta notte +3.083 e +3.910); **in cassa non ancora misurabile**. Nell'ultima ora i segni si separano (contraddizione 4) |
| 1 | Volumi di un giorno di festa | **niente da dire con misura**: nessun confronto del volume della notte con le notti normali (lacuna 12) |
| 2 | Posizionamento contro la macro | **niente da dire con misura**: report pre-CPI. Si nota solo che il lato affollato (rialzo NQ) sta su un indice che ha appena recuperato |
| 2 | Livelli del passo 6 contro muri e zeri | **NQ 28.314**: strike 28.300 e 28.325, **confermato**. **NQ 28.383-28.387**: strike 28.400 a 13-17, **confermato** (aggiunta del quadro). **NQ 27.800**: zero A a 49-62, fuori soglia. **ES 7.597, 7.609,25**: X-Ray non ha livelli entro 4 (il piu' vicino, circa 7.628, a 18). **ES 7.518**: circa 7.531-7.536 a 13-18, fuori. **NQ 30.775, ES 7.851,25**: niente |
| 2 | Forza relativa | **preso**: dal 3/11 pari (+0,24% e +0,27%), nella notte NQ circa il doppio; la correlazione NQ-ES non e' misurata (lacuna 11) |
| 3 | NQ 28.387-28.425, strike sul bordo | **confermata 28.383-28.406** (strike 28.400; VAH notte e London 28.397; VAH 3/11; VAL cassa 20; massimo notte 28.406,25). 28.425 sta a 28 dal VAH: fuori soglia. `confluenze.json` non porta lo strike 28.400 (lacuna 4) |
| 3 | NQ 28.296-28.325 | **confermata** (`stesso_dato` falso: gamma contro bridge). 28.500: niente entro 15 (VAL 4/11 28.558 a 58) |
| 3 | Regimi opposti NQ ed ES | **preso, non risolto**: contraddizione 2; da rileggere dopo le 15:30 |
| 3 | Volatilita' contro macro | **conferma**: fase 1 (VXN circa la realizzata a 24 ore) e fase 3 (implicita sotto la realizzata a 20 sedute) dicono che le opzioni non pagano un premio sul movimento; NQ fermo nelle ultime 4 ore lo vede anche la fase 4 |
| 4 | NQ 28.383-28.400: freno o acceleratore? | **non solido**: GEX viva di ieri (acceleratore, zero 28.140) non vale; `gex.py` freno A senza dicembre; in B acceleratore. Ipotesi E non provata |
| 4 | NQ 28.296-28.325 | **preso**: COT e order flow sono lo stesso dato del bridge; l'indipendente e' la gamma |
| 4 | ES 7.589-7.620 contro X-Ray | **niente da dire con misura**: nessun livello X-Ray entro 4 dal bordo. Sul flusso, X-Ray vede il retail vendere delta negli ultimi 30 minuti (-89,4) con l'ES fermo: su SPX, e nessun gruppo anticipa l'indice |
| 4 | COT e ritorno sul valore del 3/11 | **preso**: e' il fatto del giorno per tutti e due; COT e order flow lo leggono dallo stesso bridge |

## I Livelli Confermati

Entra un prezzo indicato da almeno due fasi entro `soglia_punti`: **15 punti su NQ, 4 su ES**. Le vicinanze vengono da `confluenze.json` (15:10), verificate contro i rapporti; le aggiunte del quadro sono segnate. COT, order flow e le ore della macro leggono lo stesso bridge: fra loro una vicinanza vale come una fonte sola. **Nessun livello e' validato come supporto o resistenza.** Distanze da NQ 28.369 ed ES 7.617 (15:08). I prezzi di ES di X-Ray sono SPX + base 22,15, "circa", con lo spot SPX fermo alla chiusura.

| strum. | prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|---|
| NQ | 28.383-28.406 | order flow, COT, gamma, macro | VAL cassa 20 (28.383), VAH 3/11 (28.387), VAH notte e London (28.397); strike 28.400 (+81,6; **aggiunto dal quadro**); massimo della notte 28.406,25 | il bordo dove la notte si e' fermata: accettarlo in cassa = rientrare nel valore delle venti casse. +14/+37 |
| NQ | 28.296-28.325 | order flow e COT, gamma | VAL e POC 3/11 (28.296, 28.314); strike 28.300 (+31,7) e 28.325 (+15,4) | il fondo del blocco ritrovato, la settimana del report. -44/-73 |
| NQ | 28.095-28.109 | order flow, COT, gamma | VAH 9/11 (28.095), massimo di ieri = muro alto del ping-pong (28.109); VAL della settimana del 3/11 (28.102); strike 28.100 (+11,0; **aggiunto dal quadro**) | rientrarci sotto in cassa = notte non accettata; sopra il vuoto di cassa 28.095-28.296. -260/-274 |
| NQ | 29.482-29.495 · 30.173-30.178 | COT, order flow | valori delle settimane dei report 3/11 e 20/10; sedute del 29, 26 e 14/10 | posizionamento, settimane. Oltre +1.100 |
| ES | 7.609,25-7.620 | order flow, COT, macro | VAH 3/11, POC 30/10, VAL cassa 20 (7.610), VAL settimana 3/11 (7.610,25), POC notte 7.612,5, massimo notte 7.620 | **una fonte sola** (`stesso_dato` vero): il bordo dove sta il prezzo. -8/+3 |
| ES | 7.589-7.600 | order flow, COT | VAL notte, VAL e POC 3/11, VAL 2/11 e 30/10, massimo di ieri 7.598,75, VAH 9/11 | **una fonte sola**: il fondo del blocco e il massimo di ieri insieme. -17/-28 |
| ES | circa 7.536-7.538 | gamma, order flow e COT | acceleratore piu' forte X-Ray (SPX 7.513,5); VAH del 10/11 (7.538), data del prossimo report | **aggiunto dal quadro, con riserva**: il bordo alto della fascia di ieri. Circa -80 |
| ES | 7.649,75-7.653,5 | COT, order flow | VAL settimana 27/10; VAL cassa 90 (7.652); VAL 23/10 | uscire dallo sconto sulla regola del live. +33/+36 |
| ES | circa 7.687-7.690 | gamma, order flow e COT | zero X-Ray (SPX 7.665,1); POC 22/10 e della settimana del 27/10 | **aggiunto dal quadro, con riserva**: sopra, per la stima, freno. +70 |
| ES | circa 7.733-7.736 | gamma, COT, order flow | secondo zero X-Ray (SPX 7.714,0); VAL settimana 20/10 (7.733), VAL 19/10 (7.734,75) | **aggiunto dal quadro, con riserva**. +116 |
| ES | 7.750-7.754 · 7.790,5-7.794,25 | COT, order flow | POC compositi 20 e 90 (7.754); VAH settimane 20/10 e 3/11 | posizionamento, settimane. +133/+177 |

**Non contate (`stesso_dato` o una fase sola)**: NQ 28.364 (POC notte e London, solo order flow); 27.738-27.751 (zero A, solo gamma, su catena monca; il POC del 10/11 27.800 sta a 49); 27.613-27.861 e 27.516 (valore e minimo di ieri: COT, order flow e macro dallo stesso bridge); i valori NQ di ottobre 29.584-29.883 ed ES 7.740-7.776. **Vicino al prezzo**: su NQ due zone da fonti indipendenti (28.383-28.406 e 28.296-28.325); su ES nessuna, solo il bridge.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

Il regime di `confluenze.json` di NQ (acceleratore al prezzo e sullo 0DTE) viene dalla GEX viva delle 18:17 di ieri: **non vale**. Vale la fase 3: **NQ freno supposto (A)** su tutte le scadenze lette, senza dicembre, 0DTE all'85%; in B acceleratore. **ES acceleratore** al prezzo e sullo 0DTE (X-Ray), come `dati-ES/confluenze.json`.

- **NQ 28.400** (strike +81,6, il secondo della catena) a 3 punti dal VAH della notte e della London, a 13 dal VAH del 3/11, a 17 dal VAL delle venti casse. E' l'unico muro su un bordo vicino. Regime supposto freno.
- **NQ 28.300 e 28.325** sul VAL e sul POC del 3/11: bordo basso del blocco. Regime supposto freno.
- **NQ 28.100** (+11,0, il decimo) sul VAH del 9/11 e sul massimo di ieri: un bordo, ma un muro piccolo.
- **NQ 28.500** (call e put wall): nessun bordo entro 15.
- **ES**: nessun muro nel file. L'acceleratore piu' forte (circa 7.536) sta sul VAH di ieri, circa 80 sotto il prezzo. Sul bordo 7.609-7.620 X-Ray non mette livelli.
- **Ipotesi del video, non provata**: col freno il muro tiene, con l'acceleratore si rompe ([il bias del giorno](../../../docs/research/metodo/il-bias-del-giorno.md), ipotesi D ed E). Sulle 42 sedute di ES con X-Ray il verso misurato e' l'opposto (0,55 contro 0,74 del movimento atteso, p 0,24). Il grilletto e' l'order flow, e qui non diventa un segnale.

## Le Contraddizioni

1. **Il regime di NQ.** `confluenze.json` e le quattro domande: acceleratore (GEX viva 18:17 di ieri, -768, zero 28.140). `gex.py` 15:08: freno, +579,6, zero 27.737,8, ma senza la trimestrale che ieri valeva -289,1. Convenzione B: acceleratore. Il segno vero non si conosce.
2. **NQ freno, ES acceleratore.** Puo' essere la convenzione (A supposta contro la stima di un fornitore), non il mercato. Non lo risolvo.
3. **Dove sta il valore lungo.** Tab 1 (barre di 24 ore): fair value per tutti e due. Sola cassa 90: discount per tutti e due. Cassa 20: NQ discount, ES fair value. Finestre diverse; la fase 4 usa la sola cassa (regola del live).
4. **L'ultima ora.** NQ delta +403 con massimi crescenti; ES delta -1.215, fascia del POC -1.328, un big trade netto -296, con il prezzo fermo in 7.610-7.620 e swing che si stringono. Assorbimento o coperture: il dato non distingue.
5. **Chi guida.** Fase 1: oggi NQ (+1,7% da mezzanotte, +1,94% sui future Yahoo), sul mese l'S&P largo. Fase 2: dal 3/11 pari in percentuale. Fase 4: +1,91% contro +0,96% dalla chiusura di cassa. Orizzonti e basi diversi; non li fondo.
6. **La volatilita'.** Fase 1: VXN circa uguale alla realizzata a 24 ore, contango. Fase 3: implicita sotto la realizzata a 20 sedute ("fase agitata") e 0DTE NQ sopra la realizzata a 4 ore. Finestre diverse.
7. **Il flusso di X-Ray.** Il retail ha comprato delta da inizio giornata (+544,9), ne vende negli ultimi 30 minuti (-89,4) e sullo 0DTE (-238,4). Su SPX; nessun gruppo anticipa l'indice.
8. **Legacy e TFF sul Nasdaq**: gli speculatori riducono (Legacy), gestori e fondi aggiungono (TFF). Tassonomie diverse.
9. **Il CPI annuo**: FRED 4,08% (base mancante), Polymarket 3,7% al 94,6%. **Le trimestrali**: la fonte non ne trova in 14 giorni, CNBC scrive di Nvidia "ahead of earnings".

## NQ Ed ES Insieme

**Dove si confermano**: il verso della notte (tutti e due su, delta positivo); il ritorno sul valore del 3/11; la posizione sul bordo basso delle venti casse (lo stesso punto della struttura, 14 sotto e 7 sopra); il massimo di ieri superato solo di notte; lo shift giu' della cassa di ieri; il ritmo (CHOPPY, nastro morto); le banche in vendita nel COT; la paura piu' alta su NQ (VXN circa 10 sopra il VIX) con le put care su tutti e due (skew 7,3 e 7,2).

**Dove no**: il regime delle opzioni (NQ freno supposto, ES acceleratore stimato); il delta dell'ultima ora (+403 e -1.215); gli swing H1 (NQ crescenti, ES che si stringono); gli speculatori nel COT; la distanza dal valore lungo (NQ 630 sotto, ES 35); l'ampiezza della notte (+1,9% contro +1,0%).

**Chi guida**: nel movimento NQ, per una notizia di settore. Nella struttura sono pari. Nessuno studio prova che una divergenza fra i due indichi il verso.

**Il passaggio di informazione fra le opzioni dei due indici e' un'ipotesi non provata.** La ricerca del 9/11 (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`, "La risposta breve") non trova paper secondo cui gamma, muri o zero di un indice spieghino l'altro; il legame fra indici che si vede e' comune e contemporaneo, la guida del prezzo si misura in secondi sui future liquidi (Le Coz e altri; Hasbrouck). Oggi il freno di NQ e l'acceleratore di ES stanno accanto; i prezzi non si convertono.

## Gli Orari Di Oggi

Italia e New York in ora solare: la cassa 09:30-16:00 di New York e' 15:30-22:00 italiane (14:30-21:00 UTC). Veterans Day: obbligazioni chiuse, borse aperte; gli orari CME non sono confermati alla fonte, ma NQ ed ES scambiano (fase 1).

| ora italiana | evento | cosa puo' cambiare del quadro |
|---|---|---|
| 15:30 | apre la cassa | parte il valore di oggi: si vede se la notte e' accettata; X-Ray rilegge lo spot vero e i suoi zeri |
| 21:30-22:00 | ultima mezz'ora | la finestra di BDLM (prosecuzione; sui future S&P solo con gamma negativa): ipotesi, non provata |
| 22:00 | chiude la cassa, scadono le opzioni di oggi | se ne va l'85% della GEX letta di NQ: il regime di NQ di domani e' da rifare |
| gio 12/11 14:30 | sussidi (attesa 194 mila) | evento medio |
| ven 13/11 14:30 · 21:30 | PPI (attesa 0,4%, core 0,3%) · COT con i dati del 10/11 | la seconda prova d'inflazione; il COT che vede il CPI supera la fase 2 |
| 20/11 · 9/12 20:00 | mensile SPX (X-Ray -32,2) · FOMC | regime di ES della mensile · la decisione prezzata |

## Cosa Smentirebbe Il Quadro

- In cassa NQ sotto 28.095 o ES sotto 7.598,75 con scambi costruiti: la notte non e' accettata e il ritorno sul 3/11 non vale.
- In cassa NQ ed ES costruiscono valore sopra 28.406 e 7.620: il bordo delle venti casse diventa il fondo, non il bordo.
- NQ ed ES si separano: uno sopra il bordo delle venti casse, l'altro sotto il fondo del blocco del 3/11.
- La catena di NQ torna completa con dicembre e il totale cambia segno; o NQ sotto 27.738 (acceleratore anche in A).
- X-Ray con gamma al prezzo positiva, o ES sopra circa 7.687: i regimi coincidono.
- Il PPI di venerdi' sopra l'attesa con il mezzo punto in salita; il VIX a 9 giorni sopra quello a 3 mesi.

## Cosa Non Sappiamo

- Il segno dei dealer: supposto su NQ (e oggi su una catena senza dicembre), stimato da OptionsDepth su ES con un metodo non pubblicato; l'OI e' di ieri.
- Il COT ha 8 giorni e non vede il CPI; nessuna soglia COT e' validata.
- La struttura della volatilita' di oggi (VIX9D, VIX3M, VXN fermi alla chiusura di ieri).
- Nessun livello e' provato come supporto o resistenza; l'ipotesi D e' smentita nel verso su ES, la E non e' provata.
- Il quadro e' un'istantanea delle 15:10, prima della cassa.

## Le Lacune Del Collettore

1. `gex-NQZ6.json`: dodici scadenze con zero quotate, compresa la trimestrale del 18/12 (ieri OI 69.999), e la 13/11 con 90 su 480 (fase 3).
2. La GEX viva di NQ e' delle 18:17 di ieri: da li' il regime di `quattro-domande-NQZ6.json` e di `confluenze.json`, che quindi non vale; meteo di NQ senza VXN (fasi 3 e 5).
3. `gamma.xray.in_prezzi_di_es`: `flip` vuoto, freno e acceleratore nulli, mentre `livelli` ha due zeri; `dati-ES/confluenze.json` non ha nessun livello di gamma. Il flusso dei firm e' del 10/11 ma la lista delle famiglie ferme e' vuota (fasi 3 e 5).
4. `dati/confluenze.json` non porta lo strike 28.400 (a 3 dal VAH della notte 28.397) ne' il 28.100 (a 5 dal VAH del 9/11), anche se tutti e due sono in `gamma.strike_pesanti`: li ha aggiunti il quadro (fase 5).
5. I livelli "cash" sul chart di NQ partono alle 13:30Z, un'ora prima della cassa d'inverno; il file delle regole dei livelli piu' recente scrive `"da": "13:30Z"` fisso. Anche "notte" ed "Europa" del chart non coincidono con il collettore e `pannello.json` non dichiara le finestre (fase 4).
6. La tab 4 Range non e' registrata nel bridge; `barre_range` vuoto su tutti e due (fase 4).
7. Il pannello di ES non ha livelli, CVD, livello in gioco ne' veti (fase 4).
8. Il composito di cassa "90" ha 49 sedute su NQ e 28 su ES, e non dice se le sedute prima del rollover sono aggiustate; `nodi_da_5_punti` di ES larghi 1 punto (fasi 2 e 4).
9. COT: manca `prima_del_rollover`; percentili a tre anni solo per l'ultimo report; manca lo z52 del livello del netto e l'ora di pubblicazione; manca il profilo della settimana 4-10/11; `oggi_notte` non dichiara la finestra (fase 2).
10. Macro: CPI annuo senza la base mancante dichiarata; ampiezza del Nasdaq-100 HTTP 403 (terzo giorno); VIX9D, VIX3M e VXN di oggi assenti; 2YY=F fermo al 13/10; trimestrali vuote mentre la stampa scrive di Nvidia "prima dei conti" (fase 1).
11. La correlazione NQ-ES non e' misurata (fasi 2 e 5).
12. Nessun confronto del volume della notte con le notti normali: l'effetto della festa non si misura (fase 5).

## Per Il Giro

Il blocco QUADRO e' in `docs/research/giornate/NQZ6-2026-11-11.md` ed `ESZ6-2026-11-11.md`, creati con la sezione 1. Stato. Il quadro si rifa dopo la prima ora di cassa (valore di oggi, X-Ray con lo spot vero), se NQ o ES escono dalla fascia 28.095-28.406 e 7.589-7.620 con scambi, dopo le 22:00 (scadono le opzioni di oggi) e venerdi' 13/11 dopo le 21:30.
