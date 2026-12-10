# Fase 4 · Order Flow · 2026-11-17 · NQZ6 ed ESZ6

**Stato**: parziale (mancano gli scalini e la tab 4 delle barre range; ES senza livelli del pannello)
**Dati**: `dati/` (NQ) e `dati-ES/` (ES): `in-breve.json`, `pannello.json`, `quattro-tab.txt`, `giro.txt`, `sedute-*.json` (solo le sedute del 6 e del 9/11), `ore-ESZ6.json` (solo la volatilita'), `raccolta.json`. Raccolta 15:03-15:04 ora italiana, prima della cassa delle 15:30; pannello alle 15:03 (14:03 UTC), giro alle 15:04. Errori della raccolta: `scalini` per NQ ed ES (server della pagina X-Ray su 127.0.0.1:8790 non raggiungibile). `range-*.json` vuoti: tab 4 non registrata nel bridge.

**In una riga**: NQ ed ES hanno spostato il valore in basso per tre sedute di fila, oggi stanno dentro il valore di ieri, in fondo ai compositi, e l'indicatore misura un mercato che va avanti e indietro senza direzione.

## In Parole Semplici

**Il punto**: tutti e due i mercati sono scesi per tre giorni e adesso si sono fermati dentro la zona dove si e' scambiato di piu' ieri. Stamattina vanno avanti e indietro senza direzione, e NQ ha recuperato un po' mentre ES no.

**Dal piu' ampio al piu' vicino**

1. **I mesi**: il prezzo sta sotto la zona dove si e' scambiato di piu' negli ultimi tre mesi, per NQ e per ES.
   → siamo "a sconto" rispetto alla storia recente: in basso nella curva, non in alto.
2. **La settimana**: da mercoledi' 11 la zona del valore e' scesa tre volte di fila, due volte con un salto.
   → il valore si sta costruendo piu' in basso; NQ e' sceso di piu' (circa 4%) di ES (circa 3%).
3. **La notte**: entrambi hanno bucato il fondo della zona di ieri verso le 10 e sono rientrati.
   → la rottura in basso non ha tenuto; NQ ora e' sopra la chiusura di ieri, ES appena sotto.
4. **Adesso**: l'indicatore dice "choppy" su tutti e due: molta strada, quasi nessun progresso.
   → il prezzo rimbalza da un lato all'altro; nessuno sta spingendo con forza prima della cassa.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.530 · ES circa 7.495 | il tetto della zona di ieri | sopra si apre un tratto quasi vuoto, fino a NQ 27.714 · ES 7.526 |
| NQ circa 27.240 · ES circa 7.424 | il fondo della zona di ieri | gia' bucato e ripreso stanotte; una seconda uscita direbbe se tiene |
| NQ circa 27.800 · ES circa 7.541 | il prezzo piu' scambiato del giorno della rottura (venerdi' 13) | e' il primo livello di ritorno se il tratto vuoto si attraversa |

**Quando**: 15:30 apre la cassa di New York · dopo le 22:00 trimestrale Nvidia · 18/11 20:00 verbali della Fed
**Quanto e' provato**: le zone e il regime sono misurati dall'indicatore e dal collettore; che un bordo tenga o un vuoto si attraversi e' la lettura del corso di Fabio, non una regola provata su NQ.

**Le parole**: **zona del valore** = la fascia dove si e' fatto il 70% degli scambi della seduta; **POC** = il prezzo piu' scambiato; **cassa** = la seduta ufficiale di New York, 15:30-22:00 italiane; **choppy** = mercato che va su e giu' senza costruire una direzione; **delta** = acquisti aggressivi meno vendite aggressive.

## I Fatti

**Tab 1, il composito** (fonte `in-breve.json` -> `orderflow`; continuo Daily di 24 ore, e sola cassa)

| | NQZ6 | ESZ6 |
|---|---|---|
| prezzo alle 15:03 | 27.384 | 7.430 |
| composito Daily 90 barre dal 14/7, grezzo | valore 27.965-30.260, POC 29.517,5 | valore 7.575-7.815, POC 7.767,5 |
| aggiustato al rollover (scarto dell'indicatore) | +299,25: 27.905-30.260, POC 29.817,5 | +67,75: 7.640-7.870, POC 7.762,5 |
| composito di sola cassa "90" (sedute vere) | 53 sedute dal 3/9: 28.712-31.616, POC 29.735 | 32 sedute dal 2/10: 7.610-7.869, POC 7.754 |
| composito di cassa 20 sedute dal 20/10 | 26.719-29.219, POC 28.314 | 7.572,5-7.807,25, POC 7.754 |
| zona: 20 sedute / 90 | fair value / discount | discount / discount |
| nel range delle ultime 20 sedute (`giro.txt`) | al 27% (26.366,5-30.178) | al 22% (7.322,25-7.819,5) |

**Tab 2, la settimana** (fonte `sedute-*.json`, sola cassa 15:30-22:00 italiane, shift alla lettera del live)

| seduta | NQ valore · POC · delta · shift | ES valore · POC · delta · shift |
|---|---|---|
| ven 6/11 | 27.113-27.306 · 27.175 · -4.837 · nessuno | 7.415,75-7.454,5 · 7.426 · +17.790 · - |
| lun 9/11 | 27.800-28.095 · 27.940 · -1.302 · su, staccato | 7.541,75-7.600 · 7.569,5 · -15.579 · su, staccato |
| mar 10/11 | 27.613-27.861 · 27.800 · -3.379 · giu' | 7.503,5-7.538 · 7.518 · +8.983 · giu', staccato |
| mer 11/11 | 28.370-28.695 · 28.526 · -6.961 · su, staccato | 7.614-7.661 · 7.648,25 · -7.482 · su, staccato |
| gio 12/11 | 28.213-28.491 · 28.350 · -3.689 · giu' | 7.603,25-7.649,75 · 7.615,5 · +16.346 · giu' |
| ven 13/11 | 27.714-28.022 · 27.803 · +987 · giu', staccato; chiude sopra | 7.526-7.575,75 · 7.541,25 · +9.689 · giu', staccato; chiude sopra |
| lun 16/11 | 27.240-27.530 · 27.270 · -6.817 · giu', staccato; chiude dentro | 7.424,25-7.494,75 · 7.434 · +7.374 · giu', staccato; chiude dentro |

Profilo di lunedi' 16 (fasce da 10 sopra il 2%): NQ ha due rilievi, 27.420-27.440 (4,3%) e 27.270-27.280 (3,9%), e due fasce sotto il 2% a 27.450-27.490 e 27.310-27.350. ES ha due rilievi, 7.480-7.500 (11,7%) e 7.430-7.440 (18,6%), con una sella a 7.460-7.470 (3,8%).

**Tab 3, la notte e il pannello** (`in-breve.json` `oggi_notte`, dalle 00:00 alle 15:30 italiane; `pannello.json` 15:03; `giro.txt` 15:04)

| | NQZ6 | ESZ6 |
|---|---|---|
| notte: apertura -> ultimo | 27.314,75 -> 27.384 | 7.442,25 -> 7.430 |
| notte: estremi, valore, POC | 27.085-27.498 · 27.277-27.430 · 27.375 | 7.395,25-7.456,75 · 7.423,25-7.451,25 · 7.439 |
| notte: volume, delta | 175.286 · -778 | 276.982 · +1.620 |
| dalla chiusura di ieri | +92,5 punti (+0,34%) | -11,75 punti (-0,16%) |
| regime (indicatore) | CHOPPY: 30 barre 14:34-15:03, efficienza 0,07 (34,5 netti su 485,75 di strada), 6 rotture rientrate | CHOPPY: 30 barre 14:34-15:03, efficienza 0,02 (1,5 su 81,25), 5 rotture rientrate |
| velocita' (proxy, non la speed of tape) | barra in formazione 50 lotti, 0° percentile; chiusa 15:02 561 lotti, 88° pct su 60 barre | in formazione 119 lotti, 0° pct; chiusa 15:02 710 lotti, 73° pct |
| grandi lotti in 10 barre | 2 da 60+ lotti, netto -4 | 0 da 243+ |
| CVD (delta cumulato) dalla chiusura di ieri | -1.393 (-0,7%) su 192.475 lotti; CVD al 23% del suo range, prezzo al 72% | non nel pannello |
| valore (pannello) | dentro London 27.239-27.461 POC 27.393, sotto il POC; dentro ieri 27.240-27.530; sotto venerdi' 27.714-28.022 | "nessun livello depositato" |
| in gioco | mensola 5 minimi + VAH notte 27.396-27.401, 12 sotto, arrivato da sotto | - |
| veti | 1: regime choppy | non nel pannello |
| volatilita' realizzata 4h / 24h / 48h (5 min, annua) | 23,9 / 27,5 / 27,9 | 13,3 / 16,5 / 16,2 |

Struttura oraria (`giro.txt`, H1, 72 ore): su entrambi gli ultimi due swing hanno **massimi e minimi decrescenti**. NQ: massimi 27.498 (04h) e 27.467,75 (12h), minimo 27.085 (10h). ES: massimi 7.456,75 (02h) e 7.456 (13h), minimo 7.395,25 (10h). Ultime tre ore di delta: NQ -101, -129, -39; ES -1.247, -1.723, -203.

**Tab 4, l'esecuzione**: barre range assenti. Il tape M1 del giro (barre chiuse, 15:04) e' il sostituto piu' vicino, non la stessa misura: NQ delta 15 min +141, 30 min +165, 60 min -148, range 60 min 27.319-27.432,25; ES delta 15 min -1, 30 min -552, 60 min -1.588, range 60 min 7.421,25-7.442.

## Cosa Dicono Per NQ (ed ES)

1. **Il composito** (passo 5 di `profile-framing.md`; sezione 10 di `i-tre-modelli-del-live-q1.md`: solo cassa, premium e discount): entrambi stanno **in basso nella curva** a tre mesi. Sul composito di 20 sedute NQ e' ancora fair value perche' la sua fascia (26.719-29.219) contiene il minimo di fine ottobre; ES e' gia' sotto anche quella. Il live: *"we are really low in the curve"* `[5 · 1:01:05]` e' una descrizione di posizione, non un invito.
2. **La settimana** (passo 2): tre shift giu' consecutivi (12, 13, 16/11) su entrambi, gli ultimi due staccati. Il valore si sta costruendo piu' in basso. **Le sedute della rottura** (passo 4) sono due: venerdi' 13, che ha lasciato il blocco dell'11-12, e lunedi' 16, che ha lasciato venerdi'. I loro POC (NQ 27.803 e 27.270; ES 7.541,25 e 7.434) sono i due POC che il live tiene `[1 · 24:35]`.
3. **I profili si uniscono** (passo 3): il valore di lunedi' si sovrappone a quello di venerdi' 6 su entrambi (NQ 27.113-27.530, ES 7.415,75-7.494,75). Il blocco unito e' quello che conta: il prezzo e' tornato dove era undici giorni fa. Sopra, fra il VAH di lunedi' e il VAL di venerdi' 13, c'e' **il vuoto**: NQ 27.530-27.714 (184 punti), ES 7.494,75-7.526 (31,25). Il live: *"it's the first level that the market will aggressively want to rebalance"*.
4. **La notte e il VAL** (sezione 10: *"il VAL e' una strada"*): alle 10 italiane entrambi sono usciti sotto il VAL di lunedi' (NQ a 27.085, ES a 7.395,25) e sono rientrati. Una rottura rientrata, alla stessa ora sui due strumenti. **Osservazione**: e' il comportamento che l'indicatore conta come "rotture rientrate".
5. **Il regime** (sezione 7): l'indicatore dichiara CHOPPY su tutti e due, con la finestra 14:34-15:03. Non lo ricostruisco. La velocita' "morta" e' quella della barra appena aperta (50 e 119 lotti); la barra chiusa delle 15:02 e' all'88° (NQ) e al 73° percentile (ES). **Osservazione**: il proxy della barra in formazione nei primi secondi non dice il ritmo.
6. **Il delta, dove divergono**: su NQ il delta e' negativo in quattro sedute su cinque e il CVD di oggi e' al 23% del suo range mentre il prezzo e' al 72%: il prezzo e' salito senza acquisti aggressivi netti. Su ES e' il contrario: delta positivo in quattro sedute su cinque mentre il valore scendeva, e notte con delta +1.620 e prezzo in calo. **Osservazione**, nel linguaggio di `profile-framing.md`: su ES i compratori aggressivi non hanno ottenuto il prezzo; su NQ il rimbalzo della notte non e' stato comprato in aggressione.
7. **Chi guida**: nella discesa NQ, che ha spostato il POC di 1.256 punti dall'11/11 (circa 4,4%) contro i 214,25 di ES (circa 2,8%) (differenze lette sui POC di `sedute-*.json`), e ha la volatilita' realizzata quasi doppia. Nella notte di oggi divergono: NQ +0,34%, ES -0,16%. Adesso nessuno dei due guida: il regime e' lo stesso, choppy, su entrambi.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.526 · ES 7.648,25 | POC 11/11, cima della settimana | posizionamento: dove il valore della settimana era piu' alto |
| NQ 27.940 · ES 7.569,5 | POC 9/11 | gradino della scala dei POC sopra il vuoto |
| NQ 27.800-27.803 · ES 7.541,25 | POC 13/11 (seduta della rottura); NQ anche POC 10/11: mensola di due sedute | primo livello di ritorno se il vuoto si attraversa |
| NQ 27.714 · ES 7.526 | VAL 13/11, tetto del vuoto | fine del tratto senza attrito |
| NQ 27.530 · ES 7.494,75 | VAH 16/11, fondo del vuoto | permesso: sopra, il prezzo esce dal valore di ieri verso il vuoto |
| NQ 27.396-27.430 · ES 7.451,25 | VAH notte (pannello 27.401, sedute 27.430) e mensola europea | il livello in gioco del pannello NQ |
| NQ 27.270 · ES 7.434 | POC 16/11 (seduta dell'ultima rottura) | il centro del valore di ieri: in bilancia il prezzo ci torna |
| NQ 27.240 · ES 7.424,25 | VAL 16/11 | invalidazione della bilancia: gia' rotto e ripreso alle 10 |
| NQ 27.113 · ES 7.415,75 | VAL 6/11, fondo del blocco unito | sotto, il prezzo esce dal blocco 6/11+16/11 |
| NQ 27.085 · ES 7.395,25 | minimi della notte (10 italiane) | estremo della rottura rientrata |
| muri del ping-pong | scalini | **non disponibili**: lacuna, sotto |
| 17/11 15:30 | apertura della cassa | il valore di oggi comincia a esistere; regime da rileggere |
| 17/11 dopo le 22:00 | trimestrale Nvidia (`giro.txt`, calendario) | dopo la cassa: entra nella notte di domani |
| 18/11 20:00 | verbali del FOMC | dentro la cassa di domani |

## Cosa Non Sappiamo

- **lacuna del collettore: gli scalini** di mese, settimana e giorno, per NQ ed ES (server 8790 non raggiungibile alle 15:03). Mancano accettato/visitato, la durata del ping-pong e i suoi due muri.
- **lacuna del collettore: la tab 4 (Range) non e' registrata nel bridge**: `range-*.json` vuoti, nessuna durata, verso o delta delle barre range, nessun percentile per dire "veloce" o "lenta". Uso il tape M1, dichiarato.
- **lacuna del collettore: il pannello di ES** non ha livelli depositati ("0 livelli da 0 regole"): mancano per ES il valore, il CVD, il livello in gioco e i veti. Il regime e la velocita' ci sono.
- **lacuna del collettore: il pannello di NQ si contraddice**. Le righe dicono ieri 27.240-27.530, POC 27.270 (come `sedute-NQZ6.json`); i livelli depositati dicono "VAL cash ieri" 27.338, "VAH cash ieri" 27.592, e il giro "POC cash ieri" 27.422. La notte: POC 27.375 e VAH 27.430 in `sedute`, 27.300 e 27.401 nel pannello. Londra: 27.239-27.461 POC 27.393 nelle righe, 27.216-27.462 POC 27.409 nei livelli. La convenzione dei livelli depositati non e' scritta nei dati; per le sedute chiuse uso `sedute`, e la differenza resta aperta. Anche "max cash" 27.424 e "min cash" 27.319, depositati prima della cassa, non dicono cosa misurano.
- **I compositi di cassa "90" non hanno 90 sedute**: 53 per NQ (6 prima del rollover; il file non dice se aggiustate), 32 per ES. Il composito Daily NQ ha VAL 27.965 in `in-breve` e 27.960 in `quattro-tab.txt`.
- La lettura "rottura rientrata", "vuoto" e "seduta della rottura" viene dal live, non da un test: nessuno studio la prova su NQ o ES.

## Per Il Quadro

1. **Il vuoto NQ 27.530-27.714 e la gamma**: lo zero gamma 0DTE A e' a 27.535 (`confluenze.json`), sul fondo del vuoto, e la call wall 0DTE a 27.600 sta dentro il vuoto. Coincidenza di prezzo, fonti diverse (`stesso_dato` falso). ES: X-Ray e' fermo da 1.253 minuti, il picco negativo SPX 7.423 vicino al VAL 7.424,25 e' in prezzi SPX e vecchio.
2. **La mensola NQ 27.800 ed ES 7.518-7.541 e il COT**: il POC di cassa del report del 10/11 e' 27.800 su NQ (stesso dato del POC 10/11) e 7.518 su ES. Coerente con il segno dell'ultima variazione dei Non-Commercial?
3. **La divergenza del delta**: NQ con delta negativo nel rimbalzo, ES con delta positivo nella discesa. Va confrontata con il posizionamento del COT e con il flusso X-Ray, se aggiornato.
4. **Il regime choppy prima della cassa, con Nvidia stasera** e VXN ricostruito 30,9 contro VIX 21,2 (fase 3, dati del 16/11): la volatilita' realizzata di NQ (27,5 a 24 ore) e' quasi doppia di ES (16,5). Coerente con la macro?
