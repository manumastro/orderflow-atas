# Fase 4 · L'Order Flow Delle Quattro Tab · 2026-11-10

**Stato**: parziale (manca la tab 4, le barre range, su tutti e due; ES non ha livelli sul pannello)
**Dati**: `dati/` (NQZ6) e `dati-ES/` (ESZ6): `in-breve.json` (orderflow), `pannello.json`, `quattro-tab.txt`, `giro.txt`, `range-*.json` (vuoti), `ore-*.json` (solo la volatilita' realizzata). Raccolta del 10/11 alle **14:25 italiane** (13:25 UTC), order flow raccolto di nuovo alle 14:25; COT e macro alle 14:19. Lettura **prima del CPI** (14:30) e **prima della cassa** (15:30). Errori della raccolta: nessuno; la tab 4 (Range) non e' registrata nel bridge.

**In una riga**: NQ ed ES sono dentro il valore di lunedi', in bilancia e fermi prima del CPI; la notte NQ ha ceduto circa 200 punti dal massimo, ES quasi niente, e sulle settimane tutti e due stanno sotto il valore degli ultimi mesi.

## In Parole Semplici

**Il punto**: tutti e due i future sono tornati nella fascia di prezzi scambiata ieri in cassa e li' aspettano il CPI. NQ e' quello che si e' mosso stanotte (in giu'), ES no: la debolezza della notte e' di NQ, non del mercato intero.

**Dal piu' ampio al piu' vicino**

1. **Le settimane**: tutti e due stanno sotto la fascia dove si e' scambiato di piu' negli ultimi due o tre mesi; NQ circa 1.100 punti sotto il suo bordo basso, ES circa 90.
   → il prezzo e' "a sconto" sul valore recente, e NQ molto piu' di ES.
2. **I giorni**: la settimana scorsa ha fatto uno scalino in giu', lunedi' uno in su, identici nei due; lunedi' e' salito cosi' in fretta da lasciare sotto un tratto quasi senza scambi.
   → i tre tempi sono misti; il tratto vuoto e' NQ 27.306-27.800 ed ES 7.454-7.542.
3. **La notte**: tutti e due sono rimasti dentro il valore di lunedi'. NQ e' sceso da 28.109 a 27.845 e ora sta nella meta' bassa; ES ha oscillato in 33 punti attorno al prezzo piu' scambiato di ieri.
   → NQ guida la notte, ES non lo segue: e' una divergenza, non ancora una direzione.
4. **Adesso**: l'indicatore misura su tutti e due un mercato che va avanti e indietro senza andare da nessuna parte, con il nastro quasi fermo.
   → dentro il valore e in bilancia: per il live di Fabio contano i bordi, non il centro. Nessun segnale.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.800 e 28.095 | i bordi della fascia scambiata ieri in cassa | uscirne e restarci fuori trasforma la bilancia in movimento |
| NQ circa 27.940 | il prezzo piu' scambiato di lunedi', la seduta che ha fatto la rottura in su | per il live e' il primo livello che il mercato ritrova al ritorno |
| ES circa 7.542 e 7.600 | i bordi della fascia scambiata ieri in cassa | come per NQ; 7.600 coincide con il massimo di ieri |
| NQ sotto 27.800, ES sotto 7.542 | il tratto vuoto lasciato lunedi' | in teoria si attraversa in fretta: poco scambio, poco attrito |

**Quando**: 14:30 CPI di ottobre (alto) · 15:30 apertura della cassa di New York
**Cambia idea se**: dopo il CPI il prezzo resta fuori dalla fascia di ieri e ci costruisce volume; oppure ES comincia a scendere con NQ, e la divergenza sparisce.
**Quanto e' provato**: livelli, regime e velocita' sono misurati dall'indicatore. Che in bilancia i bordi tengano e che il vuoto si attraversi in fretta e' la lettura del live, non provata su NQ. Gli scalini sono smentiti come previsione su NQ 2017-2024: si leggono come descrizione.

**Le parole**: **valore** = la fascia di prezzi dove si e' scambiata la maggior parte del volume della seduta (bordo basso VAL, bordo alto VAH); **POC** = il prezzo piu' scambiato; **sconto (discount)** = sotto il valore di lungo periodo; **delta** = acquisti aggressivi meno vendite aggressive; **choppy** = avanti e indietro senza avanzare; **vuoto** = tratto attraversato con pochi scambi; **scalino** = candela con massimo, minimo e chiusura oltre la candela prima.

## I Fatti

**Tab 1, composito** (`in-breve.json` orderflow, `quattro-tab.txt`; dati alle 14:25).

| | NQZ6 | ESZ6 |
|---|---|---|
| composito tab 1, 90 barre Daily di 24 ore dal 7/7, grezzo | valore 28.180-30.260, POC 29.517,5 | 7.615-7.860, POC 7.767,5 |
| lo stesso, aggiustato al rollover (prima dell'11/9) | +299,25: 28.180-30.285, POC 29.817,5 | +67,75: 7.650-7.860, POC 7.762,5 |
| composito di sola cassa "90" | **48 sedute** dal 3/9 (6 prima del rollover): 28.998-31.172, POC 29.735 | **27 sedute** dal 2/10: 7.664,25-7.869,25, POC 7.754 |
| composito di sola cassa 20 sedute, dal 13/10 | 28.567-30.814, POC 29.840 | 7.614,5-7.811,25, POC 7.754 |
| zona (20 e 90) | discount, discount | discount, discount |
| scalini: mese / settimana / giorno | pausa / scalino giu' (2-6/11) / scalino su (9/11): misti | uguale: misti |
| ottobre contro settembre | max 31.616,5 sopra 31.094,75 ma chiude 28.543, **sotto il minimo di settembre 29.040,5** | max sopra e min sotto settembre, chiude 7.614,5 dentro: visitato da tutte e due le parti |
| ping-pong del giornaliero | nessuno: il 9/11 e' uno scalino | nessuno |

**Tab 2, settimana**: valore di cassa di ogni giorno (`in-breve.json` ultime_5_sedute, cassa 15:30-22:00 italiane).

| seduta | NQ VAL-VAH, POC | ES VAL-VAH, POC | shift alla lettera | chiude |
|---|---|---|---|---|
| mar 3/11 | 28.296-28.387, 28.314 | 7.589,75-7.609,25, 7.597 | giu' | dentro |
| mer 4/11 | 28.558-28.785, 28.632 | 7.715,5-7.741,75, 7.729,25 | su, staccato | dentro |
| gio 5/11 | 26.829-27.361, 26.900 | 7.388,25-7.537,75, 7.406 | giu', staccato | sotto |
| ven 6/11 | 27.113-27.306, 27.175 | 7.415,75-7.454,5, 7.426 | nessuno (POC su) | sotto |
| lun 9/11 | 27.800-28.095, 27.940 | 7.541,75-7.600, 7.569,5 | su, staccato | dentro |

Delta di cassa di lunedi': NQ -1.302 su 526.348 lotti, ES -15.579 su 1.444.967. Venerdi' ES +17.790 con chiusura sotto il valore. Profilo di lunedi' (fasce da 10 sopra il 2% del volume): NQ nessuna fascia sotto 27.750; ES nessuna sotto 7.480 e niente fra 7.490 e 7.500.

**Tab 3, seduta e notte** (notte = dalle 00:00 italiane, 18:00 di New York; `oggi_notte`, `pannello.json`, `giro.txt`).

| | NQZ6 | ESZ6 |
|---|---|---|
| notte: apertura, massimo, minimo, ultimo | 28.064 / 28.109 / 27.844,75 / 27.911,25 | 7.580,75 / 7.598,75 / 7.566 / 7.575,25 |
| notte: VAL-VAH, POC; delta | 27.917-28.041, POC 28.015; -669 su 117.969 | 7.571-7.585,5, POC 7.580; +331 su 202.127 |
| dalla chiusura di ieri | -93,5 punti, -0,334% | +3,25 punti, +0,043% |
| Londra (pannello) | valore 27.885-27.976, POC 27.895, prezzo sopra il POC | **non c'e'**: "nessun livello depositato" |
| CVD dalla chiusura di ieri (pannello) | -359 su 142.341 lotti; CVD al 21% del suo range, prezzo al 25% | non c'e' |
| ore H1 italiane, chiusura (delta) | 09h 28.023,75 (-99) · 10h 28.008,5 (-281) · 11h 27.949 (-330) · 12h 27.940,5 (+61) · 13h 27.924 (+211) · 14h 27.904,75 (-241) | 09h 7.591,25 (-367) · 10h 7.587,25 (+1.867) · 11h 7.579,5 (+762) · 12h 7.581 (-437) · 13h 7.580,25 (-648) · 14h 7.574,25 (-797) |
| ultimi due swing H1 (`giro.txt`) | massimi decrescenti, minimi crescenti | massimi crescenti, minimi decrescenti |
| volatilita' realizzata 4 / 24 / 48 ore (log 5 minuti, annua) | 20,6 / 23,8 / 26,0 | 12,3 / 14,3 / 14,6 |

**Il regime come lo misura l'indicatore** (`pannello.json`, 14:25 italiane, barra in formazione).

| | NQZ6 | ESZ6 |
|---|---|---|
| regime, finestra | **CHOPPY**, ultime 30 barre 13:56-14:25 | **CHOPPY**, stessa finestra |
| efficienza (netto su strada) | 0,06 (25,25 su 455,5), 3 rotture rientrate | 0,01 (0,50 su 70,25), 1 rottura rientrata |
| velocita' (proxy, non la speed of tape) | morta: barra aperta 52 lotti, 0° percentile su 60; chiusa 14:24 316 lotti, 81° | morta: 80 lotti, 0°; chiusa 14:24 1.002 lotti, 97° |
| big trade in 10 barre | 0 da 60+ lotti | 0 da 257+ lotti |
| in gioco | niente; le due porte 27.924,75 (+14) e 27.895 (-15,75) | nessun livello |
| veti | libro sottile; regime choppy | non stampati |

**Tab 4, esecuzione**: le barre range non ci sono. Al loro posto il nastro M1 di `giro.txt` (solo barre chiuse): NQ 15 minuti delta -223 (-4,4%), 60 minuti -153 (-1,1%) in 27.844,75-27.952,25; ES 15 minuti -238 (-2,5%), 30 minuti -871 (-5,7%), 60 minuti -1.353 (-4,7%) in 7.566-7.581.

## Cosa Dicono Per NQ (ed ES)

- **Composito.** Su ogni composito, di 24 ore o di sola cassa, tutti e due sono in discount. Il live veta di vendere "really low in the curve" (`i-tre-modelli-del-live-q1.md`, sezione 10, `[5 · 1:01:05]`): qui e' una posizione nella curva, non un permesso. NQ e' piu' a fondo: 27.911 contro un bordo basso del composito di cassa a 28.998 (circa 1.090 punti, differenza fra i due numeri); ES 7.575 contro 7.664,25 (circa 89). **Osservazione**: NQ ha chiuso ottobre sotto il minimo di settembre, ES no. La debolezza di lungo periodo e' piu' di NQ.
- **Settimana.** La sequenza degli shift e' identica nei due strumenti: e' lo stesso mercato. Lunedi' e' la seduta della rottura in su (staccato da venerdi'), quindi il suo POC (NQ 27.940, ES 7.569,5) e' il secondo POC che conta (`profile-framing.md`, passo 4). Venerdi' e lunedi' non si sovrappongono: per il passo 3 non si uniscono. Il giro scrive "dentro il valore delle ultime due sedute (27.113-28.095)": e' l'inviluppo dei due, non un blocco unico.
- **Il vuoto.** Sta fra il VAH di venerdi' e il VAL di lunedi': NQ 27.306-27.800, ES 7.454,5-7.541,75. La seduta piu' recente che l'ha visitato e' lunedi', e l'ha attraversato con meno del 2% del volume per fascia da 10 (NQ sotto 27.750, ES sotto 7.500). E' un vuoto vero nel senso del passo 6, non uno scaffale (la correzione del 15/9 in `profile-framing.md`).
- **Seduta e notte.** La notte di tutti e due e' dentro il valore di lunedi': bilancia. Dentro il valore il passo 5 dice "mean reverting: dal bordo al POC", e il regime CHOPPY misurato dall'indicatore lo descrive allo stesso modo. Dentro la bilancia, NQ sta sotto il VAL della notte (27.917) e sotto il POC di ieri, sopra il POC di Londra; ES sta sopra il POC di ieri e sotto quello della notte.
- **Chi guida.** NQ: -0,33% contro +0,04%, 264 punti di escursione notturna contro 33, e realizzata quasi doppia. Le strutture orarie divergono: NQ si stringe (massimi piu' bassi, minimi piu' alti), ES si allarga. ES mostra delta negativo nelle ultime tre ore (-437, -648, -797) con il prezzo quasi fermo, fra 7.581 e 7.574: **osservazione**, vendite aggressive assorbite o solo coperture prima del dato; il dato non distingue.
- **Lunedi'.** Tutti e due sono saliti con delta di cassa negativo (NQ -1.302, ES -15.579): la salita non e' stata fatta da compratori aggressivi. **Osservazione**, senza una prova su NQ di cosa ne segua.
- **Adesso.** Nastro morto sulla barra aperta, ma barra chiusa delle 14:24 all'81° (NQ) e al 97° (ES) percentile: c'e' stato un picco di volume un minuto prima della raccolta. La velocita' e' un proxy, non la speed of tape.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.632 · ES 7.729,25 | POC di mer 4/11 (`ultime_5_sedute`) | il POC sopra il prezzo prima del composito: dice fin dove arriverebbe un ritorno al valore della settimana scorsa |
| NQ 28.296-28.387, POC 28.314 · ES 7.589,75-7.609,25, POC 7.597 | valore di mar 3/11, la settimana del COT | rientrarci vuol dire ritrovare il prezzo della settimana del report |
| NQ 28.095 · ES 7.600 | VAH di lun 9/11 | bordo alto della bilancia: accettazione sopra = valore che sale ancora |
| NQ 28.015 · ES 7.580 | POC della notte | centro della notte, sopra il prezzo in tutti e due |
| NQ 27.917-28.041 · ES 7.571-7.585,5 | valore della notte (`oggi_notte`) | NQ ne e' gia' sotto; ES dentro |
| NQ 27.940 · ES 7.569,5 | POC di lunedi', la seduta della rottura | il primo livello che il mercato ritrova al ritorno, per il live |
| NQ 27.885-27.976, POC 27.895 | valore di Londra (pannello) | la porta sotto del pannello (27.895, -15,75); per ES non c'e' |
| NQ 27.924,75 | zona pesante Europa, bordo alto (pannello) | la porta sopra del pannello (+14) |
| NQ 27.800 · ES 7.541,75 | VAL di lun 9/11 | bordo basso della bilancia; sotto comincia il vuoto ("il VAL e' una strada", `[1 · 1:19:30]`) |
| NQ 27.306-27.800 · ES 7.454,5-7.541,75 | il vuoto fra venerdi' e lunedi' | zona di transito: se ci entra, in teoria la attraversa in fretta |
| NQ 27.175 · ES 7.426 | POC di ven 6/11, sotto il vuoto | il primo POC dall'altra parte del vuoto |
| NQ 26.900 · ES 7.406 | POC di gio 5/11, la seduta della rottura in giu' | il POC dell'altra rottura, il fondo della scala |
| 10/11 14:30 · 15:30 | CPI di ottobre (alto) · apertura della cassa | la lettura qui e' tutta prima di tutti e due |
| 12/11 14:30 | sussidi di disoccupazione (medio) | |

## Cosa Non Sappiamo

- **Dopo le 14:25 non c'e' niente**: CPI e cassa (`oggi_cassa` e' vuota). Regime e velocita' vanno riletti dopo il dato.
- lacuna del collettore: **la tab 4 (Range) non e' registrata nel bridge**; `range-NQZ6.json`, `range-ESZ6.json` e `barre_range` sono vuoti. Niente verso, durata e delta delle barre range, niente metro per dire veloce o lenta.
- lacuna del collettore: **il pannello di ES non ha livelli depositati**: mancano il valore di Londra, il CVD dalla chiusura di ieri, il livello in gioco e i veti per ES.
- lacuna del collettore: **i livelli `alLivello` del pannello NQ non coincidono con le sedute**, e la convenzione non e' dichiarata: VAH e VAL cash ieri 28.033 e 27.743 contro 28.095 e 27.800 di `sedute-NQZ6.json` (e della riga PD CASH dello stesso pannello); VAH e VAL notte 28.064 e 27.966 contro 28.041 e 27.917 di `oggi_notte`. Per le sedute chiuse vale `sedute`; per la notte ho usato `oggi_notte`, la differenza resta aperta.
- Il pannello in `pannello.json` e quello stampato in `giro.txt` sono due istantanee della stessa barra in formazione: efficienza 0,06 contro 0,04, velocita' 0° contro 5° percentile, "niente in gioco" contro "in gioco POC Europa 27.895". Vale `pannello.json`.
- lacuna del collettore: il composito di cassa "90" ha **48 sedute** su NQ e **27** su ES; per le 6 sedute NQ prima del rollover il file non dice se sono aggiustate.
- Il composito della tab 1 e' su barre di 24 ore, non di sola cassa come vuole il live: per la zona vale quello di cassa, che pero' e' corto (sopra).
- Le soglie: fasce da 10 sopra il 2% del volume per il profilo, efficienza e rotture rientrate sulle ultime 30 barre M1, percentili su 60 barre, big trade da 60 (NQ) e 257 (ES) lotti. Sono del collettore e dell'indicatore, non ritarate qui.

## Per Il Quadro

1. **NQ 28.095-28.102**: VAH di lunedi' contro il muro 0DTE a 28.100 e il VAL della settimana del COT del 3/11 (28.102). Attenzione: `gex.py` alle 14:16 lo chiama call wall 0DTE, la GEX viva (ferma da 16 ore) put wall 0DTE. La fase 3 dice quale vale.
2. **NQ 28.039-28.042**: zero gamma (tutte e 0DTE, convenzione A, 14:16) a ridosso del VAH della notte (28.041). Il prezzo e' sotto tutti e due: coerente con un acceleratore sotto lo zero?
3. **Valore del 3/11 = settimana del report COT** (NQ 28.296-28.387, ES 7.589,75-7.609,25): e' lo stesso dato del bridge letto due volte, non una conferma indipendente. Su ES il VAH di ieri (7.600) e il POC del 3/11 (7.597) stanno a 3 punti.
4. **ES contro X-Ray**: acceleratore al prezzo, flip a 7.691,34 (sopra il POC del 22/10 a 7.690) e 7.760,57, acceleratore piu' forte 7.496,25, dentro il vuoto 7.454,5-7.541,75. Un vuoto di volume che coincide con la gamma piu' negativa va confrontato con la fase 3 e con la macro (CPI). E la divergenza NQ debole / ES fermo va letta con il COT dei due.
