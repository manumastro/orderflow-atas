# Fase 4 · L'Order Flow Delle Quattro Tab · 2026-11-11 (15:08)

**Stato**: parziale. La cassa apre alle 15:30, quindi oggi non c'e' ancora un valore di cassa. Manca la tab 4 (le barre range) su tutti e due. Il pannello di ES non ha livelli. I livelli "cash" del pannello di NQ partono ancora un'ora prima della cassa vera (vedi lacune).
**Dati**: `dati/` (NQZ6) e `dati-ES/` (ESZ6), raccolti l'11/11 alle 15:08-15:10 italiane (14:08-14:10 UTC, `raccolta.json`). Errori della raccolta: nessuno. Letti: `in-breve.json` (orderflow), `pannello.json` (14:08 UTC), `giro.txt` (NQ 15:10, ES 15:09), `sedute-*.json` (solo le sedute dal 30/10 al 3/11), `ore-ESZ6.json` (solo la volatilita'), `range-NQZ6.json` (vuoto). La GEX di NQ (`gex.py`) e' delle 15:07. La GEX viva di NQ e' ferma da 20 ore. Confronto con `../2026-11-10/4-orderflow.md` (ieri alle 16:17).

**In una riga**: stanotte tutti e due hanno lasciato sotto il valore di ieri e sono tornati ai prezzi del 2-3 novembre, sul bordo basso del valore degli ultimi venti giorni. NQ si e' mosso il doppio di ES. Prima della cassa l'indicatore misura su tutti e due un mercato che va avanti e indietro, con il nastro quasi fermo.

## In Parole Semplici

**Il punto**: stanotte NQ ed ES sono saliti insieme, NQ di circa l'1,9% ed ES di circa l'1%. Sono tornati alla fascia di prezzi della settimana del 2-3 novembre e li' si sono fermati. Prima della cassa il mercato e' lento e va avanti e indietro: una direzione da leggere ancora non c'e'.

**Dal piu' ampio al piu' vicino**

1. **I tre mesi**: tutti e due stanno sotto la fascia dove si e' scambiato di piu' nella sola cassa. NQ ne e' circa 630 punti sotto, ES circa 35.
   → il prezzo resta "a sconto" sul valore lungo. ES e' quasi rientrato, NQ no.
2. **Le ultime quattro settimane**: tutti e due sono arrivati proprio sul bordo basso del valore degli ultimi venti giorni. NQ e' 14 punti sotto, ES 7 sopra.
   → e' il punto dove il recupero incontra il valore recente. Se lo accetta o no lo dira' la cassa.
3. **I giorni**: ieri il valore e' sceso su tutti e due. Stanotte il prezzo lo ha lasciato sotto e ha superato il massimo di ieri (NQ 28.109, ES 7.598,75).
   → il massimo di ieri si considera superato solo se una giornata chiude oltre. Finora l'ha superato solo la notte.
4. **Adesso**: l'indicatore misura su tutti e due un mercato "choppy" (avanti e indietro) con il nastro quasi fermo. NQ sta sul prezzo piu' scambiato della notte. Su ES, nell'ultima ora, le vendite aggressive non hanno fatto scendere il prezzo.
   → in un mercato fermo contano i bordi, non il centro. Nessun segnale.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.383-28.397 · ES circa 7.609-7.620 | bordo basso del valore dei venti giorni e bordo alto della notte | restarci sopra in cassa vuol dire che il recupero viene accettato |
| NQ circa 28.296-28.314 · ES circa 7.590-7.597 | fascia e prezzo piu' scambiato del 3 novembre | il primo appoggio sotto il prezzo, dentro la notte |
| NQ circa 28.095-28.296 | tratto dove nessuna cassa recente ha costruito valore | in teoria si attraversa in fretta |
| NQ 28.095-28.109 · ES 7.598,75-7.600 | massimo e bordo alto del valore di lunedi' e di ieri | tornarci sotto in cassa vuol dire che la notte non e' stata accettata |

**Quando**: 15:30 apertura della cassa · 22:00 chiusura e scadenza delle opzioni del giorno · 12/11 14:30 sussidi di disoccupazione · 13/11 14:30 PPI (alto)
**Cambia idea se**: in cassa il prezzo torna sotto il massimo di ieri e ci costruisce volume (NQ sotto 28.095, ES sotto 7.598,75). Oppure NQ ed ES si separano, uno sopra il bordo dei venti giorni e l'altro sotto.
**Quanto e' provato**: valore, regime e velocita' li misurano l'indicatore e il collettore. Che i bordi tengano e che i vuoti si attraversino in fretta e' la lettura del live di Fabio, non provata su NQ. Gli scalini sono smentiti come previsione su NQ 2017-2024.

**Le parole**: **valore** = la fascia dove si e' scambiata la maggior parte del volume (bordo basso VAL, bordo alto VAH); **POC** = il prezzo piu' scambiato; **sconto (discount)** = sotto il valore di lungo periodo; **delta** = acquisti aggressivi meno vendite aggressive; **CVD** = il delta sommato nel tempo; **choppy** = prezzo che va avanti e indietro senza andare lontano; **ping-pong** = i due estremi dell'ultima giornata che non e' uscita da quella prima.

## I Fatti

**Tab 1, composito** (`in-breve.json` orderflow, `giro.txt`; prezzo del pannello alle 15:08).

| | NQZ6 | ESZ6 |
|---|---|---|
| prezzo; dalla chiusura di cassa di ieri | 28.369,25; **+532,75 (+1,91%)** | 7.617; **+72,5 (+0,96%)** |
| tab 1: 90 barre Daily di 24 ore dall'8/7, grezzo | 28.095-30.260, POC 29.517,5: fair value | 7.610-7.860, POC 7.767,5: fair value |
| lo stesso, aggiustato al rollover (prima dell'11/9) | +299,25: 28.065-30.290, POC 29.817,5: fair value | +67,75: 7.650-7.860, POC 7.762,5: discount |
| **sola cassa "90"** (la regola del live) | **49 sedute** dal 3/9 (6 prima del rollover): 28.998-31.232, POC 29.735: **discount** | **28 sedute** dal 2/10: 7.652-7.869,25, POC 7.754: **discount** |
| sola cassa, 20 sedute dal 14/10 | 28.383-30.660, POC 29.840: discount, **14 sotto il VAL** | 7.610-7.811,25, POC 7.754: fair value, **7 sopra il VAL** |
| scalini mese / settimana / giorno | pausa (ottobre: massimo visitato, non accettato) / giu' (2-6/11) / pausa (10/11 dentro il 9/11): misti | uguali, misti; per ES ottobre ha anche il minimo visitato e non accettato |
| ping-pong del giornaliero | dal 10/11, 1 giornata: 27.516-28.109 | dal 10/11, 1 giornata: 7.493-7.598,75 |

**Tab 2, settimana**: il valore di cassa (15:30-22:00 italiane) di ogni seduta chiusa (`sedute-*.json`, `ultime_5_sedute`). Lo shift e' alla lettera del live: VAL **e** VAH.

| seduta | NQ VAL-VAH, POC | ES VAL-VAH, POC | shift NQ / ES | chiude NQ / ES |
|---|---|---|---|---|
| ven 30/10 | 28.446-28.857, 28.778 | 7.597,75-7.669,5, 7.610 | giu' / giu', staccati | dentro / dentro |
| lun 2/11 | 28.340-28.891, 28.695 | 7.596-7.674, 7.657 | nessuno / nessuno | sotto / sotto |
| mar 3/11 | 28.296-28.387, 28.314 | 7.589,75-7.609,25, 7.597 | giu' / giu' | dentro / dentro |
| mer 4/11 | 28.558-28.785, 28.632 | 7.715,5-7.741,75, 7.729,25 | su / su, staccati | dentro / dentro |
| gio 5/11 | 26.829-27.361, 26.900 | 7.388,25-7.537,75, 7.406 | giu' / giu', staccati | sotto / sotto |
| ven 6/11 | 27.113-27.306, 27.175 | 7.415,75-7.454,5, 7.426 | nessuno / nessuno | sotto / sotto |
| lun 9/11 | 27.800-28.095, 27.940 | 7.541,75-7.600, 7.569,5 | su / su, staccati | dentro / dentro |
| **mar 10/11** | **27.613-27.861, 27.800**; delta -3.379 | **7.503,5-7.538, 7.518**; delta +8.983 | **giu' / giu'** (ES staccato) | dentro / **sopra** |

Il 10/11 chiuso e' piu' basso di quello che vedeva il rapporto di ieri alle 16:17 (NQ 27.792-28.090, ES 7.515,75-7.551,5). Rispetto a lunedi' (differenze fra i due numeri): NQ VAL -187 e VAH -234; ES VAL -38,25 e VAH -62.

**Tab 3, la notte** (`oggi_notte`: dalle 18:00 di New York, 00:00 italiane, fino alla raccolta; `pannello.json`; `giro.txt`).

| | NQZ6 | ESZ6 |
|---|---|---|
| apertura / massimo / minimo / ultimo | 27.899,5 / 28.406,25 / 27.847,75 / 28.368,75 | 7.554,25 / 7.620 / 7.547,5 / 7.617 |
| VAL-VAH, POC; delta | 28.169-28.397, POC 28.364; **+3.083 su 162.613** | 7.589-7.619, POC 7.612,5; **+3.910 su 238.718** |
| fasce da 10 sopra il 2% del volume | 28.340-28.390 (fino al 7,6%), 28.190-28.330 (2,1-4,1%), 28.160-28.170, 28.090-28.120; niente sotto 28.090 | 7.580-7.620 (14-25,7%), 7.560-7.580 (6,7-8,4%), 7.550-7.560 (2,8%) |
| London (pannello, riga VALORE) | 28.303-28.397, POC 28.364; prezzo dentro, sopra il POC | non stampato |
| CVD dalla chiusura di ieri (22:00 italiane, pannello) | +4.377 (+2,4%) su 180.163; CVD al 95% del suo range, prezzo al 94%: "i compratori sono seguiti" | non stampato |
| mezz'ore italiane, delta (`giro.txt`; l'ultima e' aperta) | 13:30 +163 · 14:00 +292 · 14:30 -91 · 15:00 -31 | 13:30 +231 · 14:00 -414 · 14:30 -272 · 15:00 -755 |
| nastro M1, barre chiuse 15 / 30 / 60 minuti | +95 / -138 / **+403 (+2,3%)** in 28.341,5-28.406,25 | -130 / -437 / **-1.215 (-3,3%)** in 7.610-7.620 |
| profilo della finestra dalle 22:00 (`giro.txt`) | fascia POC 28.350-28.400: 21,1%, delta +689 | fascia POC 7.610-7.620: 20,9%, **delta -1.328** |
| ultimi due swing H1 | massimi e minimi crescenti | massimi decrescenti, minimi crescenti |
| volatilita' realizzata 4 / 24 / 48 ore (log a 5 minuti, annua) | 13,5 / 28,3 / 25,1 | 7,9 / 17,1 / 14,9 |

**Il regime come lo misura l'indicatore** (`pannello.json`, 15:08 italiane, barra in formazione).

| | NQZ6 | ESZ6 |
|---|---|---|
| regime, finestra | **CHOPPY**, ultime 30 barre M1 14:39-15:08 | **CHOPPY**, stessa finestra |
| efficienza (netto su strada); rotture rientrate | 0,03 (10 su 317,75); 3 | 0,09 (4,25 su 46,5); 4 |
| velocita' (proxy, non la speed of tape) | morta: barra aperta 179 lotti, 14° percentile su 60; chiusa 15:07 212 lotti, 25° | morta: 305 lotti, 5°; chiusa 15:07 621 lotti, 61° |
| big trade in 10 barre | 0 da 60+ lotti | 1 da 243+ lotti, netto -296 |
| in gioco | POC Europa 28.364 (21,8%), +5,25 sopra, arrivato da sopra | nessun livello depositato |
| veti | 2: libro sottile; regime choppy | non stampati |

In `giro.txt`, due minuti dopo, l'efficienza e' 0,01 (NQ) e 0,08 (ES): vale `pannello.json`. Le righe del pannello hanno anche note operative (taglia, stop): qui non si riportano.

**Tab 4, esecuzione**: le barre range non ci sono (`range-*.json` vuoti; `giro.txt`: "TAB 4 (Range) non registrata nel bridge"). Al loro posto vale il nastro M1 qui sopra.

## Cosa Dicono Per NQ (ed ES)

- **Il composito.** Per la regola del live (sola cassa, 90 giorni, `i-tre-modelli-del-live-q1.md` sezione 10, `[4 · 14:14]`) tutti e due stanno in discount. NQ e' circa 630 punti sotto il VAL di 28.998, ES circa 35 sotto 7.652 (differenze fra i due numeri). La tab 1 dice fair value perche' usa barre di 24 ore. Impasta notte e cassa, quindi non e' il profilo che serve (passo 1 di `profile-framing.md`). Il live usa la posizione nella curva come veto ("really low in the curve", `[5 · 1:01:05]`): e' una posizione, non un permesso.
- **Il bordo dei venti giorni, insieme.** La notte si e' fermata per tutti e due sul VAL del composito di 20 sedute. Per NQ: 28.383, con il VAH del 3/11 a 28.387 e il VAH della notte a 28.397. Per ES: 7.610, con il POC del 30/10 a 7.610, il VAH del 3/11 a 7.609,25 e il POC della notte a 7.612,5. **Osservazione**: e' lo stesso punto della struttura sui due strumenti. Per la regola dei profili sovrapposti (`profile-framing.md`, passo 3) il blocco di cassa che il prezzo ha ritrovato e' quello di fine ottobre e inizio novembre. Per NQ va da 28.296 a 28.891: 2/11 e 3/11 si sovrappongono, e i POC sono 28.314 e 28.695. Per ES va da 7.589,75 a 7.674 (30/10, 2/11 e 3/11), con i POC 7.597, 7.610 e 7.657. Tutti e due stanno nella parte bassa del blocco. `giro.txt` porta il framing al 3/11 per NQ e al 2/11 per ES.
- **Il valore di ieri, lasciato sotto.** Ieri lo shift e' giu' alla lettera su tutti e due. Per NQ il valore si e' spostato di quasi 200 punti nella seconda parte della cassa. Ieri alle 16:17 il blocco NQ 27.792-28.095 era ancora unito. Ora non lo e' piu': 10/11 e 9/11 si toccano solo in 27.800-27.861. Stanotte il prezzo e' andato oltre il VAH di ieri di circa 508 punti (NQ) e 79 (ES). Il passo 5 dice quale modello vale: dentro il valore si torna dal bordo al POC, sul bordo con il valore che si sposta c'e' la continuazione. Oggi pero' manca il valore di cassa, e la scelta la fa la cassa che apre alle 15:30. Il regime misurato adesso e' CHOPPY.
- **Il POC della rottura** (passo 4, `[1 · 24:35]`). Lunedi' 9/11 e' la seduta che ha rotto in su: valore staccato, shift su. Il suo POC e' 27.940 per NQ e 7.569,5 per ES. Per il live e' il primo livello che il mercato ritrova sulla via del ritorno. Il POC della rottura in giu' (5/11) e' 26.900 per NQ e 7.406 per ES.
- **Il vuoto** (passo 6). Su NQ non c'e' valore di cassa fra il VAH del 9/11 (28.095) e il VAL del 3/11 (28.296): circa 200 punti. Stanotte il prezzo ci e' passato. Ha lasciato il 2-4% del volume per fascia in 28.190-28.330 e quasi niente in 28.120-28.190. Per la regola di `profile-framing.md` (prima di chiamarlo vuoto si guarda la seduta piu' recente che l'ha visitato) e' **un vuoto di cassa, non della notte**. Su ES fra 7.538 e 7.674 non c'e' un vuoto, perche' i valori del 9/11 e del 3/11 si toccano. I vuoti di cassa piu' bassi restano lontani: NQ 27.306-27.613, ES 7.454,5-7.503,5 (fra il 6/11 e il 10/11).
- **Chi guida.** NQ guida il verso della notte: +1,91% dalla chiusura di ieri, contro +0,96% di ES. Su NQ il delta segue il prezzo: il CVD e' al 95% del suo range con il prezzo al 94%. Ieri invece NQ era salito con il delta negativo. Su tutti e due il delta della notte e' positivo, +1,9% del volume NQ e +1,6% ES (rapporti fra i numeri del file).
- **Dove divergono.** Il primo punto e' il composito: NQ e' appena sotto il bordo dei venti giorni, ES appena sopra. Il secondo e' l'ultima ora. ES ha delta -1.215 con il prezzo fermo in 10 punti (7.610-7.620). La fascia del POC ha delta -1.328, e l'unico big trade e' netto -296. NQ nell'ultima ora ha delta +403. **Osservazione**: su ES ci sono vendite aggressive assorbite sul massimo della notte, oppure coperture. Il dato non distingue. Il terzo e' la struttura oraria. Gli swing H1 di ES si stringono (massimi decrescenti, minimi crescenti), quelli di NQ salgono. Ieri il delta di cassa era NQ -3.379 contro ES +8.983. Il segno del delta divide di nuovo i due, ma al contrario.
- **Adesso.** Il regime e' CHOPPY su tutti e due, con efficienza 0,03 (NQ) e 0,09 (ES) e 3-4 rotture rientrate in 30 minuti. La velocita' e' morta sulla barra aperta. La volatilita' realizzata a 4 ore e' circa la meta' di quella a 24 ore. E' la calma prima della cassa. Il regime si dichiara, il setup no.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 29.735 / 29.840 · ES 7.754 | POC dei compositi di cassa 90 e 20 | il centro del valore lungo; lontano |
| NQ 28.998 · ES 7.652 | VAL del composito di cassa "90" | rientrarci = uscire dal discount sulla regola del live |
| NQ 28.695 · 28.632 · ES 7.657 | POC del 2/11 e del 4/11 (NQ), del 2/11 (ES) | la scala dei POC sopra il prezzo, dentro il blocco di inizio novembre |
| NQ 28.383-28.397 · ES 7.609,25-7.620 | VAL del composito 20, VAH del 3/11, VAH e massimo della notte | il bordo dove la notte si e' fermata: accettarlo in cassa = rientrare nel valore dei venti giorni |
| NQ 28.364 · ES 7.612,5 | POC della notte (NQ: anche POC di London, "in gioco" sul pannello) | il centro della notte; il prezzo ci sta sopra |
| NQ 28.296-28.314 · ES 7.589,75-7.597 | VAL e POC del 3/11 (ES: con il VAL della notte 7.589) | il bordo basso del blocco ritrovato; e' la settimana del report COT |
| NQ 28.169 · 28.178 | VAL della notte; minimo di swing H1 delle 08 | il fondo del valore della notte |
| NQ 28.095-28.296 | vuoto di cassa fra il 9/11 e il 3/11 | zona di transito in cassa; in teoria si attraversa in fretta |
| NQ 28.095-28.109 · ES 7.598,75-7.600 | VAH del 9/11 e muro alto del ping-pong | rientrarci sotto in cassa = la notte non accettata; chiudere sopra = ping-pong rotto |
| NQ 27.940 · ES 7.569,5 | POC del 9/11, la seduta della rottura in su | il primo livello sulla via del ritorno |
| NQ 27.613-27.861, POC 27.800 · ES 7.503,5-7.538, POC 7.518 | il valore di ieri | il valore lasciato sotto stanotte |
| NQ 27.516 · ES 7.493 | muro basso del ping-pong | l'altro estremo della giornata di ieri |
| 11/11 15:30 · 22:00 | apertura e chiusura della cassa, scadenza delle opzioni del giorno | alle 15:30 parte il valore di oggi; lo shift di oggi si misura dopo |
| 12/11 14:30 · 13/11 14:30 | sussidi di disoccupazione (medio) · PPI di ottobre (alto) | `giro.txt`, eventi |

## Cosa Non Sappiamo

- lacuna del collettore: **la tab 4 (Range) non e' registrata nel bridge**. `range-NQZ6.json` e `barre_range` sono vuoti. Mancano verso, durata e delta delle barre range, e il metro per dire veloce o lenta.
- lacuna del collettore: **il pannello di ES non ha livelli** ("nessun livello depositato", 0 regole). Mancano valore, London, CVD, livello in gioco e veti. Il regime e la velocita' di ES invece ci sono.
- lacuna del collettore: **i livelli "cash" sul chart di NQ partono ancora alle 13:30 UTC, un'ora prima della cassa (14:30 UTC in inverno)**. Lo provano tre fatti. Alle 14:08 UTC, prima dell'apertura, il pannello ha gia' "max cash 28.394,5" e "min cash 28.345,25" di oggi. `giro.txt` alle 14:10 UTC conta 11.080 lotti di "cash", e le mezz'ore italiane delle 14:30 e delle 15:00 sommano 8.323 + 2.773 = 11.096 (somma dei due numeri del file). Per ieri il chart ha VAH 27.850, POC 27.720 e VAL 27.614, mentre `sedute` e la riga "PD CASH" dello stesso pannello hanno 27.861, 27.800 e 27.613. Le righe VALORE del pannello quindi usano la cassa giusta, i livelli disegnati no. Il file di regole dei livelli piu' recente nel repository, `docs/research/giornate/regole-dei-livelli-NQZ6-2026-09-24.json`, scrive `"da": "13:30Z"`, un UTC fisso. Non ho verificato che l'indicatore carichi proprio quel file. Ho usato `sedute` per le sedute e `oggi_notte` per la notte.
- lacuna del collettore: anche **"notte" ed "Europa" sul chart non coincidono** con il collettore. Il chart ha VAH, POC e VAL notte 28.200, 28.100 e 27.918, contro 28.397, 28.364 e 28.169 di `oggi_notte`. Il "VAL Europa" e' 28.279 contro i 28.303 della riga London dello stesso pannello. `pannello.json` non dichiara la finestra di ogni livello.
- La riga "MARTEDI CASH (framing) 28.296-28.387" del pannello e' il 3/11, non ieri: e' la seduta a cui torna il framing.
- Due finestre per il delta: il CVD del pannello parte dalla chiusura delle 22:00 italiane (+4.377), `oggi_notte` dalle 00:00 (+3.083).
- lacuna del collettore: il composito di cassa "90" ha 49 sedute su NQ e 28 su ES. Per le 6 sedute NQ prima del rollover il file non dice se sono aggiustate.
- Le soglie sono del collettore e dell'indicatore, non ritarate qui: fasce da 10 sopra il 2% del volume; efficienza e rotture sulle ultime 30 barre M1; percentili su 60 barre; big trade da 60 (NQ) e 243 (ES) lotti.

## Per Il Quadro

1. **NQ 28.383-28.400**: VAL del composito di 20 sedute, VAH del 3/11 e VAH della notte, contro lo strike pesante 28.400 (GEX A +81,6) e i muri a 28.500 di `gex.py` (15:07, GEX A +580, zero 27.738, prezzo sopra). La GEX viva ferma da 20 ore diceva il contrario (-768, zero 28.140, prezzo sotto): la fase 3 dice quale vale. Il bordo e' un freno o un acceleratore?
2. **NQ 28.296-28.325**: VAL e POC del 3/11 contro gli strike 28.300 e 28.325. Sono fonti diverse (`stesso_dato: false`). Il VAL e il POC del 3/11 visti dal COT sono invece lo stesso dato del bridge, non una conferma.
3. **ES 7.589-7.620 contro X-Ray**: la gamma al prezzo e' -179, acceleratore, senza flip oggi. Il picco negativo osservato e' a 7.513,5 in SPX, quelli di domani a 7.508,5 e 7.606. La fase 3 li porta in prezzi di ES e li mette contro il bordo 7.609-7.620 e contro le vendite assorbite dell'ultima ora.
4. **COT**: il prezzo e' tornato proprio nel valore della settimana del report del 3/11 (NQ 28.296-28.387, ES 7.589,75-7.609,25). Le posizioni di quel report si leggono con questo ritorno e con il fatto che NQ ha recuperato il doppio di ES.
