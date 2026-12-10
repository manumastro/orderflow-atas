# Fase 3 · La Gamma · 2026-11-27

**Stato**: parziale (NQ e X-Ray freschi; mancano le quattro domande, la GEX viva e i nodi sul chart; vedi Cosa Non Sappiamo)
**Dati**: `dati/in-breve.json` (raccolta NQ chiusa alle 15:22 italiane), `dati-ES/xray.json` e `dati-ES/in-breve.json` (riscritti alle 15:26-15:27). GEX di NQ da `gex-NQZ6.json`: calcolo delle 15:20 (il rifacimento, dopo le cadute di ATAS fra le 15:16 e le 15:19). Il future e' letto alle 15:22 (26.624,25, dalla catena ATAS). Il prezzo del bridge manca (`prezzo_bridge` nullo). X-Ray: lettore vivo (0 errori), ripreso dalle 15:25 dopo la riapertura di ATAS. Tutte le 22 famiglie sono state ricevute 1 minuto prima. Profilo, GEX dei market maker e DEX sono delle 15:24 italiane (09:24 New York). Lo spot SPX (7.178,93) e' la chiusura del 25/11, perche' la cassa non e' ancora aperta (`spx_vivo` falso). La base ES-SPX e' 12,87, del 25/11. La GEX viva di NQ e' ferma al 25/11, 17:52 (45 ore). VXN e VIX ricostruiti sono fermi al 17-18/11 e non li uso. VIX ufficiale delle 15:03 di oggi e VXN ufficiale del 25/11 vengono da `1-macro.md`. Errori della raccolta: `giro` (nessun bridge); `quattro domande` vuote ("server senza /api/quattro-domande"). Gli scalini, in errore alle 15:18, ora esistono e qui non servono. `precedenti/1520/` non e' usato.

**In una riga**: su NQ la gamma calcolata dice freno su tutti gli orizzonti, perche' il prezzo e' risalito sopra il punto di cambio. Su ES la stima di X-Ray di oggi dice acceleratore, anche per le opzioni che scadono oggi. I due indici divergono, e concordano solo sulla scadenza di lunedi' 30/11.

## In Parole Semplici

**Il punto**: su NQ chi vende le opzioni, coprendosi, oggi tenderebbe a frenare i movimenti, se e' posizionato come si suppone. Su ES, secondo la stima di stamattina, tenderebbe invece ad amplificarli. Il peso di queste coperture e' piccolo rispetto agli scambi di un giorno.

**Dal piu' ampio al piu' vicino**

1. **La paura**: la paura a 30 giorni del Nasdaq (VXN 38,5, di mercoledi') e' molto sopra quella dell'S&P (VIX 25,5, oggi).
   → NQ resta il piu' agitato dei due, come il 18 e il 24 novembre.
2. **Le settimane, NQ**: il 18/11 e il 24/11 NQ stava circa 500 punti sotto il suo punto di cambio (circa 27.750), dalla parte che accelera. Oggi sta circa 440 punti sopra il nuovo punto di cambio, circa 26.180.
   → il regime di NQ e' passato da acceleratore a freno: il prezzo e' risalito e la scadenza mensile del 20/11 e' uscita dal conto.
3. **ES, dalla stima di X-Ray di oggi**: i market maker su SPX sono stimati corti di gamma a ogni prezzo letto, senza un punto di cambio. Accade su tutte le scadenze vicine, oggi compresa.
   → stesso quadro del 18 e del 24 novembre: acceleratore. L'effetto sarebbe piu' forte intorno a 7.228 di ES, circa 60 punti sotto il prezzo.
4. **Le opzioni di oggi**: su NQ quelle che scadono oggi frenano, e il loro muro e' a 26.500. Su ES quelle che scadono oggi accelerano.
   → sulla giornata i due indici dicono cose opposte. E' un modello: nessuno studio prova che il prezzo reagisca a questi livelli.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 27.000 NQ | il muro di tutte le scadenze (call e put piu' pesanti sullo stesso strike) | e' dove la copertura pesa di piu' sopra il prezzo; nessuno studio lo prova come resistenza |
| circa 26.600 NQ | strike pesante, a 8 punti dal bordo basso del valore della notte (26.608) | un muro vicino al bordo del valore, con il regime freno: ipotesi non provata |
| circa 26.180 NQ | il punto di cambio di tutte le scadenze | sotto, NQ tornerebbe dalla parte che accelera, come nelle settimane scorse |
| circa 7.228 ES | dove la stima di X-Ray mette l'acceleratore piu' forte | in teoria i market maker inseguirebbero di piu' il prezzo; conversione da SPX con la base di mercoledi' |

**Quando**: 15:30 apre la cassa (lo spot SPX diventa vero: la base va ricontrollata) · 19:00 chiude la cassa (giornata corta) e scadono le opzioni SPX di oggi · lunedi' 30/11 scadono la fine mese di NQ e la prossima scadenza di SPX, le piu' pesanti della settimana
**Cambia idea se**: NQ scende sotto circa 26.180 (tutte le scadenze tornerebbero acceleratore). Oppure X-Ray in cassa mostra un punto di cambio vicino al prezzo di ES.
**Quanto e' provato**: la gamma di NQ e' un modello con il segno dei dealer supposto: nel caso opposto sarebbe acceleratore ovunque. Quella di ES e' una stima di un fornitore su SPX, con il metodo non pubblicato. Nessuno studio prova che questi prezzi facciano da supporto o resistenza, ne' che le opzioni di un indice spieghino l'altro.

**Le parole**: **dealer / market maker** = chi vende le opzioni e si copre col future; **gamma** = quanto deve ricoprirsi quando il prezzo si muove; **freno** = si copre contro il movimento; **acceleratore** = si copre nel verso del movimento; **punto di cambio (zero gamma, flip)** = il prezzo dove si passa dall'uno all'altro; **muro** = lo strike con piu' gamma di call o di put; **strike** = il prezzo scritto nel contratto d'opzione.

## I Fatti

**NQ, catena CME** (`gex-NQZ6.json`, 15:20-15:22). L'open interest (OI, i contratti aperti) e' di ieri. La GEX e' in milioni di $ per 1% di movimento. Le distanze sono dal future della catena (26.624,25), non dal bridge.

| orizzonte | GEX A | GEX B | zero gamma A | prezzo dallo zero | muri A (call / put) | dove pesa B |
|---|---|---|---|---|---|---|
| tutte | +189 | -1.688 | 26.181 | +443 punti (+1,7%) | 27.000 / 27.000 | 27.000, 26.500, 26.000 |
| entro 7 giorni | +270 | -1.427 | 25.909 | +715 (+2,8%) | 27.000 / 27.000 | 27.000, 26.500, 26.750 |
| 0DTE 27/11 | +255 | -717 | 25.706 | +918 (+3,6%) | 26.500 / 26.500 | 26.500, 26.750, 26.600 |

- Convenzione A = dealer lunghi di call e corti di put (quella dei fornitori e di ATAS). Convenzione B = dealer corti di tutto [GPP]. Il segno vero non si conosce.
- Scadenze (`scadenze`):
  - 27/11: OI 9.380, 468 quotate su 480, mossa attesa 341,5 punti (volatilita' ATM 46,6%).
  - **30/11, fine mese: OI 19.165 (la piu' pesante della settimana), 480 su 480, GEX A -18, zero 26.797.** Il prezzo sta 173 punti sotto (-0,6%): presa da sola, e' acceleratore. Mossa attesa 797.
  - 18/12, trimestrale: OI 12.756, GEX A -78, zero 28.581, **quotate solo 29 su 456**.
- Completezza della catena:
  - 1/12: 355 quotate su 454; 2/12: 320 su 422.
  - 3/12, 4/12, 7/12, 8/12, 10/12, 11/12, 14/12: sotto il 20%.
  - OI instabile il 4/12, il 10/12 e l'11/12; il 9/12 e' saltata.
  - Confronto dell'OI con un calcolo precedente: assente (`oi_cambiato` nullo).
- Strike pesanti (GEX netta A):
  - 26.000 -64 (OI put 2.887, 844 put scambiate oggi); 27.600 +26; 26.750 +24.
  - 26.600 +21 (234 call scambiate); 27.000 -21 (602 call scambiate); 26.700 +20; 26.950 +17.
  - 26.500 -16 (306 call e 324 put scambiate).
- **Scala** (`in-breve.gamma.scala`): in A 355 future per 1% (266 punti), **0,06%** del volume medio di cassa (625.765 contratti, 20 sedute). In B 3.170 future, **0,51%**.
- Realizzata del future (bridge, log a 5 minuti, 276x252): 19,7% (4 ore), 20,4% (24 ore, con la festa), 34,6% (48 ore). A 20 giorni 46,1% (`1-macro.md`).

**ES, X-Ray** (OptionsDepth su SPX, `dati-ES/xray.json`). Le unita' sono del fornitore: conta il segno. I dati sono delle 15:24 italiane. I prezzi ES sono convertiti con la base 12,87 del 25/11 e sono indicativi.

| misura | valore |
|---|---|
| ES / regime / gamma al prezzo (`in_prezzi_di_es`) | 7.289,75 / **acceleratore** / -297,9 |
| punto di cambio vicino al prezzo | **nessuno**: profilo negativo da 7.025,5 a 7.628 di SPX |
| acceleratore piu' forte | 7.228,4 ES (SPX 7.215,5, -314,9), anche picco osservato di oggi |
| freno piu' forte | nessuno |
| outlook per lunedi' 30/11 | punti di cambio a 7.531 e 7.599 ES; picchi negativi a SPX 7.255,5 (-364) e 7.405,5 (-289) |
| GEX dei market maker, scadenza oggi (19:00) | **-16,2** (entro 1%: -9,9); strike SPX 7.240 -9,1, 7.350 +8,8, 7.200 +8,7, 7.300 -6,9, 7.285 +5,0 |
| GEX dei market maker, prossima scadenza 30/11 | **-46,1** (entro 1%: -16,6); 7.275 -14,5, 7.400 -6,6, 7.320 -4,9 |
| GEX dei market maker, trimestrale 18/12 | -4,0 (entro 1%: **+21,4**); 7.250 +17,2, 7.300 -12,3 |
| DEX accumulato oggi (dalle 04:00 di New York, tutte le scadenze) | retail -6.787 (-2.652 negli ultimi 30 minuti); clienti pro +1.635; firm -1.164; broker +508 |
| DEX accumulato oggi (solo scadenza di oggi) | clienti pro -828; retail +540; firm +221; broker +208 |
| pressione 0DTE | -138,7 (30 minuti prima: -157,9) |

**Volatilita'** (`1-macro.md`): VIX 25,5 (oggi 15:03), VXN 38,5 (25/11). Realizzata di ES: 12,1% (24 ore), 23,6% (48 ore), 31,1% (20 giorni).

**Le settimane** (rapporti del 18/11 e del 24/11): NQ, GEX A di tutte le scadenze -240 il 18/11 (zero 27.764, prezzo -2,0%), GEX viva -439 il 24/11 (zero 27.754) e -818 il 25/11 alle 17:52, senza zero, con NQ a 25.148. ES, X-Ray: gamma al prezzo negativa e nessun flip il 18/11 (-181), il 24/11 e oggi (-298).

## Cosa Dicono Per NQ

**Il regime** (convenzione A). Tutte le scadenze, la settimana e lo 0DTE (le opzioni che scadono oggi) hanno GEX positiva, e il prezzo sta sopra lo zero gamma. E' freno su ogni orizzonte, senza segnali opposti. E' il primo freno su tutti gli orizzonti nei rapporti di queste settimane. Lo zero e' sceso di circa 1.570 punti dal 24/11. **Osservazione**: nel frattempo e' uscita la mensile del 20/11 (GEX A -130 il 18/11), e il prezzo e' risalito di circa 1.480 punti dal minimo del 25/11. Un regime dice **quanto, non dove**: con dealer lunghi di gamma le coperture vanno contro il movimento (`le-opzioni-in-atas.md`, "La GEX calcolata da noi").

**Pero' la scadenza di fine mese (30/11), la piu' pesante della settimana, presa da sola e' acceleratore.** Il suo zero e' a 26.797, 173 punti sopra il prezzo. E la trimestrale del 18/12 e' quasi vuota (29 opzioni quotate su 456): il totale e lo zero di "tutte" sono meno robusti di quanto sembrano.

**La convenzione B** [GPP]. Se i dealer fossero corti di tutto, la GEX sarebbe negativa ovunque (-1.688 su tutte le scadenze). La copertura peserebbe di piu' a 27.000, 26.500 e 26.000, e per le opzioni di oggi a 26.500-26.750. Il segno vero non si conosce: con A e' freno, con B acceleratore.

**La scala**. In A i dealer muoverebbero 355 future per l'1%, lo 0,06% di una giornata di cassa; in B lo 0,51%. E' meno del 18/11 (0,08% e 0,53%). E' la misura di quanto poco la gamma pesa rispetto al flusso, qualunque sia il segno. Oggi la cassa chiude alle 19:00 e il volume sara' piu' basso della media: lo stesso numero pesera' un po' di piu' (non misurato).

**La mossa attesa**. Lo 0DTE prezza 341 punti per la giornata (volatilita' implicita ATM 46,6%), contro una realizzata di 19,7% nelle ultime 4 ore. Sulla giornata le opzioni prezzano piu' movimento di quello visto in mattinata. La realizzata a 24 ore include la festa e non si confronta.

**ES con X-Ray** (stima di un fornitore, su SPX, non provata). I dati sono freschi (15:24), ma lo spot SPX e la base sono di mercoledi': le conversioni in ES vanno rifatte dopo le 15:30.
- Il segno stimato e' market maker corti di gamma a ogni prezzo letto, senza punto di cambio: acceleratore.
- L'acceleratore piu' forte e' a 7.228 di ES, circa 60 punti sotto il prezzo.
- Le opzioni di oggi (-16) e quelle di lunedi' (-46) sono negative; solo la trimestrale, vicino al prezzo, e' positiva (+21 entro l'1%).
- Il primo punto di cambio previsto per lunedi' e' lontano, a 7.531 di ES.
- DEX (un flusso, non una posizione): dalle 04:00 di New York il retail ha venduto delta, per lo piu' nell'ultima mezz'ora, mentre i clienti professionali ne hanno comprato. Sullo 0DTE e' il contrario: i clienti professionali vendono, il retail compra. Il conto e' di poche ore prima dell'apertura.

**NQ ed ES letti insieme**.
- **I regimi divergono**: NQ freno (convenzione A, segno supposto, +1,7% sopra lo zero); ES acceleratore (X-Ray, segno stimato, nessuno zero nel profilo). Il 18/11 e il 24/11 concordavano tutti e due sull'acceleratore.
- **Lo 0DTE diverge**: +255 su NQ, -16 su ES.
- **Concorda la scadenza di lunedi' 30/11**: acceleratore su NQ (A -18, zero 173 punti sopra) e su ES (-46).
- In B anche NQ sarebbe acceleratore ovunque. La divergenza dipende quindi dal segno supposto di NQ, e il segno stimato di ES pende dalla parte di B.
- I flussi non si confrontano: la GEX viva di NQ e' ferma al 25/11.
- Volatilita': VXN-VIX circa 13 punti (VXN del 25/11). Lo stress resta sul Nasdaq, mentre la gamma che amplifica, nella stima, sta su ES.
- **Chi guida**: nessuno, per prova. Nessun paper prova che gamma, muri o zero di un indice spieghino l'altro: il legame misurato fra indici e' comune e contemporaneo (`quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md`, La Sintesi).

**I paper, come ipotesi.**
- [BB]: con gamma dei dealer alta il giorno prima, il giorno dopo e' piu' calmo. Su NQ la gamma di ieri non e' stata misurata (festa), e il segno e' assunto.
- [BDLM]: il momento dell'ultima mezz'ora sui future S&P c'e' solo con gamma netta negativa. Oggi ES, nella stima, e' negativo; NQ in A e' positivo. La giornata corta (ultima mezz'ora 18:30-19:00 italiane) non e' nei campioni del paper.
- [GJ]: pinning del future S&P sugli strike nei venerdi' di scadenza seriale, nell'ultima mezz'ora. Non provato su NQ.
- Ipotesi D: su 42 sedute di ES il regime delle 9:35 non ha allargato la giornata (una descrizione, non una prova).

## Le Quattro Domande

- **Regime**: non calcolato dal collettore (`quattro-domande-*.json`: "server senza /api/quattro-domande"). Dalla GEX: NQ freno su tutti gli orizzonti in A; ES acceleratore (X-Ray, 15:24), anche lo 0DTE. Esito della prova: ipotesi D, nessun allargamento su 42 sedute di ES.
- **Meteo, implicita meno realizzata**:
  - NQ: VXN 38,5 meno 34,6 (48 ore) = +3,9, sopra +2: l'assicurazione e' cara. Contro i 20 giorni (46,1) e' -7,6.
  - ES: VIX 25,5 meno 23,6 (48 ore) = +1,9, neutro. Contro i 20 giorni -5,6.
  - **Segnali opposti secondo la finestra**: la soglia +-2 da sola non decide. Il VXN e' del 25/11.
- **Muri sul bordo del valore**:
  - NQ: 26.600 (strike pesante, GEX A +21) sta a 8 punti dal VAL della notte (26.608) e a 3 dal POC di cassa del 19/11 (26.603). Il regime e' freno.
  - ES, conversione indicativa: lo strike 0DTE SPX 7.285 (+5,0) cade a circa 7.298, a 2 punti dal VAL della notte (7.296). Lo strike SPX 7.320 della scadenza di lunedi' (-4,9) cade a circa 7.333, a 3 dal VAH della notte (7.330). Il regime e' acceleratore.
  - Ipotesi E (il muro tiene col freno, cede con l'acceleratore): un caso solo, non provata.
- **Grilletto**: non calcolato (lacuna del collettore).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| 27.000 NQ | muro call e put di tutte le scadenze e della settimana; strike pesante (-21 A) | posizionamento: dove la copertura pesa di piu' sopra il prezzo (+376 punti) |
| 26.797 NQ | zero gamma della scadenza 30/11 | sopra, anche la fine mese passa a freno: tutti gli orizzonti direbbero la stessa cosa |
| 26.750 NQ | strike pesante (+24 A), peso B della settimana e dello 0DTE | posizionamento; a 9 punti dal VAL cassa del 17/11 (26.759) e dal livello COT |
| 26.600 NQ | strike pesante (+21 A), peso B dello 0DTE | muro sul bordo basso del valore della notte (ipotesi E, non provata) |
| 26.500 NQ | muro call e put dello 0DTE; peso B; strike pesante (-16 A) | dove pesa di piu' la copertura di oggi (-124 punti) |
| 26.181 NQ | zero gamma di tutte le scadenze | invalidazione del regime freno: sotto, si torna all'acceleratore delle settimane scorse |
| 26.000 NQ | lo strike piu' pesante (OI put 2.887), peso B | posizionamento delle put; sotto lo zero |
| circa 7.333 / 7.298 ES | strike SPX 7.320 (30/11) e 7.285 (oggi), base 12,87 del 25/11 | vicini a VAH e VAL della notte, con il regime acceleratore (ipotesi E) |
| circa 7.228 ES | acceleratore piu' forte di X-Ray (SPX 7.215,5) | dove, nella stima, i market maker inseguirebbero di piu' il prezzo (-62 punti) |
| circa 7.531 ES | primo punto di cambio previsto per lunedi' | solo sopra X-Ray vedrebbe un freno; lontano (+241 punti) |
| oggi 15:30 | apertura della cassa | spot SPX vero: ricontrollare base e livelli ES |
| oggi 19:00 | chiusura anticipata e scadenza SPX di oggi | fine delle coperture di giornata |
| lun 30/11 | fine mese NQ (OI 19.165) e prossima scadenza SPX (-46) | le piu' pesanti della settimana; acceleratore su tutti e due |

Nessun paper prova questi livelli come supporti o resistenze. Gli strike di SPX si convertono in ES solo con la base dichiarata, e mai in NQ.

## Cosa Non Sappiamo

- Il segno dei dealer su NQ e' supposto (A): in B il quadro si rovescia. Su ES e' stimato da un fornitore con metodo non pubblicato.
- Lo spot SPX e la base ES-SPX sono di mercoledi' 25/11: i prezzi ES sono indicativi fino a una lettura dopo le 15:30. Il DEX di oggi copre solo il pre-apertura.
- La trimestrale di NQ del 18/12 e' quotata al 6%: il totale e lo zero di "tutte" sono fragili.
- L'ora esatta della scadenza dello 0DTE di NQ nella giornata corta non e' nei dati.
- I nodi sul workspace (indicatore Nodi di gamma, NQ ed ES M1/M30) **non sono verificati**: nessuna foto del chart e nessuna lettura delle impostazioni. Non si nomina nessun nodo visibile.
- lacuna del collettore: `prezzo_bridge` nullo (nessun bridge alle 15:20-15:22). Le distanze di NQ sono dal future della catena.
- lacuna del collettore: `quattro_domande` di NQ ed ES vuote (regime, meteo, muri sul profilo, grilletto).
- lacuna del collettore: GEX viva di NQ ferma al 25/11; VIX e VXN ricostruiti fermi al 17-18/11; VXN ufficiale del 25/11.
- lacuna del collettore: `oi_cambiato` assente.

## Per Il Quadro

1. **Divergenza dei regimi**: NQ freno su tutti gli orizzonti (A, 15:20), ES acceleratore anche sullo 0DTE (X-Ray, 15:24). Concordano solo su lunedi' 30/11. Da leggere con la macro: VXN al percentile 99,6 e struttura del VIX invertita.
2. **Strike pesanti da confrontare con COT e valore**: per NQ 26.750 (gia' confluenza con il VAL di cassa del 17/11 e con il COT, `confluenze.json`), 26.600 (VAL della notte 26.608, POC del 19/11 26.603), 27.600 (VAL di cassa del 10/11 e COT), 27.000 e 26.000. Per ES, l'acceleratore piu' forte a circa 7.228.
3. **Muri sul bordo del valore, con il regime**: NQ 26.600 sul VAL della notte con il freno; ES circa 7.298 e 7.333 su VAL e VAH della notte con l'acceleratore (conversione con la base del 25/11). Ipotesi E, non provata.
4. **Il punto di cambio di NQ, 26.181**, e la fine mese del 30/11 (zero 26.797, acceleratore da sola): NQ e' freno solo sopra. La scala resta piccola (0,06-0,51% del volume di cassa).
