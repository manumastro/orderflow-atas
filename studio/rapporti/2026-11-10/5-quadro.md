# Fase 5 · Il Quadro · martedi' 10 novembre 2026, dopo il CPI e l'apertura · NQZ6 ed ESZ6 insieme

**Stato**: parziale. Il valore del CPI non e' nei dati, e macro e COT sono di prima del dato. Manca la tab 4 Range su tutti e due. Il pannello di ES non ha livelli. I livelli di X-Ray in prezzi di ES sono vuoti nel file. I livelli "cash" del pannello di NQ non sono coerenti, e qui non si usano.
**Dati**: `1-macro.md` (riusato, raccolta 14:19, **prima del CPI**); `2-cot.md` (riusato, 14:19, report del 3/11 pubblicato il 6/11, 7 giorni); `3-gamma.md` (nuovo: `gex.py` di NQ alle 16:10, GEX viva 16:17, X-Ray 16:16 con lo spot di SPX vero); `4-orderflow.md` (nuovo, 16:17-16:18). Le confluenze: `dati/confluenze.json` (NQ, soglia 15 punti) e `dati-ES/confluenze.json` (ES, soglia 4), raccolte alle 16:18. Ho controllato `dati/raccolta.json` (raccolta finita alle 16:18 ora italiana, nessun errore) e `dati-ES/in-breve.json` (`gamma.xray.in_prezzi_di_es`). Il quadro di prima del dato e' in `precedenti/1617/5-quadro.md`.
**Prezzi di riferimento**: **NQZ6 27.970,25, ESZ6 7.551 alle 16:17** (pannello, `in-breve.json`). NQ si muove di decine di punti al minuto: alle 16:10 `gex.py` leggeva 28.035,5.

**In una riga**: il CPI ha spinto tutti e due nel tratto vuoto sotto la fascia di ieri. In cassa NQ e' rientrato in quella fascia e ci va da un bordo all'altro; ES ha costruito la fascia di oggi piu' in basso. Le opzioni di ES dicono ancora "acceleratore", quelle di NQ non danno piu' un segnale netto.

## In Parole Semplici

**Il punto**: dopo il dato sull'inflazione delle 14:30 NQ ed ES sono scesi insieme, poi sono risaliti. NQ e' tornato nella fascia di prezzi di ieri e ci oscilla da un bordo all'altro. ES e' risalito meno e oggi scambia piu' in basso di ieri. Alle 14:25 il piu' debole era NQ. Adesso, guardando dove si scambia, e' ES. Nessuno dei due ha una direzione: tutti e due vanno avanti e indietro.

**Dal piu' ampio al piu' vicino**

1. **Il mondo** (fotografia delle 14:19, prima del dato): la banca centrale americana alzera' i tassi a dicembre quasi certamente. La paura sul Nasdaq e' circa 28, sull'S&P circa 20. Il valore dell'inflazione non e' nei nostri file.
   → Sui tassi NQ ed ES sono uguali. La reazione al dato si vede nel prezzo (tutti e due circa -1% in pochi minuti), ma il numero non lo sappiamo.
2. **Le posizioni** (fotografia di martedi' 3): sul Nasdaq gli speculatori sono carichi al rialzo, sull'S&P al ribasso, e le banche vendono su tutti e due.
   → Adesso NQ e' circa 340 punti sotto il prezzo di quel giorno (alle 14:19 erano 430), ES circa 46 (erano 27). Il distacco di NQ si e' ridotto, quello di ES e' cresciuto.
3. **Le opzioni**: su ES chi vende le opzioni (stima di un fornitore) asseconderebbe i movimenti su ogni scadenza, e il prezzo del cambio e' lontano. Su NQ (stima nostra, segno supposto) le scadenze lontane assecondano, quelle della settimana frenano, e il prezzo sta proprio sul cambio delle opzioni di oggi.
   → Qui divergono. Su ES il segnale dice "giornata che puo' allargarsi", su NQ non dice niente di netto. E su NQ la copertura conta poco: lo 0,07% di una giornata di scambi.
4. **Le settimane**: tutti e due stanno sotto la fascia dei mesi, NQ circa 1.000 punti sotto il bordo basso, ES circa 110.
   → Stesso verso, profondita' diversa: la debolezza di lungo periodo resta di NQ. Non e' cambiato.
5. **I giorni**: il dato ha riempito di scambi la parte alta del tratto vuoto di lunedi'. NQ e' rientrato nella fascia di lunedi'; ES ha spostato la sua in basso, e le due si toccano solo per circa 10 punti.
   → Divergono sul valore, non sul verso: NQ "in bilancia" con ieri, ES ha accettato prezzi piu' bassi.
6. **Adesso** (16:17): tutti e due a zig-zag, col nastro lento. NQ e' salito di circa 500 punti in cassa con piu' vendite aggressive che acquisti. ES ha acquisti aggressivi che non lo portano sopra circa 7.566.
   → Nel movimento guida NQ (circa 1,4% dal minimo contro 0,6% di ES). Nella struttura il piu' debole e' ES: il contrario delle 14:25.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.090-28.110 | il massimo di oggi, il bordo alto della fascia di ieri e di oggi, il muro delle call di oggi, il fondo della settimana del rapporto | toccato una volta e respinto. Restarci sopra con scambi vorrebbe dire uscire dalla bilancia |
| NQ circa 27.930-28.030 | i due prezzi piu' scambiati (lunedi' 27.940, oggi 28.011) accanto ai due punti di cambio delle opzioni (settimana 27.929, oggi 28.028) | il centro della bilancia: a ogni passaggio cambia il comportamento supposto di chi vende le opzioni |
| ES circa 7.542-7.566 | il bordo basso di ieri, il bordo alto di oggi e il massimo della cassa | dove gli acquisti di oggi si sono fermati. Costruire scambi qui dentro e sopra vorrebbe dire che la divergenza sparisce |
| NQ circa 27.800 e 27.670 · ES circa 7.515 e 7.510 | il bordo basso della fascia di oggi e l'inizio del tratto ancora vuoto | uscirne in cassa riaprirebbe il tratto vuoto, dove si scambia poco |

**Quando**: 21:30-22:00 l'ultima mezz'ora · 22:00 chiude la cassa e scadono le opzioni di oggi · giovedi' 14:30 sussidi · venerdi' 14:30 prezzi alla produzione, 21:30 il nuovo rapporto sulle posizioni, con la chiusura di oggi.
**Cambia idea se**: NQ accetta prezzi sopra circa 28.100 o sotto 27.792 e ci costruisce scambi (la bilancia finisce); ES torna a costruire dentro 7.541,75-7.600 (la divergenza sul valore sparisce); NQ resta sotto 27.929 (tutte le opzioni di NQ direbbero acceleratore, come ES) o sopra 28.170 (freno); ES sopra circa 7.676 (per il fornitore, freno).
**Quanto e' provato**: prezzi, volumi e posizioni sono misurati. Cosa fanno i venditori di opzioni e' un modello: su NQ il segno e' supposto, su ES lo stima un fornitore, e sulle nostre 42 sedute di ES "acceleratore" al mattino non ha allargato la giornata. Che i bordi tengano in bilancia, o che il vuoto si attraversi in fretta, e' la lettura del live: nessuno studio lo prova su NQ. Il numero del CPI non lo conosciamo.

**Le parole**: **cassa** = la seduta di Wall Street, 15:30-22:00 italiane; **valore / fascia** = dove passa il 70% del volume; **bilancia** = il prezzo resta dentro una fascia accettata e va da un bordo all'altro; **tratto vuoto** = prezzi attraversati con pochissimi scambi; **a sconto** = sotto il valore dei mesi; **acceleratore / freno** = chi vende le opzioni insegue il prezzo / lo contrasta; **punto di cambio** = il prezzo dove si passa dall'uno all'altro; **muro** = lo strike dove la copertura pesa di piu'; **vendite / acquisti aggressivi** = ordini a mercato, che prendono il prezzo; **CPI** = l'inflazione dei prezzi al consumo.

## Cosa E' Cambiato Dal Quadro Delle 14:25

Il confronto e' con `precedenti/1617/5-quadro.md`.

- **Il prezzo** (fase 4). NQ 27.911,25 → minimo 27.590 alle 14:42 → massimo di cassa 28.090 → 27.970,25 alle 16:17. ES 7.575,25 → minimo 7.509 (ora 14) → massimo di cassa 7.566,25 → 7.551. Dalla chiusura di ieri NQ e' passato da -0,334% a -0,123%, ES da +0,043% a -0,277%.
- **Il valore** (fase 4). NQ ha la cassa di oggi in 27.792-28.090 (POC 28.011), quasi sopra lunedi' (27.800-28.095): i due si leggono come un blocco. ES ha la cassa in 7.515,75-7.551,5 (POC 7.526,25), con lo shift in giu' (VAL -26, VAH -48,5).
- **Il vuoto si e' ristretto** (fase 4): NQ da 27.306-27.800 a 27.306-27.670; ES da 7.454,5-7.541,75 a 7.454,5-7.510.
- **La gamma di NQ** (fase 3). La catena e' completa: dicembre passa da 70 a 395 strike quotati. Lo zero di tutte va da 28.038,7 a 28.170,4. La settimana va da -22,3 a +143,9 (freno), con lo zero da 27.888 a 27.929. Lo 0DTE va da -87,9 a +6,8, con lo zero da 28.042 a 28.028. La volatilita' dello 0DTE scende da 52,6% a 38,1%, la mossa attesa da 435 a 275 punti. La GEX viva, prima ferma a ieri sera, ora e' fresca.
- **X-Ray** (fase 3). Legge lo spot vero, con la base di oggi (21,9 invece di 23,25). La gamma al prezzo va da -146,6 a -163,9, il flip su ES da circa 7.691 a circa 7.676.
- **Le confluenze**. Sono sparite NQ 28.039-28.042 (lo zero si e' spostato, e il VAH della notte e' ora 28.109) e 27.845-27.850 (il minimo della notte ora e' 27.590). Sono nate NQ 27.929-27.940 e 28.000-28.028. Restano NQ 28.090-28.102 ed ES 7.596-7.600, quest'ultima da una fonte sola.

**I "cambia idea se" delle 14:25, uno per uno**

| condizione delle 14:25 | esito alle 16:17 |
|---|---|
| NQ torna sopra 27.800 e ci resta | **avverata, finora**: dalla mezz'ora delle 15:30 NQ e' dentro lunedi' (chiusa a 28.012,25). "Nel vuoto" non vale piu' per NQ |
| NQ costruisce volume fra 27.306 e 27.800 | **in parte**: fasce sopra il 2% del volume fino a 27.670-27.680; il resto e' ancora vuoto |
| ES dopo il dato: fermo mentre NQ scende, o scende con lui | **scende con lui**: dalle 14:25 ai minimi NQ circa -1,1%, ES circa -0,9% (differenze del quadro sui numeri della fase 4). Poi ES recupera meno, e la divergenza si rovescia |
| il ricalcolo sposta i punti di cambio di centinaia di punti, o X-Ray mostra gamma positiva su ES | **no**: NQ +132 sulle scadenze tutte (e' la catena completa, non posizioni nuove), -14 sullo 0DTE; ES -15; X-Ray -163,9. Ma i regimi non concordano piu' per un'altra strada: la settimana di NQ e' passata a freno |
| in cassa i chip recuperano e NQ no | **non verificabile**: la macro e' delle 14:19, nessun dato dei chip dopo (lacuna) |
| CPI sotto le attese | **non verificabile**: il valore non e' nei dati |

## Il Quadro In Cinque Righe

1. **Macro** (14:19, prima del CPI; fase 1): rialzo FOMC del 9/12 prezzato per +29 pb (future ZQ), Polymarket +25 pb all'87,5%. Waller alle 10:00 ha aperto al mezzo punto. 10 anni 4,88% (9/11). VIX 20,06 (14:04), VXN 28,97 (9/11). CPI atteso 0,3% m/m e core 0,2%; il valore non c'e'.
2. **Posizionamento** (COT 3/11, 7 giorni; fase 2): Nasdaq NC netto +42.873 (90 pct a tre anni), piede dei venditori; S&P NC -129.414, nessuno sopra soglia; Dealer TFF corti su tutti e due (Nasdaq z -1,84). Dal POC del 3/11 alle 16:17: NQ circa -344, ES circa -46 (alle 14:19: -433,5 e -27,5).
3. **Gamma** (fase 3): NQ, convenzione A, `gex.py` 16:10: tutte -218,3 M$ per 1%, zero 28.170,4; settimana +143,9, zero 27.929,3; 0DTE +6,8, zero 28.028,2 (alle 16:17, con NQ sotto: -31,7). Call wall 0DTE 28.100, put wall di tutte 28.000. Scala 389 future per 1%. ES, X-Ray 16:16: gamma al prezzo -163,9, zeri circa 7.676 e 7.765 (SPX + base 21,9).
4. **Valore** (fase 4): discount su tutti i compositi (NQ circa 1.030 sotto il VAL del composito di cassa, ES circa 113). NQ oggi 27.792-28.090 dentro lunedi' 27.800-28.095; ES oggi 7.515,75-7.551,5, shift giu' da 7.541,75-7.600. Vuoto NQ 27.306-27.670, ES 7.454,5-7.510.
5. **Adesso** (16:17; fase 4): NQ 27.970,25, ES 7.551. CHOPPY su tutti e due (efficienza 0,14 e 0,12), velocita' proxy morta sulla barra aperta. Delta di cassa NQ -823 con il prezzo al 74% del range; ES +3.808 con il prezzo fermo sotto 7.566,25. Realizzata a 4 ore 48,5 e 30,9.

## Gli Agganci, Uno Per Uno

| fase | aggancio | esito |
|---|---|---|
| 1 | Rialzo gia' prezzato: COT coerente o in ritardo? | **niente da dire con misura**: il COT si ferma al 3/11, prima di Waller e del CPI |
| 1 | VXN 29 contro VIX 20, contango sottile: la volatilita' si comprime? | **in parte**: si e' compresso il prezzo delle opzioni di oggi (0DTE NQ da 52,6% a 38,1%; VIX 19,98, VXN ricostruito 27,7). Non il movimento: implicita sotto la realizzata a 20 sedute (-8,8 NQ, -3,0 ES), e lo 0DTE sotto la realizzata a 4 ore (48,5). Struttura: vedi contraddizione 4 |
| 1 | La divergenza dei chip si vede nel delta? | **nel prezzo si e' rovesciata**: dalla chiusura NQ -0,12%, ES -0,28%. Nel delta di cassa i segni sono opposti al prezzo relativo (NQ -823, ES +3.808). Il "fattore chip" dopo le 14:19 non si puo' controllare (lacuna) |
| 1 | Il CPI non c'e': il quadro e' "prima del dato" | **superato in parte**: la reazione e' presa dal bridge (fasi 3 e 4: minimi 27.590 alle 14:42 e 7.509). Il nesso col dato e' di orario, non misurato |
| 2 | Posizionamento contro il regime | **niente da dire con misura** fino al 13/11. La chiusura di oggi e' la data del prossimo rapporto |
| 2 | Livelli del passo 6 contro muri e zeri | **NQ 28.314**: nessun livello di gamma entro 15; il VAH 28.387 sta a 13 dallo strike 28.400 (confermato). **ES 7.597**: il picco di acceleratore di X-Ray (circa 7.587) sta a circa 2,4 dal VAL del 3/11 (7.589,75), con riserva sulla base. **NQ 30.775, ES 7.851,25**: niente |
| 2 | Forza relativa contro la correlazione | **cambiata**: il ritardo dal POC del 3/11 scende per NQ (da -433,5 a circa -344, -1,2%) e sale per ES (da -27,5 a circa -46, -0,6%). In percentuale NQ resta circa il doppio di ES. La correlazione non e' misurata (lacuna) |
| 3 | NQ 28.000-28.028, il regime cambia qui | **confermata** (gamma, order flow; `stesso_dato` falso). Il prezzo ci gira intorno: 28.035,5 alle 16:10, 27.970,25 alle 16:17 |
| 3 | NQ 28.090-28.102, muro sul bordo | **confermata** (tre fasi). Toccato una volta (28.090) e respinto (fase 4). Il massimo e il VAH della notte (28.109, `oggi_notte`) la estendono a 28.109: stesso bridge |
| 3 | Strike pesanti contro COT e valore | **28.400** sul VAH del 3/11. **27.850** dentro il nodo di oggi 27.750-27.850, a 50 punti dal VAL: una zona, non un bordo. **27.500** dentro il vuoto 27.306-27.670. **28.500**: niente. **ES**: picco circa 7.527 sul POC di cassa 7.526,25 (aggiunto dal quadro); flip della prossima seduta 7.769,74 a 2,5 dal VAH del 27/10 (7.772,25) |
| 3 | Volatilita' contro la macro | **conferma**: il premio del CPI si e' sgonfiato, e il CPI era "la prova piu' grossa" della fase 1. La fase 1 non ha numeri dopo le 14:19 |
| 4 | 28.090-28.102: con l'acceleratore il muro ha frenato? | **descrittivo, non una misura**: un tocco e un ritorno. Vicino al muro il regime e' a segnali opposti (0DTE sul suo zero, settimana in freno). Ipotesi E non provata |
| 4 | 28.000-28.015 e 27.929-27.940, fonti diverse | **confermate** (`stesso_dato` falso); il prezzo sta fra le due coppie |
| 4 | ES: valore in giu' con CHOPPY e acceleratore, coerente? | **niente da dire con misura**: l'acceleratore dice quanto, non dove. Il picco circa 7.527 sta dentro 7.509-7.566, sul POC; quello circa 7.587 sta 21 sopra il massimo di cassa. Ipotesi D smentita nel verso su 42 sedute |
| 4 | COT e divergenza | **preso**: il valore del 3/11 e' lo stesso dato del bridge, non contato due volte. La divergenza si e' rovesciata dopo il report: il COT del 3/11 non la spiega |

## I Livelli Confermati

Entra un prezzo indicato da almeno due fasi entro `soglia_punti`: **15 punti su NQ, 4 su ES**. Le vicinanze vengono da `confluenze.json` (16:18) e le ho verificate contro i rapporti. Le aggiunte del quadro sono segnate. COT e order flow leggono lo stesso bridge: fra loro una vicinanza vale meno di due fonti indipendenti. **Nessun livello e' validato come supporto o resistenza.** Distanze da NQ 27.970,25 ed ES 7.551 (16:17). **I livelli "cash" del pannello di NQ non sono usati** (lacuna 12).

| strumento | prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|---|
| NQ | 27.929-27.940 | gamma, order flow | zero A della settimana (`gex.py` 16:10); POC di lunedi' | sotto, anche la settimana passerebbe ad acceleratore; il secondo POC del blocco. Circa -35 |
| NQ | 28.000-28.028 | gamma, order flow | put wall di tutte e strike piu' pesante (28.000); zero dello 0DTE 28.028,2 (aggiunto dalla fase 3, a 13 dal POC della notte); POC di cassa 28.011 e della notte 28.015 | il centro di oggi, dove cambia il regime supposto dello 0DTE. Circa +30/+58 |
| NQ | 28.090-28.109 | order flow, gamma, COT | massimo e VAH di oggi (28.090), VAH di lunedi' (28.095), VAH della notte (28.109); call wall 0DTE (28.100); VAL della settimana del report 3/11 (28.102) | il bordo alto della bilancia, toccato una volta. Circa +120/+139 |
| NQ | 28.387-28.400 | COT e order flow, gamma | VAH del 3/11 (stesso dato in due fasi); strike pesante 28.400 | il ritorno sul valore della settimana del report. Circa +420 |
| NQ | 29.482-29.495 · 30.173-30.178 | COT, order flow | valori delle settimane dei report 3/11 e 20/10; sedute del 26, 29 e 14/10 | posizionamento, settimane. Oltre +1.500 |
| ES | circa 7.526-7.527 | gamma, order flow | picco di acceleratore di X-Ray (SPX 7.505,5 + base 21,9; aggiunto dal quadro dalla fase 3); POC della cassa di oggi | il centro del valore di oggi, dove la stima mette la copertura piu' "acceleratrice". Circa -24 |
| ES | circa 7.586,5-7.589,75 | gamma, order flow, COT | picco di acceleratore circa 7.587; swing H1 7.586,5; VAL del 3/11 | **con riserva**: conversione SPX + base. Sopra il massimo di cassa. Circa +37 |
| ES | 7.596-7.600 | COT, order flow | POC del 3/11; VAH di lunedi'; VAH della notte 7.598,75 | **una fonte sola** (`stesso_dato` vero, tutto dal bridge): il ritorno sul prezzo del report. Circa +47 |
| ES | 7.649,75-7.653,5 · 7.690 · 7.733-7.734,75 · 7.750-7.754 · 7.790,5-7.794,25 | COT, order flow | valori delle settimane dei report 27/10, 20/10, 3/11; sedute di ottobre; POC dei compositi (7.754) | posizionamento, settimane. Da +99 a +243. Il flip della prossima seduta 7.685,58 sta a 4,4 da 7.690: fuori soglia di mezzo punto |
| ES | circa 7.765-7.772 | gamma, COT e order flow | zero di X-Ray di oggi (circa 7.765) e della prossima seduta (7.769,74); VAH del 27/10 (7.772,25, stesso dato in COT e order flow) | il secondo confine stimato dal fornitore. Circa +219 |

**Non contate (`stesso_dato`)**: NQ 28.296 e 28.314 (valore del 3/11) e i valori di cassa del 13, 20 e 27/10 (29.584-29.599, 29.637, 29.757-29.770, 29.805-29.817, 29.840-29.854, 29.880-29.883, 30.712, 30.775, 30.800-30.814); ES 7.589,75 da solo, 7.609,25-7.610,25, 7.740,25-7.743,25, 7.754,5-7.758,5, 7.843,5, 7.851,25-7.855, 7.856,75. **Vicino al prezzo**: su NQ tre zone da fonti indipendenti (27.929-27.940, 28.000-28.028, 28.090-28.109); su ES solo circa 7.527, con la riserva della base.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

Regime da `confluenze.json`: **ES acceleratore** al prezzo e sullo 0DTE (X-Ray 16:16). **NQ acceleratore** al prezzo e sullo 0DTE, ma il file lo prende dalla GEX viva delle 16:17 (0DTE -31,7, con NQ sotto lo zero) e non ha la settimana. `gex.py` alle 16:10 dava lo 0DTE a +6,8 e la settimana in freno. **Vale la lettura della fase 3: segnali opposti**, con lo 0DTE che cambia segno a ogni passaggio di circa 28.026-28.028.

- **NQ 28.100**, call wall dello 0DTE, a 5 punti dal VAH di lunedi' e a 10 da quello di oggi. E' l'unico muro su un bordo. Regime vicino: segnali opposti. Toccato una volta e respinto (fase 4): un'osservazione, non una prova.
- **NQ 28.000**, put wall di tutte, con lo zero dello 0DTE a 28.028: sta sui POC di oggi, al centro del valore, non su un bordo.
- **NQ 27.929**, zero della settimana, sul POC di lunedi': un confine di regime al centro del blocco, non un muro.
- **NQ 27.850**, put wall dello 0DTE e della settimana, a 50 punti dal VAL (27.792-27.800): fuori soglia.
- **ES**: nessun muro nel file (lacuna 8). Il picco di acceleratore circa 7.527 sta sul POC di oggi, non su un bordo. Sul VAH di oggi (7.551,5) e sul massimo (7.566,25) X-Ray non mette livelli.
- **Ipotesi del video, non provata**: col freno il muro tiene, con l'acceleratore si rompe ([il bias del giorno](../../../docs/research/metodo/il-bias-del-giorno.md), ipotesi D ed E). Sulle 42 sedute di ES il verso misurato e' l'opposto (0,55 contro 0,74 del movimento atteso, p 0,24). Il grilletto e' l'order flow, e qui non diventa un segnale.

## Le Contraddizioni

1. **Il regime di NQ.** `confluenze.json` dice acceleratore su tutte e sullo 0DTE (GEX viva 16:17). `gex.py` (16:10) dice tutte acceleratore, settimana freno, 0DTE +6,8. Fra le due istantanee il prezzo ha attraversato lo zero dello 0DTE. Scrivo tutte e due; la fase 3 le chiama segnali opposti.
2. **Chi e' il piu' debole.** La fase 1 (14:19) dice NQ, appeso ai chip; la fase 2 mette il Nasdaq in testa nel posizionamento. Alle 16:17 la fase 4 vede NQ guidare il recupero (circa 1,4% dal minimo contro 0,6%) ed ES peggiore dalla chiusura (-0,28% contro -0,12%) e con il valore spostato in giu'. Le due letture hanno ore diverse; non le fondo.
3. **Prezzo e delta, a specchio.** NQ sale con delta negativo (-715 nella mezz'ora delle 15:30, -823 in cassa; anche lunedi' -1.302). ES ha delta positivo (+3.808, +2.931 nella mezz'ora delle 16:00) con il prezzo fermo sotto 7.566. Assorbimento o coperture: il dato non lo distingue.
4. **La volatilita'.** Fase 1 (14:19): implicita sopra la realizzata a 24 ore (+5,5 VXN, +6 VIX), contango sottile al 9/11. Fase 3 (16:17): implicita sotto la realizzata a 20 sedute (-8,8 e -3,0) e struttura inversa nelle catene (pendenza 4,9 e 8,2). Finestre, ore e fonti diverse (VXN di Yahoo al 9/11 contro VXN ricostruito dalla catena).
5. **Il valore di NQ sale o scende?** Il POC sale (27.940 → 28.011), i bordi scendono di 5-8 punti. Il SU del giro usa il POC, lo shift del live i bordi. La fase 4 usa lo shift: giu', non staccato.
6. **Il pannello di NQ contro le sedute.** VAH e VAL "cash ieri" 28.033 e 27.743 contro 28.095 e 27.800; notte 28.064 e 27.966 contro 28.109 e 27.797; cassa di oggi POC 27.680 contro 28.011. Non risolta: e' una lacuna (la 12), e quei livelli qui non contano.
7. **Legacy e TFF sul Nasdaq** (fase 2): gli speculatori riducono nella Legacy, gestori e fondi aggiungono nella TFF. Tassonomie diverse, non si fondono.
8. **Le trimestrali** (fase 1): la fonte non ne trova nei prossimi 14 giorni; il quadro del 9/11 dava Nvidia il 17/11. Una delle due sbaglia.
9. **Il flusso di X-Ray** (fase 3): il retail ha comprato delta da inizio giornata (+1.148,7) ma ne vende negli ultimi 30 minuti (-671,7); sullo 0DTE -1.320,4. Su SPX, non su NQ; e per la ricerca del 9/11 nessun gruppo anticipa l'indice.

## NQ Ed ES Insieme

**Dove si confermano**: il verso della reazione al dato (tutti e due giu' nel vuoto, poi su); la posizione sui mesi (a sconto); gli scalini (settimana giu', lunedi' su); il ritmo di adesso (CHOPPY, efficienza 0,12-0,14, nastro morto sulla barra aperta); gli ultimi due swing H1 a massimi e minimi decrescenti; le banche in vendita nel COT; la paura alta, con le put care su tutti e due (skew 7,4 e 8,5).

**Dove no**: il valore di oggi (NQ dentro lunedi', ES spostato in giu'); il regime delle opzioni (ES acceleratore ovunque, NQ segnali opposti); la distanza dal cambio (NQ sul cambio dello 0DTE, ES circa 1,7% sotto); il delta di cassa (NQ negativo con il prezzo su, ES positivo col prezzo fermo); il recupero dal minimo (NQ circa 380 punti, ES circa 42); gli speculatori nel COT.

**Chi guida**: nel movimento NQ, con piu' volatilita' (realizzata a 4 ore 48,5 contro 30,9). Nella struttura del giorno il piu' debole e' ES. Alle 14:25 era il contrario. Nessuno studio prova che una divergenza fra i due indichi il verso.

**Il passaggio di informazione fra le opzioni dei due indici e' un'ipotesi non provata.** La ricerca del 9/11 (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`, "La risposta breve", come la cita la fase 3) non trova paper secondo cui la gamma, i muri o lo zero di un indice spieghino l'altro, ne' chi guida fra ES e NQ. I pezzi verificati parlano di flusso, non di livelli (Hasbrouck sugli E-mini; Le Coz e altri: la pressione nasce sullo strumento piu' liquido e muove i correlati nella stessa finestra, senza prevedere). Oggi il regime acceleratore di ES e quello misto di NQ stanno accanto; i prezzi non si convertono.

## Gli Orari Di Oggi

Italia e New York in ora solare: la cassa 09:30-16:00 di New York e' 15:30-22:00 italiane (14:30-21:00 UTC).

| ora italiana | evento | cosa puo' cambiare del quadro |
|---|---|---|
| ora, fino alle 21:30 | cassa in bilancia | il quadro vale finche' NQ resta in 27.792-28.095 ed ES vicino a 7.515-7.566: un'uscita con scambi lo rende vecchio |
| 21:30-22:00 | ultima mezz'ora | la finestra di BDLM (prosecuzione; sui future S&P solo con gamma negativa): ipotesi A e B, non provate |
| 22:00 | chiude la cassa, scadono le opzioni di oggi | spariscono lo zero 28.028, il call wall 28.100 e il put wall 27.850 dello 0DTE; la chiusura e' il "prezzo alla data" del prossimo COT |
| mer 11/11 | nessun evento USD | la volatilita' NQ dell'11/11 (44,5%) sopra quella di oggi non ha un evento a calendario (fase 3): non spiegata |
| 12/11 14:30 · 13/11 14:30 e 21:30 | sussidi; PPI (attesa 0,4% da 1,3%); COT con i dati di oggi | la seconda prova d'inflazione; il COT che vede il 5/11, il 9/11 e oggi supera la fase 2 |
| 20/11 · 9/12 | scadenza mensile SPX (X-Ray -30,1) · FOMC | regime di ES della mensile · la decisione prezzata |

## Cosa Smentirebbe Il Quadro

- NQ accetta prezzi sopra 28.095-28.109 o sotto 27.792 e ci costruisce volume: la bilancia con lunedi' finisce.
- ES torna dentro 7.541,75-7.600 e ci costruisce valore: la divergenza sul valore sparisce. O ES scende sotto 7.510 mentre NQ resta nel blocco: la divergenza diventa di verso.
- NQ resta sotto 27.929 (le opzioni di NQ tornerebbero tutte acceleratore, come ES) o sopra 28.170 (freno): i "segnali opposti" non valgono piu'.
- X-Ray su ES con la gamma al prezzo positiva, o ES sopra circa 7.676.
- Il delta di cassa che gira (NQ positivo mentre sale, ES negativo): cade la contraddizione 3.
- Venerdi' gli speculatori del Nasdaq che tolgono molto rialzo, o le banche che ricomprano.

## Cosa Non Sappiamo

- Il valore del CPI; la macro e il COT sono di prima del dato; nessun dato dei chip dopo le 14:19.
- Il segno dei dealer: supposto su NQ, stimato da OptionsDepth su ES con un metodo non pubblicato. L'OI e' di ieri.
- Il COT ha 7 giorni; nessuna soglia COT e' validata.
- Nessun livello e' provato come supporto o resistenza; l'ipotesi D e' smentita nel verso su ES, la E non e' provata.
- Il quadro e' un'istantanea delle 16:18: nessuna raccolta dopo.

## Le Lacune Del Collettore

1. Il valore del CPI non c'e': `esiti` vuoto, e nessuna raccolta della macro dopo l'evento (`macro.json` alle 14:19) (fasi 1, 3, 4).
2. Ampiezza del Nasdaq-100 per titolo: HTTP 403 (fase 1).
3. VIX9D, VIX3M, VXN e 10 anni fermi al 9/11; 2YY=F al 13/10; nessun prezzo dei chip (SMH, NVDA) dopo le 14:19, per cui un "cambia idea se" del quadro delle 14:25 non si verifica (fasi 1 e 5).
4. Mancano le notizie del pomeriggio e della sera del 9/11; titoli datati male passano per freschi (fase 1).
5. Trimestrali vuote anche per l'S&P, in contrasto con Nvidia il 17/11 del quadro del 9/11 (fasi 1 e 5).
6. COT: manca `prima_del_rollover`; percentili a tre anni solo per l'ultimo report; manca lo z52 del livello del netto e l'ora di pubblicazione; `composito_di_cassa_90` di ES con 27 sedute; `nodi_da_5_punti` di ES larghi 1 punto (fase 2).
7. La correlazione NQ-ES non e' misurata (fasi 2 e 5).
8. `gamma.xray.in_prezzi_di_es`: `flip` vuoto, freno e acceleratore nulli, mentre `livelli` e `profilo_gamma` hanno due zeri. Per questo `dati-ES/confluenze.json` non ha nessun livello di gamma, e i prezzi di ES di X-Ray qui sono SPX + base, "circa" (fasi 3 e 5).
9. Manca il flusso di X-Ray contro lo storico; la GEX viva non ha la settimana, e il `regime` di `confluenze.json` di NQ la ignora (fasi 3 e 5).
10. `confluenze.json` di NQ non porta lo zero dello 0DTE (28.028,2, a 13 dal POC della notte) ne' gli estremi della notte: li ha aggiunti il quadro dai rapporti (fase 5).
11. La tab 4 Range non e' registrata nel bridge; `barre_range` vuoto su tutti e due (fase 4).
12. **I livelli al prezzo (`alLivello`) del pannello di NQ non coincidono con le sedute**, e l'incoerenza sta nello stesso pannello (VAH/VAL cash ieri 28.033 e 27.743 contro 28.095 e 27.800; notte 28.064 e 27.966 contro 28.109 e 27.797; cassa di oggi POC 27.680 contro 28.011; "min cash" 27.590, che e' il minimo delle 14:42, prima della cassa). Ne dipende il livello "in gioco" (VAL notte 27.966). **Ipotesi non verificata** (fase 4): i livelli "cash" sono calcolati sulla finestra estiva 13:30-20:00 UTC invece di 14:30-21:00. Era gia' cosi' alle 14:25. Qui non sono usati come aggancio (fasi 4 e 5).
13. Il pannello di ES non ha livelli, ne' CVD, ne' livello in gioco, ne' veti (fase 4).
14. Il composito di cassa "90" ha 48 sedute su NQ e 27 su ES, e non dice se le sedute prima del rollover sono aggiustate (fase 4).

## Per Il Giro

Il blocco QUADRO e' sostituito in `docs/research/giornate/NQZ6-2026-11-10.md` ed `ESZ6-2026-11-10.md`; la sezione 1. Stato di quei file descrive ancora la raccolta di prima del CPI e va aggiornata da chi scrive la cronaca. Il quadro si rifa se NQ o ES escono dalla bilancia con scambi, dopo la chiusura delle 22:00 (scadono i livelli dello 0DTE), e venerdi' 13/11 dopo le 21:30.
