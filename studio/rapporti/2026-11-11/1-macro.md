# Fase 1 · La Macro · 11 novembre 2026 · NQZ6 ed ESZ6

**Stato**: fatto (con due riserve: il CPI annuo di FRED non e' affidabile, vedi Cosa Non Sappiamo; gli orari CME del Veterans Day non sono confermati alla fonte)
**Dati**: `dati/macro.json`, `dati-ES/macro.json` (stessi numeri, piu' settori e ampiezza S&P), `dati/ore-NQZ6.json`, `dati-ES/ore-ESZ6.json`, `raccolta.json` di entrambe. Raccolta 15:08-15:10 ora italiana (macro alle 15:08). Freschezza: future NQ, ES, dollaro, petrolio, oro alle 14:58; VIX e 10 anni (^TNX) alle 14:53; future sul 2 anni (ZT=F) alle 14:58; future sui fed funds 14:51-14:55; **VIX9D, VIX3M e VXN fermi alla chiusura del 10/11**; ETF e titoli alla chiusura del 10/11; curva Treasury del 10/11; FRED giornalieri al 9/11; CPI di ottobre in FRED. Errori: ampiezza del Nasdaq-100 (HTTP 403); 2YY=F fermo al 13/10. Due ricerche web (Veterans Day; CPI annuo).

**In una riga**: inflazione sopra le attese, Fed verso un rialzo a dicembre ormai pieno con una coda di mezzo punto, rendimenti brevi in salita e curva piu' piatta, dollaro al massimo di un anno, volatilita' in calo e in contango, credito largo: i tassi pesano sul rischio, ma oggi il ritorno del tema AI (CoreWeave) spinge il Nasdaq il doppio dell'S&P.

## In Parole Semplici

**Il punto**: ieri l'inflazione di ottobre e' uscita piu' alta del previsto, e il mercato ora da' per certo un rialzo dei tassi a dicembre, con una possibilita' su dieci che sia doppio. Le borse sono scese sul dato, poi hanno recuperato. Stanotte il Nasdaq e' salito quasi il doppio dell'S&P, spinto dai conti di CoreWeave (un'azienda di centri di calcolo per l'intelligenza artificiale). Oggi in America e' festa: le obbligazioni sono chiuse, le borse aperte.

**Dal piu' ampio al piu' vicino**

1. **L'inflazione**: i prezzi al consumo sono saliti dello 0,35% in ottobre (attesa 0,3%); senza cibo ed energia dello 0,3% (attesa 0,2%).
   → l'inflazione non rallenta quanto sperato: la banca centrale ha un motivo in piu' per stringere.
2. **I tassi**: ieri il rendimento a 2 anni e' salito di 17 centesimi di punto, a 4,73%; quello a 10 anni di 10, a 4,98%.
   → il denaro costa di piu' soprattutto sulle scadenze brevi, quelle che seguono la Fed.
3. **La Fed**: rialzo del 9 dicembre prezzato per intero; il mezzo punto e' passato dal 4,5% all'11% di probabilita' in un giorno.
   → il rischio non e' piu' "se" alza, ma "quanto": e' questo che il mercato guarda.
4. **La paura**: l'indice della paura sull'S&P (VIX) e' a 18, quello sul Nasdaq (VXN) a quasi 29; la paura di breve e' sotto quella di lungo.
   → nonostante il dato, il mercato non si e' spaventato; il Nasdaq resta il piu' nervoso dei due.
5. **Oggi**: dalla chiusura di ieri il Nasdaq sale di circa 470 punti (+1,7%), l'S&P di circa 60 (+0,8%); Nvidia recupera il 4% prima della cassa.
   → oggi guida il Nasdaq, per una notizia sull'intelligenza artificiale, non per la macro.

**Quando**: oggi nessun dato USA (Veterans Day) · giovedi' 12 14:30 sussidi di disoccupazione · venerdi' 13 14:30 prezzi alla produzione (PPI) · 9 dicembre Fed
**Cambia idea se**: il PPI di venerdi' esce di nuovo sopra l'attesa e il mezzo punto a dicembre sale ancora; o il VIX a 9 giorni torna sopra quello a 3 mesi.
**Quanto e' provato**: i numeri sono misurati (Treasury, FRED, Yahoo, Polymarket, bridge); il legame "tassi su, Nasdaq giu'" e la lettura della notte come "effetto CoreWeave" sono osservazioni, nessuno studio del repository li prova su NQ o ES.

**Le parole**: **CPI** = l'indice dei prezzi al consumo; **rendimento** = quanto paga l'anno un titolo di Stato; **punto base** = un centesimo di punto percentuale; **VIX / VXN** = la volatilita' attesa a 30 giorni su S&P e Nasdaq; **contango** = la paura di lungo sopra quella di breve, la situazione normale.

## I Fatti

**Il dato di ieri** (FRED, `esiti`; variazione mensile calcolata dall'indice destagionalizzato; attese da Forex Factory)

| 10/11 14:30 | uscito | attesa | settembre |
|---|---|---|---|
| CPI m/m | **0,35%** | 0,3% | 0,65% |
| CPI core m/m (senza cibo ed energia) | **0,30%** | 0,2% | 0,33% |

- Annuo: FRED, calcolato dal collettore, da' 4,08% (core 2,87%), ma **non e' affidabile**: il dato di ottobre 2025 non fu pubblicato per la chiusura del governo (BLS, nota del comunicato di settembre). Polymarket "October Inflation US - Annual" alle 15:08: 3,7% al 94,6%. Il valore ufficiale BLS non e' verificato.

**I tassi** (curva par Treasury, home.treasury.gov; FRED al 9/11)

| scadenza | 10/11 | 9/11 | 13/10 (20 sedute fa) | in un giorno | in 20 sedute |
|---|---|---|---|---|---|
| 3 mesi | 4,30% | 4,24% | 4,26% | +6 pb | +4 pb |
| 2 anni | 4,73% | 4,56% | 4,79% | **+17 pb** | -6 pb |
| 10 anni | 4,98% | 4,88% | 5,21% | +10 pb | -23 pb |
| 30 anni | 5,35% | 5,26% | 5,56% | +9 pb | -21 pb |
| 10A - 2A | +0,25 | +0,32 | +0,42 | si appiattisce | si appiattisce |
| 10A - 3M | +0,68 | +0,64 | +0,95 | | |

- Oggi: ZT=F (un **prezzo**, scende quando il rendimento sale) 101,957 contro 102,023, alle 14:58: il 2 anni sale ancora. ^TNX 4,998% alle 14:53 (+1,5 pb), su 8 barre a 5 minuti: il mercato a contanti e' chiuso (Veterans Day). Fed funds effettivo 3,88% (FRED, 9/11). Inflazione attesa a 10 anni 2,20% (FRED, 10/11; 2° percentile su due anni). Bilancio Fed 6.748 miliardi $ (4/11). Stress St. Louis -0,52 (30/10).

**La Fed del 9 dicembre**

| fonte | ora | lettura | ieri (10/11 14:09-14:19) |
|---|---|---|---|
| future ZQZ26/ZQF27, metodo FedWatch | 14:51-14:55 | da 3,85% a 4,18%: +32,7 pb, 131% di un passo da 25 | +29 pb, 117% |
| Polymarket "Fed Decision in December?" | raccolta 15:08 | +25 pb 85,5%; **+50 pb 11,4%**; fermi 3,7% | 87,5 / 4,5 / 6,5% |
| Polymarket, tasso a fine 2026 | idem | 4,25% all'83,5%; 4,5% o piu' 11,5% | 86,3% |
| Polymarket, primo taglio | idem | entro aprile 2027 38%, luglio 2027 47% | 47 / 48% |

**La volatilita'** (Yahoo; percentile a un anno; realizzata dal bridge, rendimenti log a 5 minuti annualizzati con 276 x 252)

| indice | valore | ora | chiusura prima | percentile 1 anno |
|---|---|---|---|---|
| VIX | 18,30 | 11/11 14:53 | 19,46 (10/11) | 65 |
| VIX9D | 18,54 | 10/11 22:15 | 19,88 | 74 |
| VIX3M | 20,64 | 10/11 22:15 | 20,85 | 67 |
| VXN | 28,57 | 10/11 22:00 | 28,97 | 87 (massimo 1 anno 38,26) |

- Struttura alla chiusura del 10/11: VIX9D 18,54 < VIX 19,46 < VIX3M 20,64, **contango**, piu' netto del 9/11 (19,88 / 19,92 / 20,85). Il giorno del CPI la paura di breve e' scesa.
- Realizzata: NQZ6 4 ore 13,5%, 24 ore 28,3%, 48 ore 25,1%; ESZ6 7,9 / 17,1 / 14,9%. A 20 giorni (Yahoo, giornaliera): NQ 34,4%, ES 21,5%. Implicita contro realizzata: VXN 28,6 circa uguale alla realizzata di NQ a 24 ore, sotto quella a 20 giorni; VIX 18,3 circa uguale a quella di ES a 24 ore. VXN meno VIX: circa 9 punti (chiusure del 10/11).

**Dollaro, petrolio, oro, credito** (Yahoo: future alle 14:58 di oggi, ETF alla chiusura del 10/11; FRED)

| | ultimo | 1 giorno | 5 giorni | 20 giorni | percentile 1 anno |
|---|---|---|---|---|---|
| dollaro DXY | 102,77 | +0,52% | +1,24% | +0,21% | **100 (massimo d'anno)** |
| petrolio WTI | 87,04 | +1,16% | -1,23% | -8,47% | 53 |
| oro | 4.044,7 | +0,36% | -0,69% | -1,54% | 7 |
| HYG (obbligazioni ad alto rendimento) | 77,18 | -0,43% | +0,26% | +0,12% | 6 |
| TLT (Treasury oltre 20 anni) | 80,88 | -1,32% | -0,28% | +3,20% | 10 |
| spread high yield (FRED, 9/11, prima del CPI) | 3,34 punti | -0,08 | | | 92 su due anni |

**Chi guida** (Yahoo; i future a oggi 14:58 sulla chiusura di ieri, il resto alla chiusura del 10/11)

| | 1 giorno | 5 giorni | 20 giorni | percentile 1 anno |
|---|---|---|---|---|
| NQ=F (28.374) / ES=F (7.618,25) | **+1,94 / +0,98%** | -0,67 / -1,32% | -5,99 / -1,96% | 52 / 75 |
| QQQ / SPY / RSP (10/11) | -0,68 / -0,37 / -0,03% | -1,54 / -0,59 / +0,74% | -9,25 / -3,61 / +3,55% | 49 / 67 / 95 |
| SMH (chip) / XLK / IWM (10/11) | -0,78 / -1,15 / -0,68% | -6,73 / -4,31 / +0,28% | -17,77 / -13,94 / +1,40% | 45 / 49 / 59 |

- Le otto grandi il 10/11: **NVDA -5,47%** (percentile 1, a 2% dal minimo d'anno; -18,3% in 5 giorni), MSFT -2,20%, AAPL -0,62%, GOOGL -0,27%, META 0,00%, TSLA +0,46%, AMZN +1,48%, AVGO +3,91%.
- S&P (`ampiezza_sp500`): RSP meno SPY +0,34 punti in 1 giorno, +1,33 in 5, **+7,16 in 20** (il titolo medio batte i grandi). Settori il 10/11: 6 su 11 in salita, mediana +0,03%, migliore finanziari +0,52%, peggiore tecnologia -1,15%. In 20 giorni 8 su 11, migliore salute +11,3%, peggiore tecnologia -13,9%. Finanziari, salute, consumi di base al 98-99° percentile.
- Ampiezza del Nasdaq-100 per titolo: non raccolta (HTTP 403). Trimestrali: nessuna nei prossimi 14 giorni fra le 14 grandi del Nasdaq e i 43 titoli dell'S&P (api.nasdaq.com); ma CNBC (14:45) scrive di Nvidia "ahead of earnings".

**Il sentiment**: Fear & Greed CNN 36,5 (paura), una settimana fa 34,2, un mese fa 43,5.

**Il calendario USD** (Forex Factory; ora italiana)

| giorno | ora | evento | attesa | precedente | uscito |
|---|---|---|---|---|---|
| mar 10/11 | 14:30 | CPI m/m / core m/m | 0,3% / 0,2% | 0,6% / 0,3% | **0,35% / 0,30%** (FRED) |
| mer 11/11 | | Veterans Day: nessun evento USD | | | |
| gio 12/11 | 14:30 | sussidi di disoccupazione | 194 mila | 189 mila | |
| ven 13/11 | 14:30 | PPI m/m / core m/m | 0,4% / 0,3% | 1,3% / 0,7% | |

- **Veterans Day**: SIFMA raccomanda la chiusura piena del mercato obbligazionario; NYSE e Nasdaq aperti; banche e Fed chiuse (fedratecalc.com e officeholidays.com, fonti secondarie). Gli orari CME non sono confermati alla fonte; nei dati **NQZ6 ed ESZ6 scambiano tutta la notte** (bridge) e ZT=F e i future sui fed funds quotano oggi (Yahoo).

**Le ore** (bridge, barre orarie, ora italiana; l'ultima e' aperta, 9 minuti)

| finestra | NQZ6 | ESZ6 |
|---|---|---|
| 10/11 ora 14 (CPI alle 14:30) | 27.924,25 -> 27.651,5 (-273, -1,0%), min 27.590; delta +468 | 7.580,25 -> 7.516 (-64, -0,85%), min 7.509; delta -685 |
| 10/11 ora 15 | -> 28.012,25 (+361) | -> 7.551,5 (+35,5) |
| 10/11 ore 16-21 | max 28.090 (ora 16), min 27.516 (ora 18), chiude 27.836 | max 7.566,25, min 7.493 (ora 18), chiude 7.544,5 |
| 10/11 giorno 00:00-23:00 | 28.064 -> 27.900,75 (-163, -0,6%) | 7.580,75 -> 7.555 (-26, -0,3%) |
| 11/11 00:00-04:59 | 27.899,5 -> 28.211,25 (+312); ore 01, 02, 04 delta +872, +859, +524 | 7.554,25 -> 7.590,25 (+36); ora 04 delta +1.588 |
| 11/11 00:00 -> 15:09 | -> 28.368,75 (**+469, +1,7%**), max 28.406,25 (ora 14) | -> 7.617 (**+63, +0,8%**), max 7.620 (ora 14) |

**Le notizie che contano** (feed RSS, ora italiana)

| ora | fonte | notizia | prezzo nell'ora |
|---|---|---|---|
| 10/11 15:41-15:48 | Yahoo, Anadolu | rendimenti in salita dopo il CPI caldo, piu' probabile il rialzo | 2 anni +17 pb in giornata; NQ ora 14 -273, ES -64 |
| 11/11 03:05 | Reuters | "le borse salgono, CoreWeave riaccende il tema AI" (stime alzate) | NQ 22:00-04:59 +310, ES +36 |
| 11/11 05:58 e 11:37 | Reuters, MarketWatch | Goldman aggiunge un rialzo alle sue previsioni sulla Fed | nessuna mossa propria (NQ ora 05 -17, ora 06 +50) |
| 11/11 14:16 | CNBC | Goolsbee (Fed): il dato e' "quasi preoccupante", si valutano altri rialzi | NQ ora 14 28.355 -> 28.374: nessuna mossa |
| 11/11 14:45 | CNBC | Nvidia +4% prima della cassa, sotto esame il caso Huang | NQ ora 14 massimo della notte 28.406 |

- **Rumore o non attuale**: WSJ 10:44 "rendimenti in calo per la vittoria dei Democratici" (elezioni del 3/11) e WSJ 13:32 "rendimenti in calo in ottobre" sono vecchi; Bessent spostato in una base militare (14:37), sciopero in Spagna, Ucraina, morbillo: nessun movimento orario associato.

## Cosa Dicono Per NQ Ed ES

- **Il CPI ha spostato i tassi brevi, non il rialzo.** Il rialzo di dicembre era gia' prezzato; il dato ha aggiunto la coda: mezzo punto dal 4,5% all'11,4% su Polymarket, 117% -> 131% di un passo nei future, primo taglio piu' lontano (entro aprile 2027 dal 47% al 38%). Il 2 anni (+17 pb) sale piu' del 10 (+10): la curva si appiattisce, come quando il mercato anticipa una Fed piu' dura.
- **La reazione e' stata grande ma riassorbita.** **Osservazione**: nell'ora del CPI NQ ha perso l'1,0% e ES lo 0,85%, poi nell'ora successiva hanno recuperato la meta' e oltre (NQ tutto). Il minimo della giornata e' arrivato in cassa alle 18, non sul dato: NQ 27.516, ES 7.493.
- **Chi guida.** Sul mese guida l'S&P largo: RSP +3,55% contro QQQ -9,25%, chip -17,8%. Oggi guida NQ (+1,7% contro +0,8% dalla chiusura) e la causa nei feed e' una notizia di settore, CoreWeave, non la macro: le notizie macro della notte (Goldman, Goolsbee) sono contrarie e non muovono il prezzo. Il fattore che separa i due strumenti resta il gruppo AI e chip.
- **La volatilita' non segue i tassi.** Con il dato caldo il VIX scende (19,9 -> 19,5 -> 18,3) e la struttura resta in contango. Il VXN circa uguale alla realizzata di NQ dice che le opzioni non pagano piu' un premio sulla volatilita' che si vede gia'.
- **Dollaro e credito vanno con i tassi.** Dollaro al massimo di un anno (+1,2% in 5 giorni); TLT -1,3% e HYG -0,4% il 10/11, HYG al 6° percentile. Petrolio e oro non spiegano il movimento.
- **Oggi e' una seduta a meta'.** Con le obbligazioni chiuse il prezzo dei tassi a contanti non si aggiorna; i future sui tassi si'. **Osservazione**: un giorno con meno partecipanti; nessuno studio del repository misura le sedute del Veterans Day.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQZ6 27.590 / ESZ6 7.509 | minimo dell'ora del CPI, 10/11 (bridge) | tornarci cancellerebbe il recupero dopo il dato |
| NQZ6 27.516 / ESZ6 7.493 | minimo della cassa del 10/11, ora 18 | il punto piu' basso del dopo-CPI: misura di quanto regge il rimbalzo della notte |
| NQZ6 28.090 / ESZ6 7.566 | massimo dell'ora 16 del 10/11 | gia' superato stanotte: la notte e' sopra tutta la cassa di ieri |
| NQZ6 28.406 / ESZ6 7.620 | massimo della notte, ora 14 di oggi | dove si trova la spinta di CoreWeave all'apertura della cassa |
| 12/11 14:30 e 13/11 14:30 | sussidi (att. 194 mila); PPI (att. 0,4%, core 0,3%) | la seconda prova d'inflazione: puo' muovere la coda del mezzo punto |
| 9/12 20:00 | FOMC | +25 pb prezzato all'85,5-100%, +50 pb all'11% |

## Cosa Non Sappiamo

- **Il CPI annuo di ottobre**: FRED calcola 4,08%, ma la base di ottobre 2025 manca (chiusura del governo); Polymarket indica 3,7% al 94,6%; il comunicato BLS non e' stato trovato in una ricerca. `lacuna del collettore: variazione annua del CPI dalla serie non destagionalizzata BLS, con la base mancante dichiarata`.
- **Gli orari CME del Veterans Day**: confermati solo dai dati (il bridge scambia), non dal calendario delle festivita' di CME; SIFMA solo attraverso una fonte secondaria.
- `lacuna del collettore: ampiezza del Nasdaq-100 per titolo (api.nasdaq.com, HTTP 403)`, terzo giorno di fila.
- `lacuna del collettore: VIX9D, VIX3M e VXN di oggi` (Yahoo li da' alla chiusura del 10/11); `2YY=F fermo al 13/10`. La struttura della volatilita' di oggi non e' misurata.
- `lacuna del collettore: trimestrali vuote anche se la stampa scrive di Nvidia "prima dei conti"`: la data di NVDA non e' nei dati.
- Il legame tassi -> NQ e la lettura "CoreWeave spinge NQ" sono **osservazioni** sul tempo delle notizie e dei prezzi, non misure del repository.

## Per Il Quadro

- Il mezzo punto a dicembre e' all'11% e il 2 anni a 4,73%: il posizionamento della fase 2 (COT, posizioni al martedi' 3/11) e' precedente al CPI, quindi non lo contiene.
- VXN circa uguale alla realizzata e VIX in contango a 18: la gamma della fase 3 su ES e NQ conferma una volatilita' che si comprime, o la notte e' solo un rimbalzo di settore?
- Oggi NQ sale il doppio di ES per una notizia di settore: l'order flow della fase 4 vede la stessa forza nel delta (NQ ore 01-04 positive, ES ora 04 +1.588) anche in cassa?
- Seduta con le obbligazioni chiuse: il quadro legga i volumi di oggi tenendo conto di un giorno di festa per una parte del mercato.
