# Fase 5 · Il Quadro · martedi' 10 novembre 2026 · NQZ6 ed ESZ6 insieme

**Stato**: parziale (tutto e' raccolto **prima del CPI delle 14:30 e prima della cassa**; manca la tab 4 Range su tutti e due, il pannello di ES non ha livelli, la GEX viva di NQ e' ferma a ieri sera).
**Dati**: i quattro rapporti di oggi, tutti congiunti e tutti nuovi (`1-macro.md` raccolta 14:19, `2-cot.md` 14:19, `3-gamma.md` GEX di NQ 14:16 e X-Ray 14:23-14:25, `4-orderflow.md` 14:25); `dati/confluenze.json` (NQ, soglia 15 punti) e `dati-ES/confluenze.json` (ES, soglia 4 punti); controllati `dati/in-breve.json` (`quattro_domande.regime`). COT: report del 3/11, pubblicato il 6/11, 7 giorni. VIX 14:04; VXN, VIX9D, VIX3M alla chiusura del 9/11. Paper: `quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`.
**Prezzi di riferimento**: **NQZ6 27.911,25, ESZ6 7.575,25 alle 14:25** (`oggi_notte`, ultimo). **Avvertenza dell'orchestratore, fuori da `dati/` e non verificata qui**: al giro delle circa 14:35 NQZ6 era a **27.705,75**, con il range del giorno salito da 264 a 411 punti. Il CPI ha mosso il prezzo dopo la raccolta: questo quadro descrive il mercato di prima del dato. Il prezzo di ES dopo il dato non lo conosco.

**In una riga**: prima del CPI i due future aspettavano dentro la fascia di ieri, con le opzioni in modalita' acceleratore su tutti e due e NQ piu' debole per i chip; il dato ha portato NQ sotto quella fascia, in un tratto quasi senza scambi, e il quadro va riletto dopo le 15:30.

## In Parole Semplici

**Il punto**: fino alle 14:25 NQ ed ES aspettavano l'inflazione nella fascia di prezzi scambiata ieri, NQ piu' debole per colpa dei chip. Per tutti e due le opzioni dicono che chi le vende tenderebbe ad assecondare i movimenti. Dopo il dato NQ e' sceso sotto quella fascia, in una zona dove ieri si e' scambiato pochissimo. Di ES dopo il dato non sappiamo nulla. Tutto qui sotto e' di prima del dato.

**Dal piu' ampio al piu' vicino**

1. **Il mondo**: la banca centrale americana alzera' i tassi a dicembre quasi certamente (circa 9 su 10), e un suo governatore stamattina ha aperto al mezzo punto; la paura sul Nasdaq e' a 29, sull'S&P a 20.
   → Sui tassi NQ ed ES sono uguali; a separarli sono i chip (Nvidia), e NQ e' il piu' fragile dei due.
2. **Le posizioni** (fotografia di martedi' 3): sul Nasdaq gli speculatori sono carichi al rialzo, sull'S&P al ribasso; le banche vendono su tutti e due.
   → Su chi specula divergono, sulle banche concordano. NQ resta circa 430 punti sotto il prezzo di quel giorno, ES quasi ci e' tornato (circa 27 sotto).
3. **Le opzioni**: per NQ (stima nostra, segno supposto) e per ES (stima di un fornitore) chi vende le opzioni si coprirebbe nel verso del movimento; NQ e' piu' vicino al cambio (circa 130 punti sopra, alle 14:25), ES piu' lontano (circa 115 punti di ES, l'1,5%).
   → Concordano. Questo dice quanto ci si puo' muovere, non in che verso; le opzioni NQ di oggi prezzavano circa 435 punti per il dato.
4. **Le settimane**: tutti e due stanno sotto il valore dei mesi, NQ circa 1.100 punti sotto il bordo basso, ES circa 90.
   → Stesso verso, profondita' molto diversa: la debolezza di lungo periodo e' di NQ.
5. **I giorni**: la settimana scorsa uno scalino in giu', lunedi' uno in su, identici nei due; lunedi' e' salito cosi' in fretta da lasciare sotto un tratto vuoto (NQ 27.306-27.800, ES 7.454-7.542).
   → E' lo stesso mercato. Il tratto vuoto, in teoria, si attraversa in fretta (lettura del live, non provata).
6. **Adesso**: alle 14:25 tutti e due erano dentro la fascia di ieri, a zig-zag e col nastro fermo; NQ aveva ceduto circa 200 punti dal massimo della notte, ES quasi niente. Alle 14:35, dopo il dato, NQ era a 27.705,75, circa 95 punti sotto il bordo basso di ieri.
   → NQ ha guidato la notte e la reazione al dato. Per ES manca il numero, quindi la divergenza dopo il dato non si puo' dire.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.800 · ES circa 7.542 | il bordo basso della fascia di ieri, dove comincia il tratto vuoto | NQ e' gia' sotto (14:35): restarci e costruire scambi vuol dire che la bilancia di ieri e' finita; tornarci sopra vuol dire che il dato e' stato riassorbito |
| NQ circa 28.040-28.100 | due studi insieme: il cambio delle opzioni e il bordo alto della notte (28.040); il muro delle opzioni di oggi, il bordo alto di ieri e la settimana del rapporto (28.100) | sopra, in teoria, chi vende le opzioni smetterebbe di inseguire il prezzo |
| ES circa 7.597-7.600 | il bordo alto di ieri, il massimo di ieri e il prezzo del giorno del rapporto | e' dove ES tornerebbe sul prezzo delle posizioni del 3/11 (una sola fonte, il nostro feed) |
| ES circa 7.690 | il cambio delle opzioni stimato dal fornitore, sul prezzo centrale della settimana del 27/10 | sopra, per la stima, chi vende le opzioni passerebbe a frenare |

**Quando**: 14:30 CPI (gia' uscito, il valore non e' nei file) · 15:30 apre la cassa e X-Ray riparte con il prezzo vero · 21:30-22:00 l'ultima mezz'ora · 22:00 scadono le opzioni di oggi · giovedi' 14:30 sussidi · venerdi' 14:30 prezzi alla produzione, 21:30 il nuovo rapporto sulle posizioni (con la chiusura di oggi).
**Cambia idea se**: NQ torna sopra 27.800 e ci resta (il dato riassorbito); ES dopo il dato resta fermo mentre NQ scende, o scende con lui (la divergenza si chiarisce); dopo le 15:30 il ricalcolo delle opzioni sposta i punti di cambio di centinaia di punti, o X-Ray mostra su ES la gamma al prezzo positiva; in cassa i chip recuperano e NQ no.
**Quanto e' provato**: prezzi, volumi e posizioni sono misurati. Cosa fanno i venditori di opzioni e' un modello: su NQ il segno e' supposto, su ES lo stima un fornitore, e sulle nostre 42 sedute di ES il "modo acceleratore" del mattino non ha allargato la giornata. Che un prezzo tenga, o che il vuoto si attraversi in fretta, nessuno studio lo prova su NQ.

**Le parole**: **cassa** = la seduta di Wall Street, 15:30-22:00 italiane; **valore** = la fascia dove passa il 70% del volume; **a sconto** = sotto il valore dei mesi; **acceleratore / freno** = chi vende le opzioni insegue il prezzo / lo contrasta; **punto di cambio** = il prezzo dove si passa dall'uno all'altro; **muro** = il prezzo dove la copertura delle opzioni pesa di piu'; **tratto vuoto** = prezzi attraversati con pochissimi scambi; **CPI** = l'inflazione dei prezzi al consumo.

## Cosa E' Cambiato Da Ieri

- Lunedi' ha chiuso con un valore staccato sopra venerdi' su tutti e due (NQ 27.800-28.095, ES 7.541,75-7.600): l'uscita dalla pausa che il quadro del 9/11 lasciava aperta ha tenuto in cassa (fase 4).
- Lo zero dello 0DTE di NQ a 27.230 e' scaduto con le opzioni di ieri. Oggi `gex.py` (14:16) mette lo 0DTE in acceleratore, con lo zero a 28.042 (fase 3).
- Il ritardo dal 3/11 si e' ridotto: NQ da -3,38% a -1,49%, ES da -1,66% a -0,35% (fase 2).
- Il CPI non c'era ieri e non c'e' oggi nei file: e' uscito fra la raccolta e questo quadro.

## Il Quadro In Cinque Righe

1. **Macro**: rialzo FOMC del 9/12 prezzato per +29 pb (117% di un passo; future ZQ, 14:09), Polymarket +25 pb all'87,5% e +50 pb al 4,5% (14:19); Waller alle 10:00, NQ -152 ed ES -25, recuperati in un'ora. 10 anni 4,88% (Treasury, 9/11), -36 pb in 20 sedute. VIX 20,06 (14:04, 81 pct), VXN 28,97 (9/11, 90 pct), contango sottile al 9/11. A 20 giorni NQ=F -9,37%, ES=F -3,56%, SMH -17,53%, RSP +3,64% (Yahoo). CPI: attese 0,3% m/m e core 0,2%; il valore non c'e'.
2. **Posizionamento**: COT del 3/11, 7 giorni. Nasdaq NC netto +42.873 (90 pct a 3 anni), variazione -5.966 (piede dei venditori, z -0,53); S&P NC -129.414 (36,2 pct), +4.954, nessuno sopra soglia. TFF Dealer Nasdaq -27.015 (z -1,84, netto allo 0,6 pct), S&P -48.981 (z -1,05). Dal POC del 3/11 alle 14:19: NQ -433,5, ES -27,5.
3. **Gamma**: NQ, convenzione A (segno supposto), `gex.py` 14:16, future 27.857,5: tutte -150,2 M$ per 1%, zero 28.038,7; entro 7 giorni -22,3, zero 27.888 (piatto, una zona); 0DTE -87,9, zero 28.042, call wall 28.100, put wall 27.850, mossa attesa 435 punti (vol ATM 52,6%). Scala: 270 future per 1%, lo 0,05% del volume medio di cassa. ES, X-Ray 14:23 su spot SPX di ieri: gamma al prezzo -146,6 (acceleratore), flip 7.691,34 e 7.760,57 di ES, acceleratore piu' forte 7.496,25.
4. **Valore**: compositi di cassa a 20 sedute NQ 28.567-30.814, ES 7.614,5-7.811,25: discount su tutti i compositi. Lunedi' 9/11 NQ 27.800-28.095 (POC 27.940), ES 7.541,75-7.600 (POC 7.569,5), staccati sopra venerdi'. Vuoto NQ 27.306-27.800, ES 7.454,5-7.541,75.
5. **Adesso**: alle 14:25 NQ 27.911,25 (-0,334% dalla chiusura), ES 7.575,25 (+0,043%); notte NQ 27.844,75-28.109 (264 punti), ES 7.566-7.598,75 (33); CHOPPY su tutti e due (efficienza 0,06 e 0,01), velocita' proxy morta sulla barra aperta. Alle circa 14:35 (orchestratore) NQ 27.705,75, range 411.

## Gli Agganci, Uno Per Uno

| fase | aggancio | esito |
|---|---|---|
| 1 | Rialzo gia' prezzato: COT coerente o in ritardo? | **niente da dire con misura**: il COT si ferma al 3/11, prima di Waller, del 5/11 e del 9/11. Le banche vendono su tutti e due, ma nessuno misura il legame con la Fed |
| 1 | VXN 29 contro VIX 20, contango sottile: la gamma conferma una volatilita' che si comprime? | **contraddizione**: la fase 3 vede i dealer in acceleratore su tutti e due (nessuna calma attesa da qui, [BB]), l'implicita sotto la realizzata a 20 sedute e la catena NQ in struttura inversa per il CPI. Si comprime solo il breve dell'S&P, e solo al 9/11 |
| 1 | La divergenza dei chip si vede nel delta? | **nel prezzo si', nel delta no in modo netto**: notte NQ -0,33% contro +0,04%, escursione 264 contro 33 (fase 4). Nell'ora di Waller i delta divergono (NQ -281, ES +1.867); nelle ore 12-14 ES ha delta negativo (-437, -648, -797) con il prezzo fermo, NQ misto (+61, +211, -241) |
| 1 | Il CPI non c'e': quadro "prima del dato" | **preso**: e' l'avvertenza in testa. La reazione si legge dal bridge dopo le 14:30 |
| 2 | Posizionamento contro il regime | **niente da dire con misura** fino al rapporto del 13/11 |
| 2 | Livelli del passo 6 contro muri e zero | **NQ 28.314**: nessun livello di gamma entro 15 punti; il VAH del 3/11 (28.387) sta a 13 dallo strike pesante 28.400 (confermato, sotto). **NQ 30.775**: la catena lontana e' povera, niente da dire. **ES 7.597** e **7.851,25**: nessun livello di X-Ray vicino. Il flip 7.691 cade sul POC della settimana del 27/10 (7.690) |
| 2 | Forza relativa contro la correlazione NQ-ES | **conferma** con la fase 1 (20 giorni -9,37% contro -3,56%) e con la fase 4 (sconto di circa 1.090 contro 89 punti). La correlazione non e' misurata (lacuna) |
| 3 | NQ 28.095-28.102, muro sul bordo con acceleratore | **confermata** dal collettore (`stesso_dato` falso, tre fasi). Il nome giusto e' **call wall 0DTE** (`gex.py` 14:16); "put wall" viene dalla GEX viva di ieri |
| 3 | NQ 28.039-28.042, zero e VAH della notte | **confermata** (gamma, order flow). **Riserva**: il pannello chiama VAH della notte 28.064, non 28.041 (contraddizione 4) |
| 3 | Strike pesanti contro COT e valore | **27.850**: a 5,25 punti dal minimo della notte 27.844,75 (fasi 1 e 4): l'aggiungo io, il collettore non legge gli estremi della notte. **28.400**: sul VAH del 3/11. **27.500**, lo strike piu' pesante, cade dentro il vuoto 27.306-27.800: una zona, non un bordo. **28.500**: niente |
| 3 | Volatilita' contro la macro | **conferma**: lo 0DTE di NQ al 52,6% contro la realizzata a 24 ore di 23,8 e' il premio del CPI, la "prova piu' grossa" della fase 1. **Contraddizione** sul confronto implicita-realizzata (la 2) |
| 4 | NQ 28.095-28.102, call o put wall? | **risolto dalla fase 3**: vale `gex.py`, call wall |
| 4 | Prezzo sotto zero e VAH della notte: coerente con un acceleratore? | **coerente, descrittivo**: sotto lo zero il regime supposto e' acceleratore. Ma lo zero della settimana (27.888) e' piatto, una zona, e alle 14:25 NQ ci stava sopra |
| 4 | Valore del 3/11 = settimana del COT | **preso**: stesso dato del bridge, non contato come conferma |
| 4 | ES: acceleratore piu' forte 7.496,25 dentro il vuoto; divergenza con il COT | **coincidenza fra una zona e un livello**, fuori soglia da ogni bordo (45 punti sotto il VAL di lunedi'): ipotesi, non provata. La divergenza va nel verso del COT (NQ piu' lontano dal prezzo del report), senza misura che la leghi |

## I Livelli Confermati

Entra un prezzo indicato da almeno due fasi entro `soglia_punti`: **15 punti su NQ, 4 su ES**. Le vicinanze vengono dal collettore (14:25) e le ho verificate contro i rapporti. COT e order flow leggono lo stesso bridge con costruzioni diverse: fra loro due una confluenza vale meno di due fonti indipendenti. **Nessun livello e' validato come supporto o resistenza.** Le distanze sono dai prezzi delle 14:25; per NQ, fra parentesi, quelle da 27.705,75 (giro delle 14:35, orchestratore).

| strumento | prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|---|
| NQ | 27.306-27.316 | macro, order flow | apertura della cassa del 9/11 (27.316,25); VAH di venerdi' e fondo del vuoto (27.306) | dove il rimbalzo di lunedi' sarebbe cancellato. Debole: stesso bridge. Circa -600 (-395) |
| NQ | 27.844,75-27.850 | order flow e macro, gamma | minimo della notte (stesso dato del bridge in due fasi); put wall 0DTE e della settimana, primo peso B | dove pesa di piu' la copertura delle put di oggi. Aggiunta del quadro. Circa -63 (+142): il dato l'ha gia' attraversato |
| NQ | 28.038,7-28.042 | gamma, order flow | zero gamma A, tutte e 0DTE (14:16); VAH della notte (`oggi_notte`) | il confine del regime supposto. Circa +130 (+335) |
| NQ | 28.095-28.102 | order flow, gamma, COT | VAH di lunedi'; call wall 0DTE e strike pesante (+17,7); VAL della settimana del report 3/11 | il muro sul bordo alto della bilancia. Circa +185 (+390) |
| NQ | 28.387-28.400 | COT e order flow, gamma | VAH del 3/11 (stesso dato in due fasi); strike pesante 28.400 (+26,0) | il ritorno sul valore della settimana del report. Circa +480 |
| NQ | 29.482-29.495 | COT, order flow | VAH della settimana del report 3/11; VAL 29/10, POC 26/10 | posizionamento, settimane. Circa +1.575 |
| NQ | 30.173-30.178 | COT, order flow | VAH della settimana del report 20/10; POC 14/10 | posizionamento, settimane. Circa +2.265 |
| ES | 7.597-7.600,5 | COT, order flow, macro | POC del 3/11, data del report; VAH di lunedi'; massimo di lunedi' | **con riserva**: il collettore lo segna `stesso_dato` per il 7.597, ma sono sedute diverse; tutto dal bridge. Il ritorno sul prezzo del report. Circa +23 |
| ES | 7.649,75-7.653,5 | COT, order flow | VAL della settimana del report 27/10; VAL 23/10 | posizionamento, settimane. Circa +76 |
| ES | 7.690-7.691,34 | gamma, COT, order flow | flip di X-Ray; POC della settimana del report 27/10; POC 22/10 | il confine del regime stimato dal fornitore. Circa +115 |
| ES | 7.733-7.734,75 | COT, order flow | VAL della settimana del report 20/10; VAL 19/10 | posizionamento, settimane. Circa +158 |
| ES | 7.750-7.754 | COT, order flow | POC della settimana del report 3/11; POC dei compositi 20 e 90; VAH della settimana 27/10 | il centro del valore dei mesi. Circa +177 |
| ES | 7.760,25-7.761,5 | gamma, order flow | secondo flip di X-Ray; VAH 29/10, VAL 28/10 | il secondo confine stimato. Circa +185 |
| ES | 7.790,5-7.794,25 | COT, order flow | VAH della settimana del report 20/10 e 3/11; POC 15/10 | posizionamento, settimane. Circa +217 |

**Non contate (`stesso_dato`)**: NQ 28.296 e 28.314 (valore del 3/11), i valori di cassa del 13, 20 e 27/10 (29.584-29.599, 29.637, 29.757-29.770, 29.805-29.817, 29.840-29.854, 29.880-29.883, 30.712, 30.775, 30.800-30.814); ES 7.589,75, 7.609,25-7.610,25, 7.740,25-7.743,25, 7.754,5-7.758,5, 7.772,25-7.776,25, 7.843,5, 7.851,25-7.855, 7.856,75. **Vicino al prezzo** solo NQ 27.845-27.850 (sotto) e 28.039-28.102 (sopra) passano il filtro con una fonte indipendente; su ES vicino c'e' solo 7.597-7.600,5, da una fonte sola.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

Regime da `confluenze.json`: **ES acceleratore** al prezzo e sullo 0DTE (X-Ray, spot di ieri). **NQ: il file dice "segnali opposti" (0DTE in freno), ma lo prende dalla GEX viva di ieri alle 21:37** (prezzo 28.091,5, 0DTE gia' scaduto; `in-breve.json`, `quattro_domande.regime`). **Vale la fase 3**: `gex.py` alle 14:16 mette in acceleratore tutte e tre le scadenze, con la settimana quasi piatta.

- **NQ 28.100**, call wall dello 0DTE, a 5 punti dal VAH di lunedi' (28.095), in acceleratore.
- **NQ 28.039-28.042**, lo zero sul VAH della notte: e' un confine di regime, non un muro.
- **NQ 27.850**, put wall dello 0DTE, a 5 punti dal minimo della notte: un estremo, non un bordo del valore. Il VAL di lunedi' (27.800) sta a 50 punti, fuori soglia. Il giro delle 14:35 lo da' gia' attraversato.
- **ES**: nessun muro entro 6 punti dai bordi di lunedi' (fase 3). I flip cadono su prezzi di sedute vecchie (7.690, 7.760), non sui bordi di ieri.
- **Ipotesi del video, non provata**: col freno il muro tiene, con l'acceleratore si rompe ([il bias del giorno](../../../../../docs/06-lettura-dal-vivo/procedure/il-bias-del-giorno.md), ipotesi D ed E). Sulle 42 sedute di ES il verso misurato e' l'opposto (0,55 contro 0,74 del movimento atteso, p 0,24). Il grilletto non sono le opzioni: e' l'order flow, e qui non diventa un segnale.

## Le Contraddizioni

1. **Il regime dello 0DTE di NQ.** `confluenze.json` e `quattro-domande-NQZ6.json` dicono freno, dalla GEX viva di ieri; `gex.py` (14:16) dice acceleratore (-87,9). Le due fonti hanno eta' diverse. Prendo `gex.py` e scrivo l'altra.
2. **L'implicita contro la realizzata.** Fase 1: le opzioni costano piu' del movimento (VXN contro le 24 ore, +5,5; VIX +6). Fase 3: NQ si muove piu' del prezzato (VXN contro 20 sedute, -7,5; ES -2,9). Cambia la finestra. Anche la realizzata a 20 giorni cambia con la fonte: NQ 33,8 (Yahoo, fase 1) contro 36,5; ES 21,4 contro 23,0. Il VIX e' 20,06 (14:04) per la fase 1 e 20,15 per la 3.
3. **La struttura della volatilita'.** Per la fase 1 c'e' contango sottile (VIX9D < VIX < VIX3M, al 9/11); per la fase 3 la catena di NQ e' inversa (pendenza 9,6), perche' lo 0DTE contiene il CPI. Indici e date diversi: non si fondono.
4. **Il VAH della notte di NQ.** `oggi_notte` dice 28.041, il pannello 28.064; il VAH di lunedi' per il pannello e' 28.033, per le sedute 28.095. La confluenza 28.039-28.042 regge solo su `oggi_notte`. Il pannello non dichiara la convenzione.
5. **Prezzo e delta di ES.** ES e' il piu' forte dei due nel prezzo, ma nelle ultime tre ore ha il delta piu' negativo (fino a -797 l'ora) col prezzo fermo; anche lunedi' e' salito con delta di cassa negativo (-15.579), e cosi' NQ (-1.302). La fase 1 da' per NQ, all'ora 15 di lunedi', un delta orario di +2.902: e' un'ora, non la seduta. Assorbimento o coperture prima del dato, il dato non lo distingue.
6. **Legacy e TFF sul Nasdaq.** Gli speculatori riducono (-5.966) nella Legacy, mentre nella TFF gestori e fondi speculativi aggiungono (+7.756 e +7.772). Le tassonomie sono diverse e non si fondono.
7. **Le trimestrali.** Oggi il collettore non trova trimestrali nei prossimi 14 giorni fra le grandi del Nasdaq. Il quadro del 9/11 dava i conti di Nvidia il 17/11 sera. Una delle due fonti sbaglia, o manca una data non confermata: la fase 1 lo sospetta.
8. **Due istantanee del pannello di NQ** (`pannello.json` e `giro.txt`): efficienza 0,06 contro 0,04, "niente in gioco" contro "POC Europa 27.895". Vale `pannello.json`.

## NQ Ed ES Insieme

**Dove si confermano**: il regime delle opzioni (acceleratore al prezzo e sullo 0DTE, il cambio sopra il prezzo); la posizione rispetto al valore (a sconto sui mesi, dentro lunedi' alle 14:25); gli scalini (settimana giu', lunedi' su) e il vuoto lasciato lunedi'; il ritmo prima del dato (CHOPPY, nastro morto, un picco di volume alla barra delle 14:24); le banche in vendita nel COT; nessun rollover; la paura alta, con le put care.

**Dove no**: la notte (NQ -0,33% e 264 punti di escursione, ES +0,04% e 33); la struttura oraria (NQ si stringe, ES si allarga); la profondita' nello sconto e nel ritardo dal 3/11 (NQ circa 4 volte ES in percentuale); gli speculatori nel COT (Nasdaq lunghi, S&P corti); la distanza dal cambio delle opzioni (NQ 0,66% con la settimana piatta, ES 1,54% con ogni scadenza negativa); il delta delle ultime ore.

**Chi guida**: NQ, nel mese, nella notte e nella prima reazione al dato (l'unica nota). Il fattore che separa i due e' il gruppo dei chip (fase 1), non i tassi. Nessuno studio prova che una divergenza fra i due indichi il verso.

**Il passaggio di informazione fra le opzioni dei due indici e' un'ipotesi non provata.** La ricerca del 9/11 non trova paper secondo cui la gamma, i muri o lo zero di un indice spieghino l'altro. I pezzi verificati parlano di flusso: Hasbrouck (scoperta del prezzo sugli E-mini, ma S&P e Nasdaq-100 stimati separatamente); Le Coz e altri (la pressione nasce sullo strumento piu' liquido e muove i correlati nella stessa finestra, senza prevedere); Chordia e altri (il flusso delle opzioni di Russell 2000 e Nasdaq-100 sommati sull'S&P a una settimana; le opzioni SPX non predicono). Il flusso di X-Ray di oggi (il retail compra delta, +452,6; i firm vendono, -93,8) e' su SPX: per la ricerca del 9/11 il retail va contro il prezzo in 33 sedute su 35, e nessun gruppo anticipa l'indice. Non si porta su NQ. Qui regimi, segni e volatilita' stanno accanto, e i prezzi non si convertono.

## Gli Orari Di Oggi

Italia e New York in ora solare: la cassa 09:30-16:00 di New York e' 15:30-22:00 italiane (14:30-21:00 UTC).

| ora italiana | evento | cosa puo' cambiare del quadro |
|---|---|---|
| 14:30 | CPI e core di ottobre (attese 0,3% e 0,2%; precedente 0,6% e 0,3%) | **gia' uscito**, il valore non e' nei file: la probabilita' del mezzo punto, la volatilita' dello 0DTE, gli zeri |
| 15:30 | apre la cassa; X-Ray riparte con lo spot di SPX vero | si rileggono il regime di ES e la GEX di NQ, e nasce il valore di oggi: si vede se NQ costruisce scambi nel vuoto |
| 21:30-22:00 | ultima mezz'ora | la finestra di BDLM (prosecuzione con gamma negativa sui future S&P): ipotesi A e B, non provate |
| 22:00 | chiude la cassa, scadono le opzioni di oggi | spariscono lo zero 28.042 e i muri 27.850 e 28.100; la chiusura e' il "prezzo alla data" del prossimo COT |
| 12/11 14:30 · 13/11 14:30 e 21:30 | sussidi; PPI (attesa 0,4% da 1,3%); COT con i dati di oggi | la seconda prova d'inflazione; il COT che vede il 5/11 e il 9/11 supera la fase 2 |
| 20/11 · 9/12 | scadenza mensile SPX (X-Ray -32,4) · FOMC | regime di ES della mensile · la decisione prezzata |

## Cosa Smentirebbe Il Quadro

- NQ torna sopra 27.800 e ricostruisce dentro la fascia di lunedi': l'uscita del dato e' riassorbita e "nel vuoto" non vale piu'.
- NQ costruisce volume fra 27.306 e 27.800: il tratto smette di essere vuoto.
- Il prezzo di ES dopo il dato: se scende quanto NQ, la divergenza dei chip sparisce; se resta fermo, si conferma.
- Dopo le 15:30 X-Ray mostra su ES la gamma al prezzo positiva o un flip vicino; o il ricalcolo della GEX di NQ sposta lo zero di centinaia di punti: i regimi non concordano piu'.
- In cassa i chip (SMH) recuperano e NQ no: cade il "fattore chip" della fase 1.
- Il CPI sotto le attese e la probabilita' del rialzo che scende; venerdi' gli speculatori del Nasdaq che tolgono molto rialzo, o le banche che ricomprano.

## Cosa Non Sappiamo

- Il valore del CPI, e il prezzo di ES dopo il dato. Il prezzo di NQ delle 14:35 viene dall'orchestratore e non dai file.
- Il segno dei dealer: supposto su NQ, stimato su ES da OptionsDepth con un metodo non pubblicato. La catena lontana di NQ e' povera (la trimestrale di dicembre e' quotata al 16%).
- Il COT ha 7 giorni; nessuna soglia COT e' validata.
- Nessun livello e' provato come supporto o resistenza; l'ipotesi D e' smentita nel verso su ES, la E non e' provata.

## Le Lacune Del Collettore

1. `esiti` vuoto: il CPI non c'e' nemmeno con `uscito` nullo e il perche' (fase 1). E nessuna raccolta dopo l'evento: il giro delle 14:35 non e' in `dati/` (fase 5).
2. Ampiezza del Nasdaq-100 per titolo: HTTP 403 (fase 1).
3. VIX9D, VIX3M, VXN e 10 anni di oggi fermi al 9/11; 2YY=F fermo al 13/10 (fase 1).
4. Mancano le notizie del pomeriggio e della sera del 9/11; titoli datati male passano per freschi (fase 1).
5. Trimestrali vuote anche per l'S&P, in contrasto con i conti di Nvidia del 17/11 del quadro di ieri (fasi 1 e 5).
6. COT: manca `prima_del_rollover`; i percentili a tre anni ci sono solo per l'ultimo report; manca lo z52 del livello del netto; manca l'ora di pubblicazione; `composito_di_cassa_90` di ES ha 27 sedute; `nodi_da_5_punti` di ES sono larghi 1 punto (fase 2).
7. La correlazione NQ-ES non e' misurata (aggancio della fase 2).
8. GEX viva di NQ ferma a ieri alle 21:37 (60.445 secondi). Da li' vengono i regimi e i muri di `quattro-domande-NQZ6.json`, **e il `regime` di `dati/confluenze.json` e `in-breve.json`, senza avviso dell'eta'** (fasi 3 e 5).
9. VIX e VXN ricostruiti e IV30 del Cboe sono di ieri sera; per ES `movimentoOggi` e `pendenza` sono nulli; manca il flusso di X-Ray contro lo storico; `oi_cambiato` di NQ e' nullo (fase 3).
10. `confluenze.json` non legge gli estremi della notte e i livelli della macro: il minimo 27.844,75 sul put wall 27.850 l'ha trovato il quadro (fase 5).
11. La tab 4 Range non e' registrata nel bridge; `barre_range` e' vuoto su tutti e due (fase 4).
12. Il pannello di ES non ha livelli, ne' CVD, ne' valore di Londra, ne' livello in gioco, ne' veti (fase 4).
13. Gli `alLivello` del pannello di NQ non coincidono con le sedute e con `oggi_notte`, e la convenzione non e' dichiarata (fasi 4 e 5).
14. Il composito di cassa "90" ha 48 sedute su NQ e 27 su ES, e non dice se le sedute prima del rollover sono aggiustate (fase 4).

## Per Il Giro

Il blocco QUADRO e' in `docs/research/giornate/NQZ6-2026-11-10.md` e `docs/research/giornate/ESZ6-2026-11-10.md`. Il quadro si rifa dopo le 15:30, con una raccolta nuova dopo il CPI (X-Ray con lo spot vero, GEX di NQ ricalcolata, valore di oggi), e venerdi' 13/11 dopo le 21:30.
