# Fase 4 · Order Flow · NQZ6 ed ESZ6 · 1 dicembre 2026

**Stato**: parziale (mancano gli scalini, la tab 4 delle barre range, il composito Daily di ES, il giro e `in-breve.json`; la cassa di oggi non era aperta)
**Dati**: `dati/` (NQ) e `dati-ES/` (ES): `pannello.json`, `tab-ruoli.json`, `sedute-*.json`, `ore-*.json`, `range-*.json` (vuoti), `scalini-*.json` (vuoti), `quattro-domande-*.json` (errore), `raccolta-nq.log`, `raccolta-es.log`; `cot.json` solo per la data del report. Istante del pannello: 14:18 UTC, **15:18 italiane**, 12 minuti prima della cassa (15:30 italiane). `raccolta.json` non c'e' ancora (sara' scritto dopo). Errori: scalini "server della pagina X-Ray non raggiungibile su 8790" (entrambi i log); `quattro-domande` "server senza /api/quattro-domande"; il pannello di ES dice "nessun livello depositato"; mancano `in-breve.json`, `giro.txt`, `quattro-tab.txt`, `confluenze.json`.

**In una riga**: dopo il crollo di novembre (NQ circa -13%, ES circa -10% dai massimi di cassa dell'11-12/11 ai minimi del 20/11), da mercoledi' 25 il valore sale ogni giorno su entrambi; i prezzi hanno recuperato circa due terzi della discesa e stanno di nuovo nella zona scambiata il 17-18 novembre; l'indicatore misura un mercato senza direzione e lento su tutti e due.

## In Parole Semplici

**Il punto**: in una settimana NQ ed ES hanno recuperato gran parte del crollo di novembre, e oggi stanno esattamente al centro di dove si e' scambiato nell'ultimo mese. Al centro il live legge una bilancia (si va avanti e indietro), e l'indicatore misura proprio questo: mercato fermo e lento. Rispetto a tre mesi NQ resta "a sconto"; per ES lo storico e' troppo corto per dirlo.

**Dal piu' ampio al piu' vicino**

1. **I tre mesi**: NQ e' circa 460 punti sotto la zona dove si e' scambiato il 70% del volume da settembre.
   → E' ancora "a sconto" rispetto al lavoro di tre mesi: in teoria non e' il posto dove si insegue un ribasso.
2. **Il mese**: il crollo e' andato dall'11-12 al 20 novembre; il 25 un secondo minimo poco piu' alto del primo, poi il rimbalzo. Oggi il prezzo e' proprio sul prezzo piu' scambiato delle ultime 20 sedute.
   → Il mercato e' tornato al suo "prezzo giusto" del mese: ne' caro ne' a sconto.
3. **Le settimane**: dal 25/11 la zona di scambio di ogni giorno e' piu' alta della precedente, tre volte di fila (il festivo del 26 pesa poco). NQ l'ha spostata di circa 1.900 punti, ES di circa 160.
   → Il valore sale, non solo il prezzo. NQ ha fatto piu' strada, in giu' e in su.
4. **La notte**: salita fino alle 12 italiane (NQ 27.422, ES 7.408), poi tutti e due sono tornati sul prezzo piu' scambiato della notte. NQ ha restituito il doppio di ES in percentuale.
   → Dalle 12 ES tiene meglio, e il flusso aggressivo della notte e' a favore dei compratori su ES, dei venditori su NQ.
5. **Adesso**: l'indicatore dice "choppy" su entrambi, con pochissimi scambi (NQ al 2° percentile delle ultime 60 barre).
   → Prezzo che va avanti e indietro in un libro sottile: e' una misura, non un'indicazione.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.150-27.190 · ES circa 7.340-7.375 | il prezzo piu' scambiato del mese e della notte | il centro della bilancia: li' si sta adesso |
| NQ circa 27.650 | il bordo basso della zona di tre mesi | sopra, NQ smette di essere "a sconto" |
| ES circa 7.424-7.434 | la zona del lunedi' 16/11, che l'indicatore usa come riferimento | sopra, ES torna dove era prima della seconda gamba del crollo |
| NQ circa 26.944 · ES circa 7.338 | il bordo basso della zona di ieri | sotto, il rialzo del valore da una settimana si interrompe |

**Quanto e' provato**: valori, regime e velocita' sono misurati dall'indicatore e dal collettore; cosa succede ai bordi e' la lettura del live di Fabio, non una regola validata su NQ. Gli scalini oggi non sono stati misurati.

**Le parole**: **valore** = la fascia dove si e' scambiato il 70% del volume; **prezzo piu' scambiato** = il POC; **bordo basso / alto** = VAL / VAH; **a sconto / prezzo giusto** = discount / fair value, sotto il valore o dentro; **cassa** = New York 09:30-16:00 (15:30-22:00 italiane); **choppy** = rotture che rientrano, poca strada netta; **flusso aggressivo** = il delta, chi compra o vende "al mercato".

## I Fatti

**Tab 1, composito** (`tab-ruoli.json` Daily 24 ore, 90 barre dal 28/7; `sedute-*.json` per la sola cassa)

| | NQZ6 | ESZ6 |
|---|---|---|
| tab 1 grezzo VAL-VAH, POC, zona | 27.025-30.280, 29.517,5, **fair value** | **assente** (`composito`: null) |
| tab 1 aggiustato (scarto 299,25 fino all'11/9) | 28.330-31.415, 29.817,5, **discount** | assente |
| cassa "90" (sedute reali) | 27.650-31.616, POC 29.735, **discount** (63, dal 3/9; 6 prima del rollover) | 7.154-7.550,25, POC 7.340, **fair value** (18, dal 5/11) |
| cassa 20 | 26.063-28.184, POC 27.150, **fair value** (dal 3/11) | uguale alla riga sopra (18) |
| nodi della cassa 20 (% del volume) | 27.150 (0,45), 27.270 (0,43), 26.980 (0,39), 27.200 (0,38), 28.310 (0,37) | 7.340 (0,53), 7.354 (0,45), 7.434 (0,34), 7.575 (0,30), 7.541 (0,29) |
| scalini mese, settimana, giorno, ping-pong | **non misurati** (`scalini-*.json` vuoti) | non misurati |
| rendimento da ieri (14:18 UTC) | +105 (+0,388%) da 27.085 | +28,5 (+0,388%) da 7.346,5 |

**Il crollo e il rimbalzo** (cassa, `sedute-*.json`; differenze aritmetiche sui numeri letti)

| | NQZ6 | ESZ6 |
|---|---|---|
| massimo di cassa di partenza | 28.697 (11/11) | 7.674,75 (12/11) |
| minimo del crollo · secondo minimo | 24.976,5 (20/11) · 25.027,5 (25/11, +51) | 6.898 (20/11) · 6.982,5 (25/11, +84,5) |
| discesa | 3.720,5 punti, circa -13% | 776,75 punti, circa -10% |
| recupero al prezzo delle 15:18 · al massimo della notte | 59% (27.190) · 66% (27.421,75) | 61% (7.375) · 66% (7.408) |

**Tab 2, il valore giorno per giorno, settimana per settimana** (cassa, `sedute-*.json`, M1; VAL-VAH · POC · chiude · shift)

| settimana | NQ | ES |
|---|---|---|
| 3-6/11 | 3: 28.296-28.387 · 28.314; 4: 28.558-28.785 · 28.632 su; **5: 26.829-27.361 · 26.900, sotto, giu'** (985.683 lotti); 6: 27.113-27.306, nessuno | 5: 7.388,25-7.537,75 · 7.406, sotto (2,89 milioni); 6: 7.415,75-7.454,5, nessuno |
| 9-13/11 | 9: 27.800-28.095 su; 10: 27.613-27.861 giu'; 11: 28.370-28.695 su; 12: 28.213-28.491 giu'; 13: 27.714-28.022 · 27.803 giu' | 9: 7.541,75-7.600 su; 10: 7.503,5-7.538 giu'; 11: 7.614-7.661 su; 12: 7.603,25-7.649,75 giu'; 13: 7.526-7.575,25 giu' |
| 16-20/11 | 16: 27.240-27.530 · 27.270 giu'; 17: 26.759-27.117 · 26.975 giu'; 18: 27.087-27.281 · 27.190 su; 19: 26.579-27.291 · 26.603; **20: 25.496-26.368 · 25.585, sotto, giu'** (1.064.697) | 16: 7.424,25-7.495 · 7.434 giu'; 17: 7.322,25-7.372,5 · 7.348,5 giu'; 18: 7.333-7.366,5 · 7.340,5; 19: 7.193-7.325 · 7.198,25 giu'; **20: 6.986,25-7.216 · 7.036, sotto, giu'** |
| 23-27/11 | 23: 26.721-26.910 · 26.810 su; 24: 26.131-26.366 · 26.271 giu'; **25: 25.061-25.858 · 25.127, sopra, giu'**; 26 (festivo, 24.925): 26.264-26.309 su; **27: 26.368-26.824 · 26.562, dentro, su** (delta +4.029) | 23: 7.243,75-7.278,5 · 7.272,75 su; 24: 7.181,75-7.228,5 · 7.215 giu'; **25: 7.034-7.213,75 · 7.200, dentro, giu'**; 26 (41.775): 7.243-7.252,5 su; **27: 7.257-7.320,5 · 7.297,75, dentro, su** (delta -8.799) |
| 30/11 | **26.944-27.126 · 27.017, dentro, su, staccato** (delta -4.932, 507.976) | **7.337,75-7.366 · 7.357, dentro, su, staccato** (delta -1.627, 1,18 milioni) |

Ottobre non c'e': `sedute-*.json` ha le ultime 20 sedute (NQ dal 3/11, ES dal 5/11). La tab 2 (`tab-ruoli`, M30) e il pannello danno 30/11 VAL 26.944 e VAH 27.126 come le sedute; il pannello stampa invece "VAL cash ieri" 26.931 e "VAH cash ieri" 27.112 (13-14 punti di scarto): si scrive, non si sceglie.

**Tab 3, seduta** (pannello alle 15:18 italiane; notte da `sedute-*.json`, 18:00 New York-09:30; ore da `ore-*.json`)

| | NQZ6 | ESZ6 |
|---|---|---|
| ultimo | 27.190 | 7.375 |
| regime | **CHOPPY**: 30 barre 14:49-15:18, efficienza 0,15 (netto 65 su strada 443,75), 3 rotture rientrate, copertura si | **CHOPPY**: efficienza 0,17 (netto 12,75 su 73), 3 rotture rientrate, copertura si |
| velocita' (proxy, non la speed of tape) | **morta**: 131 lotti, 2° percentile su 60 barre; chiusa 15:17: 222, 19° | **morta**: 359 lotti, 12°; chiusa 15:17: 556, 59° |
| big trade (10 barre) | 0 da 60+ lotti | 0 da 206+ lotti |
| framing dell'indicatore | DENTRO giovedi' 19/11 26.579-27.286, sopra il POC 26.603; sopra PD 26.944-27.126 e venerdi' 26.368-26.824; SOTTO London 27.211-27.414, POC 27.337 | `tab-ruoli`: **lunedi' 16/11** 7.424,25-7.495 POC 7.434; London 7.370-7.392,25 POC 7.375; il pannello non ha livelli |
| in gioco | min cash ~ VAL Europa 27.187 / 27.181, 9 sopra, arrivato da sopra | non misurato |
| CVD dalla chiusura di ieri | -1.465 (-0,7%) su 213.479; CVD al 15% del range, prezzo al 42% | non misurato |
| veti | 2: libro sottile (nessun big trade e velocita' al 2° percentile); regime choppy | non stampati |
| notte (`sedute`) | 27.036,75-27.421,75; POC 27.188, VAL 27.069, VAH 27.261; delta **-706** su 188.414 | 7.342,25-7.408; POC 7.375, VAL 7.359, VAH 7.386,75; delta **+4.966** su 228.404 |
| notte (pannello) | POC 27.156, VAL 27.077, max 27.317,5; Europa: POC 27.337, VAH 27.414, min 27.044 | assente |
| realizzata 4h / 24h / 48h | 18,6 / 25,5 / 23,6 | 12,4 / 16,6 / 15,4 |

Struttura oraria (ora italiana): NQ sale alle 03-04 (27.098 → 27.317,5), rientra fra 27.040 e 27.207 dalle 05 alle 10, sale alle 11-12 fino a 27.421,75, poi scende alle 14-15 fino a 27.181 (-241 dal massimo, -0,9%). ES: 7.342-7.384 nella notte, 7.351-7.379 dalle 05 alle 10, massimo 7.408 alle 12, poi 7.373,25 (-35, -0,5%). Delta orari delle 11 e 12: NQ +514 e -226, ES +2.351 e +956.

**Tab 4, esecuzione**: `esecuzione` null in `tab-ruoli`, `range-*.json` vuoti. Nessuna misura.

## Cosa Dicono Per NQ

1. **La curva lunga dice ancora discount per NQ**, ma meno: la cassa di 63 sedute ha il VAL a 27.650, 460 punti sopra il prezzo (il 27/11 era 27.802 e 1.178 sopra). Il Daily di 90 barre grezzo dice fair value (VAL 27.025), l'aggiustato discount (VAL 28.330): conta l'aggiustato, perche' il grezzo mescola il contratto di settembre (`profile-framing.md`, "Come si back-adjusta"). Il live: *"we are really low in the curve, so it doesn't make sense to reload other short"* `[5 · 1:01:05]`.
2. **La curva del mese dice fair value su entrambi**, con il prezzo sul picco: NQ 40 punti sopra il POC delle 20 sedute (27.150), ES 35 sopra il suo (7.340). Il 27/11 NQ era discount anche sulle 20 sedute: la finestra ha perso le sedute alte di fine ottobre e il POC e' sceso da 28.314 a 27.150.
3. **Il valore sale da tre sedute utili**: 26, 27, 30/11 shift su e staccati su entrambi (sezione 10: shift = VAL **e** VAH piu' alti). Dal 5/11 al 25/11 NQ aveva nove shift giu' su quindici sedute e mai due shift su di fila: tre di fila e' la prima volta nelle 20 sedute dei dati. **Osservazione**: il 30/11 il valore sale con il delta negativo su entrambi (NQ -4.932, ES -1.627).
4. **I due POC che contano** `[1 · 24:35]`: quello di ieri (NQ 27.017, ES 7.357) e quello della seduta che ha creato il rimbalzo, il 25/11 (NQ 25.127, chiude sopra il suo valore; ES 7.200, chiude dentro). Per il crollo: 5/11 (NQ 26.900, ES 7.406) e 20/11 (NQ 25.585, ES 7.036), entrambe chiuse sotto il valore.
5. **I profili sovrapposti si uniscono** `[1 · 24:02]`: oggi entrambi sono tornati nel blocco del 17-18/11 (NQ 26.759-27.281, ES 7.322,25-7.372,5) e sotto il valore del 16/11 (NQ VAL 27.240, ES VAL 7.424,25). NQ e' nel mezzo del blocco, sul POC del 18/11 (27.190); ES e' sul suo bordo alto (7.372,5), un po' sopra. Dentro un blocco il live legge mean reverting, dal bordo al POC (`profile-framing.md`, passo 5).
6. **Il vuoto del 27/11 e' chiuso**: la fascia 26.368-26.579 di NQ e' stata riempita dal valore del 27/11 (VAL 26.368). Vicino al prezzo non c'e' un vuoto netto su nessuno dei due: le zone di valore si toccano. Su NQ resta una fascia sottile fra il VAH del 16/11 (27.530) e il VAL del 10/11 (27.613), 83 punti, subito sotto il VAL dei tre mesi (27.650).
7. **Il regime lo misura l'indicatore, ed e' choppy su entrambi, con velocita' morta** (il 27/11: choppy con velocita' alta). Su NQ due veti accesi, libro sottile e regime. Il live: *"usually what you see is profit release and then you start like this for hours"* `[4 · 1:05]`. E' la misura prima della cassa: alle 15:30 cambia la popolazione.
8. **Chi guida**: nel prezzo nessuno, oggi: +0,388% su entrambi dalla chiusura di ieri, 66% del crollo recuperato al massimo della notte su entrambi. NQ ha fatto piu' strada in tutte e due le direzioni (-13% contro -10%) e ha spostato di piu' il valore (POC +1.890 contro +157 dal 25/11). Divergono il flusso e la tenuta: notte NQ delta -706, ES +4.966; dal massimo delle 12 NQ restituisce -0,9%, ES -0,5%. **Osservazione** su una mattina, non una misura di forza relativa.
9. **Il CVD di NQ** (-1.465) e' al 15% del suo range con il prezzo al 42%: il flusso aggressivo e' piu' debole del prezzo. Si descrive, non si conclude.
10. **Il framing diverge**: per NQ l'indicatore inquadra giovedi' 19/11 (e il prezzo e' dentro), per ES lunedi' 16/11 (e il prezzo e' sotto). Lo stesso rimbalzo, due riferimenti diversi: per ES la zona del 16/11 e' sopra, per NQ quella del 19/11 e' gia' attraversata.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 27.650 · 27.530-27.613 | VAL della cassa di 63 sedute · fascia sottile fra VAH 16/11 e VAL 10/11 | sopra 27.650, NQ esce dal discount dei tre mesi; la fascia sotto e' di transito |
| NQ 27.414 · 27.337 · 27.421,75 | VAH e POC di London (pannello) · massimo della notte | sopra, NQ esce dalla rotazione di stamattina |
| NQ 27.270 · 27.240 | POC e VAL del 16/11 (nodo 0,43%) | il bordo del blocco sopra |
| NQ 27.190 · 27.188 · 27.150 | POC del 18/11 · POC della notte · POC della cassa 20 | il centro: dove si sta adesso |
| NQ 27.181-27.187 | min cash ~ VAL Europa, "in gioco" | il livello che il pannello misura ora |
| NQ 27.126 · 27.017 · 26.944 | VAH, POC, VAL del 30/11 | sotto 26.944 il rialzo del valore si interrompe |
| NQ 26.975 · 26.810 · 26.603 · 26.562 | POC 17/11, 23/11, 19/11 (framing), 27/11 | la scala sotto |
| NQ 26.063 · 25.585 · 25.127 | VAL della cassa 20 · POC 20/11 e 25/11 (le sedute delle rotture) | il bordo basso del mese e i POC delle rotture |
| ES 7.434 · 7.424,25 · 7.495 | POC, VAL, VAH del 16/11 (framing dell'indicatore) | sopra, ES rientra nel valore di prima della seconda gamba |
| ES 7.408 · 7.392,25 · 7.375 | massimo notte · VAH e POC di London, POC notte | il centro e il tetto di stamattina |
| ES 7.372,5 · 7.366 | VAH del 17/11 · VAH del 30/11 | il bordo alto del blocco 17-18/11 |
| ES 7.357 · 7.340 · 7.337,75 | POC 30/11 · POC della cassa 18 (=18/11) · VAL 30/11 | il centro del mese; sotto 7.337,75 il rialzo del valore si interrompe |
| ES 7.297,75 · 7.272,75 · 7.198-7.215 | POC 27/11, 23/11 · mensola dei POC 19, 24, 25/11 | la scala sotto |
| ES 7.154 · 7.036 | VAL della cassa 18 · POC 20/11 | il bordo basso del mese |
| oggi 15:30 | apertura della cassa | regime e velocita' sono misurati prima: vanno riletti dopo |

## Cosa Non Sappiamo

- **lacuna del collettore: gli scalini** (`scalini-*.json` vuoti: server X-Ray su 8790 non raggiungibile durante la raccolta). Niente scalino di mese, settimana, giorno, niente ping-pong: non si sa se il ping-pong 25.027,5-27.036 del 27/11 e' finito (il prezzo e' sopra 27.036 da ieri, ma la misura e' degli scalini).
- **lacuna del collettore: il valore settimana per settimana da ottobre**. `sedute-*.json` tiene 20 sedute (NQ dal 3/11, ES dal 5/11) e nessun profilo settimanale; ottobre c'e' solo dentro il composito di 63 sedute.
- **lacuna del collettore: la tab 4** (`esecuzione` null, `range-*.json` vuoti): nessun verso, durata o delta delle barre range.
- **lacuna del collettore: il composito Daily di ES** (`composito` null in `tab-ruoli`) e l'archivio di ES dal 5/11: per ES "90" sono 18 sedute, e il discount o fair value a tre mesi non e' misurabile.
- **lacuna del collettore: il pannello di ES** non ha livelli: niente "in gioco", CVD ne' veti su ES.
- **lacuna del collettore: `in-breve.json`, `giro.txt`, `quattro-tab.txt`, `confluenze.json`** assenti; `quattro-domande` senza endpoint. Niente tape, niente struttura sugli ultimi due swing, niente confluenze.
- **lacuna del collettore: i livelli "cash" del pannello prima della cassa**: alle 15:18 italiane il pannello di NQ stampa VAL cash 27.200, POC 27.233, VAH 27.246, min 27.181, max 27.264,25, mentre `oggi_cassa` e' null (la cassa apre alle 15:30). La convenzione della "cash" del pannello non e' nei dati.
- **Due misure della notte**: `sedute` POC 27.188, VAL 27.069; pannello POC 27.156, VAL 27.077, max 27.317,5 (la notte del pannello si ferma prima dell'Europa). London: `tab-ruoli` VAL 27.211, pannello "VAL Europa" 27.187. Per i livelli dal vivo vale il pannello.
- La lettura ai bordi (mean reverting dentro il blocco, vuoto come transito) e' del live, non validata su NQ.

## Per Il Quadro

1. **NQ discount sui tre mesi (VAL 27.650, 460 sopra) ma fair value sul mese su entrambi, prezzo sul POC (27.150; ES 7.340)**: da confrontare con il COT del 24/11 (cassa del 24/11: NQ 26.131-26.366 POC 26.271, ES 7.181,75-7.228,5 POC 7.215; i prezzi sono saliti di circa 900 e 160 punti da allora) e con il regime macro.
2. **Valore in salita da tre sedute su entrambi, con il delta di ieri negativo**: coerente o no con il segno dei market maker e i muri della gamma? Livelli da confrontare: NQ 27.650 / 27.414 / 26.944, ES 7.424-7.434 / 7.408 / 7.337,75, ES in prezzi di ES come X-Ray.
3. **Chi guida**: prezzo pari (+0,388% ciascuno, 66% del crollo recuperato al massimo della notte), flusso divergente (notte NQ -706, ES +4.966) e framing divergente (NQ dentro il 19/11, ES sotto il 16/11): da confrontare con il flusso delle opzioni per gruppo su SPX.
4. **Regime choppy con velocita' morta alle 15:18 su entrambi**, realizzata a 4 ore NQ 18,6 ed ES 12,4: il quadro la confronta con la volatilita' implicita e con il calendario macro, e la rilegge dopo le 15:30.
