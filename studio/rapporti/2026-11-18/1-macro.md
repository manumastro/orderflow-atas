# Fase 1 · Macro · 2026-11-18 · NQZ6 ed ESZ6

**Stato**: fatto (VXN, VIX9D e VIX3M solo alla chiusura del 17/11; i numeri della trimestrale Nvidia non sono nei dati, solo i titoli)
**Dati**: `dati/macro.json` e `dati-ES/macro.json` (stesse fonti; quello di ES aggiunge settori e `ampiezza_sp500`),
`dati/ore-NQZ6.json`, `dati-ES/ore-ESZ6.json`, `raccolta.json` di entrambi. Raccolta 15:14-15:17 (macro alle 15:15),
nessun errore nella macro. Freschezza: future, VIX, 10 anni e fed funds delle 14:47-15:04 di oggi; ETF e azioni, curva
del Tesoro al 17/11; FRED giornalieri al 16/11; barre del bridge fino alle 15:15. Fuori dalla macro: scalini in errore (server X-Ray spento).

**In una riga**: tassi alti con un rialzo a dicembre quasi certo, paura alta ma in calo dopo Nvidia, dollaro al massimo
e oro e credito al minimo dell'anno: un contesto di rischio, NQ guida in entrambe le direzioni (circa il doppio di ES).

## In Parole Semplici

**Il punto**: il mondo resta di rischio. Nvidia ha rassicurato e nella notte il Nasdaq e' salito il doppio dell'S&P;
poi il dollaro e un governatore della Fed che parla di un rialzo di mezzo punto hanno quasi cancellato il guadagno.
NQ si muove circa il doppio di ES, in su e in giu'. Stasera alle 20:00 i verbali della Fed.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: il 10 anni USA rende il 5,10%, vicino al massimo dell'anno; un rialzo il 9 dicembre e' prezzato al 92%.
   → il denaro costa caro e costera' di piu': in teoria pesa soprattutto sui titoli di crescita, cioe' sul Nasdaq.
2. **La paura**: ieri sera l'indice della paura del Nasdaq (VXN) era a 34,4, sopra quasi tutti i giorni dell'anno; oggi il VIX scende a 23,9.
   → le opzioni si aspettano giornate di circa il 2,2% su NQ (circa 590 punti) e dell'1,5% su ES (circa 110 punti).
3. **Dollaro, oro, credito**: dollaro al massimo dell'anno; oro (-2% oggi) e obbligazioni delle aziende fragili al minimo dell'anno.
   → i soldi cercano il dollaro e il contante che rende, non il rischio: un vento contrario per le azioni.
4. **Chi guida**: in 20 sedute NQ -9,1%, ES -5,3%. Ieri pero' sono scesi tutti gli 11 settori dell'S&P e il titolo medio ha fatto peggio dei grandi.
   → la vendita parte dalla tecnologia ma ieri si e' allargata a tutta la borsa: ES non e' piu' protetto dal "resto".
5. **La notte e oggi**: dopo Nvidia NQ +525 punti, ES +71; poi -307 e -45 alle 02 (dollaro), -89 e -15 alle 13 (Waller).
   → la buona notizia sull'IA c'e', ma i tassi pesano di piu': il sollievo non ha tenuto.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa NQZ6 27.610 · ESZ6 7.435 | il massimo dopo Nvidia, stanotte alle 00 | il sollievo di Nvidia tornerebbe tutto in gioco |
| circa NQZ6 27.090 · ESZ6 7.360 | i minimi di stanotte e di oggi | il rimbalzo di Nvidia sarebbe cancellato |
| circa NQZ6 26.660 · ESZ6 7.310 | il minimo di ieri pomeriggio, il piu' basso delle 48 ore | un nuovo minimo della discesa |

**Quando**: 20:00 verbali della Fed · 19/11 14:30 Philly Fed e sussidi · 19/11 prima delle 15:30 Walmart · 20/11 16:00 Michigan
**Cambia idea se**: i verbali o i dati di giovedi' tolgono il rialzo di dicembre, o il dollaro scende con la paura sotto i livelli di inizio mese.
**Quanto e' provato**: i numeri sono misurati; che tassi e dollaro pesino piu' su NQ che su ES e' una lettura non provata nel repository; le giornate attese dalle opzioni sono un modello.

**Le parole**: **VIX / VXN** = quanto movimento si aspettano le opzioni su S&P e Nasdaq-100 nei prossimi 30 giorni, in % annua;
**pb** = punti base, centesimi di punto percentuale; **titolo medio** (RSP) = l'S&P con tutti i 500 titoli a pesi uguali.

## I Fatti

**Tassi** (Tesoro, curva par; il 10 anni di oggi da Yahoo ^TNX alle 14:59)

| data | 3M | 2A | 5A | 10A | 30A | 10A-2A | 10A-3M |
|---|---|---|---|---|---|---|---|
| 17/11 | 4,33 | 4,80 | 4,90 | 5,10 | 5,46 | +0,30 | +0,77 |
| 16/11 | 4,34 | 4,83 | 4,93 | 5,12 | 5,46 | +0,29 | +0,78 |
| 19/10 (20 sedute) | 4,27 | 4,77 | 4,94 | 5,15 | 5,48 | +0,38 | +0,88 |

- 10 anni oggi 5,101% (fermo, -0,2 pb), percentile a 1 anno 90,9. 2 anni FRED 4,83 (16/11), percentile a 2 anni 98,4.
  ZT=F (future sul 2 anni, un prezzo: scende se il rendimento sale) -0,031 alle 15:04. Fed funds effettivo 3,88% (16/11).
  Breakeven a 10 anni 2,21% (17/11, percentile a 2 anni 3,0): reale circa 2,9% (5,10 - 2,21, differenza semplice).
- **FOMC 9/12**. Future ZQ (14:47-15:01): dicembre 4,07%, gennaio 4,165%, variazione attesa +32,7 pb (ieri +36), cioe'
  +25 pb certi e circa il 31% di un secondo passo (metodo CME FedWatch, `fomc_future`); con il DFF come base, +28,5 pb.
  Polymarket: dicembre +25 pb 92,5%, +50 o piu' 4,9%, fermi 3,2%; gennaio +25 pb 63,5%; nessun taglio nel 2026 98,3%.
- Inflazione di ottobre (FRED): CPI +0,35% m/m, 4,08% a/a; core +0,30 m/m, 2,87 a/a. PPI +0,35 m/m, 6,52 a/a.

**Volatilita'** (Yahoo; VIX di oggi alle 14:59, il resto alla chiusura del 17/11 delle 22:15; percentile a 1 anno)
VIX 23,85 (25,46 il 17/11), percentile 89,8; VIX9D 26,70 (+15,3% il 17/11), 94,4; VIX3M 24,98, 92,8; VXN 34,44 (+4,7%),
99,6, massimo dell'anno 38,26. Struttura al 17/11: VIX9D > VIX > VIX3M, **invertita** (paura vicina sopra quella a tre
mesi). Realizzata (bridge, 5 minuti, x276x252): NQZ6 42,5% sulle 24 ore, 23,2 sulle 4; ESZ6 26,5 e 15,4; a 20 sedute (Yahoo) NQ=F 34,4%, ES=F 22,3%.

**Dollaro, petrolio, oro, credito** (Yahoo; future alle 15:04, ETF al 17/11; 1 giorno / 20 sedute in %, percentile a
1 anno): DXY 103,79, +0,29 / +1,98, 100 (massimo dell'anno); WTI 83,77, -2,60 / -13,77, 46; oro 3.786,7, -2,01 / -8,75,
0,4 (minimo dell'anno); TLT 79,55, +0,21 / -0,72, 7,2; HYG 76,63, -0,13 / -0,26, 0,4 (minimo dell'anno). Spread high
yield 3,34 punti % (FRED, 16/11, +11 pb, percentile a 2 anni 92,0); stress St. Louis -0,49 (06/11, sotto la media).

**Chi guida** (Yahoo; ETF e azioni alla chiusura del 17/11, future di oggi alle 15:04; in %)

| | 1g | 5g | 20g | percentile 1a |
|---|---|---|---|---|
| NQ=F | +0,75 (oggi) | -4,20 | -9,09 | 44,4 |
| ES=F | +0,35 (oggi) | -3,34 | -5,32 | 48,4 |
| QQQ | -0,73 | -2,64 | -8,46 | 43,4 |
| SPY | -1,01 | -2,33 | -4,76 | 47,4 |
| RSP (titolo medio) | -1,45 | -2,32 | -0,05 | 81,3 |
| SMH (chip) | -0,39 | -4,87 | -15,79 | 41,0 |
| IWM (piccole) | -1,43 | -4,11 | -2,44 | 39,8 |

Le grandi il 17/11: MSFT -2,27, GOOGL -1,24 (percentile 2), META -1,20, NVDA -0,44 (minimo dell'anno, 20g -28,2), AAPL
-0,25, AMZN +0,05, TSLA +0,10, AVGO +2,46. **Ampiezza S&P** (`ampiezza_sp500`): RSP meno SPY -0,44 a 1 giorno, +0,01 a
5, +4,71 a 20 (ieri +6,05); settori il 17/11 0 su 11 in salita, mediana -1,23%, peggiore XLF (finanziari -1,91; banche
regionali KRE -1,86), "migliore" XLE (-0,52); a 20 sedute 6 su 11 in salita, migliore XLP, peggiore XLK.
**Trimestrali**: NVDA ieri sera "sopra le stime, la previsione calma i timori sull'IA" (Reuters, WSJ, CNBC: solo titoli);
Target sopra le attese e guida alzata (CNBC 14:29); WMT 19/11 prima dell'apertura, EPS atteso 0,64 $; CRM 2/12. La
lista NQ (14 titoli) e' vuota. **Sentiment**: CNN Fear & Greed 26,2, "paura" (una settimana fa 35,9, un mese fa 18,2).

**Calendario** (Forex Factory, ore italiane; esiti da FRED; movimenti dal bridge, barre orarie, chiusura su chiusura)

| quando | evento | attesa | prec. | uscito | NQZ6 nell'ora | ESZ6 nell'ora |
|---|---|---|---|---|---|---|
| 17/11 14:30 | vendite al dettaglio ott. m/m | 0,1% | 0,8 | +0,21 | +2 (min 27.319, max 27.432) | -6 |
| 17/11 14:30 | vendite senza auto m/m | 0,4% | 0,9 | +0,63 | stessa ora | stessa ora |
| 18/11 20:00 | verbali del FOMC del 28/10 | | | | | |
| 19/11 14:30 | Philly Fed · sussidi | 20,6 · 198 mila | 20,9 · 200 | | | |
| 20/11 16:00 | Michigan finale · attese d'inflazione | 51,7 | 51,0 · 4,3% | | | |

**Le notizie** (ora italiana; movimento orario dal bridge)

| ora | notizia (fonte) | NQZ6 | ESZ6 |
|---|---|---|---|
| 17/11 16:00-17:00 | nessuna notizia nei dati | 27.314 -> min 26.658,5 -> 26.926 (delta -1.148) | 7.433 -> min 7.308 -> 7.352,5 |
| 17/11 22:00-18/11 00:59 | Nvidia sopra le stime, la previsione calma l'IA (CNBC 04:15, WSJ 10:37, Reuters) | 27.084,5 (ora 21) -> max 27.609,75 (+525, +1,9%) | 7.363,5 -> max 7.434,75 (+71, +1,0%) |
| 18/11 02:00 | dollaro al massimo di 19 mesi sulle scommesse di rialzo (Reuters 02:34) | 27.451 -> 27.144,5 (-307), delta -1.026 | 7.412,75 -> 7.368 (-45) |
| 18/11 13:20-14:32 | Waller (Fed): forse un rialzo di mezzo punto per "scuotere" (GN Fed 13:20, CNBC 14:32); oro sotto 3.800 | ora 13 -89 (min 27.170), delta -1.293 | -15 (min 7.362,25) |
| 18/11 14:29 | Target sopra le attese, guida alzata (CNBC) | ora 14 +60 | +13 |

Rumore, senza movimento proprio: Trump a Shenzhen con Xi e Putin (13:24, dentro l'ora di Waller); IPO di Anthropic e
Huang al Senato (15:09-15:10); indagine su Cantor e Nvidia (10:45). L'ora 08 (NQZ6 +162, ESZ6 +27) non ha notizia.

## Cosa Dicono Per NQ E ES

1. **I tassi stringono ancora dai corti.** In 20 sedute il 3 mesi +6 pb e il 2 anni +3, il 10 anni -5: la pendenza
   10A-2A scende da 38 a 30 pb. Il rialzo del 9/12 e' prezzato; Waller apre al mezzo punto, ma i future ne prezzano
   meno di ieri (+32,7 contro +36 pb) e Polymarket tiene il +50 sotto il 5%. Il reale a circa il 2,9% pesa piu' su NQ
   (crescita, durata lunga): **osservazione** di contesto, non provata nel repository.
2. **La paura e' vicina e sul Nasdaq.** Alla chiusura di ieri la struttura era invertita (VIX9D sopra VIX3M) e il VXN
   al 99,6 percentile; oggi il VIX scende di 1,6 punti dopo Nvidia. Il VXN (34,4) e' pari alla realizzata a 20 sedute
   di NQ=F (34,4): le opzioni non prezzano piu' del movimento gia' visto. Giornata a una deviazione standard (VXN o
   VIX / 15,9): circa 590 punti NQZ6, 111 ESZ6. **Modello**, non misura.
3. **Liquidita' che si stringe, senza crisi.** Dollaro al massimo, oro e HYG al minimo dell'anno, spread high yield
   in allargamento (+11 pb), petrolio -2,6%; ma lo stress di St. Louis e' sotto la media.
4. **Chi guida: NQ, in entrambe le direzioni.** Su 20 sedute NQ -9,1% contro ES -5,3%; dopo Nvidia +1,9% contro +1,0%;
   alle 02 -1,1% contro -0,6%; oggi alle 15:04 +0,75 contro +0,35. Il rapporto e' circa 2 a 1, come le volatilita'
   (34,4 contro 22,3). **Dove divergono**: ieri il titolo medio ha fatto peggio dei grandi (RSP -1,45, SPY -1,01,
   QQQ -0,73) e nessun settore e' salito, con finanziari e banche regionali in testa al calo: la tesi di ieri ("il
   resto dell'S&P tiene") si indebolisce, RSP meno SPY a 20 sedute scende da +6,05 a +4,71.
5. **Nvidia allevia, i tassi riprendono.** Il guadagno della notte (+525 NQZ6) e' quasi tutto restituito: alle 15:15
   NQZ6 27.231,5, ESZ6 7.375,5, sopra la chiusura delle 22:00 di ieri di circa 105 e 9 punti. Le due ore di calo
   (02 e 13) hanno accanto il dollaro e Waller: coincidenza oraria, **osservazione**, non causa misurata.
6. **I flussi divergono (per la fase 4).** Ieri dalle 17 alle 21 il delta orario di ESZ6 positivo ogni ora (fino a
   +7.720) col prezzo sotto 7.384, quello di NQZ6 per lo piu' negativo: come il 16/11.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQZ6 27.609,75 · ESZ6 7.434,75 | massimo dopo Nvidia, 18/11 ora 00 | sopra: il sollievo di Nvidia recuperato per intero |
| NQZ6 27.093 · ESZ6 7.362,25 | minimi di oggi (NQ ora 03, ES ora 13) | sotto: il rimbalzo di Nvidia cancellato |
| NQZ6 26.658,5 · ESZ6 7.308 | minimo delle 48 ore, 17/11 ora 16 | sotto: nuovo minimo della sequenza |
| circa +-590 NQZ6 · +-111 ESZ6 | VXN e VIX divisi per 15,9 | la scala di una giornata normale per le opzioni (modello) |
| 18/11 20:00 · 19/11 14:30 · 9/12 | verbali FOMC · Philly Fed e sussidi · riunione FOMC | la conferma o la smentita dei rialzi prezzati |

## Cosa Non Sappiamo

- **Lacuna del collettore**: VXN, VIX9D e VIX3M di oggi (Yahoo non li aggiorna in giornata): la struttura invertita
  e' di ieri sera e non si sa se Nvidia l'ha raddrizzata; 2YY=F e' fermo al 13/10.
- **Lacuna del collettore**: gli esiti delle trimestrali (EPS e ricavi di NVDA, HD, TGT); ci sono solo i titoli delle
  notizie, e la lista delle trimestrali NQ e' vuota.
- **Lacuna del collettore**: l'ampiezza del Nasdaq-100 dice "Nov 17" ma non torna con quella seduta (NVDA +2,5 contro
  -0,44, media +0,54 contro QQQ -0,73): sembra il pre-mercato di oggi, senza l'ora. Lo stesso problema di ieri.
- **Lacuna del collettore**: il feed della Federal Reserve non porta notizie (assente in `per_fonte`), quindi il testo
  di Waller e' solo nei titoli; nessuna notizia nei dati per il calo del 17/11 ora 16 (-655 NQZ6), il piu' grande delle 48 ore.
- **Lacuna del collettore**: il movimento nei minuti dopo un evento (solo barre orarie); il calendario della settimana prossima (404).
- I fed funds future superano il 100% con piu' di un passo, e la cifra cambia di 4 pb con la base (3,84 del metodo,
  3,88 del DFF). Nessuno studio del repository lega tassi o dollaro a NQ o ES in giornata.

## Per Il Quadro

- Rialzo a dicembre quasi certo, Waller sul mezzo punto, NQ -9,1% in 20 sedute: il COT (fase 2) e' coerente o gli speculatori restano lunghi?
- VXN al 99,6 percentile con struttura invertita ieri sera e VIX in calo oggi: la gamma (fase 3) amplifica o smorza prima dei verbali delle 20:00?
- NQ si muove circa il doppio di ES; ieri pero' l'S&P si e' venduto tutto (0 settori su 11): la fase 4 vede ancora ES assorbito (delta positivo dalle 17 alle 21)?
- Scala della giornata, circa 590 punti NQZ6 e 111 ESZ6: confrontarla con il range della fase 4 e i livelli di gamma.
