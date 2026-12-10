# Fase 1 · Macro · 2026-11-17 · NQZ6 ed ESZ6

**Stato**: fatto (VXN, VIX9D e VIX3M solo alla chiusura del 16/11; esito di Home Depot non nei dati)
**Dati**: `dati/macro.json` e `dati-ES/macro.json` (stesse fonti; quello di ES aggiunge `ampiezza_sp500`),
`dati/ore-NQZ6.json`, `dati-ES/ore-ESZ6.json`, `raccolta.json` di entrambi. Raccolta 15:03-15:04 ora italiana,
nessun errore nella macro. Freschezza: future, VIX e 10 anni delle 14:48-14:53 di oggi; ETF e azioni alla chiusura
del 16/11; curva del Tesoro del 16/11; FRED giornalieri al 13/11 (breakeven al 16/11); vendite al dettaglio di
ottobre gia' in FRED. Errori della raccolta fuori dalla macro: scalini di NQ ed ES (server X-Ray spento); feed della Fed 404.

**In una riga**: tassi alti con un rialzo della Fed a dicembre quasi certo, paura sul Nasdaq vicina al massimo
dell'anno con struttura piatta, dollaro al massimo e credito e oro al minimo dell'anno: un contesto di rischio in
cui la tecnologia (NQ) guida al ribasso, l'S&P medio tiene, e tutto aspetta Nvidia dopo le 22:00.

## In Parole Semplici

**Il punto**: il mondo e' di rischio. La Fed e' attesa alzare i tassi il 9 dicembre, il dollaro e' al massimo
dell'anno e la paura sul Nasdaq e' quasi al massimo dell'anno. Scende la tecnologia grande, non tutta la borsa:
NQ guida, ES segue a meta' passo. Oggi l'evento e' Nvidia, dopo le 22:00.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: il 10 anni USA rende il 5,14%, vicino al massimo dell'anno; un rialzo a dicembre e' prezzato al 93%.
   → il denaro costa caro e costera' di piu': in teoria pesa soprattutto sui titoli di crescita, cioe' sul Nasdaq.
2. **La paura**: l'indice della paura del Nasdaq (VXN) e' a 32,9, sopra il 98% dei giorni dell'ultimo anno; quello dell'S&P (VIX) a 23.
   → le opzioni si aspettano giornate di circa il 2% su NQ (circa 570 punti) e dell'1,5% su ES (circa 110 punti).
3. **Dollaro, credito, oro**: dollaro al massimo dell'anno; obbligazioni delle aziende fragili e oro al minimo dell'anno.
   → i soldi escono dal rischio e cercano il dollaro e il contante che rende: un vento contrario per le azioni.
4. **Chi guida**: in 20 sedute NQ -7,9%, ES -4,3%, mentre l'S&P "a pesi uguali" sale del 2,6%. Ieri i chip -5%.
   → la vendita e' sui grandi della tecnologia e dei chip; il resto della borsa tiene, e per questo ES scende meno.
5. **Oggi**: le vendite al dettaglio di ottobre sono uscite un po' sopra le attese; NQ ed ES quasi fermi nell'ora.
   → un'economia che regge conferma la Fed che alza; ma la giornata la decide Nvidia, quasi un decimo del Nasdaq-100.

**Quando**: oggi prima delle 15:30 Home Depot · 15:30 apertura di Wall Street · dopo le 22:00 Nvidia · 18/11 20:00 verbali della Fed · 19/11 14:30 Philly Fed e sussidi
**Quanto e' provato**: i numeri sono misurati (Tesoro, FRED, Yahoo, Polymarket); che tassi e dollaro pesino su NQ
e' una lettura di contesto, nessuno studio del repository la prova; le giornate attese dalle opzioni sono un modello.

**Le parole**: **VIX / VXN** = quanto movimento si aspettano le opzioni su S&P e Nasdaq-100 nei prossimi 30 giorni,
in % annua; **percentile** = la quota di giorni dell'ultimo anno con un valore piu' basso; **pb** = punti base,
centesimi di punto percentuale; **S&P a pesi uguali** (RSP) = tutti i 500 titoli con lo stesso peso, il "titolo medio".

## I Fatti

**Tassi** (Tesoro, curva par; il 10 anni di oggi da Yahoo ^TNX alle 14:48)

| data | 3M | 2A | 5A | 10A | 30A | 10A-2A | 10A-3M |
|---|---|---|---|---|---|---|---|
| 16/11 | 4,34 | 4,83 | 4,93 | 5,12 | 5,46 | +0,29 | +0,78 |
| 13/11 | 4,32 | 4,88 | 4,98 | 5,15 | 5,47 | +0,27 | +0,83 |
| 16/10 (20 sedute) | 4,26 | 4,74 | 4,89 | 5,09 | 5,43 | +0,35 | +0,83 |

- 10 anni oggi 5,141% (+2 pb), percentile a 1 anno 93,3; 2 anni FRED 4,88 (13/11), percentile a 2 anni 99,6; ZT=F
  (future sul 2 anni, un prezzo) -0,039 alle 14:53. Fed funds effettivo (DFF) 3,88% (13/11). Breakeven a 10 anni
  (inflazione attesa) 2,20% (16/11, percentile a 2 anni 2,2): reale circa 2,9% (5,12 - 2,20, differenza semplice).
- **FOMC 9/12**. Future ZQ (14:49-14:53): dicembre 4,07%, gennaio 4,175%, variazione attesa +36 pb, cioe' +25 pb
  certi e circa il 45% di un secondo passo (metodo CME FedWatch, `fomc_future`). La base del metodo (3,81%) sta 7 pb
  sotto il DFF: con il DFF come base, +30 pb. Polymarket alla raccolta: +25 pb 92,5%, +50 o piu' 5,0%, fermi 2,9%;
  nessun taglio nel 2026 98,4%; primo taglio entro luglio 2027 53,5%.
- Inflazione di ottobre (FRED): CPI +0,35% m/m, 4,08% a/a; core +0,30 m/m, 2,87 a/a. PPI +0,35 m/m, 6,52 a/a; core +0,58.

**Volatilita'** (Yahoo; VIX di oggi alle 14:48, il resto alla chiusura del 16/11 delle 22:15; percentile a 1 anno)
VIX 23,11 (22,91 il 16/11), percentile 88,2; VIX9D 23,15 (+29,9% in una seduta), 88,8; VIX3M 23,02, 87,3; VXN 32,90
(+12,0%), 98,0, massimo dell'anno 38,26. Struttura al 16/11: VIX9D > VIX3M > VIX, piatta, al limite dell'inversione.
Realizzata (bridge, rendimenti a 5 minuti, x276x252): NQZ6 27,5% sulle 24 ore, 23,9 sulle 4; ESZ6 16,5 e 13,3. A 20
sedute (Yahoo, giornaliera): NQ=F 34,6%, ES=F 22,2%.

**Dollaro, petrolio, oro, credito** (Yahoo; future alle 14:53, ETF al 16/11; 1 giorno / 20 sedute in %, percentile a
1 anno): DXY 103,69, +0,13 / +1,93, 99,6 (massimo dell'anno); WTI 87,01, +1,50 / -14,52, 52; oro 3.849,2, -0,10 /
-7,08, 0,4 (minimo dell'anno); TLT 79,38, 0,00 / -0,10, 6,4; HYG 76,73, -0,27 / -0,13, 0,0 (minimo dell'anno).
Spread high yield 3,23 punti % (FRED, 13/11, percentile a 2 anni 87,2); stress St. Louis -0,49 (06/11, sotto zero =
sotto la media); bilancio Fed 6.759 mld $ (11/11, +10,7 mld).

**Chi guida** (Yahoo; ETF e azioni alla chiusura del 16/11, future di oggi alle 14:53; in %)

| | 1g | 5g | 20g | percentile 1a |
|---|---|---|---|---|
| NQ=F | +0,22 (oggi) | -1,77 | -7,86 | 45,6 |
| ES=F | -0,20 (oggi) | -1,59 | -4,27 | 52,0 |
| QQQ | -2,67 | -2,59 | -7,88 | 45,4 |
| RSP | -1,01 | -0,91 | +2,59 | 88,0 |
| SMH (chip) | -5,11 | -5,23 | -15,78 | 41,8 |
| XLK (tecnologia) | -3,24 | -3,58 | -11,40 | 47,0 |
| NVDA | -4,12 | -12,61 | -28,08 | 0,4 |

Le altre grandi il 16/11: GOOGL -4,07 (20g -17,6), AVGO -3,92, AMZN -3,34, TSLA -2,69, META -2,38, MSFT -1,12,
AAPL -0,98 (percentile 98,8). **Ampiezza S&P** (`ampiezza_sp500`): RSP meno SPY +0,90 a 1 giorno, +0,78 a 5, +6,05 a
20; settori il 16/11 2 su 11 in salita, mediana -1,46%, migliore XLP (beni di prima necessita'), peggiore XLK; a 20
sedute 7 su 11 in salita, migliore XLV (salute), peggiore XLK. **Trimestrali**: NVDA oggi dopo la chiusura, EPS
atteso 2,49 $ (api.nasdaq.com), circa 9,3% del Nasdaq-100 per capitalizzazione; Disney sopra le stime (CNBC 14:51).
**Sentiment**: CNN Fear & Greed 30,9, "paura" (una settimana fa 37,4, un mese fa 18,2).

**Calendario** (Forex Factory, ore italiane; esiti da FRED; movimenti dal bridge, barre orarie)

| quando | evento | attesa | prec. | uscito | NQZ6 nell'ora | ESZ6 nell'ora |
|---|---|---|---|---|---|---|
| 16/11 18:00 | Warsh (Fed) apre la conferenza su produttivita' e IA | | | niente tassi, inflazione o dicembre (1) | 27.552 -> 27.410,75 (-141), delta -1.068 | 7.494,5 -> 7.469,5 (-25), delta +1.198 |
| 17/11 14:30 | vendite al dettaglio ott. m/m | 0,1% (2) | 0,8 | +0,21 | 27.396,5 -> 27.398,5 (min 27.319, max 27.432) | 7.439 -> 7.432,75 |
| 17/11 14:30 | vendite senza auto m/m | 0,4% | 0,9 | +0,63 | stessa ora | stessa ora |

(1) testo su federalreserve.gov (warsh20261116a), riferito dall'orchestratore, non letto da me. (2) Forex Factory
0,1; il calendario del giro 0,2. Settembre rivisto (FRED): +0,83 (era +0,77), senza auto +1,07 (era +0,90); +6,82%
a/a. Prossimi: 18/11 20:00 verbali del FOMC del 28/10; 19/11 14:30 Philly Fed (att. 19,2, prec. 20,9) e sussidi
(att. 199 mila, prec. 200); 20/11 16:00 Michigan finale (att. 52,1; attese d'inflazione prec. 4,3%).

**Le notizie** (ora italiana; movimento orario dal bridge)

| ora | notizia (fonte) | NQZ6 | ESZ6 |
|---|---|---|---|
| 16/11 15:00-22:00 | Wall Street chiude in forte calo per i timori sull'IA prima di Nvidia e Anthropic (Reuters 00:45) | 27.644 -> 27.285, min 27.234,75 (ora 21); delta negativo 7 ore su 8 | 7.532 -> 7.438,5, min 7.420,25; delta positivo dalle 17 alle 21 (fino a +8.923) |
| 17/11 07:59-08:07 | Nvidia avverte i clienti dei rischi legali sulla Cina; indagine USA su Megaspeed (CNBC) | ora 07 -26 (delta -845), ora 08 +70 | -5, +4 |
| 17/11 09:00-10:59 | nessuna notizia propria; "Nasdaq futures slip" (WSJ 10:34) descrive, non spiega | 27.360 -> min 27.085 (ora 10) | 7.429 -> min 7.395,25 |
| 17/11 12:00 | rimbalzo dei chip prima di Nvidia (Reuters 13:36, Barchart 14:01: dopo il movimento) | +245 (27.196 -> 27.441), delta +574 | +38 (7.414,75 -> 7.452,5), delta +2.140 |
| 17/11 13:30 | Musalem (Fed): "diversi" rialzi entro la primavera, forse quattro (Bloomberg, CNBC 14:40) | ora 13 -45 | -13 |

Rumore, senza movimento proprio: ABC (16/11 23:45) "la Fed alza i tassi per la prima volta dal 2023" e' il rialzo
del 16/09 (DFF fermo a 3,88); Trump in Asia minaccia l'Iran (CNBC 14:44), WTI +1,5% ma indici fermi; FT (14:07)
il dollaro cancella le perdite del "liberation day", coerente con il DXY al massimo dell'anno.

## Cosa Dicono Per NQ E ES

1. **I tassi stringono dai corti.** In 20 sedute il 2 anni +9 pb, il 10 anni +3, la pendenza 10A-2A da 35 a 29 pb:
   salgono di piu' le scadenze che seguono la Fed. Il rialzo del 9/12 e' prezzato; i future ne vedono piu' di uno
   e Musalem parla di quattro. Il breakeven al 2,2% (minimo dei 2 anni) dice che il mercato crede alla Fed, ma a un
   rendimento reale di circa il 2,9%. Il tasso reale alto colpisce piu' NQ (crescita, durata lunga) che la meta'
   non tecnologica di ES: **osservazione** di contesto, non provata nel repository.
2. **La paura e' sul Nasdaq e sull'evento vicino.** VXN al 98 percentile, VIX all'88; il 9 giorni +30% in una
   seduta, con Nvidia nella finestra. Il VXN (32,9) sta sotto la realizzata a 20 sedute di NQ=F (34,6). Giornata a
   una deviazione standard (VXN o VIX / 15,9): circa 570 punti NQZ6, 108 ESZ6. **Modello**, non misura.
3. **Liquidita' che si stringe, senza crisi.** Si vendono Treasury lunghi, oro e credito, si compra dollaro; ma lo
   stress di St. Louis e' sotto la media e lo spread high yield (3,23) e' alto per i 2 anni, non da crisi.
4. **Chi guida: NQ.** In 20 sedute NQ -7,9%, ES -4,3%, RSP meno SPY +6 punti: scendono i grandi della tecnologia
   (NVDA -28%, SMH -16%), non il mercato; il 16/11 la vendita si e' allargata (9 settori su 11). Oggi dal minimo
   delle 10 NQZ6 +302 (+1,1%), ESZ6 +35 (+0,5%): la meta' non tecnologica di ES frena discesa e rimbalzo.
5. **I dati non muovono, le notizie sull'IA si'.** L'ora di Warsh (NQZ6 -141) sta dentro la vendita sull'IA
   iniziata alle 15:00, e lui non ha parlato di politica; le vendite al dettaglio hanno mosso il 10 anni di 2 pb e
   gli indici di pochi punti. I movimenti grandi delle 48 ore non hanno un dato macro accanto.
6. **Nvidia e' l'evento.** Titolo al minimo dell'anno, caso Huang, stretta sulla Cina; conti a cassa chiusa, reazione
   nei future dopo le 22:00, come AMZN e INTC il 29/10 (NQZ6 -482 in sei minuti, calendario del giro). Che NQ si
   muova piu' di ES e' un'**osservazione** dai pesi e dalla volatilita' implicita, non una misura.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQZ6 28.279,25 · ESZ6 7.614,25 | massimo delle 48 ore, 16/11 ora 00 (bridge) | sopra: la vendita del 16/11 cancellata |
| NQZ6 27.234,75 · ESZ6 7.420,25 | minimo della cassa del 16/11 (ora 21 e 20) | sotto: la cassa di ieri superata al ribasso |
| NQZ6 27.085 · ESZ6 7.395,25 | minimo delle 48 ore, 17/11 ora 10 | sotto: nuovo minimo della sequenza |
| circa +-570 NQZ6 · +-108 ESZ6 | VXN e VIX divisi per 15,9 | la scala di una giornata normale per le opzioni (modello) |
| 17/11 dopo le 22:00 | trimestrale NVDA, EPS att. 2,49 $ | l'evento che puo' cambiare il regime della tecnologia |
| 18/11 20:00 · 9/12 | verbali del FOMC · riunione FOMC | la conferma o la smentita dei rialzi prezzati |

## Cosa Non Sappiamo

- VXN, VIX9D e VIX3M sono alla chiusura del 16/11: la struttura di oggi non si vede. **Lacuna del collettore**: VXN,
  VIX9D e VIX3M di oggi (Yahoo non li aggiorna in giornata); 2YY=F e' fermo al 13/10.
- **Lacuna del collettore**: l'ampiezza del Nasdaq-100 porta la data "Nov 16" ma non torna con quella seduta (43
  salgono, media +0,59, NVDA +1,18, contro QQQ -2,67 e NVDA -4,12): sembra il pre-mercato di oggi, e manca l'ora.
- **Lacuna del collettore**: l'esito delle trimestrali; `trimestrali` ha solo data ed EPS atteso, e Home Depot non
  e' fra i 14 titoli cercati.
- **Lacuna del collettore**: il movimento nei minuti dopo un dato (solo barre orarie); il "gruppo di controllo"
  delle vendite al dettaglio; il testo dei discorsi della Fed (feed in errore 404). Il core e' approssimato (RSFSXMV).
- I future sui fed funds danno piu' del 100% quando si prezza piu' di un passo; la cifra cambia di 6 pb con la base
  (3,81 del metodo, 3,88 del DFF). Nessuno studio del repository lega tassi o dollaro a NQ o ES in giornata.

## Per Il Quadro

- Rialzo a dicembre quasi certo e NQ -7,9% in 20 sedute: il COT (fase 2) e' coerente, o gli speculatori restano lunghi?
- VXN al 98 percentile e Nvidia dopo le 22:00: la gamma (fase 3) amplifica o smorza, su NQ e su ES (X-Ray)?
- NQ guida, il titolo medio dell'S&P tiene: la fase 4 conferma un ES piu' assorbito (16/11: delta ES positivo dalle 17 alle 21 mentre scendeva)?
- Scala della giornata, circa 570 punti NQZ6 e 108 ESZ6: confrontarla con il range della fase 4 e i livelli di gamma.
