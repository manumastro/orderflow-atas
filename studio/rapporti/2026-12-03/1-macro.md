# Fase 1 · La Macro · giovedi' 3 dicembre 2026

**Stato**: parziale (manca la curva Treasury, mancano gli esiti dei dati usciti, mancano i dati di ES oltre la quotazione)
**Dati**: `dati/macro.json`, `dati/ore-NQZ6.json`, `dati/raccolta.json`; raccolta alle **15:19** ora italiana
(14:19 UTC), non alle 15:00. Freschezza: quotazioni di oggi alle 15:04-15:09; VIX9D, VIX3M e VXN fermi a ieri
22:00-22:15; FRED giornaliero all'1/12; sussidi al 21/11; CPI, PPI, vendite di ottobre. Errori: `treasury` HTTP 404;
`esiti` vuoto; `dati-ES/` assente (vedi Cosa Non Sappiamo).

**In una riga**: tassi alti e in salita verso un rialzo della Fed quasi certo il 9 dicembre, 10 anni intorno al 5%,
dollaro al massimo dell'anno, credito rischioso al minimo dell'anno, volatilita' sopra la media che oggi si risveglia
dopo una settimana di calo: un contesto di rischio, con i grandi tecnologici piu' deboli del titolo medio.

## In Parole Semplici

**Il punto**: NQ si muove in un mondo di soldi cari. La Fed (la banca centrale americana) alzera' quasi certamente i
tassi il 9 dicembre, il rendimento del titolo di Stato a 10 anni e' intorno al 5% e il dollaro e' al massimo
dell'anno. La paura era scesa molto in una settimana; oggi risale. Domani alle 14:30 esce il dato sul lavoro.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: le scommesse danno il rialzo di un quarto di punto al 95%; i future ne prezzano anche un po' di piu'.
   → Il denaro costa di piu': per i tecnologici, che valgono per gli utili futuri, e' un vento contrario.
2. **Dollaro e credito**: dollaro al massimo dell'anno; le obbligazioni delle aziende piu' rischiose al minimo dell'anno.
   → Liquidita' stretta e prudenza verso il rischio: il contesto non sostiene una corsa ampia.
3. **La paura**: il VIX (la paura attesa sulle azioni americane nel prossimo mese) e' a 20, oggi +10%; in una
   settimana era sceso di un quarto.
   → La calma si e' interrotta, ma ieri sera la paura a breve era ancora sotto quella a tre mesi: niente panico vicino.
4. **Chi guida**: ieri 78 titoli del Nasdaq-100 su 98 sono scesi, i chip i peggiori (Nvidia -3%), mentre il titolo
   medio dell'S&P 500 e' salito.
   → Sono i grandi tecnologici a pesare. Oggi pero' scende un po' di piu' ES (-0,7%) di NQ (-0,5%).
5. **La notte e la mattina**: NQ e' salito di circa 400 punti nella notte asiatica, poi e' sceso fino a 27.012 alle
   13, fra l'allarme sulla crittografia (bitcoin -13%) e la debolezza dei chip; dalle 14 ha recuperato circa 200 punti.
   → La mattina ha venduto; il recupero e' venuto con i rendimenti in calo dopo un dato sul lavoro che i dati non hanno.

**Quando**: oggi 16:00 indice dei servizi ISM · domani 14:30 occupati, disoccupazione e salari · domani 16:00 fiducia
dei consumatori (Michigan) · mercoledi' 9/12 20:00 decisione della Fed
**Quanto e' provato**: i numeri sono misurati (Yahoo, FRED, Polymarket, il bridge di ATAS). Che tassi alti e dollaro
forte pesino su NQ e' una lettura di contesto: nessuno studio del repository la misura su NQ. Il legame fra notizia e
prezzo e' un'osservazione sull'ora, non una causa provata.

**Le parole**: **Fed** = la banca centrale USA; **VIX** = la volatilita' attesa dalle opzioni sull'S&P 500 a 30
giorni (VXN lo stesso sul Nasdaq-100); **rendimento** = l'interesse che paga un titolo di Stato al prezzo di oggi;
**punto base (pb)** = un centesimo di punto percentuale; **future sui fed funds** = contratti che scommettono sul tasso
medio della Fed in un mese; **credito high yield** = obbligazioni di aziende piu' rischiose.

## I Fatti

**Tassi** (FRED all'1/12 salvo dove detto; percentile = posizione nell'ultimo intervallo dichiarato)

| misura | valore | nota |
|---|---|---|
| fed funds effettivo | 3,89% | forchetta 3,75-4,00% dal FOMC del 28/10 (eventi.json) |
| 2 anni | 4,84% (+10 pb sull'1/12) | percentile 2 anni 98,6 |
| 10 anni | 5,06% (+13 pb); oggi 15:04 **5,046%** (-3 pb, Yahoo ^TNX) | percentile 1 anno 88; su 20 sedute circa +15 pb |
| 10A - 2A | **+22 pb** (pendenza positiva) | calcolata da DGS10 e DGS2 dell'1/12 |
| inflazione attesa a 10 anni | 2,16% (2/12) | percentile 2 anni 1,6; reale 10A circa 2,9% (5,06 - 2,16) |
| future 2 anni ZT=F | 101,738 (+0,06, 15:09) | prezzo: sale quando il rendimento scende |

**Il FOMC del 9/12** (20:00 italiane). Future ZQ (Yahoo, 15:00-15:08): dicembre 4,0725%, gennaio 4,175%, **+35,3 pb**
attesi; il metodo FedWatch da' 141% (vale per un passo solo: si legge un +25 pieno e circa il 41% di un secondo).
Polymarket (92,5 mln $): +25 pb **95,1%**, +50 pb 3,5%, fermi 1,1%; gennaio altro +25 al 58,5%. Le due fonti divergono
sul mezzo punto.

**Inflazione e attivita'** (FRED, ottobre): CPI 4,08% a/a (+0,35 m/m), core 2,87% a/a; PPI 6,52% a/a; vendite +0,21%
m/m; sussidi 189 mila al 21/11; Philly Fed 6,3 a novembre (da 20,9). Polymarket: surriscaldamento a fine 2026 57,7%.

**Volatilita'** (Yahoo)

| indice | ultimo | ora | var. 1 g | var. 5 g | percentile 1 anno |
|---|---|---|---|---|---|
| VIX | **20,19** | oggi 15:04 | +9,9% | -24,7% | 79 |
| VIX9D | 17,76 | 2/12 22:15 | -8,5% | -33,4% | 68 |
| VIX3M | 20,25 | 2/12 22:15 | -2,6% | -20,5% | 56 |
| VXN | 26,46 | 2/12 22:00 | -2,9% | -27,4% | 68 |

Struttura a ieri sera: VIX9D 17,76 < VIX 18,38 < VIX3M 20,25, **contango** (la paura vicina sotto quella lontana);
oggi il VIX tocca il VIX3M di ieri. Realizzata di NQZ6 (bridge, 5 minuti annualizzati): 29,5% in 4 ore, 24,8% in 48.

**Dollaro, materie prime, credito** (Yahoo; DXY, WTI, oro alle 15:09; ETF alla chiusura del 2/12; pct = percentile
1 anno): DXY **105,06** (+3,49% in 20 g, pct 99,6, massimo dell'anno); WTI 84,92 (-2,38%, pct 48); oro 3.772
(+2,52%, pct 4); HYG 76,33 (pct **0,4**, minimo dell'anno); TLT 79,80 (pct 8). Spread high yield 3,51 punti (FRED
1/12, -9 pb, pct 2 anni 93,5); stress St. Louis Fed -0,143 (27/11); bilancio Fed 6.732 mld $ (25/11, -9,4 mld).

**Chi guida** (Yahoo; NQ=F e ES=F alle 15:09 di oggi, il resto alla chiusura del 2/12)

| | 1 g | 5 g | 20 g | percentile 1 anno |
|---|---|---|---|---|
| NQ=F 27.292 | -0,45% | +4,57% | -4,46% | 44 |
| ES=F 7.363,25 | -0,69% | +2,33% | -4,63% | 47 |
| QQQ | -0,56% | +4,41% | -2,78% | 45 |
| RSP (S&P equipesato) | **+0,47%** | +2,65% | +0,16% | **89** |
| SMH (chip) | -2,51% | +6,72% | -12,17% | 39 |
| NVDA | -3,16% | -2,36% | -26,6% | **2** |

Grandi ieri: GOOGL -2,78%, AVGO -0,44%, le altre fra -0,3% e +0,2%. Ampiezza Nasdaq-100 del 2/12 (api.nasdaq.com):
20 salgono, 78 scendono, media -0,78%, mediana -0,83%.
Trimestrali: Salesforce (CRM) ieri dopo la chiusura, -10% prima della cassa (Yahoo, 11:21); **AVGO il 9/12** dopo
la chiusura, EPS atteso 3,45 $, lo stesso giorno della Fed.

**Sentiment**: Fear & Greed CNN **35,3** (paura), una settimana fa 21,3, un mese fa 23,5.

## Cosa Dicono Per NQ

- **Tassi**: 10 anni al 5% con inflazione attesa al 2,16% = rendimento reale vicino al 3%; lo sconto sugli utili
  futuri e' alto e NQ ha gli utili piu' lontani. Canale di manuale, **osservazione**: nessuno studio del repository
  misura la sensibilita' di NQ ai tassi.
- **Il +25 e' nei prezzi, il mezzo punto no**: la sorpresa possibile e' il +50, che i future prezzano piu' di
  Polymarket (Waller il 18/11, eventi.json). Occupati e salari di domani sono il fatto che puo' spostarla.
- **Volatilita'**: dopo VIX -25% in 5 giorni, oggi risale a 20; contango a ieri sera, quindi paura sopra la media ma
  non vicina. Il VXN a 26,5 pareggia la realizzata di 48 ore: le opzioni non sono care rispetto al movimento attuale.
- **Dollaro e credito**: dollaro al massimo e HYG al minimo dell'anno = condizioni strette; lo spread pero' si e'
  stretto di 9 pb l'1/12. **Osservazione**.
- **Partecipazione**: RSP al percentile 89 contro QQQ al 45 e NVDA al 2: la debolezza e' della tecnologia grande e
  dei chip, non di tutto il mercato.

## Il Calendario E Cosa Ha Fatto NQ

| quando (ora italiana) | evento | atteso / prec. | uscito | NQZ6 nell'ora (bridge) |
|---|---|---|---|---|
| 1/12 16:00 | ISM manifattura; JOLTS | 55,0 / 55,5; 7,44 / 7,52 mln | non nei dati | 27.412 -> 27.446, min 27.153, delta +994 |
| 2/12 dopo le 22:00 | trimestrale Salesforce | | CRM -10% pre-mercato | ora 00 del 3/12: 27.373,5 -> 27.203 (-170), delta -1.520 |
| **3/12 14:30** | sussidi di disoccupazione | non nel calendario del collettore | non trovato (2 ricerche) | 27.068,5 -> 27.268 (+200), delta +1.080 |
| **3/12 16:00** | ISM servizi | 54,6 / 54,5 | dopo la raccolta | |
| **4/12 14:30** | occupati non agricoli | 92 mila / 165 mila | | |
| 4/12 14:30 | disoccupazione; salari orari m/m | 4,1% / 4,1%; 0,3% / 0,4% | | |
| 4/12 16:00 | Michigan preliminare; attese d'inflazione | 53,4 / 51,0; prec. 4,3% | | |
| 9/12 20:00 | FOMC | +25 pb al 95,1% | | |

## Le Notizie Con Il Prezzo Accanto

| ora italiana | notizia (fonte) | NQZ6 nell'ora (bridge) |
|---|---|---|
| 2/12 20:42 | tech riduce le perdite dopo l'apparizione di Huang (WSJ) | ora 20: 27.455,5 -> 27.512 (+56); piccolo |
| 3/12 00:00 circa | Salesforce -10% dopo i conti (Yahoo 11:21, IBD 14:01) | ora 00: -170, delta -1.520 |
| 3/12 02:00-05:00 | **nessuna notizia nei feed** | 27.203 -> 27.610,75 (+400 circa): salita senza causa nei dati |
| 3/12 09:00-11:00 | future giu' in attesa dell'audizione di Huang al Senato e dei dati sul lavoro (Kotak 10:43, Yahoo 11:21) | ora 09: -136; ora 10: -126 (27.216,5) |
| 3/12 12:46-14:49 | avviso NSA, allarme crittografia quantistica, fuga da Anthropic; bitcoin -13% (CNBC) | ora 12: -97; ora 13: -82, minimo 27.012, delta -824 |
| 3/12 14:41 | rendimenti USA giu' dopo il dato sul lavoro (Breakingthenews, Moomoo 15:06) | ora 14: +200, delta +1.080; 10A -3 pb, oro +2,5% |

Rumore, senza movimento proprio: Bessent sull'Iran (14:37), Nvidia e il satellite iraniano (15:05; ora 15 ferma).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| 5,00% sul 10 anni | soglia citata dai titoli (Axios 13:32), ^TNX a 5,046 | sopra, il vento dei tassi resta pieno; sotto, il primo allentamento da novembre |
| 105 sul DXY | massimo dell'anno di oggi | un nuovo massimo conferma la liquidita' stretta |
| 20 sul VIX | livello di oggi, pari al VIX3M di ieri | sopra il VIX3M la struttura si inverte: paura vicina |
| 4/12 14:30 | occupati e salari | decidono la parte del mezzo punto prezzata dai future |
| 9/12 20:00 e dopo le 22:00 | FOMC e trimestrale AVGO | doppio evento sullo stesso giorno |

## Cosa Non Sappiamo

- **lacuna del collettore: la curva Treasury** (HTTP 404): mancano 3 mesi e 30 anni, quindi la pendenza 10A-3M.
- **lacuna del collettore: `esiti` vuoto**: nessun dato uscito della settimana (ISM e JOLTS dell'1/12, sussidi di
  oggi); due ricerche web non hanno trovato i sussidi.
- **lacuna del collettore: sussidi del giovedi' e ADP** assenti dal calendario raccolto, pur con +200 punti alle 14.
- **lacuna del collettore: ES**. Manca `dati-ES/` (ore, sedute), manca `ampiezza_sp500` e mancano in `quotazioni` i
  settori (XLF, XLI, XLE, XLV, XLY, XLP, XLU, XLB, XLRE, XLC), KRE, IWM, SPY: per ES c'e' solo ES=F.
- **lacuna del collettore: VIX9D, VIX3M e VXN di oggi** fermi a ieri sera; 2YY=F fermo al 30/11.
- Il metodo FedWatch da' una probabilita' di 141%: vale per un passo solo, quindi la cifra va letta come "+35 pb".
- L'ora dell'audizione di Huang al Senato non e' nei dati.

## Per Il Quadro

1. Fed +25 pb quasi certo, future a +35 pb: il dato di domani alle 14:30 e' l'evento che sposta il mezzo punto; il
   quadro lo confronti con il calendario dell'order flow.
2. VIX 20,19 contro VIX3M 20,25 (di ieri): la struttura e' al limite del piatto; coerente con l'order flow di oggi?
3. RSP al percentile 89 contro NVDA al 2 e SMH -12% in 20 sedute: la debolezza di NQ e' dei chip e dei grandi.
4. Salita notturna di circa 400 punti senza notizia, poi vendita fino a 27.012: da leggere con l'order flow.
