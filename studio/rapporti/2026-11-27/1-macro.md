# Fase 1 · La Macro · 27 novembre 2026 (NQZ6 ed ESZ6)

**Stato**: fatto (il calendario della settimana prossima manca alla fonte; vedi Cosa Non Sappiamo)
**Dati**: `dati/macro.json`, `dati-ES/macro.json` (raccolti 15:18 italiane, nessun errore), `ore-NQZ6.json`, `ore-ESZ6.json` (bridge, ultima barra aperta alle 15:19); log: errori su scalini, GEX di NQ e giro di ES, non sulla macro.
Freschezza: curva Treasury e FRED al 24-25/11; VIX e 10 anni di oggi 15:03; VXN, VIX9D, VIX3M ed ETF al 25/11 (26 festa). PCE e PIL dal rapporto `../2026-11-25/1-macro.md` (AP), perche' `esiti` e' vuoto.

**In una riga**: tassi a breve in salita verso un rialzo Fed quasi certo il 9 dicembre, volatilita' alta con struttura invertita, dollaro al massimo dell'anno, credito debole; dentro, un rimbalzo festivo guidato dal Nasdaq, che era sceso di piu'.

## In Parole Semplici

**Il punto**: il mercato e' in un mese di vendite forti, soprattutto sui titoli dei chip e dell'intelligenza
artificiale, con la Fed che si prepara ad alzare i tassi invece di tagliarli. Oggi rimbalza, ma in una
seduta corta e con poco volume: il mondo intorno non e' cambiato.

**Dal piu' ampio al piu' vicino**

1. **I tassi**: per Polymarket la Fed alza di 0,25 punti il 9 dicembre al 94,5%, e un altro rialzo a gennaio e' quasi una moneta (54,5%).
   → Il denaro costa di piu' proprio mentre la Borsa scende: e' il contrario dell'aiuto che i ribassi di solito ricevono.
2. **La paura**: il VIX, l'indice della paura sull'S&P 500, e' a 25,5, piu' alto che nel 93% dell'ultimo anno; quello del Nasdaq (VXN) a 38,5, quasi il massimo dell'anno.
   → I movimenti attesi sono grandi, e piu' grandi sul Nasdaq che sull'S&P.
3. **Le ultime settimane**: in 20 sedute il future del Nasdaq perde quasi il 10%, quello dell'S&P quasi il 6%, l'S&P "a pesi uguali" meno dell'1%.
   → E' una caduta dei grandi titoli tecnologici, non di tutto il mercato: i settori difensivi tengono.
4. **Mercoledi' 25 e la festa**: dopo i dati di inflazione e PIL il Nasdaq ha toccato il minimo, poi nel pomeriggio e' risalito di circa 1.100 punti (l'S&P di circa 230); giovedi', festa, fermo.
   → Il fondo di mercoledi' e' stato comprato forte, senza una notizia che lo spieghi nei nostri dati.
5. **Stanotte e stamattina**: il Nasdaq sale di circa 600 punti fra le 02:00 e le 07:00, l'S&P di circa 90; le notizie dicono "si ricompra l'intelligenza artificiale".
   → Il Nasdaq guida il rimbalzo come aveva guidato la discesa; dal massimo delle 07:00 ha gia' restituito circa 240 punti.

**Quando**: oggi 19:00 la Borsa di New York chiude in anticipo · 9 dicembre 20:00 la Fed decide
**Quanto e' provato**: i numeri sono misurati alle loro fonti; il legame fra tassi, paura e prezzo e'
una lettura di contesto, non una regola provata su NQ o ES. Il calendario della settimana prossima
(dati sul lavoro) non e' ancora nei nostri dati.

**Le parole**: **VIX / VXN** = quanto il mercato delle opzioni si aspetta che S&P / Nasdaq si muovano nel prossimo mese; **punto base** = un centesimo di punto percentuale; **credito high yield** = obbligazioni delle aziende piu' fragili; **S&P a pesi uguali (RSP)** = ogni azienda conta uguale, quindi misura il "titolo medio".

## I Fatti

**Tassi** (curva par Treasury del 25/11, home.treasury.gov; tra parentesi 27/10, 20 sedute fa)

| 3 mesi | 2 anni | 10 anni | 30 anni | 10A-2A | 10A-3M |
|---|---|---|---|---|---|
| 4,34 (4,22) | 4,61 (4,70) | 4,85 (4,99) | 5,24 (5,30) | +0,24 (+0,29) | +0,51 (+0,77) |

- Fed funds effettivo 3,88% (FRED DFF, 24/11). 10 anni oggi 4,902% alle 15:03 (Yahoo ^TNX), su dal 4,85 del 25/11.
  Future sul 2 anni ZT=F -0,11 alle 15:08 (prezzo giu' = rendimento su). Breakeven a 10 anni 2,12%, al percentile 0,4 di due anni (FRED, 25/11).
- Polymarket (gamma-api, ora della raccolta): dicembre rialzo 25 pb 94,5%, fermo 3,5%; gennaio rialzo 54,5%, fermo 42,5%; zero tagli nel 2026 98,5%.
- Future fed funds (Yahoo ZQ, 15:00-15:06): dicembre implicito 4,055%, gennaio 4,15%; variazione attesa +32,7 pb.
  Il metodo stampa "130,9%" di probabilita': **non e' una probabilita' valida** (supera 100%), si usa solo il segno.

**Dati usciti** (FRED salvo dove detto)

| dato | valore | prima |
|---|---|---|
| PCE ottobre, annuo / core annuo (25/11 14:30, AP) | 3,8% / 3,3% | 3,6% / 3,1% |
| PIL 3T seconda stima (25/11 14:30, AP) | +4,3% annualizzato | +3,4% |
| Sussidi iniziali, settimana al 21/11 (ICSA) | 189.000 | 202.000 |
| CPI ottobre annuo / core annuo | 4,08% / 2,87% | mensile 0,35% / 0,30% |
| PPI domanda finale ottobre annuo | 6,52% | mensile 0,35% |
| Vendite al dettaglio ottobre, mensile / annuo | +0,21% / +6,82% | +0,83% mensile |
| Philly Fed novembre | 6,3 | 20,9 |

**Volatilita'** (Yahoo; percentile a un anno)

| | ultimo | quando | 5 giorni | 20 giorni | percentile |
|---|---|---|---|---|---|
| VIX | 25,50 | oggi 15:03 | -29,0% | +31,3% | 92,9 |
| VIX9D | 29,61 | 25/11 22:15 | +23,6% | +89,8% | 97,6 |
| VIX3M | 26,29 | 25/11 22:15 | +8,2% | +36,8% | 95,2 |
| VXN | 38,53 | 25/11 22:00 | +16,3% | +62,0% | 99,6 |

Struttura al 25/11: VIX9D sopra VIX3M, **invertita**. Volatilita' realizzata (bridge, log 5 min, 276x252): NQ 34,6% a 48 ore,
20,4% a 24; ES 23,6% e 12,1%. A 20 giorni (Yahoo, giornaliera): NQ 46,1%, ES 31,1%.

**Dollaro, materie prime, credito** (Yahoo, oggi 15:08 salvo ETF al 25/11; FRED)

| | ultimo | 1 giorno | 20 giorni | percentile |
|---|---|---|---|---|
| Dollaro DXY | 103,92 | +0,25% | +1,85% | 99,2 |
| Petrolio WTI | 84,47 | +0,94% | -17,2% | 46,4 |
| Oro | 3.664 | +3,63% | -9,1% | 2,0 |
| HYG (high yield) | 76,52 | +0,12% | -1,38% | 1,6 |
| TLT (Treasury 20+ anni) | 82,24 | +0,92% | +1,54% | 27,5 |

Spread high yield 3,72 punti (24/11, da 3,63), percentile 96,2 di due anni. Stress St. Louis Fed -0,07 (20/11, da -0,87), percentile 98,1.

**Chi guida** (Yahoo; future di oggi 15:08, ETF e titoli al 25/11)

| | 1 giorno | 5 giorni | 20 giorni | percentile |
|---|---|---|---|---|
| NQ=F 26.655,75 | +2,13% | +0,21% | -9,83% | 40,5 |
| ES=F 7.301,25 | +1,47% | +1,44% | -5,84% | 46,0 |
| RSP (S&P a pesi uguali) | +0,83% | +0,14% | -0,78% | 80,5 |
| SMH (chip) | -1,01% | -8,07% | -25,6% | 35,9 |
| XLK (tecnologia) | -0,83% | -4,90% | -18,4% | 40,2 |

- Le grandi a 20 giorni: NVDA -30,7% (percentile 0,8), GOOGL -15,9% (0,8), AVGO -14,5% (2,0; -15% in 5 giorni),
  MSFT -7,7%, TSLA -6,0%, AMZN -4,0%, META -0,4%, AAPL +3,4% (percentile 99,2, vicino al massimo dell'anno).
- ES: RSP meno SPY +1,12 punti a 1 giorno, +1,99 a 5, **+6,42 a 20**. Settori al 25/11: 8 su 11 salgono,
  migliore materiali (XLB +2,07%), peggiore tecnologia. A 20 giorni migliore consumi di base (XLP +6,3%,
  percentile 98,8), peggiore tecnologia; salute XLV percentile 94. Banche regionali KRE -3,2%, Russell IWM -4,4% a 20 giorni.
- Dal massimo dell'anno (calcolo dai due file, max Yahoo contro minimo del bridge del 25/11): NQ 31.483 → 25.027,5,
  circa **-20,5%**; ES 7.874 → 6.982,5, circa -11,3%. Oggi NQ circa -15%, ES circa -7%. Trimestrali: vedi I Livelli (piu' Costco 10/12).

**Sentiment**: CNN Fear & Greed 19,9, "paura estrema"; una settimana fa 18,6, un mese fa 32,9. Il 25/11 alle 15:11 era 11,4 (rapporto del 25/11).

**Il calendario e cosa ha fatto lo strumento** (ora italiana; bridge, barre orarie)

| quando | evento | NQZ6 | ESZ6 |
|---|---|---|---|
| 25/11 14:30 | PCE, PIL, sussidi | 25.567,25 → 25.431,25 entro le 14:37 (rapporto 25/11) | 7.084,75 → 7.062,25 |
| 25/11 15:00-18:00 | apertura cassa | minimo 25.027,5 (ora 15), poi 25.061 (ora 17) | minimo 6.982,5 (ora 15) |
| 25/11 18:00-22:00 | nessun evento nei dati | da 25.281 a 26.169,5 di massimo: circa +900 punti | da 7.044 a 7.214: circa +170 |
| 26/11 | Thanksgiving | fra 26.131 e 26.436 | fra 7.187 e 7.257 |
| 27/11 02:00-07:00 | notte asiatica | da 26.280 a 26.868,75: circa +590 | da 7.246 a 7.334: circa +88 |
| 27/11 15:19 | ultima barra | 26.624,5 | 7.294 |

Oggi nessun dato USA; cassa fino alle 19:00. La settimana prossima non e' pubblicata alla fonte (Forex Factory, 404).

**Le notizie** (ora italiana; feed CNBC e Google News)

| ora | notizia | prezzo nell'ora |
|---|---|---|
| 26/11 15:58 | FT: Fed "da falco" pronta ad alzare nonostante il caos in Borsa | NQ 26.302 → 26.310, ES fermo: festa, rumore |
| 26/11 22:13 | Trump chiede un'indagine sulla revisione al rialzo del PIL | mercato chiuso: nessun movimento misurabile |
| 27/11 04:30 | Kuwait, attacco con drone; Trump: la guerra con l'Iran finisce "quando voglio" | NQ +65 nell'ora, ES +17: nessuna reazione negativa |
| 27/11 08:34 | Reuters: future Nasdaq in forte rialzo, si ricomprano i titoli IA | descrive la salita gia' avvenuta (02:00-07:00), non la causa |
| 27/11 10:49-14:24 | Rendimenti Treasury in rialzo, si ferma una serie di otto giorni | NQ fra 26.583,75 e 26.864,25, ES fra 7.294,5 e 7.342,5: oscillazione, nessun cambio netto |
| 27/11 02:10 | ABC: "la Fed tiene fermi i tassi" | nessuna riunione nei dati: non verificabile, rumore |

## Cosa Dicono Per NQ Ed ES

- **I tassi stringono davanti e scendono dietro.** Il 3 mesi sale di 12 pb in 20 sedute e sta 46 pb sopra il fed funds: il mercato monetario sconta il rialzo. Il 10 anni scende di 14 pb, la curva si appiattisce (10A-3M da +0,77 a +0,51).
  Con PCE al 3,8% e breakeven al minimo di due anni, il mercato crede che la Fed fermera' l'inflazione a costo della crescita. **Osservazione**: per azioni a lunga durata come il Nasdaq e' il contesto di tassi meno favorevole; nessuno studio del repo lo misura su NQ.
- **La paura e' vicina.** VIX9D sopra VIX3M (25/11) = struttura invertita, la protezione costa di piu' sui prossimi giorni (regola della skill). VIX -29% in 5 giorni dal massimo dell'anno ma al percentile 93; VXN al 99,6: lo stress sta nel Nasdaq.
- **Dove concordano**: stessa direzione in ogni ora delle ultime 48; il rimbalzo del 25/11 pomeriggio e quello di stanotte sono in entrambi.
- **Dove divergono**: l'ampiezza. NQ fa circa 1,5 volte ES in percentuale oggi (+2,13% contro +1,47%) e 1,7 volte in 20 sedute. ES e' sorretto da cio' che NQ non ha: consumi di base, salute, il titolo medio (RSP meno SPY +6,4 punti in 20 giorni).
  **Chi guida e' NQ**, nella discesa e nel rimbalzo, e dentro NQ i chip (SMH -25,6%, NVDA -30,7%).
- **Credito e dollaro non confermano il rimbalzo**: HYG al percentile 1,6, spread high yield al 96, dollaro al 99. **Osservazione**, non regola.
- **Seduta di oggi**: corta (cassa fino alle 19:00); volume orario di NQ 8-14 mila contratti contro 100-180 mila del 25/11: poco campione dietro i movimenti.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 25.027,5 · ES 6.982,5 | minimo del 25/11, bridge | posizionamento: il fondo della discesa di novembre (NQ circa -20% dal massimo) |
| NQ 26.868,75 · ES 7.343 | massimo di stanotte/stamattina, bridge | posizionamento: fin dove e' arrivato il rimbalzo del Black Friday |
| oggi 19:00 | chiusura anticipata cassa USA | dopo, liquidita' ancora piu' sottile |
| 2/12 22:00 | Salesforce, dopo la chiusura | peso massimo non tech per ES |
| 9/12 20:00 | FOMC | la decisione che il mercato sconta al 94,5% come rialzo |
| 9/12 22:00 | Broadcom, dopo la chiusura | chip: il settore che guida NQ |

## Cosa Non Sappiamo

- `esiti` vuoto in entrambi i JSON: PCE e PIL dal rapporto del 25/11 (AP), sussidi da FRED ICSA; beni durevoli, case nuove e Beige Book del 25/11 non sono fra i dati.
- **lacuna del collettore**: `raccolta.json` assente in `dati/` e `dati-ES/`.
- **lacuna del collettore**: calendario della settimana prossima (Forex Factory 404); la data dei dati sul lavoro citati dalle notizie manca, quindi manca nel calendario del giro.
- **lacuna del collettore**: `ore-*.json` parte dalle 15:00 del 25/11; la reazione delle 14:30 viene dal rapporto di allora.
- **lacuna del collettore**: `ampiezza` (Nasdaq-100) e' datata "Nov 25" ma da' 89 titoli su 101 in salita e NVDA +2,11%, contro NVDA -3,91% e QQQ -0,65% di Yahoo il 25/11: probabilmente quotazioni di oggi con la data dell'ultima seduta. Non la uso.
- **lacuna del collettore**: la probabilita' dai future fed funds supera il 100% (130,9%): il metodo non regge un passo gia' in parte scontato.
- VXN, VIX9D, VIX3M fermi al 25/11: la struttura di oggi non e' misurata; 2YY=F fermo al 13/10. La salita del 25/11 pomeriggio non ha una notizia con l'ora (il feed parte dal 26/11).

## Per Il Quadro

1. NQ circa -20% dal massimo dell'anno al minimo del 25/11, rialzo Fed al 94,5%: il posizionamento (COT) e' coerente
   con una discesa guidata dai tassi, o i grandi speculatori erano ancora lunghi?
2. VXN al percentile 99,6 e struttura VIX invertita: la gamma di NQ e di ES (fase 3) dice mercato che amplifica o che smorza?
3. NQ si muove 1,5 volte ES e ES e' sorretto da difensivi e titolo medio: l'order flow conferma che oggi guida NQ?
4. Il rimbalzo di oggi avviene con credito al minimo e dollaro al massimo dell'anno, e volume da seduta festiva:
   regge il confronto con i livelli del 25/11 (NQ 25.027,5, ES 6.982,5) e di stamattina (NQ 26.868,75, ES 7.343)?
