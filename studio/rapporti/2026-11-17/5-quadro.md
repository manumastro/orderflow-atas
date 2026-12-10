# Fase 5 · Il Quadro · 2026-11-17 · NQZ6 ed ESZ6

**Stato**: fatto, su due fasi complete (macro, COT) e due parziali (gamma, order flow). Scritto dopo le 15:20 ora italiana;
tutti i dati sono di prima della cassa delle 15:30. Nessun rapporto mancato.
**Dati**: i quattro rapporti di oggi; `dati/confluenze.json` (NQ, soglia 15 punti, 110 livelli) e `dati-ES/confluenze.json`
(ES, soglia 4 punti, 94 livelli), raccolte alle 15:09; `dati-ES/raccolta.json` e `dati-ES/in-breve.json` (X-Ray) per due
controlli. Gli scalini di NQ vengono dal giro d'orizzonte delle 15:20 (riferiti dall'orchestratore, non nei dati dello studio).

**L'eta' di ogni fase**

| fase | stato | i dati sono di | cosa e' vecchio |
|---|---|---|---|
| 1 macro | fatto | raccolta 15:03; future, VIX, 10 anni 14:48-14:53 | VXN, VIX9D, VIX3M alla chiusura del 16/11 (22:15); ETF e azioni al 16/11; FRED al 13/11; esito Home Depot assente |
| 2 COT | fatto | report CFTC con dati di martedi' 10/11, raccolto 15:03 | 7 giorni; data di uscita non nei dati |
| 3 gamma | parziale | GEX di NQZ6 delle 15:01 su opzioni aperte (OI) di ieri; X-Ray (OptionsDepth su SPX) delle 15:07 | spot SPX fermo alla chiusura fino alle 15:30; quattro domande delle 15:03 col server spento; GEX viva di NQ del 16/11 18:09 |
| 4 order flow | parziale | pannello 15:03, giro 15:04 | scalini assenti alla raccolta (per NQ dal giro delle 15:20, per ES nessuno); tab 4 assente; pannello ES senza livelli |

**In una riga**: un mondo di rischio che pesa di piu' sulla tecnologia; speculatori che hanno tolto rialzo; opzioni che in
teoria accelerano su tutti e due; valore sceso tre sedute di fila e prezzo dentro il valore di ieri; prima della cassa, nessuna spinta.

## In Parole Semplici

**Il punto**: NQ ed ES stanno nello stesso posto della stessa storia: tre giorni di discesa, poi una pausa dentro la zona
piu' scambiata di ieri. NQ ha guidato la discesa ed e' il piu' esposto a stasera (Nvidia dopo le 22:00). Le opzioni, in
teoria, allargano i movimenti su tutti e due, ma con poco peso; prima della cassa nessuno spinge.

**Dal piu' ampio al piu' vicino**

1. **Il mondo**: tassi alti, rialzo della Fed il 9 dicembre quasi certo, dollaro al massimo dell'anno; la paura sul Nasdaq (VXN 32,9) e' quasi al massimo dell'anno, quella sull'S&P (VIX 23) un po' meno.
   → Si vende la tecnologia grande, non tutta la borsa: in 20 sedute NQ -7,9%, ES -4,3%. NQ guida, ES segue a meta' passo.
2. **Le posizioni**: nel rapporto della CFTC del 10/11 gli speculatori hanno tolto rialzo sul Nasdaq con forza e sull'S&P poco; sull'S&P quelli al rialzo sono quasi i meno numerosi in tre anni.
   → Concordano nel verso; il Nasdaq guida il cambio. Il prezzo di quel martedi' (NQ circa 27.800, ES circa 7.518) sta sopra quello di oggi di circa l'1,5% su tutti e due.
3. **Le opzioni**: su NQ e su ES chi vende le opzioni sembra nella posizione che insegue il prezzo (l'"acceleratore"): su NQ e' una supposizione, su ES una stima di X-Ray.
   → In teoria i movimenti si allargano invece di frenarsi; ma la spinta e' piccola e su 42 sedute di ES l'idea non ha retto.
4. **Le settimane**: il valore e' sceso tre sedute di fila su tutti e due, NQ di circa il 4%, ES di circa il 3%; tutti e due sono in basso rispetto ai tre mesi.
   → Il valore si costruisce piu' in basso, e NQ scende di piu'. Gli scalini di NQ (giro delle 15:20) sono misti: mese e settimana in pausa, giorno giu'.
5. **I giorni**: oggi NQ ed ES stanno dentro la zona piu' scambiata di ieri; alle 10 tutti e due ne sono usciti sotto e sono rientrati. Sopra c'e' un tratto quasi vuoto.
   → La rottura in basso non ha tenuto, alla stessa ora sui due. Per NQ nessun "ping-pong" (nessuna fascia fra due muri di giornate).
6. **Adesso (15:03)**: l'indicatore dice "choppy" su tutti e due (avanti e indietro senza progresso); NQ +0,3% da ieri, ES -0,2%.
   → Nessuno spinge prima della cassa. Il delta diverge: NQ risale senza acquisti aggressivi, ES ha acquisti aggressivi che non muovono il prezzo.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.530-27.535 · ES circa 7.495 | il tetto della zona di ieri; su NQ anche il punto dove le opzioni di oggi cambierebbero comportamento, su ES uno strike pesante di X-Ray | sopra si entra nel tratto vuoto (NQ fino a 27.714, ES fino a 7.526) |
| NQ circa 27.240-27.250 · ES circa 7.420-7.424 | il fondo della zona di ieri e il minimo della cassa di ieri, con strike pesanti delle opzioni | gia' bucato e ripreso alle 10; una seconda uscita direbbe se il fondo regge |
| NQ circa 27.600-27.613 · ES circa 7.518-7.520 | il prezzo del rapporto della CFTC del 10/11, con il muro delle call di oggi (NQ) e lo strike put piu' pesante del 20/11 (ES) | chi ha tolto rialzo il 10/11 tornerebbe in pari; NQ e' dentro il tratto vuoto |

**Quando**: 15:30 apre la cassa (X-Ray riparte con lo spot vero) · 22:00 scadono le opzioni di oggi · dopo le 22:00 Nvidia ·
18/11 20:00 verbali della Fed · 20/11 15:30 scadenza mensile SPX, 21:30 nuovo rapporto CFTC (con i dati di oggi).
**Cambia idea se**: X-Ray dopo le 15:30 mostra una gamma positiva al prezzo; ES scende piu' di NQ in percentuale; una cassa
chiude fuori dalla zona di ieri e ci resta; il delta di ES diventa negativo e il prezzo lo segue.
**Quanto e' provato**: macro, posizioni e zone di valore sono misurati; il segno delle opzioni e' supposto (NQ) o stimato da un
fornitore (ES); nessuno studio prova muri, zone vuote o rotture rientrate come supporti; gli scalini come previsione sono smentiti.

**Le parole**: **zona del valore** = la fascia del 70% degli scambi di una seduta; **POC** = il prezzo piu' scambiato;
**tratto vuoto** = prezzi dove si e' scambiato poco fra due zone; **acceleratore / freno** = chi vende opzioni compra quando sale
e vende quando scende (o il contrario); **delta** = acquisti aggressivi meno vendite aggressive; **speculatori** = i
"Non-Commercial" della CFTC; **VXN / VIX** = movimento atteso dalle opzioni su Nasdaq e S&P, in % annua.

## Il Quadro In Cinque Righe

1. **Macro**: tassi in salita dai corti, rialzo Fed 9/12 al 93% (future ZQ, 14:53), dollaro al massimo dell'anno, VXN 98° percentile (16/11): rischio che pesa su NQ.
2. **Posizionamento**: COT 10/11, speculatori Nasdaq -13.742 (z -1,19, 87° percentile della variazione), S&P -9.220; long speculativi S&P al 4,5° percentile; Russell in controtendenza.
3. **Gamma**: acceleratore su NQ (convenzione A, 15:01) e su ES (X-Ray 15:07); zero 0DTE di NQ a 27.535; nessuno zero su ES oggi, flip di domani circa 7.657,5 ES.
4. **Valore**: tre shift giu' (12, 13, 16/11) su tutti e due; prezzo dentro il valore del 16/11 (NQ 27.240-27.530, ES 7.424,25-7.494,75); vuoto sopra.
5. **Adesso**: 15:03, NQ 27.384 ed ES 7.430, regime CHOPPY su tutti e due; rottura del VAL delle 10 rientrata; delta divergente.

## Gli Agganci, Uno Per Uno

**Dalla macro (fase 1)**
- *Rialzo a dicembre e NQ -7,9%: il COT e' coerente?* **Conferma nel verso**: speculatori Nasdaq -13.742, segno negativo su 3 indici su 4. **Non nel livello**: il netto Nasdaq resta al rialzo (71° percentile).
- *VXN al 98° e Nvidia: la gamma amplifica o smorza?* **Amplifica, in teoria**, su tutti e due; peso piccolo (716 future NQ per 1%, 0,13% del volume medio di cassa) e ipotesi D non retta (42 sedute ES). La scadenza del 18/11 al 48% contro il 29% di fine mese conferma che la paura e' su Nvidia.
- *ES piu' assorbito?* **Conferma** dalla fase 4: delta ES positivo in quattro sedute su cinque col valore in discesa, notte +1.620 col prezzo -0,16%; e dalla fase 2: seduta del 10/11 chiusa sopra il valore con delta +8.983. **Osservazione**, non provata.
- *Scala di 570 punti NQ e 108 ES*: la notte ha fatto NQ 27.085-27.498 (413 punti, circa il 72% della scala) ed ES 7.395,25-7.456,75 (61,5, circa il 57%); lo 0DTE NQ prezza 410 punti fino alle 22:00. I livelli di gamma di NQ (27.250-27.949) stanno dentro la scala; il flip ES di domani (7.657,5) e' fuori, circa 228 punti sopra. Differenze semplici mie.

**Dal COT (fase 2)**
- *Posizionamento contro il regime*: **coerente** con la macro (riduzione del rialzo mentre la Fed stringe). Il Russell che compra si accorda con RSP +2,6% in 20 sedute (il titolo medio tiene): **osservazione**. Banche Nasdaq corte al 96° percentile: niente da dire dalle altre fasi.
- *Livelli del passo 6 contro muri e zero*: NQ 27.613 (VAL 10/11) a 13 punti dalla call wall 0DTE 27.600: **conferma**. NQ 27.800: nessuna gamma vicina (28.000 a 200). NQ 27.160: conferma solo l'order flow (POC 6/11 27.175). ES 7.518 a circa 2 punti dallo strike SPX 7.500 portato su ES con la base 20,22 (**conferma**, somma mia sulla base della fase 3). ES 7.459,25 e 7.597: niente vicino.
- *Forza relativa*: dal 10/11 **insieme** (-1,59% e -1,49%); dall'11/11 sui POC NQ -4,4% ed ES -2,8% (fase 4): guida NQ sulle settimane, non dal 10/11. La correlazione NQ-ES non e' misurata.
- *Il prossimo report*: niente da dire; la cassa di oggi entra nel report del 20/11.

**Dalla gamma (fase 3)**
- *Strike pesanti contro COT e valore*: **conferma** per 27.250 (VAL 16/11 27.240), 27.600 (VAL 10/11 27.613) e 27.949 (VAH settimana COT 27.947, POC 9/11 27.940): tre righe della tabella.
- *Muri sul bordo del valore*: **contraddizione di definizione** (sotto). Il caso che rispetta la definizione e' lo zero 0DTE 27.535 sul VAH 27.530.
- *Regime comune*: **confermato** fra NQ ed ES dentro la fase 3; la fase 4 non lo conferma ne' lo smentisce (choppy, finestra pre-cassa). Da rileggere dopo le 15:30.
- *Volatilita'*: **coerente** con la macro (chip -5% il 16/11, Nvidia) e con la fase 4 (realizzata 24 ore NQ 27,5 contro ES 16,5).

**Dall'order flow (fase 4)**
- *Il vuoto NQ e la gamma*: **conferma** (27.530/27.535; call wall 27.600 dentro il vuoto). **Per ES l'aggancio e' superato**: "X-Ray fermo da 1.253 minuti, picco 7.423 SPX" e' dei dati delle 15:03; la fase 3 legge X-Ray fresco delle 15:07, picco 7.463,5 SPX (circa 7.483,7 ES).
- *Mensola e COT*: NQ 27.800 ed ES 7.518 sono **lo stesso dato** (COT e order flow leggono la stessa seduta del 10/11), non due conferme. La mensola NQ e' confermata dal POC del 13/11 (27.803), che e' un dato diverso; per ES 7.541,25 (POC 13/11) sta nel gruppo 7.537,75-7.541,75. Coerente col segno: speculatori che riducono, prezzo sotto.
- *Divergenza del delta*: su NQ delta della settimana del report -13.555 e speculatori venditori, **stesso verso**. Su ES delta della settimana +15.191 contro speculatori Legacy venditori, ma Leveraged Funds TFF +69.258 (ricoprono): il delta positivo si accorda con la ricopertura dei fondi a leva. **Osservazione**; le classificazioni non si fondono. Il flusso X-Ray del pre-mercato non aggiunge (nessun gruppo anticipa l'indice).
- *Choppy prima di Nvidia*: **coerente** con la macro (la paura e' sull'evento serale, non sulla cassa).

## I Livelli Confermati

Soglie di `confluenze.json`: 15 punti NQ, 4 punti ES. Elenco i livelli dentro una giornata normale per le opzioni (NQ +-570,
ES +-108 dal prezzo delle 15:03, modello della fase 1); i lontani in una riga. Prezzi ES da X-Ray = strike SPX + base 20,22
(mediana del 16/11, fase 3), "circa"; queste vicinanze le aggiungo io dal rapporto della fase 3: `confluenze.json` di ES non ha livelli di X-Ray.

| prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|
| NQ 27.085-27.113 | gamma, order flow, macro | strike 27.100 (GEX A -19,2, put scambiate 327); VAL 6/11 27.113, fondo del blocco unito; minimo della notte 27.085 (order flow e macro: stesso dato; a 15 dal 27.100, al limite) | sotto, il prezzo esce dal blocco 6/11+16/11 |
| NQ 27.160-27.175 | COT, order flow | POC della settimana del report 10/11; POC 6/11 | il centro della settimana in cui gli speculatori hanno venduto |
| NQ 27.234,75-27.250 | order flow, gamma, macro | VAL 16/11 27.240; strike 27.250 (GEX A -34,5); minimo di cassa del 16/11 27.234,75 | fondo del valore di ieri: invalidazione della bilancia, gia' rotto e ripreso alle 10 |
| NQ 27.300-27.306 | gamma, order flow | put wall 0DTE e strike 27.300 (-29,3); VAH 6/11 | dentro il valore di ieri, poco sopra il POC 27.270 |
| NQ 27.530-27.535 | order flow, gamma | VAH 16/11; zero gamma A dello 0DTE 27.534,6 | permesso: sopra, fuori dal valore di ieri e, in teoria, opzioni di oggi a freno |
| NQ 27.600-27.613 | gamma, COT, order flow | call wall 0DTE, unico strike positivo; VAL 10/11 (COT e order flow: stesso dato) | dentro il vuoto 27.530-27.714: il bordo basso del valore del report |
| NQ 27.800-27.803 | COT, order flow | POC 10/11 (stesso dato); POC 13/11 27.803 e VAL 9/11 (dati diversi) | primo livello di ritorno oltre il vuoto; il prezzo degli speculatori del 10/11 |
| NQ 27.940-27.949 | order flow, COT, gamma | POC 9/11; VAH della settimana del report; zero gamma A a 7 giorni | sopra, la settimana di opzioni passerebbe a freno, in teoria |
| ES 7.420-7.424,25 | order flow, macro, gamma | VAL 16/11 7.424,25; minimo di cassa 16/11 7.420,25; strike SPX 7.400 dello 0DTE (+10,3), circa 7.420 | fondo del valore di ieri: gia' rotto e ripreso alle 10 |
| ES 7.494,75-7.495 | order flow, gamma | VAH 16/11; strike SPX 7.475 dell'opex 20/11 (-19,4), circa 7.495 | permesso: sopra si entra nel vuoto fino a 7.526 |
| ES 7.518-7.520 | COT, order flow, gamma | POC 10/11 (COT e order flow: stesso dato); strike SPX 7.500 dell'opex, il piu' pesante (-43,6), circa 7.520 | il prezzo della riduzione degli speculatori; dentro il vuoto |
| ES 7.537,75-7.541,75 | COT, order flow | VAH 10/11 (stesso dato); POC 13/11, VAH 5/11, VAL 9/11 (dati diversi) | tetto del vuoto allargato, primo livello di ritorno |

**Lontani** (oltre la scala di una giornata): NQ 28.095-28.102, 28.314 (POC 3/11 e del composito a 20 sedute), 29.344-29.352
(zero gamma A di tutte, zona incerta: scadenze lontane quotate al 10-15%); ES 7.596-7.600, 7.609,25-7.614,25 (con il massimo
delle 48 ore della macro), 7.648,25-7.649,75 e piu' su. **Esclusi**: NQ 27.861, 28.296, 28.387 ed ES 7.503,5 sono lo stesso
numero letto da COT e order flow, nessun secondo dato. **Fuori soglia**: NQ 28.000 (call e put wall) a 22 dal VAH 13/11 28.022;
ES 7.483,7 (acceleratore piu' forte X-Ray) a 11 dal VAH 16/11.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

`regime` in `confluenze.json` e' vuoto (NQ ed ES): il regime viene dalla fase 3, **acceleratore** su tutti e due. Definizione
([il bias del giorno](../../../docs/research/metodo/il-bias-del-giorno.md)): muri NQ = call wall, put wall, muri e zero dello
0DTE; muri ES = acceleratore e freno piu' forti e flip di X-Ray; bordi = VAL, VAH, POC di cassa e muri del ping-pong; vicino =
25 punti NQ, 6 ES (convenzione). Ping-pong: nessuno per NQ (giro 15:20); per ES non si sa.

- **NQ, zero 0DTE 27.535 sul VAH 16/11 27.530** (5 punti), acceleratore. E' uno zero, non un muro: sopra le opzioni di oggi frenerebbero.
- **NQ, put wall 0DTE 27.300**: a 30 dal POC 27.270 e a 60 dal VAL 27.240, fuori dai 25. Lo strike pesante 27.250 sta a 10 dal VAL, ma non e' un muro per la definizione.
- **ES**: nessun muro di X-Ray entro 6 punti da un bordo (acceleratore piu' forte circa 7.483,7, a 11 dal VAH). Gli strike pesanti SPX 7.475 e 7.400 stanno sui bordi (tabella), ma non sono muri per la definizione.
- **La lettura del video** (col freno il muro tiene, con l'acceleratore si rompe) e' un'**ipotesi non provata** (ipotesi E): un caso solo, il 3/11, e in gamma negativa il muro ha tenuto, cioe' il contrario del video. Oggi e' un caso da registrare, non una regola.

## Le Contraddizioni

1. **X-Ray su ES, fase 4 contro fase 3**: la fase 4 lo dice fermo da 1.253 minuti con picco 7.423 SPX (dati 15:03); la fase 3 lo legge vivo alle 15:07, picco 7.463,5 SPX. Vale il dato piu' fresco; la fase 4 non e' sbagliata sui suoi dati.
2. **Il muro sul bordo di NQ**: la fase 3 lo trova (27.300 a 23 dal VAL della notte 27.277); la definizione usa i bordi di cassa, e li' la distanza e' 30-60 punti. Lo scrivo non confermato.
3. **Regime**: acceleratore (fase 3) e choppy, efficienza 0,07 NQ e 0,02 ES (fase 4). Finestre diverse (posizione delle opzioni, ultime 30 barre pre-cassa): non si escludono, non si confermano.
4. **Chi guida dipende dalla finestra**: NQ in 20 sedute (macro) e dall'11/11 (fase 4); nessuno dal 10/11 (fase 2, -1,59% e -1,49%); nella notte divergono (NQ +0,34%, ES -0,16%); adesso nessuno.
5. **COT, Legacy contro TFF**: Nasdaq speculatori -13.742, ma Asset Manager -352 e Leveraged Funds +3.894; S&P speculatori -9.220, Leveraged Funds +69.258. Non si riconciliano (mancano Other Reportables).
6. **Volatilita' di NQ**: l'implicita (VXN 32,9, del 16/11) sta sotto la realizzata a 20 sedute (34,6) ma sopra quella a 4-48 ore (23,9-27,9). Le due letture della fase 3 dipendono dalla finestra.
7. **Pannello NQ**: VAL di ieri 27.338 e VAH 27.592 nei livelli depositati, 27.240-27.530 nelle righe e in `sedute`; il giro da' POC di ieri 27.422 contro 27.270. Uso `sedute`; la differenza resta aperta.
8. **Il prezzo "adesso"**: NQ 27.384 (fase 4), 27.394,75 (fase 2), 27.400 (fase 3); ES 7.430 e 7.432. Istanti diversi fra le 15:01 e le 15:03; le distanze di ogni fase usano il suo.

## Gli Orari Di Oggi

| ora italiana | evento | cosa puo' cambiare del quadro |
|---|---|---|
| 14:30 (gia' uscito) | vendite al dettaglio ottobre +0,21% (att. 0,1), senza auto +0,63% (att. 0,4) | niente: indici fermi nell'ora; conferma la Fed che alza |
| prima delle 15:30 | Home Depot | esito non nei dati |
| 15:30 | apertura della cassa | X-Ray con lo spot vero: il regime ES si rilegge; nasce il valore di oggi; il regime choppy si rimisura |
| 22:00 | scadono le opzioni di oggi (NQ e SPX) | lo zero 27.535 e i muri 0DTE spariscono; la scadenza del 18/11 diventa la vicina |
| dopo le 22:00 | trimestrale Nvidia (circa 9,3% del Nasdaq-100) | il regime della tecnologia; la notte di domani |
| 18/11 20:00 | verbali del FOMC | i rialzi prezzati |
| 20/11 15:30 e 22:00 | opex mensile SPX; settimanale NQ, la piu' pesante | gli strike SPX 7.500 e 7.475 e le scadenze di NQ del 20/11 escono |
| 20/11 21:30 | rapporto CFTC con i dati di oggi | la fase 2 si rifa' |

## Cosa Smentirebbe Il Quadro

- X-Ray dopo le 15:30 con gamma positiva allo spot o uno zero vicino: cade il regime comune.
- Una cassa che chiude fuori dal valore del 16/11 e ci resta (NQ oltre 27.530 o sotto 27.240; ES oltre 7.494,75 o sotto 7.424,25): cade la bilancia di ieri.
- ES che scende o sale piu' di NQ in percentuale nella cassa: cade "guida NQ".
- Delta di ES negativo con il prezzo che lo segue, o delta di NQ positivo nel rimbalzo: cade la divergenza del delta.
- Il prossimo COT (20/11) con speculatori Nasdaq che ricomprano: cade il verso del posizionamento.

## NQ Ed ES Insieme

- **Concordano**: regime delle opzioni (acceleratore); verso del COT (riducono il rialzo); tre shift giu' del valore; prezzo dentro il valore del 16/11; rottura del VAL alle 10 rientrata, alla stessa ora; regime choppy pre-cassa; in basso nei compositi a tre mesi.
- **Divergono**: il delta (NQ negativo nel rimbalzo, ES positivo nella discesa); la notte (NQ +0,34%, ES -0,16%); la paura (VXN circa 10 punti sopra il VIX) e la realizzata (NQ quasi doppia); il composito a 20 sedute (NQ fair value, ES discount); il campo estremo del COT (Nasdaq: il flusso; S&P: i pochi long).
- **Chi guida**: NQ sulle settimane e nella paura; nessuno dal 10/11 e nessuno alle 15:03.
- **Il passaggio fra le opzioni dei due indici** e' un'**ipotesi**: per la [sintesi](../../../quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md#la-sintesi) nessun paper prova che gamma, muri o zero di un indice spieghino l'altro; il legame e' comune e contemporaneo. Qui si confrontano regimi e tempi, mai livelli convertiti.

## Le Lacune Del Collettore

- lacuna del collettore: gli scalini di NQ ed ES (server 8790 spento alle 15:03); per NQ supplisce il giro delle 15:20, per ES niente.
- lacuna del collettore: le quattro domande raccolte alle 15:03 col server spento e non rifatte alle 15:09; `regime` vuoto in `confluenze.json`.
- lacuna del collettore: `confluenze.json` di ES (15:09, X-Ray vivo) non porta i livelli di X-Ray in prezzi di ES.
- lacuna del collettore: `opzioni-vive.json` delle 15:09 con GEX viva di NQ e VIX/VXN ricostruiti del 16/11 18:09.
- lacuna del collettore: tab 4 (range) non registrata nel bridge; pannello ES senza livelli; pannello NQ con livelli depositati che non tornano con `sedute`.
- lacuna del collettore: VXN, VIX9D, VIX3M di oggi; 2YY=F fermo al 13/10; ampiezza del Nasdaq-100 con data incoerente e senza ora.
- lacuna del collettore: esito delle trimestrali (Home Depot non fra i titoli); testo dei discorsi Fed (feed 404); movimento nei minuti dopo un dato.
- lacuna del collettore: COT senza data di pubblicazione ed eta'; TFF senza Other Reportables; `prezzo_alle_date` senza distanze da VAL e VAH; settimane senza `prima_del_rollover` ne' POC su fasce larghe; z52 del livello.
- lacuna del collettore: volatilita' a termine 17-18/11; flusso X-Ray "a quest'ora" e "oltre il prezzo"; copertura del delta accumulato.
- lacuna del collettore: la correlazione e la forza relativa NQ-ES in giornata.
- lacuna del collettore: compositi di cassa "90" con 53 (NQ) e 32 (ES) sedute; VAL del composito Daily NQ 27.965 contro 27.960.
