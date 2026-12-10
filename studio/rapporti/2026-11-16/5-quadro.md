# Fase 5 · Il Quadro · lunedi' 16 novembre 2026, prima della cassa · NQZ6 ed ESZ6 insieme

**Stato**: parziale. Il COT e' il report CFTC del 3/11, vecchio di 13 giorni: il report con i dati di martedi' 10/11 non e' uscito (l'orchestratore ha controllato il sito della CFTC alle 15:30: l'ultimo e' del 3/11; ipotesi non verificata: slittato per il Veterans Day dell'11/11, uscita attesa stasera alle 21:30). X-Ray e' stato riacceso alle 15:23 dopo tre giorni fermo, e prima delle 15:30 il suo spot di SPX e' la chiusura di venerdi'. Mancano la tab 4 Range su tutti e due, i livelli del pannello di ES, la struttura della volatilita' di oggi. La cassa non e' ancora aperta.
**Dati**: `1-macro.md`, `2-cot.md`, `3-gamma.md`, `4-orderflow.md`, tutti nuovi, dati della raccolta delle 15:24 italiane (14:24 UTC), nessun errore (`raccolta.json` di `dati/` e `dati-ES/`). Controllati `dati/confluenze.json` (soglia 15 punti), `dati-ES/confluenze.json` (soglia 4) e `dati/in-breve.json` (`gamma.strike_pesanti`). Catena CME di NQ (`gex.py`) delle 15:24; X-Ray (OptionsDepth su SPX) delle 15:22; la GEX viva di NQ e' ripartita con X-Ray e coincide con `gex.py` (fase 3: zero 28.298,6 contro 28.303,7), ma ha 9 minuti e non entra nel regime. Ultimo quadro: `../2026-11-13/5-quadro.md`.
**Prezzi di riferimento**: **NQZ6 27.689, ESZ6 7.538 alle 15:24** (bridge; pannello 27.688,25 e 7.537,50). Ogni prezzo e' nei punti del suo strumento; nessuna conversione fra NQ ed ES.

**In una riga**: tassi alti e rialzo della Fed quasi certo; si vende la tecnologia e si tiene il resto, e NQ scende il doppio di ES; le opzioni dei due indici dicono la stessa cosa (acceleratore, a circa il 2% dal punto di cambio); NQ e' uscito sotto il valore di venerdi', ES ci sta ancora dentro; la foto delle posizioni e' del 3 novembre.

## In Parole Semplici

**Il punto**: Nasdaq e S&P scendono insieme, ma il Nasdaq scende il doppio: si vende la tecnologia (Nvidia), non tutto il mercato. Il Nasdaq e' gia' sotto la zona dove venerdi' si e' scambiato di piu'; l'S&P ci sta ancora dentro. Le opzioni, su tutti e due, sono nella posizione che in teoria allarga i movimenti, ma adesso, prima dell'apertura, il prezzo e' fermo. Dove si sta e' chiaro; il verso no.

**Dal piu' ampio al piu' vicino**

1. **Il mondo**: tassi a 10 anni al 5,1% e un rialzo della Fed a dicembre dato a circa 9 su 10; paura in salita, piu' sul Nasdaq (VXN 29,4 venerdi') che sull'S&P (VIX 20,5 oggi).
   → I tassi pesano su tutti e due; a separarli e' la vendita della tecnologia, che colpisce NQ e risparmia la parte di ES fatta di salute, consumi e banche.
2. **Le posizioni** (foto di martedi' 3 novembre, 13 giorni fa): sul Nasdaq gli speculatori sono carichi al rialzo come quasi mai in tre anni, sull'S&P sono al ribasso; le banche vendono su tutti e due.
   → Da quel giorno NQ e' sceso di circa 625 punti, ES di circa 60: chi e' carico al rialzo sul Nasdaq sta sotto, chi ha venduto sta sopra. La foto nuova non e' arrivata.
3. **Le opzioni**: su NQ (segno supposto) e su ES (stima di un fornitore) chi vende le opzioni insegue il prezzo; NQ e' circa 610 punti (2,2%) sotto il punto di cambio, ES circa 140 (1,8%).
   → Concordano: in teoria giornata che si allarga. Ma su 42 giornate di ES misurate e' andata al contrario, e su NQ la gamma pesa poco rispetto al future.
4. **Le settimane**: tutti e due stanno sotto il valore delle ultime venti sedute e dei mesi, "a sconto"; NQ circa 540 punti sotto il bordo basso, ES circa 52.
   → Stessa posizione, intensita' diversa: NQ e' molto piu' in basso nella sua storia recente.
5. **I giorni**: da mercoledi' il valore di ogni seduta scende, e venerdi' si e' staccato in giu' su tutti e due. NQ ha lasciato due buchi di poco scambio, ES ha costruito valore continuo.
   → La struttura e' la stessa, ma su NQ il prezzo ha strade vuote sopra e sotto, su ES no.
6. **Adesso** (15:24): NQ -1,25% dalla chiusura di venerdi', fuori dal valore di venerdi' e dentro quello di martedi' 10; ES -0,62%, dentro il valore di venerdi'. Tutti e due laterali e lenti, minimo della notte alle 13.
   → Oggi guida NQ, al ribasso. Prima delle 15:30 nessuna direzione misurata; l'indicatore si rilegge dopo l'apertura.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.700-27.714 · ES circa 7.518-7.526 | NQ: bordo basso del valore di venerdi' e uno strike pesante. ES: il prezzo piu' scambiato del 10/11, lo strike piu' pesante di venerdi' 20 (stima) e, 6 sopra, il bordo basso di venerdi' | NQ rientra nel valore di venerdi'; ES ne esce, come NQ ha gia' fatto |
| NQ circa 27.955-27.960 (ES: niente di confermato vicino) | il bordo alto della zona della notte e il punto dove cambiano segno le opzioni che scadono oggi | sopra, in teoria, le opzioni di oggi di NQ passano dalla parte del freno |
| NQ circa 28.095-28.106 · ES circa 7.600 (solo il valore) | il bordo alto dei giorni bassi; su NQ anche il cambio di segno delle opzioni della settimana | rientro nel valore di inizio settimana; su NQ sopra c'e' un buco fino a 28.213 |
| NQ circa 28.296-28.314 · ES circa 7.679-7.682 | il punto dove le opzioni di tutte le scadenze cambiano segno; su NQ anche il prezzo del 3 novembre | sopra, il regime supposto dei due indici cambierebbe: freno invece di acceleratore |

**Quando**: 15:30 apre la cassa (X-Ray legge lo spot vero) · 18:00 parla Warsh, presidente della Fed · 21:30 forse il rapporto sulle posizioni con i dati del 10/11 (non verificato) · 22:00 chiude la cassa e scadono le opzioni di oggi · domani 14:30 vendite al dettaglio, prima delle 15:30 Home Depot, dopo le 22:00 Nvidia.
**Cambia idea se**: in cassa NQ torna a costruire scambi dentro il valore di venerdi' (sopra circa 27.714) mentre ES esce sotto 7.526: chi guida si inverte; NQ fa meglio di ES dalla chiusura; X-Ray con lo spot vero da' gamma positiva al prezzo, o NQ sale sopra circa 28.300 o ES sopra circa 7.679; il rapporto nuovo mostra gli speculatori del Nasdaq che tolgono molto rialzo; Warsh apre a una pausa e il 2 anni scende di molto.
**Quanto e' provato**: prezzi, volumi, tassi e posizioni sono misurati, ma la foto delle posizioni ha 13 giorni. Cosa fanno i venditori di opzioni e' un modello (supposto su NQ, stimato da un fornitore su ES), e sulle nostre 42 sedute di ES l'acceleratore non ha allargato la giornata. Che bordi, buchi e muri tengano, e che la divergenza fra i due indici dica il verso, nessuno studio lo prova su NQ o ES.

**Le parole**: **cassa** = la seduta di Wall Street, 15:30-22:00 italiane; **valore** = la fascia dove passa il 70% degli scambi; **a sconto** = sotto il valore dei mesi; **buco (vuoto)** = fascia fra due sedute dove quasi non si e' scambiato; **freno / acceleratore** = chi vende le opzioni contrasta / insegue il prezzo; **strike** = il prezzo di esercizio di un'opzione; **muro** = lo strike dove la copertura pesa di piu'; **speculatori / banche** = i fondi che scommettono e chi fa mercato, nel rapporto settimanale della CFTC (COT); **VIX / VXN** = la paura a 30 giorni su S&P e Nasdaq.

## Cosa E' Cambiato Dall'ultimo Quadro (13/11, 15:01)

- **Il prezzo**: NQ 28.418 → 27.689 (-729); ES 7.645 → 7.538 (-107). La cassa di venerdi': NQ valore 27.714-28.022, POC 27.803, chiude sopra a 28.038; ES 7.526-7.575,75, POC 7.541,25, chiude sopra a 7.584,75 (fase 4). La notte: NQ 28.279,25 → 27.554, ES 7.614,25 → 7.520 (fase 1).
- **I "cambia idea se" del 13/11**: scambi fuori dal blocco 11-12/11 (NQ sotto 28.213, ES sotto 7.603,25): **avverato su tutti e due**, la lettura "dentro il valore" e' finita. NQ sotto 28.226-28.282: **avverato**, e i regimi ora coincidono (acceleratore). NQ ed ES separati: **no venerdi'**, **si' oggi** alla scala del giorno (NQ fuori dal valore di venerdi', ES dentro). COT nuovo: **non uscito**.
- **La gamma di NQ**: da freno (+219 M$ per 1%, zero 28.282) ad acceleratore (-601,9, zero 28.303,7). Lo zero e' quasi fermo; e' il prezzo che e' sceso sotto. L'OI totale della catena e' +162% sulle 14:48 di oggi (catena arrivata a pezzi, fase 3). X-Ray: flip da circa 7.687 a 7.678,8, regime ancora acceleratore.
- **Chi guida**: il 13/11 ES; oggi NQ, al ribasso, con il doppio della mossa.

## Il Quadro In Cinque Righe

1. **Macro** (15:09-15:14; fase 1): 10 anni 5,135% (percentile a un anno 92,8); Fed 9/12 +25 pb all'87,5% (Polymarket, ora non data), ZQ +34,4 pb; VIX 20,49 (+1,19), VXN 29,38 e VIX9D 17,82 < VIX3M 20,62 al 13/11; DXY al massimo dell'anno, oro al minimo; spread high yield 3,20 in calo. In 20 sedute NQ -6,94%, ES -2,57%, RSP +3,3%; NVDA al minimo, conti domani dopo le 22:00.
2. **Posizionamento** (COT del 3/11, 13 giorni; fase 2): Nasdaq NC netto +42.873 (90° a tre anni), piede dei venditori (skew -0,408); S&P NC -129.414 (36,2°), nessuno sopra la soglia 0,30; Dealer TFF Nasdaq -27.015 (z -1,84). Dal POC del 3/11: NQ -625 (28.314), ES -59 (7.597). Prezzo sul valore del 10/11, la data del report che manca: NQ dentro (27.613-27.861), ES sul VAH (7.538).
3. **Gamma** (fase 3): NQ, convenzione A, `gex.py` 15:24: tutte -601,9 M$ per 1%, zero 28.303,7; 7 giorni -315,1, zero 28.106,3; 0DTE -179,2, zero 27.959,7; put wall 28.000 (tutte) e 27.500 (settimana, 0DTE); scala 1.087 future per 1%, 0,2% del volume di cassa. ES, X-Ray 15:22 (spot SPX di venerdi', base 20,03): gamma al prezzo -177,3, acceleratore; flip 7.678,8; acceleratore piu' forte 7.548; freno piu' forte 7.748. VXN ricostruito 31,7; implicita meno realizzata NQ -4,3, ES -2,4.
4. **Valore** (fase 4): cassa a 20 sedute NQ 28.227-30.113, ES 7.590-7.807,25, tutti e due discount. Venerdi' NQ 27.714-28.022, ES 7.526-7.575,75. Notte NQ 27.612-27.955 POC 27.780, ES 7.529,25-7.569,50 POC 7.557. Vuoti NQ 28.095-28.213 e 27.361-27.613; ES nessuno.
5. **Adesso** (15:24; fase 4): NQ 27.688,25 CHOPPY (efficienza 0,16), ES 7.537,50 CHOPPY (0,11); velocita' al percentile 0 (proxy, non la speed of tape); delta della notte NQ -3.295, ES -2.010; ultima ora NQ +92, ES +1.091; range delle mezz'ore da 154 a 57 (NQ) e da 26 a 10 (ES).

## Gli Agganci, Uno Per Uno

| fase | aggancio | esito |
|---|---|---|
| 1 | NQ guida al ribasso con il doppio di ES: COT e gamma lo confermano? | **Conferma sul prezzo** da fasi 2 e 4 (dal 3/11 -2,16% contro -0,77%; dalla chiusura -1,25% contro -0,62%; NQ fuori dal valore di venerdi', ES dentro). **La gamma no**: stesso regime e distanza simile; NQ ha solo la paura piu' alta (VXN circa 1,5 volte il VIX). Nessun paper lega la guida alla gamma |
| 1 | Rialzo Fed prezzato, 10 anni al 5,1%: coerente con il COT? | **Niente da dire con misura**: il report e' del 3/11, prima di CPI e PPI. Speculatori Nasdaq carichi al rialzo con i tassi alti: il lato affollato e' sotto il prezzo (fase 2, modello) |
| 1 | Rotazione, non fuga: il flusso di ES segue i difensivi? | **In parte**: delta delle sedute ES positivo 3 su 5, NQ negativo 4 su 5 (fase 4), coerente con "si vende la tecnologia" (osservazione). La cassa di oggi non e' aperta; nessuna misura di flusso per settore (lacuna) |
| 1 | Nvidia domani: la gamma vede la volatilita' sulla scadenza dopo i conti? | **Niente da dire con misura**: la fase 3 da' 0DTE 55,0% e 17/11 40,6%, struttura inversa (+11,3), ma non la volatilita' del 18/11, la prima scadenza dopo i conti (lacuna) |
| 2 | Posizionamento contro il regime della macro | **Niente da dire con misura** (13 giorni). La discesa della tecnologia pesa sul lato affollato del Nasdaq: lettura del framing, non provata |
| 2 | Livelli del passo 6 contro muri e zeri | **NQ 28.296-28.314** (VAL e POC del 3/11): zero A di tutte 28.303,7 a 8-10 e strike 28.300, **confermato**. **ES 7.518** (POC 10/11): strike 7.500 di SPX circa 7.520 a 2, **confermato, aggiunto dal quadro** (base di venerdi'). **NQ 27.800, 30.775; ES 7.597, 7.851,25**: niente entro soglia |
| 2 | Forza relativa | **Confermata** da fasi 1, 3, 4. La correlazione NQ-ES non e' misurata (lacuna) |
| 2 | Il report che manca | **Preso**: se esce alle 21:30, questo quadro sul posizionamento e' superato |
| 3 | Strike pesanti contro COT e valore | **Confermati** 27.700 (VAL di venerdi' 27.714) e 28.300 (VAL/POC 3/11). **Fuori soglia**: 28.000 (22 dal VAH di venerdi'), 27.500 (54 dal minimo della notte) |
| 3 | Muro sul bordo del valore | NQ 28.000 contro 28.022: **22 punti, fuori dalla soglia di 15**, ipotesi E come caso solo. ES 7.520 contro VAL 7.526: 6, fuori dai 4; dentro i 4 con il POC del 10/11 |
| 3 | Acceleratore su tutti e due, coerente con la paura della macro? | **Conferma**: VIX +1,19, VXN al percentile 91,6, realizzata sopra l'implicita. **Contro** l'order flow: CHOPPY e ritmo in calo (contraddizione 1) |
| 3 | La scala | **Presa**: la gamma di NQ e' contesto, non motore |
| 4 | NQ guida, ES no, contro la gamma | **Confermato sul prezzo**; la gamma non lo spiega (stesso regime) |
| 4 | Confluenze NQ | **Confermate tutte e quattro** (27.700-27.714, 28.095-28.106, 28.200-28.213, 28.491-28.500); il quadro aggiunge 27.955-27.960 e allarga 28.296 a 28.314 |
| 4 | Confluenze ES | **Confermate** 7.678,8-7.682,5 e 7.748-7.752. **Non contata** 7.589,75-7.600: COT e order flow leggono lo stesso bridge (`stesso_dato`) |
| 4 | Delta delle sedute contro il COT | **Niente da dire con misura**: il report del 3/11 non vede le sedute dal 4/11 |

## I Livelli Confermati

Entra un prezzo indicato da almeno due fasi entro `soglia_punti`: **15 punti su NQ, 4 su ES**. Le vicinanze vengono da `confluenze.json` (15:24), verificate contro i rapporti; le aggiunte del quadro sono segnate. COT, order flow e le ore della macro leggono lo stesso bridge: fra loro una vicinanza vale come una fonte sola. **Nessun livello e' validato come supporto o resistenza.** Distanze da NQ 27.689 ed ES 7.538 (15:24).

| strum. | prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|---|
| NQ | 28.491-28.500 | order flow, gamma | VAH 12/11; call wall dello 0DTE | bordo alto del blocco alto, lontano. +802/+811 |
| NQ | 28.296-28.314 | gamma, COT, order flow | strike 28.300 (+20,1, unico di call) e zero A di tutte 28.303,7; VAL e POC del 3/11 (la span supera 15 punti: 28.314 e' a 10 dallo zero, **allargata dal quadro**) | sopra, tutto il regime supposto di NQ cambia segno; e' il prezzo delle posizioni del 3/11. +607/+625 |
| NQ | 28.200-28.213 | gamma, order flow | call wall entro 7 giorni; VAL 12/11 | bordo basso del blocco alto, sopra il vuoto. +511/+524 |
| NQ | 28.095-28.106 | order flow, COT, gamma | VAH 9/11; VAL della settimana del 3/11; zero A entro 7 giorni | bordo alto dei giorni bassi e fondo del vuoto 28.095-28.213; cambio di regime della settimana. +406/+417 |
| NQ | 27.955-27.960 | order flow, gamma | VAH della notte (`oggi_notte`, fasi 2 e 4); zero A dello 0DTE 27.959,7 (**aggiunto dal quadro**) | bordo alto della notte; sopra, lo 0DTE passerebbe al freno (in teoria). +266/+271 |
| NQ | 27.700-27.714 | gamma, order flow | strike 27.700 (put, -22,9); VAL di venerdi' | rientro nel valore di venerdi'. +11/+25 |
| ES | 7.748-7.752 | gamma, COT, order flow | freno piu' forte X-Ray 7.748 (flip della prossima seduta 7.749,3); VAH della settimana del 27/10; VAH 19/10 | sopra, la stima e' dove la copertura frena di piu'; POC dei compositi 7.754 a 6. +210/+214 |
| ES | 7.678,8-7.682,5 | gamma, order flow | flip X-Ray; VAH 23/10, VAL 22/10 | sopra, la stima di ES passa a freno. +141/+144,5 |
| ES | circa 7.518-7.520 | gamma, COT, order flow, macro | strike 7.500 di SPX del 20/11 (il piu' pesante, put) con la base 20,03 di venerdi'; POC del 10/11 (fasi 2 e 4); minimo della notte (fase 1) (**aggiunto dal quadro**; la base va riletta dopo le 15:30) | sotto il VAL di venerdi' 7.526: ES uscirebbe dal valore di venerdi' come NQ. -18/-20 |

**Non contate (una fonte sola)**: NQ 27.800-27.803 (POC del 10/11 e di venerdi', COT e order flow: bridge), 27.613 (VAL del 10/11) e 27.554 (minimo della notte): bridge; 27.500 e 28.000: sola gamma (28.000 a 22 dal VAH di venerdi', 45 dal VAH della notte); 28.314 e 28.387 da soli: `stesso_dato`. ES 7.548 (acceleratore piu' forte): nessun livello entro 4 (POC di venerdi' 7.541,25 a 6,75, POC della notte 7.557 a 9); 7.589,75-7.610,25, 7.648,25-7.649,75, 7.690, 7.733-7.776: solo bridge. **Vicino al prezzo**: sotto NQ nessun livello confermato fino a 27.500 (sola gamma); sopra ES il primo confermato e' a 141 punti.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

Il regime di `dati/confluenze.json` e `dati-ES/confluenze.json`: **acceleratore al prezzo e sullo 0DTE su tutti e due**. Coincide con la fase 3 (catena di `gex.py` delle 15:24 su NQ, X-Ray delle 15:22 su ES): oggi, a differenza del 13/11, vale.

- **NQ 27.700** (strike di put) 14 sotto il VAL di venerdi' 27.714: dentro la soglia, con acceleratore.
- **NQ 27.959,7** (zero dello 0DTE) sul VAH della notte 27.955: il bordo alto della notte e' anche dove il segno supposto di oggi cambia.
- **NQ 28.000** (put wall di tutte) 22 sotto il VAH di venerdi' 28.022: fuori soglia, ipotesi E come caso solo (fase 3).
- **NQ 28.106 e 28.303,7** (zeri di settimana e di tutte) sui bordi del vuoto e del 3/11: punti di cambio, non muri.
- **ES circa 7.520** (strike 7.500 di SPX) sul POC del 10/11, 6 sotto il VAL di venerdi'. Nessun altro muro di X-Ray entro 4 da un bordo vicino.
- **Ipotesi del video, non provata**: col freno il muro tiene, con l'acceleratore si rompe ([il bias del giorno](../../../docs/research/metodo/il-bias-del-giorno.md), ipotesi D ed E). Sulle 42 sedute di ES con X-Ray il verso misurato e' l'opposto (0,55 contro 0,74 del movimento atteso, p 0,24). Il grilletto e' l'order flow, e qui non diventa un segnale.

## Le Contraddizioni

1. **Acceleratore e laterale.** La gamma dice "si allarga" su tutti e due; l'indicatore misura CHOPPY (efficienza 0,16 e 0,11), velocita' al percentile 0, range delle mezz'ore che si stringe. Uno e' un modello di quanto, l'altro una misura delle 30 barre prima della cassa. In mezzo, la notte ha gia' fatto 725 punti su NQ, piu' dei 418 prezzati dallo 0DTE fino alle 22:00.
2. **La paura a breve.** Fase 1: struttura del VIX in contango al 13/11 (17,82 < 19,30 < 20,62), "paura vicina no". Fase 3: su NQ breve sopra mese di 11,3 punti, struttura inversa. Indici e date diversi (S&P venerdi', catena NQ oggi): non li fondo.
3. **La realizzata a 20 sedute di NQ**: 33,8 (fase 1) contro 36 (fase 3). Due calcoli dello stesso numero; la fase 1 dichiara 276 x 252 barre, la fase 3 no. Gia' visto il 13/11.
4. **La paura sul Nasdaq di oggi**: VXN ufficiale 29,38 (venerdi' 22:15) contro ricostruito 31,7 (oggi 15:20). Ore diverse; quello di oggi c'e' solo ricostruito.
5. **Chi guida, per fase.** Prezzo: NQ (fasi 1, 2, 4). Posizionamento: il Nasdaq ha i campi estremi (fase 2). Delta delle sedute e dell'ultima ora: ES positivo (+1.091 con il prezzo fermo in 17 punti), NQ piatto o negativo. Opzioni: nessuno. Non li fondo.
6. **Il valore della notte di NQ**: `sedute` VAL 27.612, POC 27.780; pannello VAL 27.695, POC 27.885; Europa POC 27.658 contro 27.815 (fase 4). Il quadro usa `sedute`. I livelli "cash" del pannello prima delle 15:30 fanno pensare a una finestra estiva nell'indicatore (ipotesi della fase 4, da verificare).
7. **Legacy e TFF sul Nasdaq**: gli speculatori riducono, gestori e fondi aggiungono (fase 2). Tassonomie diverse.
8. **Il COT e la data**: `cot.py` dice "ok" e `prossima_pubblicazione` 13/11, ma il report del 10/11 non c'e'. Lo stato e' quello dell'orchestratore (sito CFTC alle 15:30), non del collettore.

## NQ Ed ES Insieme

**Dove si confermano**: regime delle opzioni acceleratore su tutte le scadenze e sullo 0DTE, a circa il 2% dal punto di cambio (NQ 2,2%, ES 1,8%); implicita sotto la realizzata e put care su tutti e due; a sconto sui compositi di cassa a 20 e 90 sedute; valore che scende da mercoledi', venerdi' staccato in giu'; scalini identici (mese pausa, settimana pausa, giorno scalino giu'); massimi e minimi orari decrescenti, minimo della notte alle 13 su tutti e due; CHOPPY e lenti prima della cassa; banche in vendita nel COT; sotto il prezzo del 3/11.

**Dove no**: l'ampiezza (dalla chiusura -1,25% contro -0,62%; notte -2,6% contro -1,2%); il valore di venerdi' (NQ sotto, ES dentro); i vuoti (NQ due, ES nessuno); il delta delle sedute (NQ 4 su 5 negativo, ES 3 su 5 positivo) e dell'ultima ora; gli speculatori del COT (Nasdaq netti al rialzo, S&P al ribasso); la paura (VXN circa 1,5 volte il VIX, struttura inversa solo su NQ nei dati); quanto sono a sconto (NQ circa 540 punti sotto il VAL di cassa a 20, ES circa 52).

**Chi guida**: NQ, nel prezzo e nel posizionamento; nelle opzioni nessuno. Nessuno studio prova che una divergenza fra i due indichi il verso.

**Il passaggio di informazione fra le opzioni dei due indici e' un'ipotesi non provata.** La ricerca del 9/11 (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`, "La Sintesi") non trova paper secondo cui gamma, muri o zero di un indice spieghino l'altro: il legame fra indici e' comune e contemporaneo (CKMS, HAS, LMCB). Oggi X-Ray su SPX da' lo stesso verso della convenzione A supposta su NQ: un indizio per la convenzione, non una prova (fase 3).

## Gli Orari Di Oggi

Italia e New York in ora solare: la cassa 09:30-16:00 di New York e' 15:30-22:00 italiane (14:30-21:00 UTC).

| ora italiana | evento | cosa puo' cambiare del quadro |
|---|---|---|
| 15:30 | apre la cassa | parte il valore di oggi; X-Ray rilegge lo spot vero di SPX e la base ES-SPX; regime e velocita' dell'indicatore da rileggere |
| 18:00 | Warsh, presidente della Fed | conferma o raffredda il rialzo prezzato; da guardare 2 anni (ZT=F) e 10 anni |
| 21:30 | forse il COT con i dati del 10/11 (non verificato) | la fase 2 si rifa; il posizionamento di questo quadro e' superato |
| 21:30-22:00 | ultima mezz'ora | finestra di BDLM (momento solo con gamma negativa): ipotesi, non provata |
| 22:00 | chiude la cassa, scade lo 0DTE (-179 di -315 della settimana su NQ) | il regime di NQ di domani e' da rifare |
| mar 17/11 14:30 · prima delle 15:30 · dopo le 22:00 | vendite al dettaglio · Home Depot · Nvidia | ES (consumi) / NQ e chip |
| mer 18/11 20:00 · gio 19/11 prima della cassa | verbali del FOMC · Walmart | quanto la Fed era vicina al rialzo · ES |
| ven 20/11 15:30 e 22:00 · 9/12 20:00 | mensile SPX (all'apertura) e 20/11 di NQ · FOMC | la scadenza piu' pesante della settimana su SPX (X-Ray -54,5) · la decisione |

## Cosa Smentirebbe Il Quadro

- NQ torna a costruire scambi dentro il valore di venerdi' (27.714-28.022) e ES esce sotto 7.526: chi guida si inverte.
- NQ recupera la forza di ES dalla chiusura, con il delta che gira: "guida NQ al ribasso" non vale piu'.
- X-Ray con lo spot vero da' gamma positiva al prezzo, o NQ sopra circa 28.300, o ES sopra circa 7.679: il regime comune non vale piu'.
- In cassa l'indicatore resta CHOPPY e la giornata resta stretta: per oggi il regime acceleratore non descrive il prezzo (come sulle 42 sedute di ES).
- Il COT, quando esce, mostra gli speculatori del Nasdaq che tolgono molto rialzo o le banche che ricomprano.
- Warsh apre a una pausa e il 2 anni scende di molto; o la paura a 9 giorni supera quella a 3 mesi.

## Cosa Non Sappiamo

- Il segno dei dealer: supposto su NQ, stimato da OptionsDepth su SPX con un metodo non pubblicato. La catena NQ oltre il 19/11 e' a pezzi (20/11: 163 quotate su 480), la GEX a 7 giorni e' probabilmente sottostimata.
- Cosa ha fatto X-Ray nei tre giorni fermo e fra le 10:00 e le 15:23 di oggi; la base ES-SPX di oggi.
- Il COT ha 13 giorni e non vede CPI, PPI ne' le sedute dal 4/11; non sappiamo se il report del 10/11 esce stasera.
- La struttura della volatilita' di oggi (VXN, VIX9D, VIX3M fermi a venerdi'); la cassa di venerdi' manca nelle ore della macro.
- Nessun livello e' provato come supporto o resistenza; l'ipotesi D e' smentita nel verso su ES, la E non e' provata. Il quadro e' un'istantanea delle 15:24, prima della cassa.

## Le Lacune Del Collettore

1. COT: `cot.py` dice "ok" su un report vecchio, senza controllo dell'eta' (data attesa contro data trovata); `prossima_pubblicazione` senza calendario delle festivita' federali; manca il profilo della settimana 4-10/11 e la distanza dal valore del 10/11 in `prezzo_alle_date`; manca `prima_del_rollover`; percentili a tre anni solo per l'ultimo report; manca lo z52 del livello del netto; `oggi_notte` non dichiara la finestra (fase 2).
2. La raccolta non registra quando X-Ray e la GEX viva sono ripartiti, ne' quanto e' durato il buco; il VIX ricostruito e' fermo a venerdi' 18:19 senza avviso d'eta' (fase 3).
3. Il flusso per gruppo di X-Ray contro lo storico (`/api/flusso`) non e' in `dati/`; nessuna scala per ES (unita' di X-Ray non dichiarate); nessun confronto fra la base ES-SPX di venerdi' e quella di oggi (fase 3).
4. `quattro-domande-ESZ6.json` senza struttura a termine e senza movimento atteso di ES (fase 3); manca la volatilita' implicita per scadenza intorno a un evento (il 18/11 dopo Nvidia) (fase 5).
5. Macro: VXN, VIX9D, VIX3M di oggi; scomposizione 25/50 pb di `fomc_future`; quotazioni pre-mercato delle grandi; `ore-<strumento>.json` di lunedi' senza la seduta di venerdi'; 2YY=F fermo al 13/10 (fase 1).
6. La tab 4 Range non e' registrata nel bridge; `range-*.json` vuoti su tutti e due (fase 4).
7. Il pannello di ES non ha livelli, CVD, livello in gioco ne' veti; il pannello di NQ da' due misure della notte e livelli "cash" prima della cassa (fase 4).
8. Il composito di cassa "90" ha 52 sedute su NQ e 31 su ES; non dice se le sedute prima del rollover sono aggiustate; il suo VAH NQ coincide con il massimo di ottobre (fase 4).
9. `confluenze.json` non legge il valore della notte (27.955 contro lo zero 0DTE 27.959,7) ne' gli strike di SPX in prezzi di ES (7.520 contro il POC 7.518), e spezza le zone oltre la soglia (28.314 a 10 dallo zero di tutte): li ha aggiunti il quadro (fase 5).
10. La correlazione NQ-ES non e' misurata, e i delta in lotti dei due non sono normalizzati; manca una misura di flusso per settore (fasi 1, 2, 4 e 5).

## Per Il Giro

Il blocco QUADRO e' in `docs/research/giornate/NQZ6-2026-11-16.md` ed `ESZ6-2026-11-16.md`, creati con la sezione 1. Stato. Il quadro si rifa dopo la prima ora di cassa (valore di oggi, X-Ray con lo spot vero), se NQ rientra nel valore di venerdi' o ES ne esce, dopo le 18:00 (Warsh), dopo le 21:30 se esce il COT e dopo le 22:00 (scade lo 0DTE).
