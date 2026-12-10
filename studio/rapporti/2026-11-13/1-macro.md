# Fase 1 · La Macro · 13 novembre 2026 (NQZ6 ed ESZ6)

**Stato**: parziale (manca il PPI core di ottobre: non in FRED, non nelle notizie, non trovato in due ricerche web)
**Dati**: `macro.json`, `ore-NQZ6.json`, `ore-ESZ6.json`, `raccolta.json` di `dati/` e `dati-ES/`: raccolta 15:01 del 13/11,
nessun errore. Freschezza: future, VIX, 10 anni, ZQ di oggi (14:45-14:51); VXN, VIX9D, VIX3M ed ETF al 12/11 22:15;
curva Treasury al 12/11; FRED giornalieri al 10-11/11, PPI fermo a settembre; Fear & Greed e Polymarket di oggi.

**In una riga**: tassi alti (10 anni sopra il 5%) con un rialzo della Fed a dicembre dato quasi per certo, volatilita'
del Nasdaq ancora alta ma in calo con struttura normale, dollaro al massimo di un anno, credito debole: un contesto teso,
in cui la tecnologia ha rimbalzato in settimana ma oggi resta indietro all'S&P per il caso Nvidia.

## In Parole Semplici

**Il punto**: il denaro costa caro e la Fed si prepara ad alzare ancora i tassi il 9 dicembre. L'inflazione dei
produttori di oggi e' uscita un po' sotto l'attesa, ma su un anno e' la piu' alta da quasi quattro anni. Il Nasdaq ha
recuperato in settimana, oggi e' piu' debole dell'S&P per Nvidia.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: il 10 anni USA e' al 5,13%, piu' alto del 93% dei giorni dell'ultimo anno; la Fed e' data in rialzo.
   → I soldi a prestito costano molto: e' un freno per i titoli che valgono per gli utili futuri, cioe' la tecnologia.
2. **La paura**: il VIX (la paura attesa sull'S&P) e' a 17,8 e scende; il VXN (la stessa misura sul Nasdaq) e' a 28,5.
   → La paura sul Nasdaq e' molto piu' alta che sull'S&P: NQ si muove circa il doppio di ES.
3. **Le altre piazze**: dollaro al massimo di un anno, oro al minimo di un anno, obbligazioni rischiose vicino ai minimi.
   → Un mondo in cui i rendimenti alti attirano i soldi verso il dollaro e li tolgono a oro e credito.
4. **Chi guida**: in cinque giorni NQ +4,9% contro ES +3,3%; in venti giorni NQ -3,3% contro ES -0,8%.
   → Il rimbalzo della settimana l'ha guidato la tecnologia; sul mese e oggi e' piu' forte l'S&P.
5. **Oggi**: alle 14:30 il PPI (i prezzi all'ingrosso) e' uscito a +0,3% sul mese contro +0,4% atteso.
   → Nell'ora del dato NQ e' salito fino a circa 195 punti e ne ha restituiti quasi tutti; ES ha fatto lo stesso in piccolo.

**Quando**: oggi 21:30 i dati sulle posizioni dei grandi operatori (COT) · lunedi' 17/11 dopo le 22:00 i conti di
Nvidia · 9/12 alle 20:00 la decisione della Fed.
**Quanto e' provato**: i numeri sono misurati alle fonti dette sotto. Che i tassi alti pesino di piu' sul Nasdaq e' una
relazione nota ma qui non misurata; nessuno studio del repository la prova su NQ o ES.

**Le parole**: **10 anni** = il rendimento del titolo di Stato USA a dieci anni; **VIX / VXN** = quanto le opzioni
prezzano che S&P e Nasdaq si muoveranno nei prossimi 30 giorni; **PPI** = l'indice dei prezzi alla produzione;
**Fed** = la banca centrale USA; **pb** = punti base, centesimi di punto percentuale.

## I Fatti

**Tassi** (Treasury, curva par del 12/11; 20 sedute fa = 14/10)

| scadenza | 12/11 | 10/11 | 14/10 | in 20 sedute |
|---|---|---|---|---|
| 3 mesi | 4,32 | 4,30 | 4,28 | +4 pb |
| 2 anni | 4,86 | 4,73 | 4,82 | +4 pb |
| 10 anni | 5,10 | 4,98 | 5,19 | -9 pb |
| 30 anni | 5,43 | 5,35 | 5,52 | -9 pb |
| 10A-2A | +0,24 | +0,25 | +0,37 | -13 pb (si appiattisce) |
| 10A-3M | +0,78 | +0,68 | +0,91 | -13 pb |

- 10/11 -> 12/11 (l'11 obbligazioni chiuse), dopo il CPI: 2 anni +13 pb, 10 anni +12 pb. 10 anni adesso 5,131% (Yahoo
  ^TNX, 14:45) contro 5,103% della chiusura prima: +2,8 pb dopo il PPI; percentile a un anno 92,9.
- Fed funds effettivo 3,88% (FRED, 11/11), forchetta 3,75-4,00%. Breakeven 10 anni 2,24% (percentile a due anni 11,4).
- **FOMC 9/12**: Polymarket +25 pb 91,5%, +50 pb 6,0%, fermi 2,7%. Future ZQ del CBOT (14:50): variazione attesa
  +34,4 pb, cioe' 1,38 passi da 25 pb (FedWatch vale per un passo: sopra il 100% = un passo pieno e parte di un secondo).
  Polymarket: nessun taglio nel 2026 98,2%; primo taglio a luglio 2027 46,5%.

**Volatilita'** (Yahoo)

| indice | ultimo | quando | percentile 1 anno | 5 giorni |
|---|---|---|---|---|
| VIX | 17,80 (prima 18,70) | oggi 14:46 | 59,1 | -30,6% |
| VIX9D | 17,51 | 12/11 22:15 | 68,5 | -46,4% |
| VIX3M | 20,06 | 12/11 22:15 | 53,8 | -21,5% |
| VXN | 28,55 (prima 26,74) | 12/11 22:15 | 86,5 | -25,4% |

- Struttura alla chiusura del 12/11: VIX9D 17,51 < VIX 18,70 < VIX3M 20,06: **contango** (la paura vicina costa meno di
  quella lontana; struttura normale, non invertita).
- Realizzata dal bridge (5 minuti, x 276 x 252), 4/24/48 ore: NQZ6 18,0/26,7/25,6%; ESZ6 10,9/14,2/13,6%. Yahoo 20 sedute: NQ=F 33,7%, ES=F 21,4%.

**Dollaro, materie prime, credito** (Yahoo; FRED per lo spread)

| | ultimo | 5 giorni | 20 giorni | percentile 1 anno |
|---|---|---|---|---|
| dollaro DXY | 103,23 (oggi) | +0,91% | +1,36% | 100 (massimo) |
| WTI | 89,17 (oggi) | -1,83% | -12,07% | 57,5 |
| oro | 3.878,7 (oggi) | -4,81% | -7,23% | 0,4 (minimo) |
| HYG | 76,98 (12/11) | -0,39% | -0,19% | 2,8 |
| TLT | 79,72 (12/11) | -2,70% | -0,31% | 6,4 |

Spread high yield 3,30 punti (11/11, percentile a due anni 90,6, -4 pb); stress St. Louis -0,49 (6/11).

**Chi guida** (Yahoo; ETF e titoli alla chiusura del 12/11, future alle 14:51 di oggi)

| | 1 giorno | 5 giorni | 20 giorni | percentile 1 anno |
|---|---|---|---|---|
| NQ=F 28.423,5 | +0,14% | +4,94% | -3,29% | 52,4 |
| ES=F 7.644,75 | +0,39% | +3,28% | -0,77% | 77,8 |
| RSP (S&P equipesato) | -0,87% | +1,78% | +2,66% | 94,0 |
| SMH (chip) | -1,03% | +12,06% | -10,22% | 46,2 |
| NVDA | -4,34% | -8,49% | -23,50% | 0,4 |

- RSP meno SPY: -0,52% a 1 giorno, -1,51% a 5, +4,56% a 20: sul mese il titolo medio batte i grandi, in settimana no.
- Settori S&P (12/11): 1 su 11 sale (XLE +1,51%), peggiore XLB -1,28%; a 5 giorni 10 su 11 (migliore XLK +7,0%); a 20
  giorni 8 su 11, peggiore XLK -8,15%. XLV, XLP, XLF fra il 97 e il 99 percentile a un anno.
- Otto grandi (12/11): AVGO +5,54%, GOOGL +1,79%, TSLA +1,69%, AMZN +0,48%, MSFT +0,36%, AAPL -0,21%, META -0,82%, NVDA -4,34%.
- Trimestrali: NVDA 17/11 dopo la chiusura (EPS atteso 2,49 $); HD 17/11 e WMT 19/11 prima dell'apertura (Nasdaq API).

**Sentiment**: Fear & Greed CNN 40,5, "paura"; una settimana fa 24,4 (paura estrema), un mese fa 45,6.

**Il calendario** (Forex Factory; orari italiani; esiti da FRED salvo nota)

| quando | evento | attesa | uscito | NQZ6 nell'ora | ESZ6 nell'ora |
|---|---|---|---|---|---|
| 12/11 14:30 | sussidi di disoccupazione | 194 mila | 200 mila (FRED) | 28.182 -> min 28.013,75 -> 28.126 | 7.606,5 -> min 7.572 -> 7.595, delta -4.565 |
| 13/11 14:30 | PPI m/m | 0,4% | 0,3%, 6,5% a/a (CNBC 15:00) | 28.388,75 -> max 28.583,75 -> 28.416,75 | 7.633,25 -> max 7.669,25 -> 7.646, delta +1.368 |
| 13/11 14:30 | PPI core m/m | 0,3% | non trovato | stessa ora | stessa ora |

**Le notizie** (ora italiana; movimento orario dal bridge)

| ora | notizia | NQZ6 | ESZ6 |
|---|---|---|---|
| 12/11, giornata | Jensen Huang lascia la guida di Nvidia (CNBC) | ore 15-22 da 28.124,5 a 28.401,5 | da 7.595 a 7.621,75 |
| 12/11 22:03 · 13/11 02:35 | Daly: "tempo per calibrare i rialzi"; Williams: "lavoro da fare" sull'inflazione (Reuters) | ora 22 +14 | ora 22 +5 |
| 13/11 00:00-01:19 | i future recuperano dopo la chiusura in calo (Yahoo) | ora 00 da 28.399 a 28.544, delta +762 | da 7.620 a 7.642, delta +1.232 |
| 13/11 09:43 | i Treasury salgono di rendimento sulle scommesse di rialzo Fed (CNBC) | ora 09 da 28.336 a 28.264 | da 7.613 a 7.603 |
| 13/11 10:54-13:50 | "Nasdaq futures subdued as Nvidia upheaval roils AI trade" (Reuters, Yahoo) | ore 10-12 da 28.263 a 28.445: la notizia non ha un movimento proprio | da 7.603 a 7.635 |

Le altre (Microsoft Outlook, Cuba, criptovalute, calendario Fed 2027) non hanno un movimento orario proprio: rumore.

## Cosa Dicono Per NQ (ed ES)

- **Il regime e' di tassi in salita guidati dalla Fed, non dalla crescita attesa.** Il 2 anni sale (+13 pb in due
  sedute) e la curva si appiattisce (10A-2A da 37 a 24 pb in 20 sedute); il breakeven resta basso (percentile 11):
  la salita e' nei tassi attesi della Fed, non nell'inflazione attesa a lungo. **Osservazione** sui numeri di oggi.
- **Il mercato prezza piu' di un rialzo**: ZQ +34 pb a dicembre contro Polymarket al 6% per +50 pb; le due fonti
  divergono sul secondo passo (il ZQ include anche un premio a termine). Il PPI sotto l'attesa non ha abbassato i
  rendimenti (10 anni +2,8 pb dopo il dato).
- **NQ ed ES: dove concordano.** Nell'ora del PPI entrambi salgono e restituiscono (NQ circa 195 punti di massimo, ES
  36), stesso verso; nell'ora dei sussidi del 12/11 entrambi scendono e recuperano dalle 15. La reazione ai dati e'
  comune: e' il tasso, non il settore. **Osservazione** su due eventi, barre orarie.
- **Dove divergono, e chi guida.** In settimana NQ (+4,9% contro +3,3%, SMH +12%); sul mese e oggi ES (dalle 22:00 del
  12/11 alle 15:01: NQZ6 +16,5 punti, +0,06%; ESZ6 +23,25, +0,31%). Il nome e' Nvidia, al minimo di un anno, circa 9% del
  Nasdaq-100. Sul mese RSP-SPY +4,56% e difensivi ai massimi: partecipazione larga ma non tecnologica.
- **L'implicita sta sopra la realizzata per entrambi** (VXN 28,5 contro 26,7% di NQZ6 a 24 ore; VIX 17,8 contro 14,2%
  di ESZ6), in contango: un premio di paura che scende da una settimana. VXN/VIX circa 1,5 e realizzata di NQ circa il
  doppio di ES: lo stesso evento muove NQ di piu' in percentuale.
- **Dollaro al massimo, oro al minimo, HYG e TLT vicino ai minimi**, ma credito non in stress (spread 3,30, stress St. Louis negativo).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQZ6 28.583,75 · ESZ6 7.669,25 | massimo dell'ora del PPI (bridge) | dice fin dove il mercato ha esteso la lettura del dato; sopra, il movimento va oltre il dato |
| NQZ6 28.013,75 · ESZ6 7.572 | minimo dell'ora dei sussidi, 12/11 (bridge) | il punto basso della reazione ai dati della settimana; sotto, la lettura del dato e' cambiata |
| 10 anni 5,31% | massimo a un anno (Yahoo ^TNX) | un nuovo massimo sposterebbe il regime dei tassi oltre quello dell'anno |
| 13/11 21:30 | COT | per la fase 2 |
| 17/11 dopo le 22:00 | trimestrale NVDA, la prima dopo l'uscita di Huang | evento proprio di NQ piu' che di ES |
| 9/12 20:00 | decisione FOMC | il rialzo e' prezzato al 91,5% (Polymarket) |

## Cosa Non Sappiamo

- Il **PPI core** di ottobre: FRED non ha ancora ottobre, la notizia CNBC non lo riporta, due ricerche web non lo trovano.
  Anche il dato principale (0,3%, 6,5% a/a) e' da fonte secondaria (CNBC), non da BLS.
- Barre **orarie**: il massimo dell'ora 14 puo' essere prima o dopo le 14:30. `lacuna del collettore: barre a 1 o 5
  minuti intorno all'ora di un dato macro`.
- `lacuna del collettore: ampiezza Nasdaq-100 "Nov 12" con NVDA +2,08%, Yahoo 12/11 -4,34%`: data incerta, non usata.
- `lacuna del collettore: VXN, VIX9D e VIX3M fermi alla chiusura del 12/11` (la struttura di oggi non e' misurata);
  `2YY=F fermo al 13/10`; `calendario della settimana prossima assente (404 Forex Factory)`.
- L'ora dell'uscita di Huang non e' nei dati: il movimento del 12/11 non si lega a un minuto.

## Per Il Quadro

- Tassi guidati dalla Fed (2 anni +13 pb in due sedute, rialzo al 91,5%), VXN al percentile 86: coerente con fasi 2 e 3?
- NQ guida in settimana, ES sul mese e oggi: la fase 4 vede la stessa divergenza (delta ora PPI ESZ6 +1.368, NQZ6 +188)?
- Implicita sopra la realizzata e in calo: coerente con le opzioni vive e con X-Ray su ES?
- NVDA al minimo di un anno, conti il 17/11: il rischio proprio di NQ che ES non ha.
