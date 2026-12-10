# Fase 5 · Il Quadro · 10 dicembre 2026 (NQZ6 ed ESZ6)

**Stato**: parziale (tre fasi su quattro sono parziali: niente numeri di Broadcom; SPX fermo alla chiusura di ieri e base ES-SPX delle mappe da correggere; ES senza Daily nel bridge; nessuna barra range)
**Dati**: i quattro rapporti di oggi (`1-macro.md`, `2-cot.md`, `3-gamma.md`, `4-orderflow.md`), `dati/confluenze.json` (soglia 15 punti) e `dati-ES/confluenze.json` (soglia 4 punti). Raccolta alle 15:25 ora italiana, prima della cassa (apre alle 15:30). COT al martedi' 1 dicembre, 9 giorni. Prezzi di riferimento: NQZ6 26.521,25 ed ESZ6 7.188,5 alle 15:25 (bridge). Riscritto con la regola "il quadro si racconta" (D-009, 10 dicembre 2026): stessi fatti del quadro a gradini, che resta in `precedenti/1540/5-quadro.md`.

**In una riga**: dopo il rialzo dei tassi di ieri e i dubbi della notte sul finanziamento dell'intelligenza artificiale, NQ ed ES aprono la cassa sotto il valore dei giorni scorsi, con le opzioni che per i modelli fanno da acceleratore e il mercato che adesso gira in tondo.

## In Parole Semplici

**Il punto**: il mondo e' in modalita' rischio, e il Nasdaq ne soffre piu' dell'S&P 500. NQ ed ES
arrivano alla cassa sotto il valore degli ultimi due giorni, con opzioni che per i modelli amplificano
i movimenti; ma alle 15:25 nessuno spinge e il prezzo gira in tondo.

Il mondo prima di tutto. Ieri la Fed, la banca centrale americana, ha alzato i tassi e ne promette
altri; l'inflazione di oggi e' uscita come attesa. Il tema del giorno e' un altro: i dubbi su chi
finanzia l'intelligenza artificiale, che stanotte hanno fatto scendere il Nasdaq di oltre 700 punti e
l'S&P 500 meno, in proporzione. Il dollaro e' al massimo dell'anno; la paura e' alta, non da panico.

Chi e' posizionato non spinge. Nel rapporto settimanale sulle posizioni dei futures (il COT, vecchio di
nove giorni) i grandi speculatori non hanno scommesse estreme ne' su NQ ne' su ES. Diverge solo la
storia del mese: sul Nasdaq hanno venduto forte a meta' novembre, sull'S&P 500 hanno ricomprato per tre
settimane. Ma quegli acquisti su ES sono stati fatti piu' in alto, e ora sono in pari o in perdita.

Le opzioni raccontano la stessa storia su tutti e due. Per i modelli i dealer, cioe' chi vende le
opzioni e si copre col future, oggi fanno da acceleratore: le loro coperture amplificano i movimenti
invece di smorzarli. Le mappe hanno blocchi forti sotto il prezzo e quasi niente sopra. Su NQ il nodo
piu' forte, il "king", sta a 26.000 ed e' cresciuto molto nell'ultima mezz'ora; su ES tutte e tre le
mappe concordano su un nodo intorno a 7.200, appena sopra il prezzo. Piu' sotto, intorno a 7.145 di
ES, le mappe non sono d'accordo: una dice freno, un'altra acceleratore. Il regime dice quanto il
mercato puo' muoversi, non dove; e SPX era fermo a ieri: in cassa le mappe si ridisegnano.

Nelle settimane tutti e due stanno nella parte bassa, "a sconto" rispetto al valore, cioe' alla fascia
dove passa la gran parte degli scambi: NQ ancora dentro il valore del mese, ES appena sotto. Nei giorni
hanno perso il valore di martedi' e mercoledi': NQ e' tornato a quello di lunedi', ES fino a fine
novembre. Quindi NQ scende di piu' in percentuale, ma ES e' piu' in basso nella sua storia recente:
chi guida, oggi, non si sa.

Adesso l'indicatore misura un mercato a zig-zag su tutti e due, con poco volume e nessun ordine grande.
Le opzioni dicono "movimenti ampi possibili", il flusso dice "nessuno spinge": misurano momenti
diversi, e si rilegge dopo l'apertura della cassa.

**Cosa guardare**: su NQ circa 26.500, appena sotto il prezzo, dove stanno il muro delle call (lo
strike con piu' opzioni d'acquisto) e il prezzo piu' scambiato di lunedi': dice se NQ accetta di stare
sotto il valore della notte. Piu' in basso il king di NQ a 26.000, che anche il valore della settimana
del COT indica. Su ES circa 7.200, il nodo delle tre mappe e il prezzo piu' scambiato della notte: dice
se ES rientra nel valore della settimana o resta sotto. Gli orari: alle 15:30 apre la cassa; domani alle
20:00 parla Waller della Fed e alle 21:30 esce il nuovo COT; il 18 dicembre scade la serie di dicembre.

**Cosa ci farebbe cambiare idea**: il king di NQ che lascia 26.000, o un nodo forte che nasce sopra il
prezzo. NQ che torna sopra circa 26.950, dove il modello passa a freno, o ES che rientra stabilmente
sopra 7.200; oppure NQ che chiude sotto circa 26.310, rompendo la "scatola" di due giorni.

**Quanto e' provato**: prezzi, valori e posizioni sono misurati; il segno dei dealer e' un modello, e
nessuno studio prova questi nodi come supporti o resistenze, ne' che un indice guidi l'altro.

## Le Mappe

Dal rapporto della gamma (`3-gamma.md`, "Le Mappe"). SPX (X-Ray, OptionsDepth) e' fermo a 7.258,27, la chiusura di ieri: i prezzi di ES sono SPX + 6,65, la base mediana della cassa del 9/12, quindi a meno di qualche punto. Ultimo passo X-Ray 15:22. Forza = percentuale del king della stessa mappa. Segno: − acceleratore, + freno (per il modello).

| SPX | ES | mappa | segno | forza |
|---|---|---|---|---|
| 7.300 | 7.306,65 | SPX tutte, **king** | − | 100% |
| 7.285 | 7.291,65 | SPX tutte | + | 56% |
| 7.250 | 7.256,65 | SPXW / SPX tutte | − / + (opposti) | 32% / 58% |
| 7.200 | 7.206,65 | SPXW / SPX tutte | − / − | 49% / 83% |
| 7.190 | 7.196,65 | SPXW / SPX tutte | + / + | 37% / 29% |
| *prezzo* | *7.186,75* | | | |
| 7.145 | 7.151,65 | SPXW | − | 28% |
| **7.140** | **7.146,65** | **SPXW, king** / SPX tutte | **+** / + | **100%** / 66% |
| 7.135 | 7.141,65 | SPXW / SPX tutte | − / − | 63% / 45% |

| strumento | mappa (catena CME, convenzione A, OI di ieri, 15:24) | king | altri nodi |
|---|---|---|---|
| ES (7.188,25) | tutte le scadenze | 7.200 −407,5 | 7.150 −274,6 (67%), 7.100 −170,2 (42%); sopra 7.275 +143,4 (35%), 7.325 +156,2 (38%) |
| ES | 0DTE | 7.325 +152,4 | 7.275 +137,8 (90%), 7.150 −88,5 (58%), 7.200 −81,3 (53%) |
| NQ (26.522,5) | tutte le scadenze | 26.000 −173,9 (era −31,8 alle 15:03) | 26.400 −65,7 (38%), 25.750 −57,5 (33%), 26.200 −54,2 (31%); sopra solo nodi sotto il 20% |
| NQ | 0DTE | 26.000 −83,7 | 26.400 −46,4 (55%), 26.200 −32,5 (39%); sopra 26.875-27.000 positivi al 14% |

**Le mappe sono d'accordo?** Si' sulla forma (forti sotto, vuote sopra, NQ ed ES uguali) e su ES circa 7.200 (3 mappe su 3); no su ES 7.140-7.150 (segni opposti a pochi punti; in dubbio vale SPX). Nessun nodo e' provato come livello.

## Il Quadro In Cinque Righe

1. **Macro**: Fed +25 punti base (centesimi di punto) ieri, altri rialzi attesi; CPI in linea; dollaro al percentile 100, credito ad alto rendimento vicino al minimo dell'anno; VIX 21,84 (15:09), VXN 28,87 (di ieri). Tema IA: NQ -1,31%, ES -1,03% (Yahoo 15:14).
2. **Posizionamento**: COT al 1/12, Non-Commercial neutri (NQ pct 45,6, ES pct 75 su 3 anni); la mossa del mese e' la vendita NQ del 17/11 (z -2,11), contro tre settimane di ricoperture su ES.
3. **Gamma**: acceleratore su NQ (zero gamma tutte 26.948,6 viva, 0DTE 26.814,2) e su ES (X-Ray, nessuno zero fra SPX 6.905 e 7.508); king NQ 26.000, ES 7.200 su 3 mappe.
4. **Valore**: NQ fair value a 20 sedute (26.158-27.744), discount a 69; ES discount a 20 (3,5 sotto il VAL 7.192); tutti e due sotto le sedute 8-9/12.
5. **Adesso**: CHOPPY su NQ (efficienza 0,01) ed ES (0,02), velocita' bassa (proxy: lotti per barra), 0 big trade; NQ CVD al 63% del range col prezzo al 28%.

## Gli Agganci, Uno Per Uno

| fase · aggancio | verifica | esito |
|---|---|---|
| macro 1 · NQ guida, ES segue: COT e opzioni lo dicono? | COT: vendita NQ 17/11 e acquisti ES, coerente con NQ piu' debole. Gamma: stessa forma, nessuno guida. Order flow: NQ piu' ampio, ES piu' basso nel valore | **conferma parziale**, con una contraddizione (sotto) |
| macro 2 · realizzata sopra l'implicita, gamma negativa? | gamma: acceleratore su tutti e due | **conferma** del regime; ma l'ipotesi D su ES non lo lega a giornate piu' ampie |
| macro 3 · minimi dei tre shock | NQ 26.310-26.324 = muro del ping-pong (stesso dato del bridge); 26.370,5 a 4,5 dal VAH del 24/11 (COT); ES 7.163-7.169 a 16-22 da 7.147 di SPX, fuori soglia | **conferma** su NQ (vedi tabella); **niente** su ES |
| macro 4 · stretta e dollaro contro speculatori NQ | Non-Commercial NQ neutri; asset manager NQ lunghi al pct 96,8 | **niente da dire** sul netto; i lunghi istituzionali in una fase di rischio sono un fatto, non una lettura |
| COT 1 · posizionamento coerente con la macro? | speculatori neutri, ES "meno corto del solito" in un mercato che scende | **contraddizione blanda**: le ricoperture ES sono state fatte piu' in alto, ora in perdita |
| COT 2 · livelli del passo 6 contro le opzioni | NQ 26.759: gamma 26.750 e POC 9/12, tre fasi. ES 7.181,75-7.228,5: gamma 7.200 dentro. ES 7.322-7.348: nessun nodo vicino | **conferma** su NQ 26.750-26.759 ed ES 7.197-7.200 |
| COT 3 · chi guida: NQ piu' debole dal 1/12 | macro e order flow: NQ cala di piu' in percentuale | **conferma** |
| COT 4 · peso della scadenza di dicembre | gamma: la mensile del 18/12 ha l'OI piu' grande (44.540) ma quotata al 62% | **conferma**, con riserva sulla completezza |
| gamma 1 · NQ 26.000 = VAL settimana COT 26.004 | `confluenze.json`, stesso_dato falso | **conferma** (due fasi, misure diverse) |
| gamma 2 · NQ 26.493-26.500 | order flow: POC 7/12 e VAL della notte | **conferma** |
| gamma 3 · NQ 26.900 a 11 dalla VAH 9/12 | order flow: blocco 8-9/12 fino a 26.911; macro: chiusura post-FOMC 26.885,75 | **conferma**, tre fasi |
| gamma 4 · ES 7.207 e 7.142-7.147 | ES 7.207 a 3,6 dal VAL 7/12 (7.210,25) e a 7 dal POC notte 7.200; ES 7.147: nessun'altra fase entro 4 | **conferma** su 7.200-7.210, **niente** su 7.147 |
| order flow 1 · choppy contro acceleratore | non si escludono: il regime dice quanto, l'indicatore misura la notte | **contraddizione** da rileggere in cassa |
| order flow 2 · livelli COT | gia' in `confluenze.json` (alcuni stesso dato) | **conferma** |
| order flow 3 · la macro spiega chi guida? | FOMC e Nscale colpiscono di piu' l'IA: spiegano l'ampiezza di NQ, non la posizione bassa di ES | **in parte** |
| order flow 4 · CVD NQ in salita, contro X-Ray per gruppo | X-Ray: retail vende delta, professionali comprano; nessun verso comune; strumenti diversi | **niente da dire** |

## I Livelli Confermati

Soglia: 15 punti su NQ, 4 su ES (`soglia_punti` di `confluenze.json`). "Stesso dato" = due fasi leggono lo stesso numero del bridge: non e' una conferma indipendente. Nessun livello e' validato come supporto o resistenza.

| prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|
| NQ 26.885,75-26.911 | macro, gamma, order flow | chiusura di cassa post-FOMC; zero gamma 7 giorni 26.895, muro call 0DTE 26.900; VAH 9/12 26.911 | il bordo alto del blocco 8-9/12; sopra, il modello va verso il freno |
| NQ 26.750-26.759 | gamma, order flow, COT | nodo -34,6; POC 9/12; VAL del 17/11 (giorno della vendita COT) | rientro nel valore dove hanno venduto i Non-Commercial |
| NQ 26.600 | gamma, order flow | nodo -30,2; POC della notte e del composito a 20 sedute | il centro del valore della notte e del mese |
| NQ 26.493-26.500 | gamma, order flow | muro call tutte e 7 giorni; POC 7/12, VAL della notte | il primo nodo sotto il prezzo, a circa 21 punti |
| NQ 26.400-26.407 | gamma, order flow | nodo -67 (38% del king); VAL 7/12 | perderlo mette NQ sotto tutto il valore della settimana |
| NQ 26.366-26.370,5 | macro, COT (order flow, stesso dato) | minimo della reazione al FOMC; VAH del 24/11 | posizionamento: i compratori del 24/11 tornano in pari |
| NQ 26.310-26.324 | macro, order flow (stesso dato) | minimi di Broadcom e della notte; muro basso del ping-pong | solo una fonte vera; la chiusura sotto rompe la scatola |
| NQ 26.131-26.161 | COT, order flow | VAL 24/11 (stesso dato) e della settimana; VAL composito 20 | sotto, NQ e' in discount anche a 20 sedute |
| NQ 26.000-26.004 | gamma, COT | king, muro put di ogni orizzonte, OI put 3.626; VAL settimana 1/12 | il nodo piu' forte del modello |
| ES 7.257-7.257,15 | gamma, order flow | acceleratore piu' forte di X-Ray (SPX 7.250,5); VAL 27/11 | dentro il blocco 7-9/12 |
| ES 7.206,65-7.210,25 | gamma, order flow | SPX 7.200 su tre mappe (base +6,65); VAL 7/12 | il bordo basso del blocco 7-9/12 |
| ES 7.197,5-7.200 | COT, order flow, gamma (catena CME) | VAL settimana 1/12; POC notte e 25/11; king ES CME 7.200 | il centro del valore a cui torna il framing |
| ES 7.181,75 | COT, order flow (stesso dato) | VAL del 24/11, giorno di acquisti COT | sotto, i compratori del 24/11 sono sotto il loro valore |

Fuori soglia, scritti per non rileggerli come conferme: NQ zero gamma tutte (26.949-27.000) e POC COT 17/11 26.975 (25 punti); ES 7.147 (SPX king) e minimi macro 7.163-7.169 (16 punti).

## I Muri Sul Bordo Del Valore, Col Regime

Regime in `confluenze.json`: acceleratore al prezzo e sullo 0DTE, su NQ e su ES. Ipotesi del video, **non provata** ([il bias del giorno](../../../docs/06-lettura-dal-vivo/procedure/il-bias-del-giorno.md)): col freno il muro tiene, con l'acceleratore si rompe. Su ES, ipotesi D, il regime delle 9:35 non ha allargato la giornata (0,55 contro 0,74, p 0,24).

- NQ 26.900 (muro call 0DTE) sul VAH 9/12 26.911: bordo alto, acceleratore.
- NQ 26.500 (muro call) sul VAL della notte 26.493: bordo basso, acceleratore.
- NQ 26.400 (nodo) sul VAL 7/12 26.407: bordo basso della settimana, acceleratore.
- NQ 26.000 (muro put) sul VAL della settimana COT 26.004, acceleratore.
- ES SPX 7.200 (circa 7.207) sul VAL 7/12 7.210,25; X-Ray 7.257 sul VAL 27/11: acceleratore.

## Le Contraddizioni

1. **Chi guida.** Macro: NQ (piu' ampio in ogni tratto). Order flow: ES piu' in basso nel valore (discount a 20 sedute, torna al 25/11; NQ solo al 7/12) e struttura oraria ES con minimi decrescenti, NQ crescenti. Gamma: non si sa. Non si risolve.
2. **Acceleratore contro choppy.** Le opzioni dicono "movimenti amplificati", la realizzata supera l'implicita, ma alle 15:24 l'efficienza e' 0,01-0,02. Misure di momenti diversi (notte contro modello di oggi).
3. **Flussi opposti.** Notte: NQ delta +241 con 700 punti di discesa e CVD al 63% del range; ES delta -1.182. X-Ray: retail vende delta, professionali comprano. Nessun verso comune.
4. **COT ES contro prezzo.** Tre settimane di ricoperture ES, ora in perdita o in pari; i lunghi degli asset manager NQ al pct 96,8 in un mercato in calo.
5. **Dati che si contraddicono da soli**: cassa di ieri NQ dal pannello (26.697-26.917) contro `sedute` (26.669-26.911; vale `sedute`); due realizzate a 20 giorni (23,9 e 35,4); ampiezza Nasdaq "Dec 9" contro QQQ +0,61% del 9/12; base ES-SPX di `mappe.json` -67,77 contro +6,65.

## NQ Ed ES Insieme

**Si confermano**: stesso regime (acceleratore, tutte le scadenze e 0DTE), stessa forma delle mappe, stesso rischio macro, stessa posizione rispetto al valore recente (sotto le sedute 8-9/12, dentro un valore piu' vecchio), stesso "choppy" alle 15:25, Non-Commercial neutri su tutti e due.
**Divergono**: ampiezza (NQ -1,35% contro -1,05% dalla chiusura di ieri), profondita' nel valore (ES piu' basso), struttura oraria, delta della notte, storia COT del mese (vendite NQ, acquisti ES).
**Il passaggio fra le opzioni dei due indici**, come ipotesi: la ricerca (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`, riassunta in `3-gamma.md`) trova un legame comune e contemporaneo, non una guida; nessun paper fa spiegare a un indice la gamma dell'altro.

## Gli Orari Di Oggi

| ora italiana | evento | cosa puo' cambiare |
|---|---|---|
| 10/12 15:30 | apertura della cassa | SPX vivo: mappe, base ES-SPX e X-Ray si ridisegnano; cominciano i profili di oggi |
| 10/12 dopo le 22:00 | Costco (Nasdaq-100 e S&P) | la notte; poco sul tema IA |
| 11/12 20:00 | Waller (Fed) | primo commento dopo il rialzo |
| 11/12 21:30 | COT con dati dell'8/12 | se la vendita NQ e le ricoperture ES continuano; settimana di rollover, con riserva |
| 14/12 dopo le 22:00 | Oracle | tema IA e finanziamento dei data center |
| 18/12 | scadenza mensile di NQZ6, ESZ6 e SPX | l'OI piu' pesante; dopo il roll i livelli Z6 vanno riportati su marzo |

## Cosa Smentirebbe Il Quadro

- In cassa le mappe si ridisegnano: il king NQ lascia 26.000, SPX 7.200 o 7.140 si spengono, o compare un nodo sopra il prezzo oltre il 30% del king.
- NQ sopra 26.950-27.000 (il modello va a freno) o ES che rientra stabilmente sopra 7.210: "sotto il valore" diventa falso.
- NQ con chiusura sotto 26.310 o ES sotto 7.169: la scatola di due giorni e la struttura oraria si rompono.
- Il regime dell'indicatore smette di essere choppy dopo le 15:30.
- I numeri di Broadcom, quando arrivano, possono spostare il peso del tema IA.

## Le Lacune Del Collettore

- Esito delle trimestrali gia' uscite (Broadcom) e movimento del titolo dopo la chiusura.
- `fomc_future` vuoto; `calendario.prossimo_fomc` nullo; calendario della settimana prossima 404.
- VIX9D, VIX3M, VXN fermi al 9/12; `opzioni-vive.volatilita` vuoto; implicita meno realizzata nulla.
- Core CPI a/a non in `esiti`; ora d'uscita dei sussidi assente; ora della fonte dell'ampiezza Nasdaq-100.
- COST e ORCL etichettati male nelle trimestrali.
- Base ES-SPX di `mappe.json` da prendere dall'ultima cassa quando SPX non e' vivo.
- Nodi delle mappe SPX e della catena CME di ES non entrano in `dati-ES/confluenze.json` (c'e' solo 7.257,15).
- Nessuna GEX viva di ES; nessun nodo dell'indicatore Skylit nei dati.
- ES: manca il Daily nel bridge (scalini, ping-pong, composito Daily), tab 2 M30, London, livelli del pannello (CVD, veti).
- Barre range (tab 4) non registrate per NQ ed ES; `range-*.json` vuoti.
- `sedute-NQZ6.json` senza la seduta del 4/12; composito "90" di ES con 25 sedute.
- Nessuna serie COT combinata futures e opzioni, nessun percentile storico dello skew di fondo.
- Nessuna misura diretta di forza relativa NQ contro ES.
