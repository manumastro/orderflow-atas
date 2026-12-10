# Fase 5 · Il Quadro · 2026-11-18 · NQZ6 ed ESZ6

**Stato**: fatto, su due fasi complete (macro; COT riusato) e due parziali (gamma, order flow). Scritto dopo le 15:22 ora
italiana; tutti i dati sono di prima della cassa delle 15:30. Nessun rapporto mancato.
**Dati**: i quattro rapporti di oggi; `dati/confluenze.json` (NQ, soglia 15 punti, 86 livelli) e `dati-ES/confluenze.json`
(ES, soglia 4 punti, 70 livelli), con le confluenze in fondo a `in-breve.json` (uguali); `dati/raccolta.json` per le ore.
**Il COT non e' fra i dati di oggi** (`dati/` non ha `cot.json`): le vicinanze col COT le aggiungo io dal rapporto della fase 2.

**L'eta' di ogni fase**

| fase | stato | i dati sono di | cosa e' vecchio |
|---|---|---|---|
| 1 macro | fatto | raccolta 15:15; future, VIX, 10 anni 14:47-15:04; bridge fino alle 15:15 | VXN, VIX9D, VIX3M alla chiusura del 17/11 (22:15); ETF e azioni al 17/11; FRED al 16/11; numeri di Nvidia assenti (solo titoli) |
| 2 COT | fatto, **riusato** | rapporto del 17/11 (raccolta 15:03 del 17/11), CFTC con dati di martedi' 10/11 | **8 giorni**; le distanze del rapporto sono dai prezzi delle 15:03 di ieri (NQZ6 27.394,75, ESZ6 7.432): qui le riscrivo dai prezzi di oggi |
| 3 gamma | parziale | GEX NQ (catena CME) delle 15:14 su open interest di ieri; X-Ray 15:18-15:20 | GEX viva di NQ alle 18:20 del 17/11 (21 ore); VIX e VXN ricostruiti al 17/11; nove famiglie X-Ray ferme da 1.268 minuti; spot SPX = chiusura di ieri |
| 4 order flow | parziale | pannello e sedute 15:21, giro 15:22 | tab 4 assente; pannello ES quasi vuoto; chart NQ M1 con 1 giorno di storico (VAH/VAL di ieri del pannello errati: valgono quelli di `sedute-NQZ6.json`) |

**In una riga**: un mondo di rischio che pesa di piu' sul Nasdaq; speculatori che otto giorni fa toglievano rialzo; opzioni che
in teoria amplificano su tutti e due; valore sceso tre sedute di fila; stanotte NQ rimbalza e ES no; prima della cassa, bilancia.

## In Parole Semplici

**Il punto**: tassi, dollaro e paura tengono NQ ed ES in un mondo di rischio, e da venerdi' il valore di tutti e due scende ogni
giorno. Nvidia ha fatto rimbalzare NQ piu' di ES, ma il rimbalzo e' quasi svanito. Le opzioni in teoria amplificano i movimenti
su tutti e due; l'order flow, prima della cassa, misura un mercato in attesa. Alle 20:00 parlano i verbali della Fed.

**Dal piu' ampio al piu' vicino**

1. **Il mondo**: rialzo dei tassi a dicembre quasi certo, dollaro al massimo dell'anno; paura alta, sul Nasdaq piu' che sull'S&P, e NQ si muove circa il doppio di ES.
   → Un vento contrario che soffia piu' forte su NQ; ma ieri si e' venduto tutto l'S&P, quindi ES non e' al riparo.
2. **Le posizioni** (dati di 8 giorni fa): gli speculatori hanno tolto rialzo su tutti e due, molto sul Nasdaq; sull'S&P quelli al rialzo sono quasi i meno numerosi in tre anni.
   → Concordano nel verso. Il prezzo di quel giorno (NQ circa 27.800, ES circa 7.520) sta molto sopra: chi e' rimasto al rialzo e' in perdita su tutti e due.
3. **Le opzioni**: chi vende le opzioni, coprendosi, in teoria amplifica i movimenti su NQ e su ES; fanno eccezione le opzioni di NQ che scadono oggi, che sopra circa 27.090 frenerebbero.
   → Concordano: acceleratore. Su NQ pero' la copertura pesa poco rispetto al volume; e' un modello, non una misura.
4. **Le settimane**: tutti e due stanno sotto la zona piu' scambiata dei tre mesi ("a sconto"); NQ e' dentro il valore delle ultime 20 sedute, ES sotto.
   → ES sta piu' in basso nella sua curva: ieri ha fatto il minimo delle 20 sedute, NQ no.
5. **I giorni**: venerdi', lunedi' e martedi' il valore e' sceso ogni giorno, staccato dal giorno prima, su tutti e due; su NQ con vendite aggressive, su ES con acquisti aggressivi che non hanno alzato il prezzo.
   → Stesso verso del valore, flussi opposti: su ES qualcuno vende in silenzio contro chi compra.
6. **Adesso** (15:21): dopo Nvidia NQ sta sopra il valore di ieri (+0,5%), ES sul suo bordo alto (+0,1%); dollaro e Waller hanno tolto quasi tutto il guadagno; tutti e due in bilancia.
   → NQ guida il rimbalzo, ES non lo segue. Tutto da rileggere dopo le 15:30.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.240-27.250 · ES circa 7.424-7.435 | il valore di lunedi' (NQ il bordo basso, con uno strike pesante; ES il prezzo piu' scambiato, con l'acceleratore piu' forte delle opzioni e il massimo della notte) | i due tornerebbero nel valore di lunedi': il rimbalzo diventerebbe comune |
| NQ circa 27.090-27.120 · ES circa 7.362-7.372 | NQ: il punto di cambio delle opzioni di oggi, il minimo della notte, il bordo alto di ieri; ES: il bordo alto di ieri e il minimo di oggi | sotto, il rimbalzo di Nvidia si spegne e su NQ anche le opzioni di oggi passano ad accelerare |
| NQ circa 27.610 · ES circa 7.435 | il massimo dopo Nvidia; per NQ anche il bordo basso del valore del 10/11, il giorno del COT | il sollievo di Nvidia recuperato per intero |
| NQ circa 26.750-26.760 · ES circa 7.308-7.322 | il bordo basso del valore di ieri (NQ con uno strike pesante di put); per ES anche il minimo delle 20 sedute | sotto, la discesa del valore continua |

**Quando**: 15:30 apre la cassa · 20:00 verbali della Fed · 22:00 chiude la cassa e scadono le opzioni di oggi · ven 20/11 scadenza mensile, 16:00 Michigan, 21:30 nuovo COT
**Cambia idea se**: NQ sale sopra 27.240 e ES accetta sopra 7.424 (i due si riallineano); NQ scende sotto 27.090 con ES sotto 7.362 (il rimbalzo si spegne); NQ sopra circa 27.760 (le opzioni passano a freno); i verbali tolgono il rialzo di dicembre.
**Quanto e' provato**: prezzi, valore e flussi sono misurati; la gamma e' un modello (NQ col segno supposto, ES una stima di un fornitore su SPX); nessun paper prova che le opzioni di un indice spieghino l'altro; il COT ha 8 giorni e nelle nostre verifiche non ha previsto la direzione.

**Le parole**: **valore** = la fascia del 70% degli scambi della seduta; **prezzo piu' scambiato** (POC); **staccato** = il valore di oggi non tocca quello di ieri; **delta** = acquisti aggressivi meno vendite aggressive; **acceleratore / freno** = chi vende opzioni si copre nel verso / contro il movimento; **punto di cambio** = il prezzo dove si passa dall'uno all'altro; **bilancia** = il prezzo oscilla senza fare strada; **a sconto** = sotto il valore dei tre mesi; **speculatori** = i "Non-Commercial" del COT.

## Il Quadro In Cinque Righe

1. **Macro**: rischio. 10 anni 5,10%, rialzo il 9/12 al 92%, dollaro al massimo, oro e credito al minimo dell'anno; VXN 34,4 (ieri sera) contro VIX 23,9; NQ circa 2 volte ES in tutti e due i versi (fase 1).
2. **Posizionamento**: al 10/11 speculatori Nasdaq -13.742 (z -1,19), netto ancora al rialzo (71° percentile); S&P -9.220, posizioni al rialzo al 4,5° percentile; prezzo sotto il valore del 10/11 su tutti e due (fase 2).
3. **Gamma**: acceleratore su tutte le scadenze, NQ per modello (prezzo 542 sotto lo zero 27.764) ed ES per X-Ray (nessun flip); lo 0DTE di NQ freno sopra 27.092 (convenzione A); scala NQ 0,08% del volume (fase 3).
4. **Valore**: tre shift in basso staccati (13, 16, 17/11) su tutti e due; tre mesi a sconto; NQ in fair value sulle 20 sedute, ES in discount; delta di cassa NQ negativo, ES positivo (fase 4).
5. **Adesso** (15:21): NQZ6 27.218, 100,75 sopra il VAH di ieri; ESZ6 7.371,75 sul VAH di ieri; BALANCE su tutti e due, efficienza circa 0,25; NQ libro sottile (fase 4).

## Gli Agganci, Uno Per Uno

**Dalla macro**
- *COT coerente col rialzo dei tassi e NQ -9,1%?* **Conferma** nel verso: al 10/11 gli speculatori riducono su Nasdaq, S&P e Dow,
  e il Nasdaq e' il flusso piu' forte. **Non del tutto** nel livello: il netto Nasdaq resta al rialzo (71°). Il Russell comprato e'
  in controtendenza; la macro non lo spiega (IWM -2,44% a 20 sedute, meno di NQ).
- *La gamma amplifica o smorza prima delle 20:00?* **Conferma "amplifica"** in teoria su tutti e due, tranne lo 0DTE di NQ sopra
  27.092. Ma la scala e' piccola (0,08-0,53% del volume) e su ES l'acceleratore delle 9:35 non ha allargato la giornata (ipotesi D).
- *La fase 4 vede ancora ES assorbito?* **Conferma** sulle sedute (delta di cassa +16.645 il 17/11, Daily +18.236, valore in
  basso). **Niente da dire** su stanotte: delta di ES -71 su 287.921, e -374, -1.482, -567 nelle ore 13-15: nessun assorbimento visibile.
- *La scala 590 / 111 contro il range*: la notte ha fatto NQ 516,75 punti (27.093-27.609,75) ed ES 72,5 (7.362,25-7.434,75),
  circa 0,9 e 0,65 della scala (differenza semplice); lo 0DTE prezza 442 punti di NQ fino alle 22:00. **Conferma** NQ piu' teso.

**Dal COT**
- *Posizionamento contro il regime*: **conferma** (vedi sopra). Le banche Nasdaq con le posizioni al ribasso al 96° percentile: **niente da dire** dalle altre fasi.
- *Livelli del passo 6 contro muri e zero gamma*: NQ 27.800 a 36 punti dallo zero 27.764 (**fuori soglia**); NQ 27.613 sul massimo
  della notte 27.609,75 (**conferma**, tabella); ES 7.503,5 sul secondo picco di X-Ray circa 7.504,75 (**conferma**, con la base di ieri).
- *La forza relativa*: dalla chiusura del 10/11 (NQ 27.836, ES 7.544,5) a oggi NQ -2,2%, ES -2,3% (differenza semplice): **nessuno
  guida** sulle settimane; stanotte guida NQ (fase 4). **Contraddizione di scala**, non di misura.
- *Il prossimo rapporto*: il rapporto del 17/11 diceva "la cassa di oggi"; oggi e' il 18. Il martedi' del rapporto di venerdi' 20/11
  e' **ieri, 17/11**: la seduta del minimo di 20 sedute di ES, del delta di ES +16.645 e del terzo shift.

**Dalla gamma**
- *Strike pesanti contro COT e valore*: 27.250 sul VAL del 16/11 27.240 e 26.750 sul VAL del 17/11 26.759 (**confermati**, `confluenze.json`);
  27.000 a 25 dal POC di ieri 26.975 (**fuori soglia 15**, nella sezione dei muri); 27.500 a 30 dal VAH del 16/11 (**fuori**); nessuno
  vicino ai livelli del COT di NQ.
- *Il muro 0DTE 27.000, regime misto*: vedi la sezione dei muri.
- *La paura divisa e' coerente con la macro?* **Conferma**, ma con lo stesso dato: VXN 34,4 e VIX 23,9 vengono da Yahoo in tutte e due
  le fasi. La macro dice VXN pari alla realizzata Yahoo (34,4), la gamma implicita sotto la realizzata del bridge (36,7, -2,3): stesse
  conclusioni ("NQ non prezza piu' del visto"), misure diverse.
- *ES sul VAH di ieri, acceleratore 7.434,75 sul massimo della notte*: **conferma** dalla fase 4 (prezzo dentro, sul bordo alto) e
  dalla macro (stesso massimo). L'uguaglianza al quarto di punto e' in parte aritmetica: SPX 7.415,5 + base di ieri 19,25.

**Dall'order flow**
- *Gamma acceleratore contro bilancia*: **niente da dire** prima delle 15:30; tutte e due le misure sono di prima dell'apertura. Resta una contraddizione aperta.
- *COT contro discount*: **conferma** su ES (pochi speculatori al rialzo, prezzo basso nella curva); **parziale** su NQ (a sconto sui 90
  giorni, in fair value sulle 20 sedute; il netto al rialzo degli speculatori sta sopra il prezzo).
- *La macro spiega perche' guida NQ?* **Conferma oraria**: Nvidia +525 contro +71, le ore 02 (dollaro) e 13 (Waller) di calo su
  tutti e due, piu' forti su NQ. Coincidenza oraria, **osservazione**, non causa misurata.
- *Il delta positivo di ES nei giorni di shift*: compatibile con il COT TFF (Leveraged Funds S&P +69.258 a ricoprire, Dealer -46.715)
  e con X-Ray stamattina (retail venditore, clienti pro e firm compratori); ma periodi e strumenti diversi: **niente lo prova**.

## I Livelli Confermati

Soglie di `confluenze.json`: 15 punti NQ, 4 punti ES. Prezzi ES da X-Ray = strike SPX + base 19,25 (17/11, fase 3), "circa".
Scala di una giornata normale (fase 1, modello): NQ +-590, ES +-111 dai prezzi delle 15:21 (27.218 e 7.371,75).

| prezzo | quali fasi | cosa dice ciascuna | a cosa serve arrivarci |
|---|---|---|---|
| NQ 26.750-26.759 | gamma, order flow | strike pesante di put (GEX A -18,7); VAL di cassa del 17/11 | sotto, il valore scende ancora: lo shift continua |
| NQ 27.092-27.093 | gamma, order flow, macro | zero gamma dello 0DTE (A); minimo della notte (order flow e macro: stesso dato, un secondo dato diverso dalla gamma) | sotto, anche le opzioni di oggi accelerano e il rimbalzo della notte e' cancellato; il VAH di ieri 27.117 e' a 24 punti |
| NQ 27.240-27.250 | order flow, gamma | VAL di cassa del 16/11; strike pesante 27.250 (GEX A -17,0), scambiato alla pari oggi | riconquista del valore di lunedi', sopra il vuoto 27.117-27.240 |
| NQ 27.609,75-27.613 | macro, order flow, COT | massimo dopo Nvidia (stesso dato del bridge); VAL del 10/11, il giorno del COT | il sollievo recuperato, e il bordo del valore in cui gli speculatori hanno venduto |
| NQ 27.800-27.803 | COT, order flow | POC del 10/11; POC del 13/11, il "POC della rottura" (dati diversi) | primo livello di ritorno oltre il vuoto 27.530-27.714; a 582 punti, al limite della scala |
| NQ 26.658,5-26.659 | macro, order flow | minimo delle 48 ore; VAL del composito di cassa a 20 sedute (probabilmente legati: il bordo tocca il minimo) | sotto, nuovo minimo della sequenza e fuori dal valore di 20 sedute |
| ES 7.434-7.434,75 | order flow, gamma, macro | POC di cassa del 16/11; acceleratore piu' forte di X-Ray; massimo della notte | riconquista del centro di lunedi', dove l'acceleratore stimato e' piu' forte |

**Lontani** (oltre la scala di ES): ES 7.503,5-7.504,75 (COT, VAL del 10/11; gamma, secondo picco di X-Ray), 7.538-7.541,25
(COT, VAH del 10/11; order flow, POC del 13/11). **Esclusi** (lo stesso numero letto due volte): ES 7.308 (macro e order flow,
minimo delle 20 sedute); NQ 27.861 e ES 7.518 (COT, senza un secondo dato). **Fuori soglia**: NQ 27.000 (muro) a 25 dal POC
26.975; NQ 27.500 (muri di tutte) a 30 dal VAH del 16/11 27.530; NQ 27.764 (zero di tutte) a 36 dal POC del 10/11 27.800.

## I Muri Delle Opzioni Sul Bordo Del Valore, Col Regime

`regime` in `confluenze.json`: acceleratore al prezzo e nello 0DTE su tutti e due. **Per NQ e' vecchio**: viene dalla GEX viva
delle 18:20 di ieri; con la GEX delle 15:14 lo 0DTE e' **freno** sopra 27.092 (A). Definizione ([il bias del giorno](../../../docs/research/metodo/il-bias-del-giorno.md)):
muri NQ = call e put wall e muri e zero dello 0DTE; muri ES = acceleratore e freno piu' forti e flip di X-Ray; bordi = VAL, VAH,
POC di cassa e muri del ping-pong; vicino = 25 punti NQ, 6 ES (convenzione). Ping-pong: nessuno su tutti e due.

- **NQ, muro 0DTE 27.000 a 25 punti dal POC di ieri 26.975**, regime misto (tutte acceleratore, 0DTE freno). Al limite della convenzione.
- **NQ, zero 0DTE 27.092 a 25 punti dal VAH di ieri 27.117**: uno zero, non un muro; sopra, in A, le opzioni di oggi frenano.
- **ES, acceleratore piu' forte circa 7.434,75 a 0,75 dal POC del 16/11 7.434**, regime acceleratore. Va riletto dopo le 15:30, con lo spot SPX vero.
- **La lettura del video** (col freno il muro tiene, con l'acceleratore si rompe) e' un'**ipotesi non provata** (ipotesi E: un caso
  solo, il 3/11, dove in gamma negativa il muro ha tenuto, il contrario del video). Oggi sono casi da registrare, non regole.

## Le Contraddizioni

1. **Gamma contro order flow**: la gamma dice acceleratore su tutti e due, l'indicatore misura BALANCE (efficienza 0,24-0,25). Tutte
   e due prima della cassa; l'ipotesi D (su ES l'acceleratore delle 9:35 non ha allargato la giornata) va nello stesso verso della bilancia.
2. **Il regime 0DTE di NQ**: acceleratore per `quattro-domande-NQZ6.json` e `confluenze.json` (GEX viva di ieri), freno per la GEX
   fresca di gex.py (A), acceleratore in B. Vale la fresca, col segno supposto.
3. **Chi guida**: NQ nella macro (2 a 1) e stanotte (+0,49% contro +0,11%); nessuno dal 10/11 (-2,2% e -2,3%); sui minimi ES ha fatto
   il minimo delle 20 sedute e NQ no.
4. **Il delta di ES**: positivo in cassa nei tre giorni di shift, mentre gli speculatori S&P al rialzo sono al 4,5° percentile e ieri
   nessun settore e' salito. Chi compra aggressivo non e' chiaro; le fasi non lo dicono.
5. **La paura di NQ**: VXN pari alla realizzata Yahoo (fase 1) o sotto quella del bridge (fase 3); struttura inversa da tutte e due, ma
   e' di ieri sera.

## Gli Orari Di Oggi

| ora italiana | evento | cosa potrebbe cambiare |
|---|---|---|
| 18/11 15:30 | apre la cassa | X-Ray con lo spot SPX vero (rileggere i prezzi ES); `oggi_cassa` si riempie; il regime si rilegge |
| 18/11 20:00 | verbali del FOMC del 28/10 | la conferma o la smentita del rialzo di dicembre; il gradino del mondo |
| 18/11 22:00 | chiude la cassa, scade lo 0DTE | il freno dello 0DTE di NQ sparisce; il valore di oggi diventa "ieri" |
| 19/11 14:30 · prima delle 15:30 | Philly Fed e sussidi · Walmart | prima della cassa di domani |
| 20/11 | scadenza mensile (NQ OI 10.390, muri 28.000; opex di X-Ray) | la scadenza piu' pesante della settimana |
| 20/11 16:00 · 21:30 | Michigan finale · nuovo COT con i dati del 17/11 | il gradino delle posizioni si rifa' |

## Cosa Smentirebbe Il Quadro

- NQ sopra 27.240 con ES che accetta sopra 7.424: la divergenza "NQ rimbalza, ES no" non vale piu'.
- NQ sotto 27.092 e dentro il valore di ieri, con ES sotto 7.362: "NQ guida il rimbalzo" e' falso, e le opzioni di NQ accelerano tutte.
- NQ sopra 27.764, o X-Ray in cassa con un flip vicino al prezzo di ES: il gradino delle opzioni passa a freno.
- I verbali delle 20:00 tolgono il rialzo di dicembre, o il dollaro scende con la paura: il gradino del mondo cambia.
- Un delta di ES negativo in cassa con il valore in basso: l'assorbimento dei tre giorni si chiude.
- Il COT del 20/11 con gli speculatori del Nasdaq che ricomprano.

## NQ Ed ES Insieme

**Si confermano**: lo stesso regime di gamma di fondo (acceleratore, metodi diversi); lo stesso verso del valore (tre shift staccati,
tre mesi a sconto); lo stesso verso del COT (speculatori in riduzione); la stessa bilancia alle 15:21. **Divergono**: il delta delle
sedute (NQ negativo, ES positivo); la notte (NQ sopra il valore di ieri, ES sul bordo); il composito di 20 sedute (NQ fair value, ES
discount); la paura (VXN 34 contro VIX 24); lo 0DTE (NQ freno in A, ES acceleratore). **Chi guida**: NQ nella notte e nella scala,
nessuno sulle settimane. **Il passaggio di informazione fra le opzioni dei due indici** e' un'**ipotesi**: nessun paper trovato prova
che gamma, muri o zero gamma di un indice spieghino l'altro; ci sono prove solo sul flusso delle opzioni del Nasdaq-100 che predice
l'S&P (Chordia e altri) e sulla pressione degli ordini che parte dal future piu' liquido (Le Coz e altri; Hasbrouck)
(`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`).

## Le Lacune Del Collettore

- **COT**: `cot.json` manca da `dati/` e `dati-ES/` di oggi, quindi `confluenze.json` non legge i livelli del COT (aggiunti a mano qui); `cot.py` non registra la data di pubblicazione; TFF senza Other e Non-Reportables; `prezzo_alle_date` senza distanza da VAL e VAH.
- **Confluenze**: lo zero 0DTE di NQ 27.092 e il minimo della notte 27.093 non sono accoppiati; X-Ray di ES non ha i suoi picchi fra i livelli oltre all'acceleratore piu' forte (7.504,75 contro il COT 7.503,5).
- **Gamma**: GEX viva di NQ ferma alle 18:20 del 17/11, e con lei il regime di `quattro-domande-NQZ6.json` e di `confluenze.json`; VIX e VXN ricostruiti fermi al 17/11; nove famiglie di X-Ray ferme da 1.268 minuti; nessuna scala per ES; `oi_cambiato` vuoto.
- **Order flow**: tab 4 (range) non registrata per nessuno dei due; pannello di ES quasi vuoto (niente London, CVD, livello in gioco, veti); chart NQ M1 con 1 giorno di storico, livelli "di ieri" del pannello errati; composito "90" con 54 e 33 sedute.
- **Macro**: VXN, VIX9D, VIX3M solo alla chiusura; numeri delle trimestrali (Nvidia) assenti; ampiezza del Nasdaq-100 con la data sbagliata; feed della Fed vuoto; movimenti nei minuti dopo un evento; calendario della settimana prossima (404); 2YY=F fermo al 13/10.
