# Fase 4 · L'Order Flow Delle Quattro Tab · 2026-11-10 (16:17)

**Stato**: parziale. Manca la tab 4 (le barre range) su tutti e due. Il pannello di ES non ha livelli. I livelli al prezzo del pannello di NQ non coincidono con le sedute.
**Dati**: `dati/` (NQZ6) e `dati-ES/` (ESZ6). Letti: `in-breve.json` (orderflow e quattro_domande), `pannello.json`, `giro.txt` (16:18), `range-*.json` (vuoti), `ore-ESZ6.json` (solo la volatilita' realizzata). Raccolta del 10/11 alle **16:17-16:18 italiane** (15:17 UTC, `raccolta.json`). COT e macro alle 14:19, GEX di NQ (`gex.py`) alle 16:10, X-Ray alle 16:16. Errori della raccolta: nessuno. Confronto con il rapporto delle 14:25 (`precedenti/1617/4-orderflow.md`).

**In una riga**: dopo il CPI tutti e due sono scesi nel tratto vuoto sotto il valore di lunedi'. In cassa NQ e' tornato dentro la fascia di ieri e ci va da un bordo all'altro, mentre ES ha costruito la fascia di oggi piu' in basso. L'indicatore misura su tutti e due un mercato che va avanti e indietro.

## In Parole Semplici

**Il punto**: il CPI ha spinto tutti e due nel tratto quasi senza scambi sotto la fascia di ieri. Dall'apertura della cassa NQ e' risalito fino al bordo alto di ieri e adesso sta in mezzo. ES e' risalito meno e ha spostato in basso la fascia di oggi. Alle 14:25 il piu' debole era NQ. Adesso, sulla struttura, e' ES.

**Dal piu' ampio al piu' vicino**

1. **Le settimane**: tutti e due stanno ancora sotto la fascia dove si e' scambiato di piu' negli ultimi mesi. NQ ne e' circa 1.000 punti sotto, ES circa 110.
   → il prezzo e' "a sconto" sul valore recente, NQ molto piu' di ES. Questo non e' cambiato.
2. **I giorni**: la settimana scorsa ha fatto uno scalino in giu', lunedi' uno in su, uguali nei due. Lunedi' ha lasciato sotto di se' un tratto quasi vuoto.
   → oggi il CPI ha riempito la parte alta di quel tratto. NQ ha lasciato vuoto sotto circa 27.670, ES sotto circa 7.510.
3. **Il CPI e l'apertura**: alle 14:42 NQ ha toccato 27.590 ed ES 7.509. In cassa NQ e' risalito di circa 500 punti fino a 28.090, ma con piu' vendite aggressive che acquisti. ES e' risalito di circa 40 punti, con acquisti aggressivi.
   → NQ si e' ripreso il valore di ieri e ci lavora dentro. ES ha accettato prezzi piu' bassi: la sua fascia di oggi tocca quella di ieri solo per circa 10 punti.
4. **Adesso**: l'indicatore misura su tutti e due un mercato che va avanti e indietro, con il nastro lento. NQ sta sotto il prezzo piu' scambiato di oggi. ES sta sul bordo alto della sua fascia di oggi.
   → siamo in bilancia, e in bilancia per il live di Fabio contano i bordi, non il centro. Nessun segnale.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.090-28.100 | massimo di oggi, bordo alto della fascia di ieri e di oggi, un muro delle opzioni del giorno | toccato una volta e respinto: restarci sopra vorrebbe dire uscire dalla bilancia |
| NQ circa 27.800, e sotto circa 27.670 | bordo basso della fascia di ieri e di oggi; sotto, il tratto ancora vuoto | uscirne di nuovo, in cassa, riaprirebbe il tratto vuoto |
| ES circa 7.551-7.566 | bordo alto della fascia di oggi e massimo della cassa | qui gli acquisti aggressivi di oggi non hanno fatto salire il prezzo |
| ES circa 7.510, e sotto fino a 7.454 | il minimo dopo il CPI e il tratto ancora vuoto | come per NQ: poco scambio, poco attrito |

**Quando**: 22:00 chiusura della cassa e scadenza delle opzioni del giorno · 12/11 14:30 sussidi di disoccupazione · 13/11 21:30 COT di oggi
**Cambia idea se**: NQ accetta prezzi sopra 28.095 o sotto 27.792 e ci costruisce volume. Oppure ES torna a costruire valore dentro 7.541,75-7.600, e la divergenza sparisce.
**Quanto e' provato**: livelli, regime e velocita' sono misurati dall'indicatore e dal collettore. Che in bilancia i bordi tengano e che il vuoto si attraversi in fretta e' la lettura del live, non provata su NQ. Gli scalini sono smentiti come previsione su NQ 2017-2024. Il numero del CPI non e' nei miei dati.

**Le parole**: **valore** = la fascia dove si e' scambiata la maggior parte del volume della seduta (bordo basso VAL, bordo alto VAH); **POC** = il prezzo piu' scambiato; **sconto (discount)** = sotto il valore di lungo periodo; **delta** = acquisti aggressivi meno vendite aggressive; **CVD** = il delta sommato dall'apertura; **bilancia** = prezzo che resta dentro una fascia accettata; **vuoto** = tratto attraversato con pochi scambi; **scalino** = candela con massimo, minimo e chiusura oltre la candela prima.

## I Fatti

**Cosa e' cambiato dalle 14:25** (`in-breve.json` orderflow alle 16:17 contro il rapporto precedente).

| | NQZ6 | ESZ6 |
|---|---|---|
| prezzo; dalla chiusura di cassa di ieri | 27.911,25 → **27.970,25**; -0,334% → **-0,123%** (-34,5) | 7.575,25 → **7.551**; +0,043% → **-0,277%** (-21) |
| minimo della notte (00:00-15:30 italiane) | 27.844,75 → **27.590** (14:42, dopo il CPI) | 7.566 → **7.509** (H1 delle 14) |
| volatilita' realizzata 4 / 24 / 48 ore (log a 5 minuti, annua) | 20,6 / 23,8 / 26,0 → **48,5 / 31,7 / 28,8** | 12,3 / 14,3 / 14,6 → **30,9 / 18,6 / 16,5** |
| ultimi due swing H1 (`giro.txt`) | si stringeva → **massimi e minimi decrescenti** | si allargava → **massimi e minimi decrescenti** |
| regime (pannello) | CHOPPY → CHOPPY | CHOPPY → CHOPPY |

**Tab 1, composito** (`in-breve.json`, `giro.txt`; 16:17).

| | NQZ6 | ESZ6 |
|---|---|---|
| tab 1, 90 barre Daily di 24 ore dal 7/7, grezzo | 28.160-30.260, POC 29.517,5 | 7.610-7.860, POC 7.767,5 |
| lo stesso, aggiustato al rollover (prima dell'11/9) | +299,25: 28.150-30.285, POC 29.817,5 | +67,75: 7.650-7.860, POC 7.762,5 |
| sola cassa "90" (`composito_di_cassa_90`) | **48 sedute** dal 3/9: 28.998-31.172, POC 29.735 | **27 sedute** dal 2/10: 7.664,25-7.869,25, POC 7.754 |
| sola cassa, 20 sedute dal 13/10 | 28.567-30.814, POC 29.840 | 7.614,5-7.811,25, POC 7.754 |
| zona (20 e 90) | discount, discount | discount, discount |
| scalini mese / settimana / giorno | pausa / giu' (2-6/11) / su (9/11): misti | uguale: misti |
| ping-pong del giornaliero | nessuno: il 9/11 e' uno scalino | nessuno |

**Tab 2, settimana**: valore di cassa (15:30-22:00 italiane) di ogni giorno (`ultime_5_sedute`, `oggi_cassa`). La colonna "shift" e' alla lettera del live (VAL **e** VAH). Il "SU/GIU" del giro confronta solo il POC con il giorno prima.

| seduta | NQ VAL-VAH, POC | ES VAL-VAH, POC | shift NQ / ES | chiude |
|---|---|---|---|---|
| mar 3/11 | 28.296-28.387, 28.314 | 7.589,75-7.609,25, 7.597 | giu' / giu' | dentro |
| mer 4/11 | 28.558-28.785, 28.632 | 7.715,5-7.741,75, 7.729,25 | su, staccato | dentro |
| gio 5/11 | 26.829-27.361, 26.900 | 7.388,25-7.537,75, 7.406 | giu', staccato | sotto |
| ven 6/11 | 27.113-27.306, 27.175 | 7.415,75-7.454,5, 7.426 | nessuno | sotto |
| lun 9/11 | 27.800-28.095, 27.940 | 7.541,75-7.600, 7.569,5 | su, staccato | dentro |
| **mar 10/11, in corso** | **27.792-28.090, 28.011** (POC su) | **7.515,75-7.551,5, 7.526,25** (POC giu') | giu' / giu'; non staccato | ultimo dentro |

Di quanto si e' spostato oggi il valore rispetto a lunedi' (differenza fra i due numeri): NQ VAL -8 e VAH -5, ES VAL -26 e VAH -48,5. Profilo di cassa di oggi (fasce da 10 sopra il 2% del volume): NQ ha un nodo a 27.750-27.850 (3,0-5,0% per fascia) e uno a 28.000-28.060 (3,3-4,6%), niente sotto 27.680. ES ha il 33% a 7.520-7.530, il 20,4% a 7.550-7.560, niente sotto 7.510. La notte NQ ha fasce sopra il 2% fino a 27.670, ES fino a 7.510.

**Tab 3, seduta e notte** (`oggi_notte` 00:00-15:30 italiane, `oggi_cassa`, `giro.txt`).

| | NQZ6 | ESZ6 |
|---|---|---|
| notte: apertura / massimo / minimo / ultimo | 28.064 / 28.109 / 27.590 / 27.743,75 | 7.580,75 / 7.598,75 / 7.509 / 7.523 |
| notte: VAL-VAH, POC; delta | 27.797-28.109, POC 28.015; -75 su 172.361 | 7.544,75-7.598,75, POC 7.580; +812 su 318.594 |
| cassa: apertura / massimo / minimo / ultimo | 27.743 / 28.090 / 27.637,25 / 27.970,25 | 7.523 / 7.566,25 / 7.514,5 / 7.551 |
| cassa: delta (CVD) | **-823 (-0,6%) su 143.403**; CVD al 37% del suo range, prezzo al 74% (pannello) | **+3.808 su 292.384** (`oggi_cassa`; il pannello non lo stampa) |
| mezz'ore italiane (`giro.txt`, tab 2) | 14:30 → 27.651,5 (+572) · 15:00 → 27.743,75 (-92) · 15:30 → 28.012,25 (**-715** su 96.167) · 16:00 → 27.971,5 (-107) | 14:30 → 7.516 (+280) · 15:00 → 7.523 (+388) · 15:30 → 7.551,5 (+862) · 16:00 → 7.551,5 (**+2.931**, range 20) |
| swing H1 vicini | sopra 28.014,75 · 28.044,25 · 28.050,5 · 28.109; sotto 27.870 · 27.869 · 27.590 | sopra 7.566 · 7.567,25 · 7.568,75 · 7.586,5; sotto 7.509 · 7.452,5 |

**Il regime come lo misura l'indicatore** (`pannello.json`, 16:17 italiane, barra in formazione).

| | NQZ6 | ESZ6 |
|---|---|---|
| regime, finestra | **CHOPPY**, ultime 30 barre 15:48-16:17 | **CHOPPY**, stessa finestra |
| efficienza (netto su strada); rotture rientrate | 0,14 (187,75 su 1.338); 1 | 0,12 (25,25 su 204,5); 1 |
| velocita' (proxy, non la speed of tape) | morta: barra aperta 1.875 lotti, percentile 29 su 60; chiusa 16:16 3.015 lotti, percentile 63 | morta: 3.255 lotti, percentile 22; chiusa 16:16 7.898 lotti, percentile 86 |
| big trade in 10 barre | 0 da 60+ lotti | 1 da 257+ lotti, netto +271 |
| in gioco | "VAL notte 27.966", +4,25 sopra, arrivato da sopra (vedi lacune) | nessun livello depositato |
| veti | 2: libro sottile; regime choppy | non stampati |

Le righe del pannello hanno anche note operative (taglia, stop). Qui non si riportano.

**Tab 4, esecuzione**: le barre range non ci sono. Al loro posto, il nastro M1 di `giro.txt` alle 16:18 (solo barre chiuse). NQ: 15 minuti delta -534 (-1,5%) in 27.949-28.080; 30 minuti +399 (+0,5%); 60 minuti -541 (-0,4%) in 27.637,25-28.090. ES: 15 minuti +1.751 (+2,5%) in 7.545,75-7.566,25; 30 minuti +7.041 (+4,2%); 60 minuti +3.557 (+1,2%) in 7.514,5-7.566,25.

## Cosa Dicono Per NQ (ed ES)

- **Composito.** Tutti e due restano in discount su ogni composito, di 24 ore o di sola cassa. Il live veta di vendere "really low in the curve" (`i-tre-modelli-del-live-q1.md`, sezione 10, `[5 · 1:01:05]`). Qui e' una posizione nella curva, non un permesso. NQ sta circa 1.030 punti sotto il bordo basso del composito di cassa, ES circa 113 (differenze fra i due numeri). In proporzione NQ resta piu' a fondo.
- **Il vuoto, oggi.** Alle 14:25 il vuoto era NQ 27.306-27.800 ed ES 7.454,5-7.541,75. Il CPI ci e' entrato prima della cassa, e la notte e la cassa hanno messo volume nella parte alta: NQ fino a 27.670-27.680, ES fino a 7.510 (fasce sopra il 2%). Il vuoto che resta e' NQ 27.306-27.670 ed ES 7.454,5-7.510. E' il passo 6 di `profile-framing.md`: "si attraversano in fretta o si respingono al bordo". Qui il prezzo e' entrato e poi e' tornato su, e ha lasciato volume dove prima non c'era.
- **NQ, i profili si uniscono.** Il valore di oggi (27.792-28.090) copre quasi tutto quello di lunedi' (27.800-28.095). Lo shift giu' alla lettera e' di 5-8 punti. Per il passo 3 i due si leggono come un blocco unico, 27.792-28.095, con due POC: 27.940 (lunedi', la seduta della rottura in su, passo 4) e 28.011 (oggi). Dentro il blocco vale il modello mean reverting, dal bordo al POC (passo 5). La cassa ha fatto proprio questo: e' partita sotto il bordo basso (27.743), ha toccato il bordo alto (28.090, a 5 punti dal VAH di ieri) e ora sta fra i due POC.
- **NQ, la salita senza compratori aggressivi.** La mezz'ora delle 15:30 ha fatto circa 270 punti in su con delta -715. La cassa intera e' a -823 con il prezzo al 74% del suo range e il CVD al 37%. Lunedi' era lo stesso (-1.302 in una seduta in salita). **Osservazione**: chi spinge il prezzo non e' chi compra a mercato. Non c'e' una prova su NQ di cosa ne segua.
- **ES, il valore si sposta.** ES ha aperto la cassa sotto il VAL di ieri (7.523 contro 7.541,75) e ci ha costruito il valore di oggi (POC 7.526,25). Lo shift giu' e' vero, 26 e 48,5 punti. Oggi e lunedi' si sovrappongono solo in 7.541,75-7.551,5, e il prezzo (7.551) sta li'. E' il caso "sul bordo, con il valore che si sposta" del passo 5. Ma il regime misurato e' CHOPPY e la rottura non continua: il dato descrive un bordo, non una direzione.
- **ES, gli acquisti fermi.** Nella mezz'ora delle 16:00 il delta e' +2.931 su un range di 20 punti, e il massimo di cassa e' 7.566,25. **Osservazione**: acquisti aggressivi assorbiti sotto 7.566, oppure coperture. Il dato non distingue.
- **Chi guida.** NQ guida il movimento: dal minimo del CPI ha recuperato circa 380 punti, ES circa 42. NQ e' circa l'1,4%, ES circa lo 0,6% (differenze sui numeri del file). La realizzata a 4 ore di NQ e' 48,5, quella di ES 30,9. Sulla struttura invece si e' girato tutto rispetto alle 14:25. Ora e' ES ad avere il valore piu' basso di ieri e il rendimento peggiore dalla chiusura (-0,28% contro -0,12%). **Osservazione**: NQ e ES divergono sul valore, non sul verso. Tutti e due hanno gli ultimi swing H1 a massimi e minimi decrescenti.
- **Adesso.** Il regime e' CHOPPY su tutti e due, con efficienza 0,12-0,14 e una rottura rientrata. La velocita' e' morta sulla barra aperta. La barra chiusa delle 16:16 e' al percentile 63 (NQ) e 86 (ES). La velocita' e' un proxy, non la speed of tape.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.632 · ES 7.729,25 | POC di mer 4/11 | il POC sopra il prezzo piu' lontano prima del composito |
| NQ 28.296-28.387, POC 28.314 · ES 7.589,75-7.609,25, POC 7.597 | valore di mar 3/11, la settimana del report COT | rientrarci = tornare ai prezzi della settimana del report |
| NQ 28.090-28.095 · ES 7.600 | massimo di cassa di oggi e VAH di lunedi' (NQ); VAH di lunedi' (ES) | il bordo alto della bilancia: accettare sopra = uscire dal blocco |
| NQ 28.011 e 28.015 | POC della cassa di oggi e della notte | il centro di oggi, sopra il prezzo |
| NQ 27.940 · ES 7.569,5 | POC di lunedi', la seduta della rottura in su | il secondo POC del blocco NQ; per ES e' sopra il prezzo, dentro la fascia di ieri |
| ES 7.551,5-7.566,25 | VAH di oggi e massimo di cassa | il bordo dove si sono fermati gli acquisti aggressivi di oggi |
| ES 7.541,75 | VAL di lunedi' | il bordo fra la fascia di ieri e quella di oggi; il prezzo ci sta sopra |
| ES 7.526,25 · 7.515,75 | POC e VAL di oggi | il centro e il fondo del valore che si e' spostato in giu' |
| NQ 27.792-27.800 | VAL di oggi e di lunedi' | il bordo basso del blocco; "il VAL e' una strada" (`[1 · 1:19:30]`) |
| NQ 27.590 · ES 7.509 | minimo dopo il CPI (14:42; H1 delle 14) | l'estremo della notte: rivederlo in cassa vorrebbe dire riaprire il vuoto |
| NQ 27.306-27.670 · ES 7.454,5-7.510 | il vuoto che resta fra venerdi' e lunedi' | zona di transito, in teoria si attraversa in fretta |
| NQ 27.175 · ES 7.426 | POC di ven 6/11 | il primo POC dall'altra parte del vuoto |
| NQ 26.900 · ES 7.406 | POC di gio 5/11, la seduta della rottura in giu' | il fondo della scala dei POC |
| 10/11 22:00 · 12/11 14:30 · 13/11 21:30 | chiusura della cassa e scadenza delle opzioni del giorno · sussidi (medio) · COT del 10/11 | la cassa di oggi diventa una seduta chiusa alle 22:00 |

## Cosa Non Sappiamo

- lacuna del collettore: **la tab 4 (Range) non e' registrata nel bridge**. `range-NQZ6.json`, `range-ESZ6.json` e `barre_range` sono vuoti. Mancano verso, durata e delta delle barre range, e il metro per dire veloce o lenta.
- lacuna del collettore: **il pannello di ES non ha livelli** ("nessun livello depositato", 0 regole sul chart). Mancano valore, CVD, livello in gioco e veti di ES. Il delta di cassa di ES viene da `oggi_cassa`.
- lacuna del collettore: **i livelli al prezzo (`alLivello`) del pannello NQ non coincidono con le sedute, e l'incoerenza sta nello stesso pannello**. Il pannello scrive "VAH cash ieri 28.033" e "VAL cash ieri 27.743", ma la sua riga PD CASH e `sedute` dicono 27.800-28.095. "VAH/VAL notte" sono 28.064 e 27.966 contro 28.109 e 27.797 di `oggi_notte`, con lo stesso POC, 28.015. La cassa di oggi ha "VAH 27.926, POC 27.680, VAL 27.599, min 27.590" contro 27.792-28.090, POC 28.011, minimo 27.637,25 di `oggi_cassa` e della riga "NY oggi" del pannello. Il "max cash ieri" sul chart e' 28.114,75 contro 28.129,25 di `sedute`. Ne dipende il livello "in gioco" (VAL notte 27.966). Alle 14:25 l'incoerenza c'era gia'. **Ipotesi da verificare, non verificata**: i livelli "cash" sembrano calcolati un'ora prima, su 13:30-20:00 UTC (l'orario estivo) invece di 14:30-21:00. Il "min cash" 27.590 e' il minimo delle 14:42, prima dell'apertura delle 15:30. Per le sedute ho usato `sedute`, per la notte `oggi_notte`.
- Due convenzioni per "il valore sale": `valore_rispetto_a_ieri` (e il SU/GIU del giro) confronta il POC, lo shift confronta i bordi. Per NQ oggi danno "SU" e "giu'". Vale lo shift, che e' la regola del live.
- Piccoli scarti fra due istantanee: VAL di oggi NQ 27.791 (pannello) contro 27.792 (`oggi_cassa`); VAH di oggi ES 7.551,5 contro 7.551,25 (quattro_domande). `pannello.json` (16:17) e `giro.txt` (16:18) sono la stessa barra in formazione un minuto dopo: efficienza 0,14 contro 0,15. Vale `pannello.json`.
- Il numero del CPI non e' nei dati di questa fase (`giro.txt`: "non nei dati"). Il nesso fra il dato e la discesa delle 14:30 e' di orario, non misurato qui.
- lacuna del collettore: il composito di cassa "90" ha 48 sedute su NQ e 27 su ES. Per le 6 sedute NQ prima del rollover il file non dice se sono aggiustate. Il composito della tab 1 e' su barre di 24 ore, non di sola cassa.
- Le soglie sono del collettore e dell'indicatore, non ritarate qui: fasce da 10 sopra il 2% del volume; efficienza e rotture sulle ultime 30 barre M1; percentili su 60 barre; big trade da 60 (NQ) e 257 (ES) lotti.

## Per Il Quadro

1. **NQ 28.090-28.102**: massimo di cassa e VAH di oggi, VAH di lunedi' (28.095), call wall delle opzioni del giorno (28.100, `gex.py` 16:10) e VAL della settimana del report COT del 3/11 (28.102). E' il primo bordo toccato in cassa, una volta. La fase 3 dice se con l'acceleratore misurato (GEX tutte -218, prezzo sotto lo zero 28.170) quel muro ha frenato o no.
2. **NQ 28.000-28.015 e 27.929-27.940**: put wall di tutte le scadenze (28.000) contro i POC di oggi e della notte; zero gamma entro 7 giorni (27.929) contro il POC di lunedi' (27.940). Il prezzo (27.970) sta fra le due coppie: sono confluenze di fonti diverse (`stesso_dato: false`).
3. **ES contro X-Ray**: gamma al prezzo -164, acceleratore. Oggi non c'e' flip nella giornata, quelli della prossima seduta sono 7.685,58 e 7.769,74 in prezzi di ES. Il valore di ES si e' spostato in giu' mentre il regime misurato e' CHOPPY: e' coerente con un acceleratore? I picchi negativi in SPX vanno messi dalla fase 3 contro 7.509-7.566.
4. **COT e divergenza**: il valore del 3/11 (NQ 28.296-28.387, ES 7.589,75-7.609,25) e' lo stesso dato del bridge letto due volte, non una conferma. Alle 14:25 il debole era NQ, alle 16:17 sulla struttura e' ES. Va letto con le posizioni dei due nel report del 3/11, e con il CPI della macro.
