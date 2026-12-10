# Fase 5 · Il Quadro · venerdi' 13 novembre 2026, prima della cassa · NQZ6 ed ESZ6 insieme

**Stato**: parziale. Il COT e' **riusato**: `2-cot.md` e' la copia del rapporto dell'11/11 (stesso report CFTC del 3/11, ora di 10 giorni); i suoi prezzi e le sue distanze sono delle 15:08 dell'11/11, non di oggi. La GEX viva di NQ e' ferma al 12/11 alle 20:25 e non si usa, e da li' viene il regime di `dati/confluenze.json`: non vale. X-Ray e' fresco ma con lo spot di SPX alla chiusura di ieri. Manca il PPI core. Manca la tab 4 Range su tutti e due; il pannello di ES non ha livelli. La cassa non e' ancora aperta.
**Dati**: `1-macro.md` (nuovo, 15:01), `2-cot.md` (riusato dall'11/11, report del 3/11, pubblicato il 6/11; il nuovo esce stasera alle 21:30), `3-gamma.md` (nuovo: catena CME di NQ 14:58-15:01, X-Ray 14:58-14:59), `4-orderflow.md` (nuovo, pannello 15:01). Raccolta alle 15:01 ora italiana (14:01 UTC), nessun errore (`dati/raccolta.json`). Controllati `dati/confluenze.json` (soglia 15 punti), `dati-ES/confluenze.json` (soglia 4) e `dati/in-breve.json` (`gamma.strike_pesanti`, chiusura di ieri). Ultimo quadro: `../2026-11-11/5-quadro.md` (il 12/11 non c'e').
**Prezzi di riferimento**: **NQZ6 28.418, ESZ6 7.645 alle 15:01** (pannello, fase 4). Future dalla catena alle 15:00:45: NQ 28.420 (fase 3).

**In una riga**: dopo un PPI un po' sotto l'attesa, NQ ed ES stanno dentro il blocco di valore di mercoledi' e giovedi', ES in alto e NQ a meta'; oggi guida ES, le opzioni dei due indici danno regimi opposti, e la foto delle posizioni e' vecchia di dieci giorni e si rinnova stasera.

## In Parole Semplici

**Il punto**: Nasdaq e S&P sono fermi dentro la zona dove si e' scambiato di piu' mercoledi' e giovedi'. Nessuno dei due ne e' uscito. Oggi l'S&P e' piu' forte: sta piu' in alto nella sua zona e stanotte ha avuto piu' compratori. Il Nasdaq e' a meta' e pesa il caso Nvidia. Dove si sta e' chiaro; il verso no, e prima delle 15:30 non si misura.

**Dal piu' ampio al piu' vicino**

1. **Il mondo**: i tassi sono alti e la Fed e' data in rialzo il 9 dicembre (91,5%); l'inflazione dei produttori e' uscita a +0,3% contro +0,4% atteso, ma i rendimenti sono saliti lo stesso.
   → I tassi pesano su tutti e due; la paura sta sul Nasdaq (VXN 28,5 contro VIX 17,8), e oggi a separarli e' Nvidia, non la macro.
2. **Le posizioni** (foto di martedi' 3 novembre, dieci giorni fa): sul Nasdaq gli speculatori sono carichi al rialzo, sull'S&P al ribasso; le banche vendono su tutti e due.
   → Adesso NQ ed ES stanno poco sopra il prezzo di quel martedi' (circa 100 e 50 punti): chi ha preso posizione quella settimana e' poco sopra il pari. Stasera alle 21:30 arriva la foto nuova.
3. **Le opzioni**: su NQ chi vende le opzioni (segno supposto) frenerebbe i movimenti; su ES, per la stima di un fornitore, li asseconderebbe.
   → Divergono, e puo' essere colpa delle fonti, non dei mercati. Dicono quanto si muove, non dove; su NQ quasi tutta la gamma della settimana scade stasera.
4. **Le settimane**: sulle ultime venti casse tutti e due stanno nel valore, ma in basso; sui mesi il Nasdaq e' sotto il valore, l'S&P sul suo bordo basso.
   → ES e' piu' vicino al suo valore lungo; NQ e' "a sconto" sulla sua storia recente.
5. **I giorni**: mercoledi' e giovedi' si sovrappongono e formano un blocco; tutti e due ci sono dentro. ES in alto, a 3 punti dal prezzo piu' scambiato di mercoledi'; NQ a meta', circa 110 punti sotto.
   → Stessa struttura, posizione diversa dentro la struttura.
6. **Adesso** (15:01): dalla chiusura di ieri ES +0,38%, NQ +0,11%; stanotte su ES hanno prevalso gli acquisti aggressivi, su NQ le vendite. Al dato delle 14:30 tutti e due sono saliti e hanno restituito.
   → Oggi guida ES. Il ritmo prima della cassa e' lento su tutti e due: nessuna direzione misurata.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.491-28.500 · ES circa 7.648-7.650 | il bordo alto del valore di ieri; su NQ c'e' anche lo strike con piu' gamma della catena (il muro delle call) | esce dalla zona di giovedi' verso l'alto; su NQ si vede come reagisce al muro |
| NQ circa 28.365-28.387 · ES circa 7.633 | dove la notte ha costruito; su NQ anche uno strike pesante e il bordo alto del 3 novembre | e' il mezzo del blocco: starci vuol dire bilancia |
| NQ circa 28.213-28.300 · ES circa 7.603-7.610 | il bordo basso del blocco di due giorni; su NQ anche il punto dove il segno supposto delle opzioni cambia | sotto, il blocco non tiene piu' il prezzo, e su NQ le opzioni passerebbero ad acceleratore, come su ES |
| ES circa 7.687 (nessun equivalente su NQ) | il punto di svolta delle opzioni stimato dal fornitore | sopra, per la stima, ES passerebbe a freno, come NQ |

**Quando**: 15:30 apre la cassa (X-Ray si rilegge con il prezzo vero) · 21:30 il nuovo rapporto sulle posizioni · 22:00 chiude la cassa e scadono le opzioni di oggi · lunedi' 17/11 dopo le 22:00 i conti di Nvidia.
**Cambia idea se**: una barra oraria di cassa chiude fuori dal blocco di due giorni con scambi (NQ 28.213-28.695, ES 7.603,25-7.661); NQ ed ES si separano, uno fuori e l'altro dentro; NQ scende sotto circa 28.226-28.282 o ES sale sopra circa 7.687 (le opzioni tornano d'accordo); stasera gli speculatori sul Nasdaq risultano aver tolto molto rialzo.
**Quanto e' provato**: prezzi, volumi, tassi e posizioni sono misurati. Cosa fanno i venditori di opzioni e' un modello: supposto su NQ, stimato da un fornitore su ES. Che i bordi e i muri tengano, e che una divergenza fra i due indici dica il verso, nessuno studio lo prova su NQ o ES.

**Le parole**: **cassa** = la seduta di Wall Street, 15:30-22:00 italiane; **valore / zona** = la fascia dove passa il 70% degli scambi; **blocco** = due sedute con il valore sovrapposto; **a sconto** = sotto il valore dei mesi; **freno / acceleratore** = chi vende le opzioni contrasta / insegue il prezzo; **strike** = il prezzo di esercizio di un'opzione; **muro** = lo strike dove la copertura pesa di piu'; **acquisti / vendite aggressive** = ordini a mercato; **speculatori / banche** = i fondi che scommettono e chi fa mercato, nel rapporto settimanale della CFTC (COT).

## Cosa E' Cambiato Dall'ultimo Quadro (11/11, 15:08)

- **Il prezzo**: NQ 28.369 → 28.418 (+49); ES 7.617 → 7.645 (+28). In mezzo la cassa del 12/11: NQ valore 28.213-28.491, POC 28.350, chiude 28.387,75; ES 7.603,25-7.649,75, POC 7.615,5 (fase 4).
- **Il blocco**: 11 e 12/11 si sovrappongono (NQ 28.213-28.695, ES 7.603,25-7.661). Il 12 e' uno shift giu' che resta dentro.
- **I "cambia idea se" dell'11/11**: NQ sotto 28.095 in cassa: visitato (minimo 28.044,5) ma il valore e' rimasto sopra, **non avverato**; ES sotto 7.598,75: **no**; valore sopra 28.406 e 7.620: **in parte** (il valore del 12 sta a cavallo di tutti e due); ES sopra circa 7.687: **no**.
- **La gamma di NQ**: zero di tutte da 27.737,8 a 28.282 (catena oggi con dicembre, 69 quotate su 416); regime ancora freno in A. X-Ray: flip ancora circa 7.687, regime ancora acceleratore.
- **Chi guida**: l'11/11 NQ nel movimento; oggi ES.

## Il Quadro In Cinque Righe

1. **Macro** (15:01; fase 1): PPI ottobre +0,3% m/m contro 0,4% (CNBC 15:00, fonte secondaria), 6,5% a/a; core non trovato. 10 anni 5,131% (Yahoo 14:45, +2,8 pb dopo il dato, percentile 93). FOMC 9/12: +25 pb 91,5% (Polymarket), ZQ +34,4 pb. VIX 17,80 (14:46), VXN 28,55 (12/11 22:15), contango al 12/11. DXY al massimo di un anno, NVDA al minimo.
2. **Posizionamento** (COT del 3/11, 10 giorni, rapporto riusato; fase 2): Nasdaq NC netto +42.873 (90° percentile a tre anni), piede dei venditori (skew -0,41); S&P NC -129.414, nessuno sopra soglia 0,30; Dealer TFF corti su tutti e due (Nasdaq z -1,84). Dal POC del 3/11 oggi, differenza semplice del quadro: NQ circa +104 (28.314), ES circa +48 (7.597); tutti e due sopra il VAH del 3/11 (28.387, 7.609,25).
3. **Gamma** (fase 3): NQ, convenzione A, catena CME 14:58-15:01, OI di ieri: tutte +219 M$ per 1%, zero 28.282; settimana +287, zero 28.223; 0DTE +241 (84% della settimana), zero 28.226; call wall 28.500, put wall 28.100; scala 386 future per 1% (0,07% della cassa). ES, X-Ray 14:58: gamma al prezzo -103, acceleratore; flip 7.687,35 e 7.826,68; freno piu' forte 7.768,4, acceleratore piu' forte 7.548,4 (base ES-SPX 21,9 del 12/11).
4. **Valore** (fase 4): blocco 11-12/11 NQ 28.213-28.695, ES 7.603,25-7.661. Cassa 20 sedute: fair value per tutti e due (NQ 96 sopra il VAL 28.322, ES 38 sopra 7.606,5). Cassa lunga (51 e 30 sedute): NQ discount (VAL 28.987), ES 8 sopra il VAL 7.637. Notte: NQ 28.300-28.516 POC 28.365; ES 7.620-7.663 POC 7.633. Vuoto NQ 28.095-28.213; su ES no.
5. **Adesso** (15:01; fase 4): NQ 28.418 BALANCE (efficienza 0,17), ES 7.645 CHOPPY (0,11). Delta della notte NQ -1.086, ES +1.560; CVD di NQ al 27% del suo range con il prezzo al 47%. Barra chiusa delle 15:00 intorno al 60° percentile su tutti e due (proxy, non la speed of tape).

## Gli Agganci, Uno Per Uno

| fase | aggancio | esito |
|---|---|---|
| 1 | Tassi guidati dalla Fed, VXN al percentile 86: coerente con fasi 2 e 3? | **fase 3 conferma** la paura concentrata sul Nasdaq (VXN 28,55 contro VIX 17,8; put care su tutti e due, skew 7,2 e 8,2). **Fase 2: niente da dire con misura**: il report e' del 3/11, prima di CPI e PPI |
| 1 | NQ guida in settimana, ES sul mese e oggi: la fase 4 vede la stessa divergenza? | **conferma per oggi**: ES +0,38% contro +0,11% dalla chiusura, delta della notte di segno opposto. Nella mezz'ora del PPI (fase 4) il delta e' positivo su tutti e due (NQ +257, ES +835), come nell'ora della fase 1 (+188, +1.368): stesso verso; i lotti dei due non si confrontano |
| 1 | Implicita sopra la realizzata e in calo: coerente con le opzioni vive? | **contraddizione di finestra** (n. 4): sopra sulle 24 ore (fase 1), sotto sulle 20 sedute (fase 3) |
| 1 | NVDA, conti il 17/11: rischio proprio di NQ | **niente da dire con misura**: nessuna fase misura l'esposizione a NVDA; la catena NQ ha la 16/11 e la 20/11, la 17/11 con 450 quotate su 480 |
| 2 | Posizionamento contro il regime della macro | **niente da dire con misura**: report pre-CPI e pre-PPI; si rifa stasera |
| 2 | Livelli del passo 6 contro muri e zeri | **NQ 28.296 (VAL 3/11)**: zero A tutte 28.282 a 14, **confermato** (`confluenze.json`). **NQ 28.387 (VAH 3/11)**: strike 28.375 a 12, **confermato, aggiunto dal quadro**. **NQ 28.314 (POC)**: zero a 32, fuori. **NQ 27.800, 30.775; ES 7.597, 7.518, 7.851,25**: niente entro soglia (ES 7.548,4 a 30 da 7.518; 7.826,68 a 25 da 7.851,25) |
| 2 | Il bordo VAH 3/11 = VAL composito sul prezzo | **superato**: oggi il VAL della cassa 20 e' NQ 28.322 (finestra dal 16/10), 65 sotto il VAH del 3/11; su ES 7.606,5, 3 sotto 7.609,25, ancora insieme. E il prezzo e' sopra tutti e due |
| 2 | Forza relativa | **preso, con i numeri di oggi** (fase 4): ES piu' forte. La correlazione NQ-ES non e' misurata (lacuna) |
| 3 | Regimi divergenti contro chi guida nell'order flow | **preso, non risolto**: guida ES, che ha la stima acceleratore; NQ, freno supposto, sta a meta' del blocco. Nessun paper lega i due fatti (contraddizione 2) |
| 3 | Muri sul bordo del valore, col regime | **confermati tutti e due** dal collettore: 28.491-28.500 e 28.213-28.226 (sotto) |
| 3 | Strike pesanti contro COT e valore | **confermati**: 28.500, 28.375, 28.100; ES 7.687, 7.768. **Niente**: 27.500, 30.000 (VAH cassa 20 30.113 a 113), 28.725 (VAH 11/11 a 30) |
| 3 | Meteo contro macro | **conferma**: paura sul Nasdaq; implicita sotto la realizzata a 20 sedute su tutti e due. Ma vedi contraddizione 4 |
| 4 | COT 3/11: VAL 28.296 su VAL notte 28.300 e nodo 28.310 | **confermato**, ma COT e order flow sono lo stesso bridge; l'indipendente e' la gamma (zero 28.282) |
| 4 | Gamma NQ sui bordi; quale GEX vale | **confermato**; vale la catena di `gex.py` (fase 3), non la GEX viva del 12/11 |
| 4 | Gamma ES contro valore; acceleratore contro choppy | **confermati** 7.687/7.690 e 7.768/7.765,75. 7.548,4: nessun livello entro 4 (VAL 9/11 7.541,75 a 6,65). Acceleratore contro choppy: **contraddizione 3**, non risolta |
| 4 | Chi guida: ES, la macro e la gamma lo spiegano? | **la macro in parte** (NVDA -4,34% il 12/11, Reuters "Nvidia upheaval"; ma la notizia delle 10:54 non ha un movimento proprio). **La gamma no**: nessun paper |

## I Livelli Confermati

Entra un prezzo indicato da almeno due fasi entro `soglia_punti`: **15 punti su NQ, 4 su ES**. Le vicinanze vengono da `confluenze.json` (15:01), verificate contro i rapporti; le aggiunte del quadro sono segnate. COT, order flow e le ore della macro leggono lo stesso bridge: fra loro una vicinanza vale come una fonte sola. **Nessun livello e' validato come supporto o resistenza.** Distanze da NQ 28.418 ed ES 7.645 (15:01).

| strum. | prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|---|
| NQ | 28.695-28.700 | order flow, gamma | VAH 11/11 (bordo alto del blocco) e POC 2/11; strike 28.700 (+21,9) | uscire dal blocco verso l'alto: fine della lettura "dentro il valore". +277/+282 |
| NQ | 28.625-28.632 | gamma, order flow | strike 28.625 (+25,9); POC 4/11 | posizionamento sotto il muro alto del ping-pong (28.652,25, fuori soglia). +207/+214 |
| NQ | 28.491-28.500 | order flow, gamma | VAH cassa di ieri; call wall di tutti gli orizzonti, lo strike piu' pesante (+82,3) | bordo alto del valore di ieri con il muro sopra. +73/+82 |
| NQ | 28.365-28.387 | order flow, gamma, COT | POC notte 28.365, VAL 11/11 28.370; strike 28.375 (+46,2); VAH 3/11 28.387 (**aggiunto dal quadro**) | il mezzo del blocco, dove la notte ha costruito. POC di ieri 28.350 a 15. -31/-53 |
| NQ | 28.282-28.300 | gamma, COT, order flow | zero A tutte 28.282; VAL 3/11 28.296; VAL notte 28.300 (**aggiunto dal quadro**, fase 4) | scaffale sotto il prezzo; sotto, il regime supposto di "tutte" cambia. -118/-136 |
| NQ | 28.213-28.226 | order flow, gamma | VAL di ieri (bordo basso del blocco); zero A settimana 28.223 e 0DTE 28.226 | sotto, il blocco non tiene e il regime supposto passa ad acceleratore. -192/-205 |
| NQ | 28.095-28.100 | order flow, gamma | VAH 9/11, bordo alto del vuoto 28.095-28.213; put wall e strike (-33,7) | il fondo del vuoto fra i due blocchi. -318/-323 |
| ES | circa 7.765,75-7.768,4 | order flow, gamma | VAL cassa 21/10; freno piu' forte X-Ray | sopra, la stima e' dove la copertura frena di piu'. +121/+123 |
| ES | circa 7.687,35-7.690 | gamma, order flow | flip X-Ray; POC cassa 22/10 | sopra, la stima di ES passa a freno. +42/+45 |

**Non contate (una fonte sola)**: ES 7.648,25-7.649,75 (POC 11/11, VAH di ieri), ES 7.603,25-7.610 (VAL di ieri, VAL cassa 20, VAH 3/11), ES 7.669,25-7.674,75 (massimo della notte e dell'ora del PPI, muro alto del ping-pong; il flip X-Ray sta 13 sopra): tutto bridge. NQ 28.583,75-28.607,75 (massimo dell'ora del PPI e della notte) e 28.013,75 (minimo dell'ora dei sussidi = muro basso del ping-pong): bridge. NQ 27.500 e 30.000: sola gamma. **Vicino al prezzo**: su NQ due zone da fonti indipendenti entro 100 punti (28.365-28.387, 28.491-28.500); su ES nessuna, solo il bridge.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

Il regime di `dati/confluenze.json` (acceleratore al prezzo e sullo 0DTE) viene dalla GEX viva del 12/11 alle 20:25 (-228, zero 28.484): **non vale**. Vale la fase 3: **NQ freno supposto (A)** su tutte le scadenze, 0DTE 84% della settimana; in B acceleratore. **ES acceleratore** al prezzo e sullo 0DTE (X-Ray), come `dati-ES/confluenze.json`.

- **NQ 28.500** (call wall, il piu' pesante) 9 sopra il VAH di ieri 28.491. Regime supposto freno; peso massimo anche in B.
- **NQ 28.223-28.226** (zero A di settimana e 0DTE) 10-13 sopra il VAL di ieri 28.213: il bordo basso del blocco e' anche il punto dove il segno supposto cambia.
- **NQ 28.100** (put wall) sul VAH del 9/11, bordo alto del vuoto. **NQ 28.375** dentro il valore, sul POC della notte.
- **ES**: nessun muro entro 4 da un bordo vicino. Il flip 7.687 sta 13 sopra il muro alto del ping-pong (7.674,75) e 26 sopra il VAH dell'11 (7.661).
- **Ipotesi del video, non provata**: col freno il muro tiene, con l'acceleratore si rompe ([il bias del giorno](../../../docs/research/metodo/il-bias-del-giorno.md), ipotesi D ed E). Sulle 42 sedute di ES con X-Ray il verso misurato e' l'opposto (0,55 contro 0,74 del movimento atteso, p 0,24). Il grilletto e' l'order flow, e qui non diventa un segnale.

## Le Contraddizioni

1. **Il regime di NQ.** `confluenze.json` e le quattro domande: acceleratore (GEX viva del 12/11, -228, zero 28.484). Catena di oggi: freno, +219, zero 28.282. Convenzione B: acceleratore. A prezzi quasi uguali il segno e' cambiato per la scadenza del giorno e l'OI nuovo (fase 3). Il segno vero non si conosce.
2. **NQ freno, ES acceleratore.** Puo' essere la convenzione (A supposta contro la stima di un fornitore), non il mercato: in B coinciderebbero. Non lo risolvo.
3. **ES acceleratore e ES choppy.** La gamma dice "si allunga"; l'indicatore misura la notte a strappi (efficienza 0,11). Uno e' un modello di quanto, l'altro una misura delle ultime 30 barre prima della cassa.
4. **La volatilita'.** Fase 1: implicita sopra la realizzata (VXN 28,5 contro 26,7% a 24 ore; VIX 17,8 contro 14,2%). Fase 3: implicita sotto la realizzata a 20 sedute (-7,8 e -5,2). Finestre diverse. La realizzata a 20 sedute stessa diverge: NQ 33,7% (Yahoo, fase 1) contro 36,4% (bridge, fase 3).
5. **Chi guida.** Fase 1: NQ in settimana (+4,9% contro +3,3%), ES sul mese e oggi. Fase 2 (11/11): la notte dell'11 NQ circa il doppio. Fase 4: oggi ES. Orizzonti diversi; non li fondo.
6. **Dove sta il valore lungo.** Cassa 20: fair value per tutti e due. Cassa lunga: NQ discount, ES fair value. Tab 1 (24 ore): NQ fair value; ES grezzo fair value, aggiustato discount di mezzo punto. La fase 4 usa la sola cassa.
7. **Il delta di NQ.** L'ora 00 della notte ha +762 (fase 1), la notte dalle 00:00 chiude -1.086 (fase 4): le vendite aggressive sono venute dopo l'una, con il prezzo che non scendeva. Assorbimento o altro: il dato non distingue.
8. **I livelli del pannello di NQ** contro `sedute`: VAH di ieri 28.527 contro 28.491, POC 28.320 contro 28.350; Europa e notte con finestre diverse. Il quadro usa `sedute` (fase 4).
9. **Legacy e TFF sul Nasdaq**: gli speculatori riducono, gestori e fondi aggiungono. Tassonomie diverse (fase 2).

## NQ Ed ES Insieme

**Dove si confermano**: dentro il blocco 11-12/11 tutti e due; sopra il valore del 3/11 tutti e due; scalini identici (mese pausa, settimana scalino giu', giorno pausa) e ping-pong da una giornata con la notte dentro; massimi e minimi orari decrescenti; reazione al PPI dello stesso verso (su e restituito); implicita sotto la realizzata a 20 sedute e put care; banche in vendita nel COT.

**Dove no**: il regime delle opzioni (NQ freno supposto, ES acceleratore stimato); il delta della notte (NQ -1.086, ES +1.560); la posizione nel blocco (ES in alto, NQ a meta'); il valore lungo (NQ a sconto, ES sul bordo); il vuoto fra i blocchi (su NQ 118 punti, su ES 3,25); la paura (VXN circa 1,6 volte il VIX); gli speculatori nel COT; il regime dell'indicatore (BALANCE contro CHOPPY, differenza piccola).

**Chi guida**: oggi ES, nel prezzo e nel delta della notte; in settimana NQ. Nessuno studio prova che una divergenza fra i due indichi il verso.

**Il passaggio di informazione fra le opzioni dei due indici e' un'ipotesi non provata.** La ricerca del 9/11 (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`, "La Sintesi") non trova paper secondo cui gamma, muri o zero di un indice spieghino l'altro: il legame fra indici e' comune e contemporaneo, e la guida del prezzo sui future liquidi si misura in secondi (LMCB, HAS). Oggi il freno di NQ e l'acceleratore di ES stanno accanto; i prezzi non si convertono.

## Gli Orari Di Oggi

Italia e New York in ora solare: la cassa 09:30-16:00 di New York e' 15:30-22:00 italiane (14:30-21:00 UTC).

| ora italiana | evento | cosa puo' cambiare del quadro |
|---|---|---|
| 15:30 | apre la cassa | parte il valore di oggi; X-Ray rilegge lo spot vero di SPX e il regime di ES |
| 16:00 | mezz'ora dopo | il live aspetta che il prezzo si stabilizzi (fase 4) |
| 21:30 | COT con i dati del 10/11 | vede CPI e crollo del 5/11; la fase 2 si rifa e questo quadro sul posizionamento e' superato |
| 21:30-22:00 | ultima mezz'ora | finestra di BDLM (sui future S&P solo con gamma negativa): ipotesi, non provata |
| 22:00 | chiude la cassa, scadono le opzioni di oggi | la GEX di NQ della settimana scende da +287 a circa +46: il regime di NQ di lunedi' e' da rifare |
| lun 17/11 dopo le 22:00 | conti di Nvidia; HD 17/11, WMT 19/11 prima dell'apertura | evento proprio di NQ piu' che di ES |
| 20/11 · 9/12 20:00 | mensile (SPX alle 15:30 italiane; X-Ray -31,7) · FOMC | regime della mensile · la decisione prezzata |

## Cosa Smentirebbe Il Quadro

- In cassa NQ o ES costruiscono scambi fuori dal blocco (NQ sotto 28.213 o sopra 28.695; ES sotto 7.603,25 o sopra 7.661): la lettura "dentro il valore" e' finita.
- NQ ed ES si separano: uno fuori dal blocco, l'altro dentro.
- NQ raggiunge o supera la forza di ES dalla chiusura, con il delta che gira: "guida ES" non vale piu'.
- X-Ray con lo spot vero da' gamma al prezzo positiva, o ES sopra circa 7.687; o NQ sotto 28.226-28.282: i regimi coincidono.
- Il COT di stasera mostra gli speculatori del Nasdaq che tolgono molto rialzo, o le banche che ricomprano.
- Il PPI core, quando si trova, molto sopra l'attesa dello 0,3%.

## Cosa Non Sappiamo

- Il segno dei dealer: supposto su NQ, stimato da OptionsDepth su SPX con un metodo non pubblicato; OI di ieri; la trimestrale di dicembre e' parziale (69 quotate su 416).
- Il COT ha 10 giorni e non vede ne' il CPI ne' il PPI; il rapporto di fase 2 e' dell'11/11 e le sue distanze sono di quel giorno.
- Il PPI core e la fonte primaria del PPI (BLS); la struttura della volatilita' di oggi.
- Nessun livello e' provato come supporto o resistenza; l'ipotesi D e' smentita nel verso su ES, la E non e' provata.
- Il quadro e' un'istantanea delle 15:01, prima della cassa.

## Le Lacune Del Collettore

1. La GEX viva di NQ (12/11 20:25) passa a `quattro-domande-NQZ6.json` e al `regime` di `dati/confluenze.json` senza avviso d'eta' (fasi 3 e 5).
2. VIX e VXN ricostruiti dalla catena fermi al 12/11 sera; VXN, VIX9D e VIX3M ufficiali fermi alla chiusura del 12/11 (fasi 1 e 3).
3. X-Ray riacceso alle 14:58: manca il conto dei minuti mancanti dalle 10:00 e la prima colonna dell'archivio di oggi; il flusso per gruppo contro lo storico (`/api/flusso`) non e' in `dati/` (fase 3).
4. La GEX di QQQ e NDX dal Cboe non e' in `dati/` (fase 3).
5. La tab 4 Range non e' registrata nel bridge; `barre_range` vuoto su tutti e due (fase 4).
6. Il pannello di ES non ha livelli, CVD, livello in gioco ne' veti; il pannello di NQ non dichiara le finestre dei suoi livelli (fase 4).
7. Il composito di cassa "90" ha 51 sedute su NQ e 30 su ES; non dice se le sedute prima del rollover sono aggiustate; `nodi_da_5_punti` di ES larghi 1 punto (fasi 2 e 4).
8. `profilo_da_10` omette le fasce sotto il 2%: il vuoto NQ 28.095-28.213 non si misura fascia per fascia (fase 4).
9. Macro: PPI core assente (FRED fermo a settembre); barre a 1 o 5 minuti intorno all'ora di un dato; ampiezza del Nasdaq-100 con data incerta; 2YY=F fermo al 13/10; calendario della settimana prossima 404 (fase 1).
10. COT: manca `prima_del_rollover`; percentili a tre anni solo per l'ultimo report; manca lo z52 del livello del netto, l'ora di pubblicazione, il profilo della settimana 4-10/11; `oggi_notte` non dichiara la finestra (fase 2).
11. `dati/confluenze.json` non porta il VAH del 3/11 (28.387) vicino allo strike 28.375; l'ha aggiunto il quadro (fase 5).
12. La correlazione NQ-ES non e' misurata, e i delta in lotti dei due non sono normalizzati per confrontarli (fasi 2, 4 e 5).

## Per Il Giro

Il blocco QUADRO e' in `docs/research/giornate/NQZ6-2026-11-13.md` ed `ESZ6-2026-11-13.md`, creati con la sezione 1. Stato. Il quadro si rifa dopo la prima ora di cassa (valore di oggi, X-Ray con lo spot vero), se NQ o ES escono dal blocco 28.213-28.695 e 7.603,25-7.661 con scambi, dopo le 21:30 (COT nuovo) e dopo le 22:00 (scadono le opzioni di oggi).
