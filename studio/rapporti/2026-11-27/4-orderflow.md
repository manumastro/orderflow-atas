# Fase 4 · Order Flow · NQZ6 ed ESZ6 · 27 novembre 2026

**Stato**: parziale (manca la tab 4, cioe' le barre range; manca il giro; la cassa di oggi non era ancora aperta)
**Dati**: `dati/` (NQ) e `dati-ES/` (ES): `in-breve.json`, `pannello.json`, `tab-ruoli.json`, `sedute-*.json`, `ore-*.json`, `range-*.json`, `scalini-*.json`, `quattro-tab.txt`, `quattro-domande-*.json`, `raccolta-nq.log`, `raccolta-es2.log`. Istante del pannello: 14:18 UTC, **15:18 italiane**, 12 minuti prima della cassa (15:30 italiane). Errori della raccolta: ATAS caduto durante la prima raccolta; `scalini-*.json` riscritti alle 15:30 italiane dal server X-Ray tornato su (ultima candela chiusa: 26/11); `giro.txt` vuoto e `quattro-tab.txt` con "nessun bridge su 8787-8796" al momento della lettura; `range-*.json` vuoti; `quattro-domande`: "server senza /api/quattro-domande"; il pannello di ES dice "nessun livello depositato".

**In una riga**: dopo tre settimane di valore in discesa, NQ ed ES hanno recuperato nella notte del venerdi' corto; NQ e' salito di piu' ed e' tornato sul bordo basso del blocco di valore della settimana scorsa, ES sta in mezzo a un'unica grande bilancia; l'indicatore misura un mercato senza direzione su entrambi.

## In Parole Semplici

**Il punto**: la notte ha riportato i prezzi su, NQ quasi il doppio di ES in percentuale. Da stamattina pero' i massimi scendono e l'indicatore dice "choppy" (il prezzo va avanti e indietro senza andare da nessuna parte) su tutti e due. NQ e' appoggiato al bordo basso di una zona dove la settimana scorsa si e' scambiato molto; sotto c'e' una fascia quasi vuota.

**Dal piu' ampio al piu' vicino**

1. **Le settimane**: dal 30 ottobre NQ ha perso circa 2.000 punti; la settimana del 16-20 novembre e' stata un gradino in giu' su tutti e due, e i prezzi di oggi sono sotto la zona scambiata negli ultimi tre mesi.
   → Siamo "a sconto" rispetto a dove il mercato ha lavorato di piu': nel metodo del live non e' il posto dove si insegue un ribasso.
2. **I giorni**: NQ ha due blocchi di valore separati da una fascia vuota di circa 200 punti, e da tre giorni rimbalza fra circa 25.030 e 27.040; ES ha un blocco solo, largo, dal 19 al 26 novembre, e giovedi' ha fatto un gradino in su.
   → NQ si muove a scalini e poi rimbalza fra due muri, ES gira dentro una bilancia: lo stesso movimento, due forme diverse.
3. **La notte**: NQ +403 punti dalla chiusura di giovedi' (+1,5%), ES +59 (+0,8%); il rialzo e' venuto fra le 2 e le 5 italiane.
   → NQ ha guidato la salita della notte.
4. **Adesso**: dalle 7 i massimi scendono su tutti e due; ES e' tornato al minimo della mattina, NQ e' 40 punti sopra il suo.
   → Dopo una salita forte il live si aspetta ore di avanti e indietro, e l'indicatore misura proprio questo.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 26.580-26.600 | il bordo basso e il prezzo piu' scambiato di giovedi' 19, il blocco della settimana scorsa | sotto, comincia la fascia vuota fino a circa 26.370 |
| NQ circa 26.370-26.580 | la fascia vuota fra i due blocchi | la notte l'ha attraversata in un paio d'ore: e' una zona di passaggio |
| NQ circa 27.040 | il muro alto del rimbalzo degli ultimi tre giorni | sopra, il rimbalzo fra i due muri finisce |
| ES circa 7.273-7.325 | il bordo basso della zona di tre settimane e il bordo alto di giovedi' 19 | ES e' in mezzo: dentro, il live legge una bilancia |

**Quando**: 15:30 apertura della cassa · 19:00 chiusura anticipata della borsa di New York (venerdi' dopo il Thanksgiving)
**Cambia idea se**: il regime che misura l'indicatore passa da choppy a direzionale; NQ torna dentro la fascia vuota sotto 26.580, o sopra la zona della notte (circa 26.870).
**Quanto e' provato**: valori, regime e velocita' sono misurati dall'indicatore; cosa succede ai bordi e' la lettura del live di Fabio, non una regola validata su NQ; i gradini su e giu' come previsione sono stati smentiti su NQ 2017-2024.

**Le parole**: **valore** = la fascia dove si e' scambiato il 70% del volume della seduta; **prezzo piu' scambiato** = il POC; **bordo basso / alto** = VAL / VAH; **cassa** = la seduta di New York 09:30-16:00 (15:30-22:00 italiane); **choppy** = rotture che rientrano, poca strada netta; **vuoto** = fascia fra due zone di valore dove si e' scambiato poco; **gradino (scalino)** = una candela con massimo, minimo e chiusura tutti oltre la precedente.

## I Fatti

**Tab 1, composito** (`tab-ruoli.json`, Daily 24 ore, 90 barre dal 26/7; `sedute-*.json` per la sola cassa; `scalini-*.json`)

| | NQZ6 | ESZ6 |
|---|---|---|
| tab 1 grezzo VAL-VAH, POC | 27.110-30.280, 29.517,5 | 7.570-7.840, 7.767,5 |
| tab 1 aggiustato (scarto al rollover) | 26.955-30.315, 29.817,5 (299,25) | 7.610-7.885, 7.762,5 (67,75) |
| cassa, 90 (sedute reali) | 27.802-31.616, POC 29.735 (61, dal 3/9) | 7.273-7.671,25, POC 7.340 (16, dal 5/11) |
| cassa, 20 | 26.890-28.893, POC 28.314 (dal 30/10) | come sopra (16) |
| zona | discount ovunque | discount sul Daily, **fair value** sulla cassa |
| scalino mese (ottobre) | pausa: massimo piu' alto, chiusura sotto: visitato, non accettato; ingloba settembre | pausa: visitato non accettato in alto e in basso; ingloba settembre |
| scalino settimana (16-20/11) | **scalino giu'** | **scalino giu'** |
| scalino giorno (26/11, giorno CME) | pausa: massimo 26.436 sopra 26.350,75, chiusura 26.221,25 sotto: visitato, non accettato | **scalino su** (ultimo il 26/11) |
| insieme · ping-pong | misti · dal 24/11, 3 giornate dopo lo scalino su del 23/11, muri 27.036 e 25.027,5 | misti · niente ping-pong (26/11 e' uno scalino) |
| realizzata 20 giornate | 45,1 | 30,8 |
| rendimento da ieri (14:18 UTC) | +403,25 (+1,538%) da 26.221,25 | +59,5 (+0,822%) da 7.234,5 |

**Tab 2, settimana** (cassa, `sedute-*.json`; shift alla lettera del live)

| giorno | NQ VAL-VAH · POC | chiude · shift | ES VAL-VAH · POC | chiude · shift |
|---|---|---|---|---|
| 17/11 | 26.759-27.117 · 26.975 | dentro · giu' | 7.322,25-7.372,5 · 7.348,5 | dentro · giu' |
| 18/11 | 27.087-27.281 · 27.190 | dentro · su | 7.333-7.366,5 · 7.340,5 | dentro · nessuno |
| 19/11 | 26.579-27.291 · 26.603 | dentro · nessuno | 7.193-7.325 · 7.198,25 | dentro · giu' |
| 20/11 | 25.496-26.368 · 25.585 | sotto · giu' | 6.986,25-7.216 · 7.036 | sotto · giu' |
| 23/11 | 26.721-26.910 · 26.810 | dentro · su | 7.243,75-7.278,5 · 7.272,75 | dentro · su |
| 24/11 | 26.131-26.366 · 26.271 | dentro · giu' | 7.181,75-7.228,5 · 7.215 | dentro · giu' |
| 25/11 | 25.061-25.858 · 25.127 | **sopra** · giu' | 7.034-7.213,75 · 7.200 | dentro · giu' |
| 26/11 | 26.264-26.309 · 26.300 | sotto · su | 7.243-7.252,5 · 7.250 | sotto · su |

Il 26/11 e' il Thanksgiving: 24.925 lotti su NQ e 41.775 su ES, contro 650.000-1.060.000 e 1,2-2,3 milioni delle altre sedute. La tab 2 e' su M30, le sedute su M1: differenze fino a 5 punti (19/11 VAH NQ 27.286 contro 27.291), si scrivono e non si sceglie.

**Tab 3, seduta** (pannello alle 15:18 italiane; notte da `sedute-*.json`, 18:00 New York-09:30)

| | NQZ6 | ESZ6 |
|---|---|---|
| ultimo | 26.624,50 | 7.294,50 |
| regime | **CHOPPY**: 30 barre 14:49-15:18, efficienza 0,22 (netto 75,50 su strada 345,25), 3 rotture rientrate, copertura no | **CHOPPY**: efficienza 0,24 (netto 15,25 su 63,00), 4 rotture rientrate, copertura si |
| velocita' (proxy, non la speed of tape) | alta: 280 lotti, 78° percentile su 60 barre; chiusa 15:17: 273, 75° | alta: 494 lotti, 73°; chiusa 15:17: 756, 88° |
| big trade (10 barre) | 1 da 60+ lotti, netto -105 | 0 da 273+ lotti |
| valore (tab 3 dell'indicatore) | DENTRO giovedi' framing 26.579-27.286, sopra il POC 26.603; sopra PD (26/11) e mercoledi'; SOTTO London 26.634-26.782, POC 26.717 | nessun livello depositato; tab 3 (`tab-ruoli`): framing 7.194-7.324,5 POC 7.197,75; London 7.299-7.327,5 POC 7.300,5 |
| in gioco | min cash ~26.631,25, 6,75 sotto, arrivato da sotto | non misurato |
| CVD da ieri | +1.803 (+1,2%) su 153.363 lotti; CVD al 72% del suo range, prezzo al 62% | non misurato |
| veti | 1: regime choppy | non stampati |
| notte (sedute) | 26.219-26.868,75; POC 26.717, VAL 26.608, VAH 26.825; delta +1.813 su 153.381 | 7.236,5-7.343; POC 7.315, VAL 7.296,25, VAH 7.330; delta +3.241 su 232.481 |
| notte (pannello, livelli dal vivo) | POC 26.850, VAL 26.529, VAH 26.868; Europa 26.655-26.793 | assenti |
| volatilita' realizzata 4h / 24h / 48h | 19,7 / 20,4 / 34,6 | 13,4 / 12,1 / 23,6 |

Struttura oraria (`ore-*.json`, ora italiana): salita fra le 02 e le 05 (NQ 26.280 → 26.733, ES 7.246 → 7.315). Massimi orari poi in discesa: NQ 26.868,75 (07) → 26.864 (10) → 26.793 (11) → 26.787 (12) → 26.745 (14); ES 7.343 (09) → 7.342,5 → 7.336 → 7.334 → 7.320 → 7.305,5 (15). Minimi: NQ 26.583,75 alle 12, ora 26.623; ES 7.294,5 alle 12, ora 7.294.

**Tab 4, esecuzione**: `tab-ruoli.json` "esecuzione": null, `range-*.json` vuoti. Nessuna misura.

## Cosa Dicono Per NQ

1. **Il composito dice discount** su entrambe le finestre di cassa e sul Daily: NQ e' 266 punti sotto il VAL delle 20 sedute e 1.178 sotto quello delle 61. Il live: *"we are really low in the curve, so it doesn't make sense to reload other short"* `[5 · 1:01:05]` (`i-tre-modelli-del-live-q1.md`, sez. 10). ES e' fair value sulla cassa, ma la finestra e' di 16 sedute dal 5/11 e non e' confrontabile con le 61 di NQ; sul Daily di 90 barre ES e' discount come NQ.
2. **Gli scalini**: la settimana 16-20/11 e' uno scalino giu' su entrambi; il mese di ottobre e' una pausa con il massimo visitato e non accettato. Sul giornaliero divergono: il 26/11 di NQ ha visitato 26.436 sopra il massimo del 25/11 ma ha chiuso sotto (non accettato), ed e' in ping-pong da tre giornate fra 25.027,5 e 27.036; ES il 26/11 ha fatto uno scalino su. E' descrizione: come previsione gli scalini sono smentiti su NQ 2017-2024 (`il-bias-del-giorno.md`).
3. **Il valore e' sceso per tre settimane**: dal 13/11 NQ ha sei shift giu' su nove sedute di cassa, ES sette. Le due eccezioni concordano: il 23/11 (shift su, staccato) e il 26/11 (festivo, peso trascurabile).
4. **I profili sovrapposti si uniscono** `[1 · 24:02]`, e qui i due strumenti divergono:
   - **NQ ha due blocchi**: alto 26.579-27.291 (17, 18, 19, 23/11), basso 25.061-26.368 (20, 24, 25, 26/11). Fra il VAH del 20/11 (26.368) e il VAL del 19/11 (26.579) c'e' il **vuoto** di circa 210 punti. La notte l'ha attraversato fra le 02 e le 04, con 9.625 e 14.308 lotti l'ora: transito, come vuole il passo 6 del framing.
   - **ES ha un blocco solo**, 6.986,25-7.325 dal 19 al 26/11, che tocca quello del 17-18/11 a 7.322-7.325. Dentro ci sono tre POC fra 7.198,25 e 7.215 (19, 24, 25/11): **una mensola**, non un livello di una seduta (`profile-framing.md`).
5. **La seduta che ha creato la rottura**: il 25/11 NQ costruisce il valore in basso (POC 25.127) e chiude sopra (26.104,25): il rientro nel blocco alto parte da li'. ES lo stesso giorno costruisce il valore in alto (POC 7.200) e chiude dentro. **Osservazione**: NQ ha fatto piu' strada nel crollo e nel recupero; ES ha tenuto la sua bilancia.
6. **Dove sta nella curva**: NQ e' sul bordo basso del blocco alto (45 punti sopra il VAL 26.579, 21 sopra il POC 26.603), sotto il valore di Londra e della notte, a meta' fra i muri del ping-pong. Il live: il bordo con il valore che si sposta e' il modello momentum, dentro la bilancia il mean reverting; *"consider the value area low like a road"* `[1 · 1:19:30]`. ES e' nella parte alta della sua bilancia (7.294 contro VAH 7.325 del 19/11), sopra il VAL di tre settimane (7.273), sotto il valore della notte (VAL 7.296,25).
7. **Il regime lo misura l'indicatore, ed e' choppy su entrambi**, con velocita' alta (proxy). E' la sequenza che il live si aspetta: *"usually what you see is profit release and then you start like this for hours"* `[4 · 1:05]`. Il veto choppy del pannello di NQ e' acceso.
8. **Chi guida**: NQ nella salita della notte (+1,54% contro +0,82%). Nelle ultime ore scendono insieme, ma ES e' gia' sul minimo delle 12 e NQ no: **osservazione** su un'ora, non una misura di forza relativa.
9. **Il CVD di NQ** (+1.803 dalla chiusura di ieri) e' al 72% del suo range con il prezzo al 62%: il flusso aggressivo non ha seguito la discesa dalle 07. La barra delle 15:18 (delta -68, chiusa nel 12% alto) e il big trade netto -105 dicono il contrario nel minuto. Si descrive, non si conclude.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 27.036 | muro alto del ping-pong giornaliero (`scalini`) | sopra, il ping-pong dal 24/11 finisce |
| NQ 26.868,75 / 26.850 | massimo della notte / POC notte del pannello | sopra, il prezzo esce dalla rotazione della mattina |
| NQ 26.810 · 26.975 · 27.190 | POC del 23/11, 17/11, 18/11 (scala sopra) | i nodi del blocco alto: dentro, il live legge bilancia |
| NQ 26.717 | POC di Londra (tab 3) e della notte (`sedute`) | il centro della rotazione di oggi |
| NQ 26.631,25 | min cash del pannello, "in gioco" | il livello che l'indicatore sta misurando ora |
| NQ 26.579 / 26.603 | VAL e POC di giovedi' 19, framing | bordo del blocco alto: sotto, il vuoto |
| NQ 26.368-26.579 | vuoto fra VAH 20/11 e VAL 19/11 | zona di transito, attraversata in due ore stanotte |
| NQ 26.300 · 26.271 | POC 26/11 (festivo) e 24/11 | i primi nodi del blocco basso |
| NQ 25.127 · 25.027,5 | POC del 25/11, la seduta della rottura; muro basso del ping-pong | il secondo POC che conta nel live `[1 · 24:35]`; sotto, il ping-pong finisce |
| NQ 26.890 · 27.802 | VAL del composito di cassa a 20 e a 61 sedute | il rientro dal discount al fair value |
| ES 7.343 · 7.315 · 7.300,5 | massimo notte, POC notte, POC Londra | sopra, ES esce dalla rotazione |
| ES 7.325 / 7.273 | VAH del 19/11 / VAL del composito di 16 sedute | i bordi fra cui ES sta adesso |
| ES 7.272,75 · 7.250 | POC del 23/11 e del 26/11 | nodi sotto il prezzo |
| ES 7.198-7.215 | mensola dei POC 19, 24, 25/11 | il cuore della bilancia di ES |
| ES 7.340 | POC del composito di cassa, = POC 18/11 | il centro delle tre settimane |
| oggi 15:30 · 19:00 | apertura cassa · chiusura anticipata NYSE (13:00 New York) | seduta corta: il profilo di oggi avra' meno ore; l'orario del CME non e' nei dati |

## Cosa Non Sappiamo

- **lacuna del collettore: la tab 4** (`esecuzione` null, `range-*.json` vuoti): nessun verso, durata o delta delle barre range; il ritmo non e' misurato.
- **lacuna del collettore: il giro** (`giro.txt` vuoto in `dati/` e `dati-ES/` alla lettura, `quattro-tab.txt` senza bridge): niente tape, niente livelli sul chart, niente struttura sugli ultimi due swing. Se il rifacimento l'ha scritto dopo, questo rapporto non l'ha letto.
- **lacuna del collettore: il pannello di ES** non ha livelli depositati: niente valore, "in gioco", CVD ne' veti su ES.
- **lacuna del collettore: la notte ha due misure su NQ**: `sedute` POC 26.717, VAL 26.608, VAH 26.825; pannello POC 26.850, VAL 26.529, VAH 26.868. La convenzione della notte del pannello non e' nei dati; per i livelli dal vivo vale il pannello.
- **lacuna del collettore: l'archivio di ES** parte dal 5/11: il composito "90" ha 16 sedute.
- Gli scalini usano barre giornaliere CME (24 ore): il 26/11 "giorno" comprende la sera del 25, non solo la mezza seduta festiva.
- `quattro-domande`: il server non espone l'endpoint. La cassa di oggi non era aperta: `oggi_cassa` e' null per orario, non per errore.
- Il valore del 26/11 (festivo) entra come "PD CASH" nel pannello con il 3% circa del volume solito: pesa poco.
- La lettura ai bordi (momentum, mean reverting, vuoto come transito) e' del live, non validata su NQ.

## Per Il Quadro

1. **NQ discount su tutte le finestre, ES fair value sulla cassa ma con 16 sedute**; scalino settimanale giu' su entrambi, giornaliero misto (NQ pausa e ping-pong, ES scalino su): va letto con il COT e con la gamma.
2. **Il bordo 26.579-26.603 di NQ, il vuoto 26.368-26.579 e i muri 25.027,5 / 27.036**: da confrontare con i muri della gamma (la GEX viva di NQ in `in-breve` e' del 25/11 alle 11:52 di New York: putWall 25.000/25.500, callWall 28.500; usare quella rifatta) e con le date del COT: VAL 26.759, POC 26.975, VAH 27.117 della cassa del 17/11 (report del 17/11, stesso dato del bridge, non conferme indipendenti).
3. **La mensola di ES 7.198-7.215 e il VAL di tre settimane 7.273**: da confrontare con i livelli X-Ray su SPX convertiti in prezzi di ES (in `in-breve` `in_prezzi_di_es` era null).
4. **Regime choppy misurato su entrambi alle 15:18** e chiusura anticipata alle 19:00: il quadro lo confronta con la volatilita' (realizzata NQ 19,7 a 4 ore, ES 13,4) e con il calendario macro.
