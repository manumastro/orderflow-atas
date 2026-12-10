# Fase 5 · Il Quadro · 27 novembre 2026 (NQZ6 ed ESZ6, studio congiunto, prima della cassa)

**Stato**: fatto, su quattro rapporti parziali (macro senza calendario della settimana prossima; COT senza `dati-ES/cot.json`; gamma senza quattro domande e GEX viva; order flow senza tab 4, giro e pannello ES)
**Dati**: `1-macro.md` (raccolta 15:18), `2-cot.md` (report CFTC del 17/11, 10 giorni, raccolta 15:19), `3-gamma.md` (GEX NQ delle 15:20, X-Ray ES delle 15:24, spot SPX e base ES-SPX 12,87 del 25/11), `4-orderflow.md` (pannello delle 15:18). `dati/confluenze.json` (soglia 15 punti, 110 livelli) e `dati-ES/confluenze.json` (soglia 4 punti, 58 livelli), `regime` nullo in tutti e due. Controllati a mano nei JSON: lo zero gamma di NQ (`gex-NQZ6.json`: 26.181 tutte, 26.797 il 30/11) e i minimi di cassa del 20/11 e del 25/11 (`sedute-NQZ6.json`, `sedute-ESZ6.json`). ATAS caduto due volte fra le 15:16 e le 15:19, ripartito alle 15:20.
Prezzi di riferimento: NQZ6 26.624,25-26.624,5, ESZ6 7.294-7.294,5 alle 15:18 italiane.

**In una riga**: un rimbalzo festivo, guidato da NQ, dentro un mese di vendite con la Fed che alza i tassi; NQ ed ES si muovono insieme ma divergono su posizioni e opzioni, e la seduta corta parte senza direzione su tutti e due.

## In Parole Semplici

**Il punto**: dopo il crollo di novembre, NQ ed ES sono risaliti; NQ di piu', come era sceso di piu'. Il contesto non e' cambiato: Fed verso un rialzo, paura alta, credito debole. Oggi la seduta e' corta e da stamattina i prezzi vanno avanti e indietro, su tutti e due.

**Dal piu' ampio al piu' vicino**

1. **Il mondo**: rialzo della Fed il 9 dicembre quasi certo (94,5%), paura alta su tutti e due e piu' alta sul Nasdaq, dollaro al massimo dell'anno.
   → Il contesto pesa su entrambi, di piu' su NQ, che e' sceso quasi il 10% in un mese contro quasi il 6% di ES.
2. **Le posizioni**: al 17/11 gli speculatori del Nasdaq hanno venduto come quasi mai in tre anni, quelli dell'S&P hanno ricomprato.
   → I due indici sono in versi opposti nelle posizioni; il rapporto e' vecchio di 10 giorni e non vede il crollo del 19-20/11.
3. **Le opzioni**: su NQ, nel modello, chi vende le opzioni oggi frenerebbe i movimenti; su ES, nella stima di X-Ray, li amplificherebbe.
   → Il segnale delle opzioni diverge fra i due; concorda solo sulla scadenza di lunedi' 30/11, che su tutti e due amplificherebbe.
4. **Le settimane**: tre settimane di valore in discesa su tutti e due; il minimo di novembre e' del 20/11, e il 25/11 ha fatto un minimo piu' alto.
   → NQ ci e' tornato vicino (circa 50 punti sopra), ES no (circa 85 sopra): nel fondo ES ha tenuto meglio.
5. **I giorni**: NQ e' tornato sul bordo basso della zona scambiata la settimana scorsa; ES sta nella parte alta di un'unica grande zona di scambio.
   → Stesso movimento, due forme: NQ a scalini con un buco sotto, ES dentro una bilancia.
6. **Adesso**: NQ +1,5% e ES +0,8% dalla chiusura di ieri; dalle 7 i massimi scendono e l'indicatore misura "avanti e indietro" su tutti e due.
   → Nessuna direzione misurata, su nessuno dei due, alle 15:18.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 26.600 | bordo basso della zona della settimana scorsa e strike di opzioni pesante | sotto comincia un buco di circa 200 punti fino a circa 26.370 |
| NQ circa 26.750-26.810 | strike pesanti, bordo del 17/11, punto di cambio delle opzioni di lunedi' | sopra, anche la scadenza di lunedi' su NQ passerebbe dalla parte del freno (modello) |
| NQ circa 26.180 | il punto di cambio di tutte le opzioni di NQ | sotto, NQ tornerebbe nel regime che amplifica, come nelle settimane scorse (modello) |
| ES circa 7.296-7.333 | valore della notte di ES, con due strike di SPX sui bordi | fuori, ES lascia la rotazione della mattina; X-Ray dice amplificatore (stima) |

**Quando**: 15:30 apre la cassa · 19:00 chiude in anticipo e scadono le opzioni SPX di oggi · lunedi' 30/11 scadenza di fine mese di NQ e la prossima di SPX · prossimo rapporto sulle posizioni: oggi 21:30 o, piu' probabile, lunedi' (non verificato)
**Cambia idea se**: l'indicatore passa da "avanti e indietro" a direzionale; NQ scende sotto circa 26.180 o ES mostra in cassa un punto di cambio vicino al prezzo; NQ ed ES smettono di muoversi insieme.
**Quanto e' provato**: prezzi, posizioni e regime dell'indicatore sono misurati; il segno di chi vende le opzioni su NQ e' supposto e su ES e' una stima di un fornitore; nessuno studio prova questi prezzi come supporti o resistenze, ne' che le opzioni di un indice guidino l'altro.

**Le parole**: **cassa** = la seduta di Borsa di New York (15:30-22:00 italiane, oggi fino alle 19:00); **valore** = la fascia dove si e' scambiato il 70% del volume; **strike** = il prezzo scritto in un contratto d'opzione; **punto di cambio** = il prezzo dove chi vende le opzioni passa dal frenare all'amplificare i movimenti; **X-Ray** = la stima di OptionsDepth sulle opzioni dell'S&P 500 (SPX).

## Il Quadro In Cinque Righe

1. **Macro**: Fed verso un rialzo (94,5% al 9/12), VIX 25,5 (oggi 15:03) e VXN 38,5 (25/11, percentile 99,6), dollaro e credito al peggio dell'anno: contesto avverso, piu' su NQ.
2. **Posizionamento** (COT 17/11): speculatori Nasdaq venditori a z -2,11, netto quasi pari (20° percentile); S&P compratori a z +1,22; prezzo sotto il valore del 17/11 su tutti e due.
3. **Gamma**: NQ freno su ogni orizzonte in convenzione A (zero 26.181, +443 punti), acceleratore in B; ES acceleratore ovunque (X-Ray, nessun flip); scala piccola (0,06-0,51% del volume).
4. **Valore**: NQ a sconto, sul VAL del blocco alto (26.579-26.603) con il vuoto sotto; ES in alto nel suo blocco unico 6.986-7.325; tre settimane di shift giu'.
5. **Adesso** (15:18): CHOPPY su tutti e due, velocita' alta (proxy), massimi orari in discesa dalle 07; NQ guida la notte (+1,54% contro +0,82%).

## Gli Agganci, Uno Per Uno

**Dalla macro**

1. *COT coerente con una discesa guidata dai tassi?* **Conferma per il Nasdaq, contraddizione per l'S&P.** Gli speculatori Nasdaq non erano piu' lunghi: dal 90° percentile (3/11) al 20° (17/11), il quarto flusso di vendita in crescita. Gli speculatori S&P hanno invece ricomprato (+44.668) mentre le banche vendevano per la terza settimana. **Osservazione**: coerente con la macro che vede ES sorretto da difensivi e titolo medio, non con un posizionamento comune.
2. *La gamma amplifica o smorza, con VXN al 99,6 e struttura invertita?* **Contraddizione parziale.** ES acceleratore (X-Ray) e' coerente con lo stress; NQ freno in A no, ma in B sarebbe acceleratore. Lo stress sta su NQ, l'amplificatore stimato su ES. Vedi Le Contraddizioni.
3. *L'order flow conferma che guida NQ?* **Conferma**: notte NQ +403,25 (+1,538%) contro ES +59,5 (+0,822%), circa 1,9 volte in percentuale. Nelle ultime ore scendono insieme; ES e' gia' al minimo delle 12, NQ no (un'ora: osservazione).
4. *Il rimbalzo regge il confronto con i livelli del 25/11 e di stamattina?* **Correzione di un numero.** Il minimo di novembre non e' del 25/11: in cassa e' del 20/11, NQ 24.976,5 e ES 6.898 (`sedute-*.json`, verificato). Il 25/11 (NQ 25.027,5, ES 6.982,5) e' un minimo piu' alto: +51 punti NQ, +84,5 ES. La macro leggeva `ore-*.json`, che parte dal 25/11. Oggi i prezzi stanno fra il 25/11 e il massimo di stanotte (NQ 26.868,75, ES 7.343), sotto di 244 e 49 punti alle 15:18.

**Dal COT**

1. *Posizionamento contro il regime macro*: vedi macro 1. Niente da aggiungere.
2. *I livelli del passo 6 contro muri e zero gamma*: **conferma su NQ 26.759** (strike 26.750, 9 punti) e **su NQ 27.613** (strike 27.600). **Niente** su 26.975 (muro 27.000 a 25 punti, oltre soglia) e su ES 7.348,5 (lo strike SPX 7.320 convertito, circa 7.333, e' a 15 punti). Su ES il VAL del 17/11, 7.322,25, sta a 2,75 dal VAH del 19/11 (7.325): vicinanza fra due sedute diverse, non trovata dal collettore perche' manca `dati-ES/cot.json`.
3. *La forza relativa*: **conferma e una contraddizione apparente.** NQ ha piu' ampiezza nei due versi: -1,7% dal 17/11 contro circa -0,9%, poi +1,54% stanotte contro +0,82%. Posizioni speculative di segno opposto, ma prezzi nello stesso verso in ogni ora delle ultime 48 (macro): il segno del COT non si vede nel verso del prezzo.
4. *Il report non vede il 19-20/11*: niente da dire oggi; il prossimo (dati del 24/11) e' oggi 21:30 secondo il collettore o lunedi' 30/11 (slittamento probabile, non verificato).

**Dalla gamma**

1. *Divergenza dei regimi*: vedi macro 2 e Le Contraddizioni.
2. *Strike pesanti contro COT e valore*: **conferma** 26.750 (con VAL 17/11), 26.600 (con POC 19/11 26.603 e VAL notte 26.608), 27.600 (con VAL 10/11), ES circa 7.228 (con VAH 24/11 7.228,5). **Niente** su 27.000 (muro alto del ping-pong 27.036 a 36 punti) e 26.000.
3. *Muri sul bordo del valore col regime*: **conferma con una riserva di misura.** NQ 26.600 sta sul VAL della notte da `sedute` (26.608), ma il pannello mette il VAL della notte a 26.529 (71 punti sotto): la vicinanza vale solo con la prima misura. ES circa 7.298 e 7.333 sui bordi della notte (7.296,25 e 7.330), con base del 25/11.
4. *Zero 26.181 e fine mese 26.797*: **conferma e aggiunta.** Lo zero di tutte le scadenze sta dentro il blocco basso di NQ (25.061-26.368), sotto il vuoto: fra il prezzo e lo zero c'e' la fascia vuota 26.368-26.579. Lo zero del 30/11 (26.797) sta a 1 punto dal VAL della settimana del 10/11 (26.798) e a 13 dal POC del 23/11 (26.810): `confluenze.json` ha la coppia COT-order flow ma non lo zero di scadenza (lacuna).

**Dall'order flow**

1. *Discount NQ, fair value ES su 16 sedute*: **conferma dal COT** (prezzo sotto il valore di tutte e quattro le date, su tutti e due). La "fair value" di ES non contraddice: sul Daily di 90 barre ES e' a sconto come NQ, e la finestra di cassa di 16 sedute non e' confrontabile.
2. *Bordo 26.579-26.603, vuoto, muri 25.027,5 / 27.036*: **conferma** del bordo dalla gamma (26.600). 25.027,5 e' anche il minimo del 25/11 della macro: **stesso dato** del bridge, non una conferma indipendente; vale lo stesso per 26.759 / 26.975 / 27.117 fra COT e order flow (lo dice gia' la fase 4). 27.036 non ha conferme. La GEX viva del 25/11 (putWall 25.000) e' vecchia di 45 ore e non entra.
3. *Mensola ES 7.198-7.215 e VAL 7.273 contro X-Ray*: **niente** sulla mensola (l'acceleratore piu' forte, circa 7.228, sta 13 punti sopra) e sul 7.273. L'X-Ray tocca invece il VAH del 24/11 (7.228,5). `in_prezzi_di_es` ora c'e' (7.289,75 alle 15:24).
4. *Choppy contro volatilita' e calendario*: **contraddizione di scala, non di verso.** La realizzata a 4 ore e' 19,7% su NQ e 13,4% su ES; lo 0DTE di NQ prezza 341 punti (implicita 46,6%), VXN 38,5. Le opzioni prezzano piu' movimento di quello visto in mattinata. Oggi nessun dato USA: l'unico orario e' la chiusura delle 19:00.

## La Tabella Dei Livelli Confermati

Soglia: 15 punti su NQ, 4 su ES (`soglia_punti`). Si parte da `confluenze.json`; le righe con * vengono dai rapporti e non dal collettore. "Stesso dato" = due fasi che leggono lo stesso profilo del bridge: entra, ma non e' una conferma indipendente. I prezzi ES della gamma sono SPX + base 12,87 del 25/11, indicativi fino a una lettura dopo le 15:30.

| prezzo | fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|
| NQ 26.600-26.608 | gamma, order flow | strike +21 A, peso B dello 0DTE · POC 19/11 26.603, VAL notte 26.608 (`sedute`; pannello 26.529) | bordo basso del blocco alto: sotto, il vuoto fino a 26.368 |
| NQ 26.750-26.759 | gamma, order flow, COT | strike +24 A · VAL cassa 17/11 (COT e order flow: stesso dato) | posizionamento: il bordo del valore dove gli speculatori hanno venduto |
| NQ 26.797-26.810 * | gamma, COT, order flow | zero gamma della scadenza 30/11 · VAL settimana del 10/11 26.798 · POC 23/11 26.810 | sopra, tutti gli orizzonti NQ dicono freno in A (modello) |
| NQ 26.868,75 | macro, order flow | massimo della notte (stesso dato); VAH notte del pannello 26.868 | posizionamento: fin dove e' arrivato il rimbalzo |
| NQ 25.027,5 | macro, order flow | minimo 25/11 · muro basso del ping-pong (stesso dato) | il minimo piu' alto; il minimo del mese e' 24.976,5 (20/11) |
| NQ 26.975 · 27.117 | COT, order flow | POC e VAH cassa 17/11 (stesso dato) | posizionamento COT: oggi circa 350 e 490 punti sopra |
| NQ 27.600-27.613 | gamma, COT, order flow | strike +26 A · VAL cassa 10/11 | scala delle settimane, circa 990 punti sopra |
| ES 7.228-7.228,5 | gamma, order flow | acceleratore piu' forte di X-Ray (stima) · VAH cassa 24/11 | dove, nella stima, la copertura inseguirebbe di piu' il prezzo |
| ES circa 7.296-7.298 * | gamma, order flow | strike SPX 7.285 dello 0DTE (+5,0) · VAL notte 7.296,25 | bordo basso della rotazione della mattina |
| ES 7.322,25-7.325 * | COT, order flow | VAL cassa 17/11 · VAH cassa 19/11 (sedute diverse) | posizionamento: dove gli speculatori S&P hanno comprato; bordo del blocco |
| ES circa 7.330-7.333 * | gamma, order flow | strike SPX 7.320 del 30/11 (-4,9) · VAH notte 7.330 | bordo alto della rotazione della mattina |

Le altre vicinanze di `dati/confluenze.json`, da 27.800 a 28.695, sono COT e order flow sullo stesso bridge e lontane piu' di 1.100 punti: restano nel JSON.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

`regime` e' nullo in tutti e due i `confluenze.json` (lacuna): il regime viene da `3-gamma.md`.

| strumento | muro | bordo | regime | lettura del video, **ipotesi E non provata** |
|---|---|---|---|---|
| NQ | 26.600 (strike, 0DTE in B) | VAL notte 26.608, POC 19/11 26.603 | freno in A, acceleratore in B | col freno il muro terrebbe; dipende dal segno supposto |
| NQ | 26.750 | VAL 17/11 26.759 | freno in A | come sopra; il 30/11 da solo e' acceleratore fino a 26.797 |
| ES | circa 7.298 (SPX 7.285, 0DTE) | VAL notte 7.296,25 | acceleratore (X-Ray) | con l'acceleratore il muro cederebbe |
| ES | circa 7.333 (SPX 7.320, 30/11) | VAH notte 7.330 | acceleratore (X-Ray) | come sopra |

Un caso solo nel repo per l'ipotesi E (`il-bias-del-giorno.md`): e' descrizione, non regola.

## Le Contraddizioni

1. **Regime delle opzioni**: NQ freno (A, segno supposto), ES acceleratore (X-Ray, segno stimato). In B anche NQ sarebbe acceleratore: la divergenza dipende da un segno che non si conosce. Il 18/11 e il 24/11 concordavano sull'acceleratore.
2. **Dentro NQ**: freno su tutte le scadenze, ma la scadenza piu' pesante della settimana (30/11, OI 19.165) da sola e' acceleratore, con zero 173 punti sopra; la trimestrale e' quotata al 6%.
3. **Stress e amplificatore su indici diversi**: VXN al percentile 99,6 e paura concentrata su NQ; l'amplificatore stimato sta su ES.
4. **Posizioni opposte, prezzi insieme**: speculatori Nasdaq venditori e S&P compratori al 17/11; i prezzi nello stesso verso in ogni ora delle ultime 48. Dentro il Nasdaq, speculatori e fondi a leva vendono, gestori comprano (+10.115, 93,6° percentile).
5. **Il fondo di novembre**: la macro lo mette al 25/11 (NQ 25.027,5, ES 6.982,5) e calcola NQ -20,5% dal massimo; il bridge lo mette al 20/11 (24.976,5, 6.898). Il -20,5% resta all'incirca (circa -20,7% dal 20/11, calcolo semplice nostro).
6. **La notte di NQ ha due misure**: `sedute` VAL 26.608, POC 26.717, VAH 26.825; pannello VAL 26.529, POC 26.850, VAH 26.868. La confluenza 26.600 regge solo con la prima. Non si sceglie.
7. **Flusso e prezzo su NQ**: CVD +1.803 da ieri, al 72% del suo range con il prezzo al 62%; la barra delle 15:18 (delta -68) e il big trade netto -105 dicono il contrario nel minuto.
8. **Movimento atteso e visto**: opzioni che prezzano 341 punti su NQ oggi contro una mattina choppy a realizzata 19,7%.
9. **Credito e dollaro non confermano il rimbalzo** (HYG percentile 1,6, dollaro 99,2): osservazione della macro, non smentita da nessuna fase.

## NQ Ed ES Insieme

- **Si confermano**: verso del prezzo in ogni ora delle ultime 48; tre settimane di valore in discesa; scalino settimanale giu' (16-20/11); prezzo sotto il valore di tutte le date del COT; regime CHOPPY alle 15:18; acceleratore sulla scadenza di lunedi' 30/11.
- **Divergono**: ampiezza (NQ circa 1,5-1,9 volte ES in percentuale); segno del flusso speculativo al 17/11; regime gamma di oggi (con la riserva del segno su NQ); forma del valore (NQ due blocchi e un vuoto, ES un blocco solo); scalino giornaliero del 26/11 (NQ pausa, ES scalino su); il fondo del 25/11, piu' vicino al minimo del mese su NQ che su ES.
- **Chi guida**: NQ, nel prezzo (discesa e rimbalzo, macro e order flow) e nel posizionamento (il flusso COT piu' raro dei quattro indici). Non nelle opzioni: nessuna prova.
- **Il passaggio di informazione fra le opzioni dei due indici e' un'ipotesi**: la sintesi di `quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md` dice che nessun paper prova che gamma, muri o zero di un indice spieghino l'altro; il legame misurato fra indici e' comune e contemporaneo.

## Gli Orari Di Oggi

| ora italiana | evento | cosa potrebbe cambiare del quadro |
|---|---|---|
| 15:30 | apertura cassa | spot SPX vero: base ES-SPX e livelli X-Ray in ES vanno riletti; il pannello misura la cassa |
| 18:30-19:00 | ultima mezz'ora della seduta corta | [BDLM] e [GJ] parlano dell'ultima mezz'ora con gamma negativa e di pinning: non provati sulla seduta corta ne' su NQ |
| 19:00 | chiusura anticipata NYSE (13:00 New York), scadenza SPX di oggi | fine delle coperture di giornata; dopo, liquidita' piu' sottile; l'orario CME non e' nei dati |
| 21:30 o lunedi' 30/11 | prossimo COT (dati del 24/11) | si rifa' la fase 2: dira' chi ha venduto o comprato nel crollo del 19-20/11 |
| lunedi' 30/11 | fine mese NQ (OI 19.165), scadenza SPX (-46) | la scadenza che su tutti e due e' acceleratore esce dal conto |
| 9/12 20:00 | FOMC | la decisione scontata al 94,5% come rialzo |

## Cosa Smentirebbe Il Quadro

- Il regime dell'indicatore che passa da CHOPPY a direzionale, su uno o su tutti e due.
- NQ sotto 26.181: il freno di NQ non vale piu' nemmeno in A, e i regimi tornano concordi sull'acceleratore.
- X-Ray in cassa con un punto di cambio vicino al prezzo di ES: cade la divergenza dei regimi.
- NQ ed ES che si muovono in versi opposti nella cassa: cade "si muovono insieme, NQ amplifica".
- NQ che resta sotto 26.579 (dentro il vuoto) o sopra 26.868,75: cambia la posizione nella curva, e il quadro va rifatto (`il-framing-e-il-cot-si-leggono-insieme.md`, "Quando si rifa").
- Un COT dei dati del 24/11 con speculatori Nasdaq di nuovo compratori o S&P di nuovo venditori.

## Le Lacune Del Collettore

- `raccolta.json` assente in `dati/` e `dati-ES/` alla lettura della macro; `in-breve` NQ senza `prezzo_bridge`.
- `confluenze.json`: `regime` nullo su NQ ed ES; zero gamma per scadenza (26.797) non fra i livelli; niente COT ES.
- `dati-ES/cot.json` assente: niente `prezzo_alle_date`, `ritardo_in_prezzo`, `settimane_dei_report` per ES.
- `cot.py` senza calendario delle feste federali per la prossima pubblicazione; TFF senza Other e Non-Reportables; `prezzo_alle_date` senza distanze da VAL e VAH.
- `ore-*.json` parte dal 25/11: la macro non vede il minimo del 20/11.
- `quattro-domande` vuote su NQ ed ES (server senza `/api/quattro-domande`); grilletto non calcolato.
- GEX viva di NQ ferma al 25/11 17:52; VIX e VXN ricostruiti fermi al 17-18/11; VXN, VIX9D, VIX3M fermi al 25/11; `oi_cambiato` assente.
- Tab 4 (`esecuzione` null, `range-*.json` vuoti); `giro.txt` vuoto; pannello ES senza livelli depositati.
- Due misure della notte di NQ (`sedute` contro pannello) senza la convenzione del pannello.
- Archivio ES dal 5/11: il composito "90" ha 16 sedute.
- Calendario della settimana prossima (Forex Factory 404); `esiti` vuoto; `ampiezza` del Nasdaq-100 con data sbagliata; probabilita' dai future fed funds oltre il 100%.

## Cosa Non Sappiamo

- Il segno dei dealer su NQ (A o B) e il metodo di X-Ray su SPX; le conversioni SPX-ES con la base del 25/11.
- Come la seduta corta cambia il peso delle coperture e il volume: non misurato.
- Nessun livello di questa tabella e' validato come supporto o resistenza; la data COT come livello e' la procedura del corso, mai contata.
