# Specifica funzionale: ricostruzione del chart Atlas (Skylit.ai) con overlay GEX (Heatseeker) in ATAS

*Documento redatto il 24 novembre 2026 sulla base della documentazione pubblica di Skylit (`docs-llms-full.txt`, `llms-full.txt`, `llms.txt`, `changelog-atlas.xml`, `skill-api.md`, `api-terms.html`, `terms.html`).*

*Legenda delle etichette usate in tutto il documento:*
- **`FATTO`**: informazione esplicitamente riportata nelle fonti Skylit, con citazione di pagina e URL (e frase originale in inglese per le definizioni).
- **`INFERENZA`**: deduzione logica che collega quanto documentato agli elementi visibili nello screenshot, non dichiarata esplicitamente da Skylit.
- **`NON TROVATO`**: dato necessario per l'implementazione ma assente nella documentazione pubblica esaminata.

---

## Riassunto esecutivo

Questo documento raccoglie i fatti pubblici necessari per progettare in ATAS (C#) una replica della schermata **Atlas** di Skylit.ai su **ES1** e **NQ1** (3 minuti) con overlay GEX **Heatseeker**, livelli **σ**, livelli di sessione e indicatori di order flow.

**1. Overlay GEX (Orbs) e mapping su futures (`FATTO`):** Atlas disegna i nodi di Heatseeker come **orbs** (cerchi/forme per ogni barra a ciascuno strike), dove **dimensione e luminosità** codificano la forza del nodo e il **colore** segue la palette scelta (o il segno positivo/negativo in palette Default). Su ES e NQ, che non hanno una propria chain di opzioni in Heatseeker, Atlas attiva i livelli **Derived** mappando le chain S&P (`SPY`, `SPXW`, `SPX`) su ES e le chain Nasdaq (`QQQ`, `NDXP`, `NDX`) su NQ, con forme distinte (diamante/triangoli) e opzione `Derived at latest ratio` per evitare il drift intraday ("the wiggle"). Le etichette (`Node labels`) mostrano strike e **% rispetto al King Node**; con solo GEX o solo VEX attivo, il nodo più forte mostra invece l'esposizione in dollari.

**2. Livelli σ e altri indicatori (`FATTO`):** I livelli `Day +1σ`, `Wk -1σ`, `Wk -2σ`, `Mo -1σ` sono disegnati dal plugin **Tempest** (modalità **Levels**, fissi intraday e ancorati alla chiusura precedente giornaliera, settimanale o dell'ultimo OPEX mensile). I livelli `OVNH`/`OVNL` vengono da **Session Levels**; `ASIA High`, `LNDN High`, `NYAM High/Low` da **Killzones**; le bolle con numero di lotti sulle candele da **Timmy Trades** (exchange match events su CME). Presenti anche **VWAP** e **EMA 21**. L'etichetta `"fx 7/11"` è `NON TROVATO`.

**3. API, costi e limiti (`FATTO`):** L'API REST di Heatseeker (`https://api.skylit.ai`) espone `GET /v1/heatmap` (1 credito/chiamata fino a 10 simboli), `GET /v1/stream` SSE (1 credito/simbolo all'apertura + 1/simbolo/minuto) e storico (`GET /v1/historical`, `/v1/historical/range`). **I dati futures (ES, NQ) non sono disponibili via API su nessun piano (`403 not_entitled`)**: in ATAS le candele ES/NQ devono arrivare dal datafeed del trader. Per aggiornare al minuto `SPX,SPXW,SPY,NDX,NDXP,QQQ` (390 min × 21 sedute), il polling batch su `/v1/heatmap` costa **8.190 crediti/mese** (~$8,19), contro **~49.140–50.022 crediti/mese** via SSE. Il piano **Developer ($349/mese)** include 100.000 crediti/mese, tutti i simboli e Tempest (`/v1/vol/cones`), senza web app. I Termini API consentono uso personale e strumenti privati propri (`API Terms §2`), vietando redistribuzione, scraping e reverse engineering.

---

## 1. Atlas: l'overlay GEX sul chart

### 1.1 Come si disegnano i nodi (Orbs): dimensione, luminosità, colore, forme

- **`FATTO`** (*Atlas field guide*, `https://www.skylit.ai/docs/guides/atlas`):
  - Definizione di Orb: *"Circles at the strikes where dealer positioning is concentrated, bar by bar. Each of those strikes is a **node**. Bigger and brighter means stronger. The strongest is the **King Node**."*
  - Glossario: *"Orb: A circle on the chart marking a Heatseeker node at its strike, bar by bar. Bigger and brighter means stronger."*
  - Lettura di dimensione e luminosità: *"Size and brightness: bigger, brighter orbs are stronger nodes. The King Node is the strongest on the board for your Expirations setting."*
  - Lettura del colore: *"Color (Default palette): yellow orbs are positive exposure and purple orbs are negative (with GEX+VEX, gold and orange). Strength shows in size and brightness, not in a different color. With Match heatmap palette on, orbs take the heatmap's color scale instead."*
  - Palette colore disponibili nella card Exposure: **`Default`**, **`Warm`**, **`Cool`**, **`Mono`**, più il toggle **`Match heatmap palette`** (*"colors orbs exactly like the heatmap cells"*).
  - Controlli grafici sugli orbs: **`Orb size, clamps, opacities`** (*"How big and how bright orbs get, including a separate **King Opacity** so the King Node stands out"*).
- **`FATTO`** (*Changelog Atlas*, 20 ott 2026 — `https://www.skylit.ai/docs/guides/atlas#dealer-positioning-the-orbs`):
  - *"King node colour and soft glow: The Colors card has a King node colour for the orb and its label. King orbs also get a soft glow, which Performance mode turns off."*
- **`FATTO`** (*Atlas field guide* + *Changelog Atlas*, 15 nov 2026 — `https://www.skylit.ai/docs/guides/atlas#dealer-positioning-the-orbs`):
  - Forme dei nodi derivati: *"With **Distinct derived shapes** on (the default), derived orbs draw as a diamond and triangles so you can tell them apart."*
  - *"With Derived on, derived GEX nodes draw in the scheme's colour or your picked colour and stay apart by shape and label."*
- **`INFERENZA`** (riferita allo screenshot): i pallini in bianco, azzurro e grigio visti nello screenshot su sfondo nero corrispondono verosimilmente alla palette **`Cool`** o **`Mono`** (con eventuale King Node colour impostato su bianco/brillante), poiché la palette `Default` usa giallo/viola. I codici RGB esatti delle palette `Cool`/`Mono`/`Warm` sono `NON TROVATO`.

### 1.2 Evoluzione nel tempo, storico e Replay

- **`FATTO`** (*Atlas field guide*, `https://www.skylit.ai/docs/guides/atlas`):
  - Gli orbs sono disegnati **barra per barra** (*"bar by bar"*) in file orizzontali ai rispettivi strike, riflettendo la forza del nodo nel tempo.
  - **`Realtime values`**: *"Keep orb sizes and labels updating live (Front expiration only, not with GEX+VEX)."*
  - **`Scroll as replay`** (attivo di default): *"When you scroll back, past orbs are sized only by what was known at that time, not by later bars. On by default."*
  - **`Replay`** (`Shift+R`): *"The session runs candle by candle, with the orbs, flow and overlays as they were at that minute."*
- **`FATTO`** (*Changelog Atlas*, 15 nov 2026 — `https://www.skylit.ai/docs/guides/atlas#dealer-positioning-the-orbs`):
  - *"Orbs at a zero node update live: Orbs at a node that read exactly 0 now update with live values."*
  - *"GEX orbs reach further back on higher timeframes: On paid plans, GEX orbs now show further back in history on 1H, 4H, 1D and 1W charts."*
- **`FATTO`** (*Changelog Atlas*, 21–25 ott 2026 — `https://www.skylit.ai/docs/guides/atlas#replay`):
  - In Replay i sidecar Heatmap e Trinity si aggiornano circa ogni secondo a qualsiasi velocità (*"now update about once a second at any speed, instead of about once a minute"*) e fuori finestra di sessione (es. futures overnight) mostrano la chiusura precedente (*"show the previous close instead of another day's boards"*).

### 1.3 Etichette (`Node labels`): dollari vs percentuale e formato

- **`FATTO`** (*Atlas field guide*, `https://www.skylit.ai/docs/guides/atlas`):
  - *"Node labels: Label the strongest live nodes with strike and size as a percent of the king, pinned left, right, or just after the newest candle. With only GEX or only VEX selected, the strongest node shows its dollar exposure instead."*
  - *"King Node: The strongest node on the board for the selected expirations. Other nodes' sizes are shown as a percentage of it."*
- **`FATTO`** (*Changelog Atlas*, 14 ott e 30 ott 2026 — `https://www.skylit.ai/docs/guides/atlas`):
  - Formato separatore: *"Chart labels now use ' · ' and 'to' in place of dashes."* (corrisponde esattamente al formato nello screenshot: `$23.8M · SPX 7200`, `-$607.6M · SPY 710`, `-$318K · NDX 26200`).
- **`FATTO`** (*Changelog Atlas*, 3 ott, 7 ott, 14 ott, 2 nov 2026 — `https://www.skylit.ai/docs/guides/atlas`):
  - Card **`Labels`** in Settings > Levels: *"sets side and visibility for node and session labels, and whether overlaps are avoided."*
  - Overlap avoidance: evita sovrapposizioni tra node labels, titoli di sessione (`PDH`, `VWAP`), header del simbolo, chip di sessione e badge del prezzo live.
  - Opzioni stile etichette citate nel changelog: **`Match orb Color`**, **`Match orb Opacity`**, **`Projection & Label Opacity`**.
  - *"With Match opacity on, the King node label for SPX and SPY is highlighted like SPXW's when the board is out of session."*
  - *"The Distinct derived shapes help says labels need Node labels and its Derived option on."*
- **`INFERENZA`** (riferita allo screenshot): le etichette in dollari con punto mediano (`$23.8M · SPX 7200`, `-$607.6M · SPY 710`, `-$318K · NDX 26200`) sono i **King Node** (nodo più forte) di ciascuna sorgente derivata con solo GEX attivo, mentre le etichette in percentuale (`54% SPXW 7140`, `57% NDX 26600`, `41% NDXP 26250`) sono gli altri nodi forti espressi come `% del King Node` della rispettiva sorgente; un'etichetta come `QQQ 640` senza valore numerico può essere un'etichetta compatta o abbreviata (`NON TROVATO` il criterio esatto di omissione del numero).

### 1.4 Ticker di opzioni sovrapponibili ai futures e conversione strike → prezzo future

- **`FATTO`** (*Atlas field guide*, `https://www.skylit.ai/docs/guides/atlas`):
  - Controllo **`Derived`**: *"Also draw exposure borrowed from related products: the S&P chains (SPY, SPXW, SPX) on ES and on each other, the Nasdaq chains (QQQ, NDXP, NDX) on NQ and on each other, and GLD, SLV, DIA and IWM on gold, silver, Dow and Russell futures. The **Derived** button also sits in the chart header next to GEX and VEX."*
  - Mappatura riepilogativa:
    - Su **ES** (e tra loro): `SPY`, `SPXW`, `SPX`.
    - Su **NQ** (e tra loro): `QQQ`, `NDXP`, `NDX`.
    - Su **GC / SI / YM / RTY**: rispettivamente `GLD`, `SLV`, `DIA`, `IWM`.
  - Conversione e "the wiggle": *"Derived levels move a little. On ES, NQ and SPXW, some levels are mapped from a related product. They drift slightly during the day as the two prices move apart (people call it 'the wiggle'). A level that briefly disappears was hidden, not drawn in the wrong place."*
  - Opzione **`Derived at latest ratio`**: *"holds each derived strike on one horizontal line instead of letting it drift with the small price gap between the two products."*
  - Sidecar **Trinity** (`Shift+T`): *"When a panel maps onto your chart, press the **Spot** pill in the Trinity header to show that panel in the chart's prices, so SPY strikes read as ES prices on an ES chart."*
- **`FATTO`** (*Changelog Atlas*, 15 nov 2026 — `https://www.skylit.ai/docs/guides/atlas#sidecars`):
  - Back-adjusted futures (`B-ADJ`): *"With B-ADJ on for a futures chart, GEX orbs and derived levels line up with the candles. The Trinity and Heatmap sidecars show their projected ladders, spot pointer and King row on the same basis as the chart."*
- **`NON TROVATO`**: la formula matematica esatta con cui Atlas converte uno strike cash/ETF (es. `SPX 7200` o `SPY 710` → prezzo `ES1`; `QQQ 640` o `NDXP 26250` → prezzo `NQ1`) non è documentata. Dal nome dell'opzione **`Derived at latest ratio`** si deduce (`INFERENZA`) una proiezione moltiplicativa basata sul rapporto tra il prezzo del future e lo spot del sottostante opzioni (es. `strike × (future_price / underlying_spot)`), calcolato barra per barra di default oppure fissato all'ultimo rapporto quando `Derived at latest ratio` è attivo.

### 1.5 Scadenze (Expirations), filtri, impostazioni e pulsante GEX

- **`FATTO`** (*Atlas field guide*, `https://www.skylit.ai/docs/guides/atlas` + *Changelog Atlas*, 25 set e 15 nov 2026):
  - **Pulsante/chip `GEX` nell'header/toolbar**: nell'header del chart compaiono i controlli rapidi **GEX**, **VEX** e **Derived** (nel changelog: *"the Exposure chip"*, *"the bottom toolbar keeps the workspace name and GEX on screen"*). Scorciatoie: `Shift+G` (GEX), `Shift+V` (VEX), `Shift+C` (GEX+VEX). Tutte le impostazioni complete vivono in **Settings (`Shift+S`) > Exposure**.
  - **Modalità di esposizione**: `GEX`, `VEX`, `GEX+VEX`, `Off`. (Su piano Free sono offerti solo `Front` e `GEX`; su singoli titoli con piano Initiate l'Exposure chip è bloccato su `Off`).
  - **Expirations**:
    - Preset calendario: **`Front`** (scadenza più vicina / 0DTE sugli indici), **`To Friday`**, **`To Next Friday`**, **`To OPEX`**, **`To Next OPEX`**, **`To Q-OPEX`**, **`To Next Q-OPEX`**, **`All`**.
    - Conteggio esatto di scadenze (Front inclusa): **`2`, `3`, `5`, `7`, `10`, `15`, `20`, `30`, `50`**.
  - **Nodes** (filtro di numero / soglia per candela):
    - Conteggio fisso: **`1`, `3`, `5`, `10`, `15`, `20`** strike per candela.
    - Soglia percentuale rispetto al King Node (**P-value**): **`P10`** (aggiunto il 25 set 2026 nel changelog: *"P10 in the Nodes dropdown"*) fino a **`P60`** (`P10`–`P60`; la guida cita *"P15 to P60"*, la doc di GEX VWAP elenca `P60, P50, P40, P30, P25, P20, P15, P10`) — *"that keeps every strike at least that percent of the King Node."*
  - **Projection**: Settings > Projection — *"draws exposure zones ahead of price. It is a positioning scenario, not a probability forecast."*
  - **Sidecars** (barra laterale): **Heatmap** (`Shift+H`, mostra un board derivato su ES/NQ), **Trinity** (`Shift+T`, fino a 10 heatmap affiancate, default `SPXW, SPY, QQQ`, salvate nel layout), **Watchlist**, **Alerts** (`Shift+A`), **Sniper**.

### 1.6 Voci chiave del Changelog Atlas (`changelog-atlas.xml`)

| Data | Voce | Contenuto rilevante (`FATTO`) |
|---|---|---|
| 21 nov 2026 | Session level labels hold steady | Etichette IB e linee NYAM High/Low stabilizzate sui tick live. |
| 21 nov 2026 | Flux Field marks match on futures and ETFs | Su ES/MES/NQ/MNQ le candele hollow outer-band coincidono con SPY/QQQ. |
| 18 nov 2026 | Timmy Trades on stock charts | Su azioni/ETF marca grandi sweep (diamanti) e dark pool (esagoni). |
| 15 nov 2026 | Free plan offers Front and GEX | Piano Free sblocca Expirations=`Front` e Exposure=`GEX`. |
| 15 nov 2026 | Derived GEX nodes use the scheme's colours | I nodi derivati usano i colori dello schema e si distinguono per forma e label. |
| 15 nov 2026 | B-ADJ futures: orbs and sidecars line up | Su futures back-adjusted orbs, livelli derivati e sidecar si allineano alle candele. |
| 15 nov 2026 | Orbs at a zero node update live | Orbs su nodi a valore esattamente 0 ora si aggiornano live. |
| 15 nov 2026 | GEX orbs reach further back on higher timeframes | Sui piani a pagamento gli orbs coprono più storico su 1H/4H/1D/1W. |
| 15 nov 2026 | Session Levels add RTH open and futures PDH/PDL | Aggiunto chip `RTH` (09:30 ET open, off di default) e PDH/PDL RTH sui futures. |
| 15 nov 2026 | VWAP has a NY session anchor | Aggiunta ancora `NY session` (09:30–16:00 ET). |
| 15 nov 2026 | Toolbar keeps workspace name and GEX in view | Su finestre strette la toolbar mantiene visibili workspace name e pulsante `GEX`. |
| 02 nov 2026 | King labels keep their highlight on every source | Con `Match opacity` attivo, il King label di SPX e SPY è evidenziato come SPXW anche fuori sessione. |
| 02 nov 2026 | Matched-colour node labels keep opacity on Safari | Conferma le impostazioni `Match orb Color`, `Match orb Opacity`, `Projection & Label Opacity`. |
| 30 / 14 ott 2026 | Chart labels use " · " and "to" instead of dashes | Separatore `" · "` nelle etichette del chart. |
| 29 ott 2026 | Flow VWAP ±2σ candles setting | Restyling candele oltre bande ±2σ (poi evoluto/affiancato a Flux Field). |
| 28 ott 2026 | Flow VWAP on ES and NQ, with an Anchor setting | Flow VWAP mappato da SPY/QQQ su ES/MES e NQ/MNQ. |
| 24 ott 2026 | Replay sidecars update every second | Sidecar Trinity e Heatmap in Replay aggiornati ogni ~1s. |
| 23 ott 2026 | Narrow Trinity keeps percentages, GEX beside Spot | In Trinity stretto le percentuali restano visibili, stella sul King, pill GEX accanto a Spot. |
| 21 ott 2026 | Dark Pool volume levels and profile on the chart | Aggiunta modalità Volume levels e profilo volume Dark Pool. |
| 20 ott 2026 | King node colour and soft glow | Colore dedicato per King node orb+label e soft glow (disattivabile in Performance mode). |
| 13 ott 2026 | Killzones replace Session Zones | `Killzones` sostituisce Session Zones (ASIA, LNDN, NYAM, NYPM, <= 30m). |
| 13 ott 2026 | Session Levels no longer draws Initial Balance | Initial Balance separato in indicatore dedicato. |
| 09 ott 2026 | Timmy Trades minimum size takes any number | Soglia custom in lotti accetta qualsiasi numero (sotto il minimo dello strumento mostra il minimo). |
| 03 ott 2026 | Node labels no longer overlap session titles | Introdotta card `Labels` in Settings > Levels con overlap avoidance. |
| 25 set 2026 | P10 in the Nodes dropdown | Aggiunta soglia `P10` (10% del King) nel menu Nodes. |

---

## 2. Heatseeker: i concetti fondamentali

### 2.1 Node e unità del valore

- **`FATTO`** (*Heatseeker field guide*, `https://www.skylit.ai/docs/guides/heatseeker`):
  - *"For one ticker, Heatseeker shows **dealer exposure at every strike (rows) and every expiration (columns)**. Each cell is a **node**: a positive or negative dollar value, coloured by size."*
  - Glossario: *"Node: One cell: the exposure at one strike and one expiration."*
- **`FATTO`** (*Skylit AI `llms.txt`*, `https://www.skylit.ai/llms.txt`; *Gamma Exposure Explained*, `https://www.skylit.ai/learn/gamma-exposure`):
  - *"GEX (Gamma Exposure): Measures net notional gamma exposure across options strikes. Positive GEX = dealers stabilize price. Negative GEX = dealers amplify moves."*
  - *"Gamma (Γ) measures the rate of change of delta per $1 move in the underlying."*
  - *"VEX (Vanna Exposure): Measures net notional vanna exposure. Captures how dealers respond to implied volatility changes."*
- **`FATTO`** (*Heatseeker field guide*, `https://www.skylit.ai/docs/guides/heatseeker`, sezione Velocity):
  - I valori sono espressi in dollari (`$25K`, `$100K`, `$500K`, `$1M` per gamma; *"vanna uses five times that"*), e sulle celle del board formattati in `K` o `K/M` (`Cell values`: `Thousands (K)` o `Short (K/M)`).
- **`NON TROVATO`**: la documentazione **non specifica** l'unità normalizzata esatta della formula (es. se il dollar value di `strikes[].value` sia dollari di delta-hedge per variazione di **$1**, per **1 punto**, o per **1%** del sottostante, né il moltiplicatore/normalizzazione esatta usata per VEX).

### 2.2 Convenzione di segno dei dealer, Pika / Barney e Regola del Valore Assoluto

- **`FATTO`** (*Intro to Gamma*, `https://www.skylit.ai/learn/intro-to-gamma`; *Dealer Positioning*, `https://www.skylit.ai/learn/dealer-positioning`; *Heatseeker field guide*, `https://www.skylit.ai/docs/guides/heatseeker`):
  - **Convenzione di segno (punto di vista del dealer):**
    - **`+GEX` (Positive Gamma / Dealer Long Gamma)**: *"Positive dealer GEX: dealers hedge contra-trend. They buy dips and sell rips, which tends to dampen moves and keep price in a range."*
    - **`-GEX` (Negative Gamma / Dealer Short Gamma)**: *"Negative dealer GEX: dealer hedges are pro-cyclical. They sell weakness and buy strength, which tends to amplify moves."*
    - **Sign ≠ direzione:** *"Positive does not mean bullish, negative does not mean bearish. The lessons teach that sign describes how price tends to move through a level."*
  - **Pika Node**: *"Pika: A positive node (the Academy's 'yellow node'). The right-click label marks only the standout ones. Positive means dampened interactions, not bullish."*
  - **Barney Node**: *"Barney: A negative node (the Academy's 'purple node'). The right-click label marks only the standout ones. Negative means volatile interactions, not bearish."*
  - **Avvertenza sui colori del board**: *"On the default palette (viridis), **yellow** is the highest value on the board and **purple** the lowest. Greens and blues sit in between... The colours stretch from the board's lowest value to its highest, so zero has no fixed colour. **Read the number, not the colour.** A purple- or blue-looking cell without a minus sign is still a positive node."*
  - **Absolute Value Rule**: *"The Absolute Value Rule: size determines influence, regardless of sign. When you're looking at the heatmap, don't filter by color first. Look at the largest nodes across the whole structure, then assess whether they're positive or negative... The bigger node wins."* (*Core Concepts*, `https://www.skylit.ai/docs/core-concepts`: *"The larger the absolute value, the stronger the pull it exerts on price."*)

### 2.3 Gerarchia dei nodi: King Node, Gatekeeper, Floor, Ceiling

- **`FATTO`** (*Reading Heatseeker Maps*, `https://www.skylit.ai/learn/reading-heatseeker`; *Core Concepts*, `https://www.skylit.ai/docs/core-concepts`; *Node classification and velocity*, `https://www.skylit.ai/docs/api-reference/node-classification`):
  - **King Node**: *"The King Node is the strike carrying the largest absolute exposure value on the board. Not the largest positive, not the largest negative. The largest absolute. It is the center of structural gravity for the current session."* Marcato con una stella; margine di deflessione tipico su SPX: *"roughly 5–10 points on SPX."*
  - **Gatekeeper**: *"A Gatekeeper is a prominent node that sits between price and the King Node. Its job is not to be the target. Its job is to determine whether price can reach the King Node cleanly or gets stopped in transit."* Regola esatta di classificazione API: *"Any other strike whose absolute `value` is **at least 25% of the King's**."* (Precedenza API: `king` → `gatekeeper` (>=25% del King) → `pika` (3 più grandi positivi rimanenti) → `barney` (3 più negativi rimanenti) → `normal`).
  - **Floor**: *"A **floor** is a large node sitting beneath current price... The strongest floor is always the largest exposure node below spot, not the nearest node, the biggest one."* Può essere positivo o negativo (*Heatseeker field guide*: *"It can be positive or negative"*).
  - **Ceiling**: *"A **ceiling** works the same way in reverse. It's a large node above spot... The strongest ceiling is the largest exposure node above current price."*

### 2.4 Rolling Floor / Ceiling ("roll up", "roll down")

- **`FATTO`** (*Core Concepts*, `https://www.skylit.ai/docs/core-concepts`; *Rolling Floors and Ceilings*, `https://www.skylit.ai/learn/rolling-floors-ceilings`):
  - **Rolling Floor Up**: *"Occurs when we see the downside floor and/or downside price targets decrease in value with the floor moving to a higher strike."* (*"When the largest floor node migrates higher strike by strike across two or three consecutive map updates, the floor is rolling up... A rolling floor up is a bullish structural condition."*)
  - **Rolling Ceiling Down** (il *"QQQ ceiling roll down"* citato dallo youtuber): *"Occurs when we see the upside ceiling and/or upside price targets decrease in value with the ceiling moving to a lower strike."* (*"A rolling ceiling down is the bearish mirror. Each new ceiling forms lower than the last. Dealers are repositioning downward. The range compresses from above... Considered strong presumptive evidence of a bearish thesis playing out."*)
  - Regola operativa: *"One migration across one update is noise. Two consecutive migrations in the same direction are signal. Three is confirmation."*

### 2.5 Air Pocket, Midpoint, Retest e Node Lifecycle

- **`FATTO`** (*Air Pockets, Liquidity Vacuums, and Velocity Mode*, `https://www.skylit.ai/learn/air-pockets-velocity`; *Core Concepts*, `https://www.skylit.ai/docs/core-concepts`; *Node Lifecycle*, `https://www.skylit.ai/learn/node-lifecycle`):
  - **Air Pocket**: *"An air pocket is a zone with low or weak GEX exposure... Air pockets are not targets. They are pathways. You do not trade to an air pocket. You trade through one."* Più violento in gamma negativa, più lento in gamma positiva. Un **Liquidity Vacuum** è *"an extended air pocket. Multiple consecutive zones of low GEX exposure stacked together."*
  - **Midpoint**: *"Midpoints sit between the edges of a range. Direction there is the least clear, which makes them a poor spot for directional risk-to-reward... Trading the midpoint between nodes is trading no-man's-land."*
  - **Node Lifecycle (4 fasi)**:
    1. **Fresh Node**: *"Untested. Price hasn't touched it yet. This is full strength, maximum probability."*
    2. **Tested Node**: *"Price has interacted. A reaction occurred and price pulled back... A portion of the positioning behind that node got absorbed on the test."*
    3. **Delivered Node**: *"Price rejected and moved away. The node did its job... The mechanical obligation behind it has been partially or fully satisfied."*
    4. **Decaying Node**: *"Influence weakens over time with no further price interaction."*
  - **Retest / Tap Probability** (esplicitamente qualificati nella *Heatseeker field guide* come *"teaching guides, not measured results"*): 1° tap (Fresh) ~80%, 2° tap (Tested) ~66%, 3° tap (Delivered) ~33%, oltre il 3° tap livello esaurito.
  - **Real Nodes vs Hedge Nodes**: *"Growth equals intent. Decay equals protection."* I **Hedge Nodes** sono grandi posizioni protettive far OTM tipiche di FOMC/CPI/NFP/earnings, statiche o in lento unwind; i **Real Nodes** crescono nel tempo.
  - **Nota operativa**: *"The board does not flag which levels are delivered and which are fresh, so replay is how you check."*

### 2.6 Rate of Change / Velocity Mode e Trinity Mode

- **`FATTO`** (*Heatseeker field guide*, `https://www.skylit.ai/docs/guides/heatseeker`; *Node classification and velocity*, `https://www.skylit.ai/docs/api-reference/node-classification`):
  - **Velocity Mode**: misura quanto rapidamente cambia l'esposizione di un nodo su timeframe selezionabili: **`1 min`, `5 min`, `10 min`, `15 min`, `1 hour`, `4 hours`, `1 day`** (con `1 day` confrontato con la chiusura della sessione precedente).
  - Semantica: *"'Increasing' means the node is getting bigger, whatever its sign. A negative node going from -100 to -150 is increasing."*
  - Filtri e liste: direzione (`All`, `Increasing`, `Decreasing`), **`Movers`** (ordinati per variazione in dollari), **`Emerging`** (da 0 a non-0) e **`Fading`** (da non-0 a 0), **`Halo · must agree`** (marca strike dove almeno 2 timeframe concordano), **`Minimum size`** (Off default; `% of largest`: 0.5/1/2/5% o `Fixed $`: $25K/$100K/$500K/$1M per gamma, 5× per vanna).
  - Formula API (`velocityPct` su `/v1/heatmap`): `velocityPct = (value - value_5_minutes_ago) / |value_5_minutes_ago| * 100`.
- **`FATTO`** (*Trinity Mode*, `https://www.skylit.ai/learn/trinity-mode`; *Heatseeker field guide*):
  - *"Trinity Mode is a combined heatmap view of SPXW, SPY, and QQQ displayed simultaneously by default, and you can change the instruments."* (Fino a 6 pannelli in Heatseeker, fino a 10 nel sidecar Atlas).
  - Tre scenari: **Full Alignment** (3/3 concordano), **Partial Alignment** (2/3, soglia minima), **Divergence** (tutti in disaccordo → attendere).

### 2.7 Tenor/Scadenze, GEX vs VEX, metodo pubblico vs proprietario

- **`FATTO`** (*Gamma Exposure Explained*, `https://www.skylit.ai/learn/gamma-exposure`; *API Reference*, `https://www.skylit.ai/docs/api-reference/introduction`):
  - **Tenor**: `0DTE` (dominano Gamma e Charm, Vanna quasi zero), `1–7 DTE` (zona di transizione), `>30 DTE` (dominano Vanna/Vega). Gamma scala circa come `1/√T`.
  - **Root degli indici (critico!)**: *"`SPXW` is the PM-settled S&P 500 options (every daily and weekly expiration, 0DTE included), the board the Skylit app's Trinity view uses. `SPX` is only the AM-settled monthlies, so it has no 0DTE or weekly gamma and reads very differently from `SPXW`. The same split applies to `NDXP` / `NDX` and `RUTW` / `RUT`."*
  - **GEX vs VEX**: GEX = sensibilità del delta-hedge al prezzo (supporti/resistenze intraday, 0–5 DTE); VEX = sensibilità del delta-hedge alla volatilità implicita (bias multi-day 5–30+ DTE e giornate con spike di IV).
  - **Cosa dichiarano sul calcolo**: *"market data licensed directly from OPRA, NASDAQ, and CBOE, not resold through a retail aggregator."* (*llms.txt*). *"Exchanges don't report dealer positioning. It is derived: a platform has to estimate which side of each position dealers hold and model the exposure that results."* (*Dealer Positioning*).
  - **Cosa tengono proprietario**: *"Skylit's exposure readings are proprietary, built from years of research into dealer microstructure and how dealers actually position and hedge."* (*Best GEX Tools*). La formula di attribuzione lato dealer e calcolo GEX/VEX **non è pubblica** (`NON TROVATO`); perfino Talon rifiuta di spiegarla (*"It also will not explain how exposure is calculated"*, *Heatseeker field guide*).

---

## 3. I livelli σ (`Day +1σ`, `Wk -1σ`, `Wk -2σ`, `Mo -1σ`)

- **`FATTO`** (*Tempest field guide*, `https://www.skylit.ai/docs/guides/tempest`, sezione *"Expected moves on your chart"*):
  - **Indicatore che li disegna su Atlas**: plugin **Tempest** (Atlas > Plugins > **Tempest**), in modalità **Levels** (*"Horizontal price lines at the range options priced at a fixed moment, drawn like Heatseeker's exposure levels and following zoom and pan"*).
  - **Volatilità usata**: **SVX** / varianza implicita (*"from implied variance"*) calcolata dalla catena opzioni del simbolo (`GET /v1/vol/cones`). Per S&P Tempest usa il root `SPXW`, per Nasdaq-100 usa `NDXP` (*"Tempest keys the S&P complex on the option root `SPXW` and Nasdaq-100 on `NDXP`"*).
  - **Prezzo di riferimento (fissi intraday, non si muovono col prezzo)**:
    - **`Daily range` (`Day ±1σ`, opz. `±2σ`)**: *"today's 1σ range as priced at the prior close"* (dalla chiusura precedente alla chiusura di oggi).
    - **`Weekly range` (`Wk ±1σ`, opz. `±2σ`)**: *"this week's range as priced at last week's final close"* (dalla chiusura finale della settimana scorsa a quella di questa settimana).
    - **`Monthly range` (`Mo ±1σ`, opz. `±2σ`)**: *"this month's range as priced at the last monthly expiration's close (the third Friday), running to the next one."*
    - **`±2σ lines`** (opzionali): *"the 95% edges of each."*
  - **Distinzione Cones vs Levels**: i **Cones** partono dal prezzo corrente (si muovono ad ogni tick: *"range from now"*); i **Levels** partono dalla chiusura passata e restano fissi tutta la giornata (*"range from the close"*).
  - **Impostazioni del plugin Tempest su Atlas**:
    - `Show`: `Cones`, `Levels` (`Daily` / `Weekly` / `Monthly` range, `±2σ lines`), o `Both`.
    - `Cone horizons`: `Today`, `Next day`, `This week`, `Monthly`, `30 days` (default: `Today + This week`).
    - `Bands`: `68%` (1σ), `95%` (2σ), `Labels`, `Out-of-range note` (on di default), `Band opacity`.
    - `Skew` ("each side as priced", on di default) ed `Events` (earnings, FOMC, CPI, on di default).
    - `Compare with priced` (off di default): `Reference cone`, `Weekly reference`, `Monthly reference`, `Open reference` (snapshot 09:40 ET), `Move vs priced` readout (`Moved`, `Time used`, `Pace`, `Options now`, `Touch +1σ / -1σ`).
    - `Cone at replay time` e `Pin` (congela il cono e mostra scorecard).
- **`FATTO`** (*Atlas field guide*, `https://www.skylit.ai/docs/guides/atlas`): esiste anche un plugin a pagamento separato, **The Quiet Calf**, che include `Std Legs` (*"an analyst's standard-deviation ranges"*), ma *"It is not on sale yet"*. I livelli `Day +1σ`, `Wk -1σ`, `Wk -2σ`, `Mo -1σ` dello screenshot corrispondono alla nomenclatura e ai tre orizzonti di **Tempest Levels** (`INFERENZA` fortemente supportata dai tre orizzonti `day`/`week`/`month` e `±1σ`/`±2σ` di Tempest).
- **`NON TROVATO`** (`"fx 7/11"` nello screenshot): la stringa esatta `"fx 7/11"` non compare in nessun documento né changelog di Skylit. (`INFERENZA`: potrebbe essere un'etichetta personalizzata/script o un'etichetta di Flux Field/Dark Pool con data `7/11`, ma non è confermabile dalle fonti).

---

## 4. Gli altri indicatori della schermata

Tutte le informazioni seguenti sono **`FATTO`** dalle rispettive pagine di `https://www.skylit.ai/docs/atlas/indicators/*` e da `changelog-atlas.xml`.

### 4.1 Session Levels (`https://www.skylit.ai/docs/atlas/indicators/session-levels`)

- **Famiglie attive di default**: `Asia`, `Prev Day`, `Opens`. Tutte le altre partono spente (`Off`).
- **Mappatura su ETF/Indici**: su `SPY, SPXW, QQQ, IWM, DIA, GLD, SLV` i livelli vengono presi dal future corrispondente e mappati sul prezzo del simbolo. Su futures, `Prev Day High/Low` è disponibile accanto ai livelli ETH (changelog 15 nov 2026) e usa il settlement ufficiale CME per la chiusura daily (changelog 3 nov 2026).

| Famiglia | Livelli (label corta) | Definizione oraria (fuso) | Default |
|---|---|---|---|
| **Asia** | High, Low (`ASH` / `ASL`) | **19:00–02:00 ET** (live nella finestra, poi fissa) | **On** |
| **London** | High, Low (`LSH` / `LSL`) | **08:00–16:30 London time (UK)**, DST-aware | Off |
| **Prev Day** | High, Low, Close (`PDH`/`PDL`/`PDC`); ETH (`EPDH`/`EPDL`/`EPDC`) | Sessione RTH precedente **09:30–16:00 ET** (early-close aware); ETH usa sessione estesa | **On** (RTH) / Off (ETH) |
| **Week** | High, Low (`WH`/`WL`) + ETH | Dall'apertura settimanale corrente | Off |
| **Prev Week** | High, Low (`LWH`/`LWL`) | Settimana precedente Lun–Ven | Off |
| **Month** | High, Low (`MH`/`ML`) + ETH | Dal 1° del mese corrente | Off |
| **Prev Month** | High, Low (`LMH`/`LML`) | Mese solare precedente | Off |
| **Opens** | Midnight (`MO`), Weekly (`WO`), Monthly (`MOP`), RTH Open (dal 15 nov 2026) | `MO` = **00:00 ET**; `WO` = **Domenica 18:00 ET**; `MOP` = prima apertura del mese; `RTH` = **09:30 ET** | **On** (`MO`, `WO`) / Off (`MOP`, `RTH`) |
| **Swing** | High, Low (`SWH`/`SWL`) + ETH (`ESWH`/`ESWL`) | Massimo/minimo ultime `N` sessioni RTH completate (default `N=5`, range 1–20) | Off |
| **Premarket** | High, Low (`PMH`/`PML`) | **04:00–09:30 ET** (non presente sui futures 24h) | Off |
| **Overnight** | High, Low (`OVNH`/`OVNL`) | **18:00 ET** sera precedente – **09:30 ET** apertura | Off |

- **Altre impostazioni**: `Labels` (**Short** default, Full), `Show labels` (**Always** default, On hover, Off), `Opacity` (10%–**100%**), `Windows` personalizzabili (`HHMM-HHMM`), `Shade Asia session` (**Off**), `Shade London session` (**Off**), `Shade opacity` (0.02–0.4, default **0.1**).

### 4.2 Killzones (`https://www.skylit.ai/docs/atlas/indicators/killzones`)

Disegna box attorno ai range di sessione con linee di High e Low (etichette come `"ASIA High"`, `"LNDN High"`, `"NYAM High"` / `"NYAM Low"`, identiche allo screenshot). Tutti gli orari sono **New York time (ET, DST-aware)**. Funziona solo su timeframe **≤ 30 minuti**.

| Killzone | Orario default (ET) | Default |
|---|---|---|
| **ASIA** | 20:00 – 00:00 | **On** |
| **LNDN** | 02:00 – 05:00 | **On** |
| **NYAM** | 09:30 – 11:00 | **On** |
| **NYL** (lunch) | 12:00 – 13:00 | Off |
| **NYPM** | 13:30 – 16:00 | **On** |
| **RTH** | 09:30 – 16:00 | Off |

- **Impostazioni**: Label/Hours/Color per sessione; `Opacity` (0.04–0.6, default **0.16**); `Sessions to keep` (1–20, default **3**); `Extend pivots` (**Until taken** default — la linea si ferma alla prima barra che la attraversa — oppure `Past taken`); `From which sessions` (**Most recent** default, All); `Labels` (**On** default, Off); `Separators` (**Off** default, On — linea tratteggiata a 18:00 ET su futures, 09:30/04:00 ET su azioni).

### 4.3 VWAP (`https://www.skylit.ai/docs/atlas/indicators/vwap`)

- **Anchor**: **Session** (default), **NY session** (09:30–16:00 ET, aggiunto nel changelog 15 nov 2026), Week, Month, Quarter, Year (su azioni anche earnings/dividend/split).
- **Source**: **hlc3** (default), Close.
- **Bands**: fino a 3 coppie, **Off** di default; `Band basis`: **Standard deviation** (default, σ pesata per volume) o Percent; `Multipliers`: **1, 2, 3** di default.
- Su `SPXW` (privo di volume proprio) usa il volume del future `ES`.

### 4.4 EMA (`https://www.skylit.ai/docs/atlas/indicators/ema`)

- **Period**: **9** (default), intero 1–5.000 (nello screenshot è configurata a **21**).
- **Offset**: **0** (default), da -500 a +500 barre.
- **Stile**: Colour, Width (**1** default, 2–4), Style (**Solid** default, Dashed, Dotted), Opacity (10%–**100%**), Label (**Always** default, On hover, Off). Calcolata sul `close`, seed iniziale con SMA del periodo.

### 4.5 Timmy Trades (`https://www.skylit.ai/docs/atlas/indicators/timmy-trades`)

- **Definizione**: *"The largest aggressive trades on the major CME futures, marked on the chart at their price, sized by lots and coloured by side... A mark is one **exchange match event**: all the fills that share one exchange timestamp on one side. It is not one order."*
- **Futures coperti**: **`ES, NQ, MES, MNQ, CL, GC, RTY, YM, SI`** (dal 18 nov 2026 anche sweep/dark pool su azioni/ETF). Solo intraday **1m–4H** (no daily, tick o secondi).
- **Impostazioni e default**:
  - `Minimum`: **Auto** (default, mostra solo i più grandi eventi della sessione) o `Custom` (soglia in lotti; dal 9 ott 2026 accetta qualsiasi numero, ma sotto il minimo tracciato per lo strumento mostra il minimo). *Nota:* i valori numerici delle soglie `Auto` e i minimi per strumento sono **`NON TROVATO`**.
  - `Bursts`: **On** (default), Off — aggrega eventi ravvicinati dello stesso lato sulla stessa barra in un unico mark con somma lotti.
  - `Shape`: **Diamond** (default), Square, **Circle** (nello screenshot le bolle tonde corrispondono a `Circle` — `INFERENZA`).
  - `Size`: 25%–200%, default **70%**.
  - `Placement`: **On candle** (default), By time.
  - `Opacity`: 10%–**100%**. `Fill`: **Auto** (default), Solid, Hollow. `Border`: **Side colour** (default), Background, None.
  - `Colors`: Source **Candles** (default: buy = colore candela up, sell = colore candela down, lato sconosciuto = grigio) o Custom; Fill opacity **60%**, Border **100%** a **1 px**.
  - `Size labels`: **On** (default), Off; `Label position`: **On mark** (default), Beside.

### 4.6 GEX VWAP (`https://www.skylit.ai/docs/atlas/indicators/gex-vwap`) e VEX VWAP

- **Definizione**: *"GEX VWAP draws the **centre of gravity of dealer positioning** directly on the price chart... Despite the name, this is **not a volume VWAP**."* Ricalcolato ogni minuto senza smoothing dal board delle opzioni.
- **Linee**: `Centre` (centro di gravità), `Upper` (peso sopra il centro), `Lower` (peso sotto il centro), `Envelope` (opzionale: estremi raggiunti dalla banda).
- **Impostazioni e default**: `Expirations` (**Front only** default, 1W, 1M, 3M, 6M, All); `Nodes` (**All** default, P60..P10); `Band` (**Band + centre** default, Centre only); `Envelope` (**Off** default, Opening window 8–60 min default 15 dopo 09:30 ET, Session). Su `SPXW`: opzione **Trinity combine** (con `QQQ coef` default 0.5 su VEX VWAP).

### 4.7 Flux Field (`https://www.skylit.ai/docs/atlas/indicators/flux-field`)

- **Definizione**: *"Skylit's proprietary fair-value line, with an inner band, an outer band and an optional extreme band around it."*
- **Futures**: *"On ES/MES and NQ/MNQ the line is SPY's or QQQ's Flux Field scaled onto the future's price, labelled SPY Flux Field or QQQ Flux Field, regular hours only."*
- **Impostazioni e default**: `Anchor` (**Auto** default = Session intraday / Month su 1D+, Session, Week, Month, Quarter, Year); `Center line` (Amber, solid, width 2); `Inner band` (**On**), `Outer band` (**On**), `Extreme band` (**Off**); `Bands` (dashed, width 1, amber); `Shading` (**Off**, opacity **8%**); `Outer band candles` (**Off** — ricolora candele oltre la banda esterna); `Price label` (**On**). Esposto via API: `GET /v1/underlying/{ticker}/flux-field`.

### 4.8 Dark Pool (`https://www.skylit.ai/docs/atlas/indicators/dark-pool`)

- **Definizione**: linee orizzontali ai prezzi dei maggiori blocchi off-exchange (FINRA TRF), etichettate con nozionale e data (es. `DP SPY $2.20B · 5/15`). Dal 21 ott 2026 include anche modalità `Volume levels` e profilo volume.
- **Futures**: mappati dal rispettivo ETF (`ES`/`SPX` ← `SPY`, `NQ`/`NDX` ← `QQQ`, `YM` ← `DIA`, `RTY` ← `IWM`, `GC` ← `GLD`, `SI` ← `SLV`).
- **Impostazioni e default**: `Top N` (1, 2, **3** default, 5, 10); `Lookback` (10d, 15d, 20d, 30d, **45d** default, 90d, 180d); `Label` (**Always** default, On hover).

### 4.9 Flow (`https://www.skylit.ai/docs/atlas/indicators/flow`)

- **Definizione**: subpane con premio opzioni per barra (call sopra zero, put sotto zero). Fino a 4 istanze per chart; cliccando una barra si apre il **Flow Bucket**.
- **Impostazioni (tutte aperte di default)**: `Leg Count` (Single, Multi), `Trade Type` (Sweep, Non-Sweep), `Moneyness` (ITM, ATM, OTM), `Trade Side` (Bid, Mid, Ask), `DTE` (min/max, blank), `Premium` (min/max, blank), `Flow Score %` (0–100, blank), `Sweep C/P Ratio` (**Off** default, On), `Calls color` / `Puts color` (dal 21 nov 2026, default = colori candele).

---

## 5. L'API e il server MCP

### 5.1 Architettura, autenticazione, limiti e simboli per piano (`FATTO`)

Fonti: `skill-api.md`, *API Reference* (`https://www.skylit.ai/docs/api-reference/introduction`), *Authentication* (`.../authentication`), *Plans and credits* (`.../plans-and-credits`), *Rate limits and retries* (`.../rate-limits-and-retries`).

- **Base URLs**:
  - `https://api.skylit.ai` → **Heatseeker**, **Flowseeker** (alias `https://flow-api.skylit.ai`), **Tempest** (`/v1/vol/*`).
  - `https://atlas-api.skylit.ai` → **Atlas** (barre OHLCV e simboli).
  - `https://mcp.skylit.ai/mcp` → **Skylit MCP server** (streamable HTTP).
- **Autenticazione**: esclusivamente header `Authorization: Bearer <SKYLIT_API_KEY>` (una sola chiave vale per tutti i prodotti; `X-API-Key` e query string danno `401`). Su MCP è supportato anche OAuth ("Sign in with Skylit").
- **Crediti e rimborsi**: `1 credito = $0,001`. Header `X-Credits-Remaining` su ogni risposta a pagamento. **Qualsiasi errore `4xx`/`5xx` viene rimborsato automaticamente.**
- **Rate limits** (leggibili dinamicamente via `GET /v1/account`, gratis):
  - **Pro, Developer, Initiate, Community**: **120 req/min per chiave**, fino a **5 chiavi** (600 req/min per account), condivisi su tutti gli host Skylit. Nessun daily cap.
  - **Invite code**: 60 req/min per chiave, 2 chiavi (120/account), no Tempest.
  - Header di risposta: `X-RateLimit-Limit`, `X-RateLimit-Remaining`, `X-RateLimit-Reset` (Unix sec), `Retry-After` (su 429 di concorrenza/stream e 503).
  - Concorrenza: storico `/v1/historical` max `limits.historicalInFlight` (consigliato 1–2 in parallelo; la 3ª dà `429`). Stream Heatseeker: max **10 simboli/connessione**, max **25 simboli concorrenti/account per server**, durata massima **1 ora** (poi evento `reconnect` con `Last-Event-ID`).
- **Simboli per piano**:
  - **Pro / Developer**: tutti i simboli (5.000+ ticker Heatseeker) + tutti gli endpoint incluso **Tempest** (`/v1/vol/*`).
  - **Initiate**: i **63 simboli indici/ETF** (inclusi `SPX, SPXW, SPY, NDX, NDXP, QQQ, RUT, RUTW, VIX, IWM, DIA, GLD, SLV`, ETF settoriali/macro), Heatseeker + Flowseeker + Atlas + storico + stream + MCP; **NO Tempest** (`403 not_entitled`).
  - **Community**: solo Flowseeker e relativi tool MCP.
  - **FUTURES SU API/MCP — LIMITAZIONE CRITICA**: *"Futures (for example ES, NQ and their micro contracts) aren't available through the API or MCP on any plan. Requests for a futures symbol return `403 not_entitled` at no charge, and symbol search doesn't list them."*

### 5.2 Endpoint utili per ricostruire la schermata

#### A. Heatseeker (`https://api.skylit.ai`)

| Endpoint | Scopo | Parametri principali | Costo | Cache / Limiti |
|---|---|---|---|---|
| `GET /v1/heatmap` | Snapshot live per-strike (fino a 10 simboli) + `velocityPct*` | `symbols` (req, max 10), `metric` (`gamma`\|`vanna`), `maxStrikes` (def 92, max 1000 o `all`), `maxExpirations` (def 5, max 60 o `all`), `expirations` (`YYYY-MM-DD,...`), `includeEmpty` (def `false`), `layout` (`net`\|`matrix`), `velocity` (`nodes`), `velocityRank` | **1 credito / chiamata** (1–10 simboli) | Cache 5s; timeout 20s (`504` rimborsato) |
| `GET /v1/stream` | **Streaming SSE live** (`text/event-stream`, v2 fino a 10 simboli) | `symbols` (max 10, v2), `metric`, `maxStrikes`, `maxExpirations`, `expirations`, `includeEmpty`, `layout`, `Last-Event-ID` / `lastEventId` | **N crediti apertura + N crediti/min** (N = n° simboli) | Max 10 simb/conn, 25 simb/server, durata max **60 min** (poi `reconnect`) |
| `GET /v1/gex/levels` | Solo nodi classificati (`king`, `gatekeeper`, `pika`, `barney`) + `summary` (walls, flip) | Come `/v1/heatmap` (`symbols` max 10, `metric`, `maxStrikes`, `maxExpirations`, `expirations`) | **1 credito / chiamata** | Cache 5s |
| `GET /v1/historical` | Replay singolo istante passato (dal `2023-03-28`, risoluzione `1s` o `1m`) | `symbols` (max 10), `at` (req, RFC3339), `metric`, `maxStrikes`, `maxExpirations`, `expirations`, `layout` | **5 crediti / chiamata** | Max `historicalInFlight` in parallelo (1–2) |
| `GET /v1/historical/range` | Replay bulk di tutti gli snapshot in finestra **max 15 minuti**, **max 5 simboli** | `symbols` (max 5), `from` (RFC3339, max 365gg fa), `to` (max `from`+15m), `metric`, `maxStrikes`, `maxExpirations`, `expirations` | **25 crediti / chiamata** | Gzip supportato; `1s` se disponibile, altrimenti `1m` |
| `GET /v1/stats/daily` | Statistiche giornaliere (spot OHLC, min/max cell, `peakAbsMean`) | `symbols` (max 50), `from`, `to` (max 31gg), `extended` (`false` 09:30–16:00 ET / `true` 04:00–20:00 ET), `metric` | **5 crediti / chiamata** | Max 400 symbol-sessions |
| `GET /v1/symbols` | Catalogo simboli, metriche e date storico | Nessuno | **0 (gratis)** | — |
| `GET /v1/account` | Saldo crediti e limiti correnti del piano | Nessuno | **0 (gratis)** | — |

**Esempio risposta `GET /v1/heatmap?symbols=SPY&metric=gamma`** (*Live per-strike heatmap*, `https://www.skylit.ai/docs/api-reference/heatmap/live-per-strike-heatmap-one-or-more-symbols`):
```json
{
  "data": {
    "symbols": [{
      "symbol": "SPY",
      "asOf": "2026-05-22T14:31:00Z",
      "spot": 591.23,
      "previousClose": 589.1,
      "priceChange": 2.13,
      "priceChangePercent": 0.36,
      "expirations": ["2026-05-22", "2026-05-23", "2026-05-30"],
      "strikes": [
        { "strike": 590, "value": 1894300.4, "nodeType": "king", "velocityPct": 12.4, "velocityPctSigned": 12.4, "velocityPctMagnitude": 12.4 },
        { "strike": 595, "value": 642100.2, "nodeType": "gatekeeper", "velocityPct": -3.1, "velocityPctSigned": -3.1, "velocityPctMagnitude": -3.1 },
        { "strike": 585, "value": -88010, "nodeType": "normal", "velocityPct": -0.4, "velocityPctSigned": -0.4, "velocityPctMagnitude": 0.4 }
      ]
    }]
  },
  "meta": { "metric": "gamma", "resolution": "1s", "mode": "live", "cached": false }
}
```
*(Con `layout=matrix` viene aggiunto `matrix[i][j]`, dove `matrix[i][j]` è lo strike `i` alla scadenza `j` e la somma di riga è `strikes[i].value`.)*

**Esempio risposta `GET /v1/historical/range`** (`https://www.skylit.ai/docs/api-reference/heatmap/replay-every-snapshot-in-a-window-up-to-15-minutes-5-symbols`):
```json
{
  "data": {
    "from": "2026-03-05T14:30:00Z",
    "to": "2026-03-05T14:30:01Z",
    "symbols": [{
      "symbol": "SPY",
      "axes": [{ "id": 0, "strikes": [510, 512, 515], "expirations": ["2026-03-05", "2026-03-06"] }],
      "frames": [
        { "asOf": "2026-03-05T14:30:00.000Z", "axis": 0, "spot": 512.4, "previousClose": 510.02, "values": [88010, 1500200, 410000] },
        { "asOf": "2026-03-05T14:30:01.000Z", "axis": 0, "spot": 512.43, "previousClose": 510.02, "values": [87120.5, 1502113.2, 409877.1] }
      ]
    }]
  },
  "meta": { "metric": "gamma", "resolution": "1s", "mode": "historical", "cached": false }
}
```

**Eventi SSE `GET /v1/stream` (v2)**: `connected`, `resumed`, `snapshot` (`SymbolHeatmap` + `lagged`), `velocity` (movers/halo ogni ~3s), `symbol_unavailable`, `credits`, `closed`, `reconnect` (dopo 60m), `: ping` ogni 15s. **Non esiste WebSocket**: lo streaming Skylit è **SSE (`text/event-stream`)**.

#### B. Atlas (`https://atlas-api.skylit.ai`) — OHLCV (solo azioni/ETF/indici, NO futures)

| Endpoint | Scopo | Parametri principali | Costo | Note / Limiti |
|---|---|---|---|---|
| `GET /v1/history` | Barre OHLCV in formato TradingView UDF (`s, t, o, h, l, c, v`, più `bv, sv, uv` su azioni) | `symbol`, `resolution` (`1,2,3,5,10,15,30,45,60,120,240,480,D,W`), `from`, `to` (Unix sec), `extended` (def `false`) | **1 credito** | Max 90 gg trading (tier 1m), 720 gg (tier 1h), 2.600 gg (tier 1d). Futures → `403 not_entitled` |
| `GET /v1/stream/bars` | **SSE live barre OHLCV** (fino a 10 simboli) | `symbols` (max 10), `resolution` (`1,2,3,5,15,30`), `Last-Event-ID` | **1/simb apertura + 1/simb/min** | Abilitato per account (`403 stream_not_enabled`); durata max 60m; no futures |
| `GET /v1/search` | Ricerca simboli | `query`, `limit` (def 25, max 500), `kinds` | **1 credito** | Futures non listati su alcun piano |
| `GET /v1/symbols` | `LibrarySymbolInfo` di un ticker | `symbol` | **1 credito** (`INFERENZA`/standard Atlas) | — |
| `GET /v1/config` / `/v1/time` | Config UDF / server time | Nessuno | **0 (gratis)** | — |

#### C. Tempest & Flowseeker (`https://api.skylit.ai`) — per gli altri layer dello screenshot

| Endpoint | Layer corrispondente | Parametri principali | Costo | Note |
|---|---|---|---|---|
| `GET /v1/vol/cones` | Livelli σ (`Day/Wk/Mo ±1σ, ±2σ` in `levels[]`) e Cones (`horizons[]`) | `symbols` (max 10, es. `SPXW,NDXP,SPY,QQQ`) | **1 credito** | Richiede piano con **Tempest** (Pro o Developer) |
| `GET /v1/vol/stream` | SSE live Tempest | `symbols` (max 10), `modules`, `market` | **1 apertura + 1/min** | Push ogni ~1m sui più attivi; richiede Tempest |
| `GET /v1/underlying/{ticker}/flux-field` | Indicatore **Flux Field** | `interval` (def `1D`, max 30D @ 1m), `resolution` (`1min`\|`1d`), `anchor`, `date`, `limit` | **1 credito** | — |
| `GET /v1/dark-pool/top-prints/{ticker}` | Linee **Dark Pool** (top prints) | `top_n` (def 5, max 20), `lookback_days` (def 45, max 180), `as_of_date` | **3 crediti** | — |
| `GET /v1/dark-pool/levels/{ticker}` | Dark Pool volume levels | `lookback_days` (def 30), `bucket`, `mode` (`all`\|`peaks`), `limit` | **3 crediti** (`INFERENZA` da MCP/tier; verificare OpenAPI) | — |
| `GET /v1/flow/{ticker}` / `GET /v1/flow/stream` | Subpane **Flow** (REST / SSE) | Filtri per `min_premium`, `option_type`, `trade_type`, `moneyness`, `min_dte`/`max_dte`, `min_flow_score` | REST **1 credito** | SSE live flow disponibile su `/v1/flow/stream` |

### 5.3 Server MCP (`https://mcp.skylit.ai/mcp`)

- **`FATTO`** (*Skylit MCP server*, `https://www.skylit.ai/docs/mcp/overview`; *Tool Catalog*, `.../mcp/tools`; *Intelligence tools*, `.../mcp/intelligence`):
  - Transport: **streamable HTTP** (stateless, JSON-RPC su `POST`, risposte JSON o SSE).
  - Tool Heatseeker: `heat_heatmap` (1 cr), `heat_levels` (1 cr), `heat_historical_heatmap` (5 cr), `heat_stats_daily` (5 cr), `heat_symbols` (0 cr). Wrap 1:1 con gli endpoint REST, stesso costo in crediti.
  - Tool Tempest (`tempest_cones` 1 cr, `tempest_sigma` 1 cr, ecc.) e Flowseeker (`flux_field` 1 cr, `dark_pool_top_prints` 3 cr, `flow_feed` 1 cr, ecc.).
  - **Atlas (OHLCV) NON è ancora sul server MCP** (*"Atlas (OHLCV price bars) isn't on the MCP server yet; use the Atlas REST API"*).
  - Toolset compatto `?toolset=intelligence`: `explain_levels` (1 cr), `vol_context` (2 cr), `whats_changed` (6 cr), `market_brief` (5 cr), `flow_context` (9 cr).

### 5.4 Conto dei crediti mensili: `SPX, SPXW, SPY, NDX, NDXP, QQQ` al minuto

Ipotesi: **6 simboli** (`SPX,SPXW,SPY,NDX,NDXP,QQQ`), seduta di cassa di **390 minuti** (09:30–16:00 ET), **21 sedute/mese** = **8.190 minuti/mese**. Valore nominale: `1 credito = $0,001`.

| Modalità di acquisizione | Costo per chiamata / minuto | Crediti / seduta (390 min) | Crediti / mese (21 sedute) | Valore nominale ($0,001/cr) | Copertura con piano **Developer** ($349/m, 100k cr/m) | Copertura con piano **Initiate** ($349/m, 5k cr una tantum + pack) |
|---|---|---:|---:|---:|---|---|
| **A1. Polling REST `GET /v1/heatmap` (1 call/min per tutti i 6 simboli, solo GEX)** | 1 cr / chiamata (batch fino a 10 simboli) | **390** | **8.190** | $8,19 | **Incluso** (8,2% dei 100k cr) | 1 pack da **$50** (55k cr) dura **~6,7 mesi** (~$7,45/mese) |
| **A2. Polling REST `GET /v1/heatmap` (GEX + VEX: 2 call/min)** | 2 cr / min | **780** | **16.380** | $16,38 | **Incluso** (16,4% dei 100k cr) | 1 pack da **$50** (55k cr) dura **~3,3 mesi** (~$14,90/mese) |
| **B1. Stream SSE `GET /v1/stream` (v2, 6 simboli, solo GEX)** | 6 cr/min + 6 cr/apertura (7 aperture/seduta con reconnect ogni 60m) | **2.340** (minuti) + 6..42 (aperture) = **2.346–2.382** | **49.140–50.022** | $49,14–$50,02 | **Incluso** (~50% dei 100k cr) | Serve ~1 pack da **$50/mese** (55k cr) o $150 ogni ~3,5 mesi |
| **B2. Stream SSE `GET /v1/stream` (GEX + VEX: 2 stream da 6 simboli)** | 12 cr/min + aperture | **4.692–4.764** | **98.532–100.044** | $98,53–$100,04 | **Al limite** (98,5%–100% dei 100k cr) | ~2 pack da $50/mese o 1 pack da $150 ogni ~1,7 mesi |
| **Opzionale: Tempest `GET /v1/vol/cones` (livelli σ fissi, 1 call/giorno)** | 1 cr / chiamata (batch `SPXW,NDXP,SPY,QQQ`) | **1** | **21** | $0,02 | **Incluso** (Tempest abilitato) | **Non disponibile** (`403 not_entitled` su Initiate) |
| **Opzionale: Backfill intera seduta via `GET /v1/historical/range`** | 25 cr / 15m / max 5 simb (26 finestre × 2 call = 52 call) | **1.300** | **27.300** (se fatto ogni giorno) | $27,30 | Incluso se combinato con A1/A2 | Extra su credit pack |

**Nota tecnica sul confronto A1 vs B1:** per aggiornamenti al minuto, il **polling REST batch (`GET /v1/heatmap?symbols=SPX,SPXW,SPY,NDX,NDXP,QQQ`) costa 6× meno dello stream SSE** (8.190 vs ~50.000 crediti/mese), perché `/v1/heatmap` addebita 1 credito a chiamata fino a 10 simboli mentre `/v1/stream` addebita 1 credito *per simbolo* al minuto (in cambio di aggiornamenti push sub-minuto a ogni cambio del board). I pacchetti di crediti extra costano **$50 = 55.000 cr** ($0,000909/cr), **$150 = 175.000 cr** ($0,000857/cr), **$400 = 480.000 cr** ($0,000833/cr), validi 12 mesi.

---

## 6. Piani e prezzi (`FATTO`)

Fonti: `llms.txt` (`https://www.skylit.ai/llms.txt`), *What Is Skylit?* (`https://www.skylit.ai/learn/what-is-skylit`), *Plans and credits* (`https://www.skylit.ai/docs/api-reference/plans-and-credits`).

| Piano | Prezzo mensile | 3 mesi | 6 mesi | 12 mesi | Web App inclusa | API & MCP inclusi |
|---|---|---|---|---|---|---|
| **Community** | **$149/m** | $379 ($126/m) | $669 ($112/m) | $1.079 ($90/m) | Discord + Heatseeker Bot, Flowseeker, Nexus, Academy, Live Stages, Aegis (Glitch+Stages). **NO Heatseeker web, NO Atlas, NO Talon, NO Tempest** | Solo Flowseeker + MCP; 5.000 cr una tantum, poi pack |
| **Initiate** | **$349/m** | $899 ($300/m) | $1.569 ($262/m) | $2.499 ($208/m) | Tutto Community + Heatseeker web (**63 simboli indici/ETF** inclusi SPX, SPXW, SPY, NDX, NDXP, QQQ) + **Atlas per indici e futures** (*vedi nota sotto*) | I 63 simboli indici/ETF (Heatseeker, Flowseeker, Atlas, replay, `/v1/historical/range`, stream, MCP); **NO Tempest**; 5.000 cr una tantum, poi pack |
| **Pro** | **$699/m** | $1.799 ($600/m) | $3.149 ($525/m) | $4.999 ($417/m) | Tutto Initiate + Heatseeker **5.000+ ticker**, **Atlas completo**, **Talon**, **Tempest**, 1:1 Success Sessions | **Tutti i simboli e tutti gli endpoint** (incluso Tempest) + **100.000 crediti/mese** |
| **Developer** | **$349/m** | `NON TROVATO` | `NON TROVATO` | `NON TROVATO` | Discord + Live Stages. **NO web app** (niente Heatseeker, Atlas, Talon, Tempest nel browser) | **Identico a Pro**: tutti i simboli, tutti gli endpoint incluso **Tempest**, **100.000 crediti/mese** |

- **Discrepanza documentale rilevata (`FATTO`):** *Atlas field guide* (`https://www.skylit.ai/docs/guides/atlas`) riporta *"Atlas comes with the Pro plan. On other plans the page shows 'Available to Pro Tier only'"*, ma le pagine più recenti (`llms.txt`, *What Is Skylit?*, e i changelog Atlas del 1° ott e 15 nov 2026) confermano che **Initiate include Atlas per indici e futures** (e perfino singoli titoli senza overlay Exposure), e il piano Free offre Atlas con `Front` e `GEX`.
- **Minimo per avere Atlas web con futures e GEX**: **Initiate** ($349/mese, o $208/mese su piano annuale). Per avere in Atlas anche i **livelli σ di Tempest** serve **Pro** ($699/mese, o $417/mese annuale).
- **Minimo per avere solo i dati via API**:
  - **Developer ($349/mese)** è la scelta più efficiente se servono i dati completi per ATAS: a parità di prezzo mensile di Initiate include **100.000 crediti/mese** (reset il 1° del mese) e **Tempest** (`/v1/vol/cones` per `Day/Wk/Mo ±1σ, ±2σ`).
  - **Initiate annuale ($208/mese) + credit packs ($50 ogni ~6,7 mesi con polling REST)** è l'opzione più economica in assoluto (~$215/mese effettivi) **se si rinuncia a Tempest** (i 6 simboli `SPX, SPXW, SPY, NDX, NDXP, QQQ` sono tutti coperti da Initiate).

---

## 7. Termini d'uso (`api-terms.html`, `terms.html`)

*Solo citazioni dirette dai documenti scaricati (`Last updated: September 29, 2026`). Nessun parere legale.*

### 7.1 Uso personale via API e visualizzazione in software proprio (`api-terms.html`)
- **§1 (Your key is personal):** *"A key is issued to one person, for that person's use. Do not share, sell, lend or publish your key, or build it into software that other people use. Scripts, bots and AI agents that act only for you are fine. You are responsible for everything done with your key."*
- **§2 (Personal and research use):** *"Without any further license, you may: Use API Data for your own trading, investing, research and education; Build private tools, dashboards, alerts, models and agents that serve only you; Combine API Data with your own data and methods to create your own signals, indicators, scores and analysis ('Derived Works')."*
- **§5 (Derived Works):** *"Your Derived Works, including your code, ideas and signals, belong to you. Skylit and its licensors keep all rights in API Data and in the methods behind it. If a Derived Work can stand in for API Data, or API Data can be recovered from it, it counts as API Data under these API Terms. That includes a rescaled, smoothed, delayed or renamed version of a Skylit series."*

### 7.2 Condivisione, uso commerciale e redistribuzione (`api-terms.html`, `terms.html`)
- **API Terms §3 (Sharing what you build, with attribution):** consente di condividere gratuitamente *"Charts, screenshots, commentary, research, papers and backtest results"* e *"Open-source code that calls the API, as long as each user brings their own key"* con attribuzione visibile `"Data: Skylit"` o `"Powered by Skylit"` + link a `skylit.ai`. Esclude espressamente: *"Real-time or near-real-time feeds, or systematic or scheduled publication"*, *"Bulk data: tables, files, datasets or time series of API Data"*, *"Raw exchange data (prices, quotes, trades) beyond incidental amounts"*.
- **API Terms §4 (Commercial use needs a license):** *"You need a written commercial license from Skylit before you: Charge for, or earn revenue from, anything that uses API Data or Derived Works... Provide API Data or Derived Works to other people through an app, bot, website, API or agent, even for free, beyond the attributed sharing in section 3; Use the API for a business, a fund, or other people's money."*
- **API Terms §6 (Never allowed):** *"Reselling, sublicensing, proxying or re-serving the API or API Data, or caching it for others; Building or improving a product that competes with Skylit, including any market-data, analytics, signal, API or MCP service; Training or fine-tuning AI or machine-learning models on API Data, or building datasets from it. The only exception is models used privately for your own trading and research."*
- **Terms of Service §14 (License, Content Usage and Redistribution):** *"Skylit grants you a limited, personal, non-exclusive, non-transferable, revocable license to use the Services and the data, visualizations and analytics they display ('Content') for your own personal, non-commercial use. Prohibited redistribution includes, but is not limited to: Live-streaming or screen-sharing real-time Content to any audience, including via Discord, Twitch, YouTube, Zoom or similar platforms; Providing real-time access to anyone who does not hold their own active subscription... Systematically redistributing Content in real time or near-real time, or reselling or commercially redistributing Content in any form."*

### 7.3 Scraping e reverse engineering (`api-terms.html`, `terms.html`)
- **Terms of Service §5 (Acceptable Use):** *"You agree not to: ... Reverse engineer, decompile, disassemble, or attempt to derive the methods, models, formulas or source of any part of the Services, including by systematically querying the Services or Talon; Scrape, crawl or extract data from the Services by automated means, except through an API we provide and within its terms."*
- **API Terms §6 (Never allowed):** *"Reverse engineering Skylit's methods, or querying the API systematically to reconstruct or replicate its datasets; Getting around rate limits, quotas, entitlements or security, including by using more than one account."*

---

## 8. Cosa NON c'è nella documentazione (gap per l'implementazione in ATAS)

Tutti i punti seguenti risultano **`NON TROVATO`** nella documentazione pubblica e dovranno essere decisi in fase di progettazione dell'indicatore C# in ATAS:

1. **Formula di conversione strike opzioni → prezzo ES1 / NQ1**: non è pubblicata la formula esatta usata per proiettare gli strike di `SPX`/`SPXW`/`SPY` su `ES1` e di `NDX`/`NDXP`/`QQQ` su `NQ1`, né la gestione esatta del basis/dividendi/carry o del calcolo di `Derived at latest ratio` (in ATAS andrà implementata una conversione basata sul rapporto o sullo spread tra il prezzo live/storico del future in ATAS e lo `spot` restituito dall'API di Heatseeker).
2. **Funzione esatta di rendering degli Orbs**: non sono documentate le formule matematiche di mappatura da `|value|` (o `% del King`) a **diametro in pixel**, **opacità/luminosità**, **clamps** min/max, né i codici RGB esatti delle palette `Default`, `Warm`, `Cool`, `Mono` (e del `soft glow` del King Node).
3. **Regola esatta delle Node Labels con sorgenti multiple derivate**: è noto che con solo GEX attivo il nodo più forte mostra il valore in dollari e gli altri la `% del King`, ma non è documentato il numero massimo di etichette mostrate simultaneamente per ciascuna sorgente derivata né il caso di etichette senza numero come `QQQ 640`.
4. **Unità esatta e formula di GEX/VEX**: il modello di calcolo dell'esposizione dei dealer è proprietario; non è documentato se `value` sia normalizzato per variazione di $1, 1 punto o 1% del sottostante (comunque non serve ricalcolarlo se si consumano direttamente i valori dell'API Skylit).
5. **Dati futures via API Skylit**: **ES1 e NQ1 non esistono sull'API Skylit** (`403 not_entitled`). Le candele, i volumi e il tape per **VWAP**, **EMA 21**, **Session Levels**, **Killzones** e **Timmy Trades** devono essere alimentati dal datafeed CME collegato ad ATAS.
6. **Soglie `Auto` e minimi per strumento di Timmy Trades**: non sono documentati i valori numerici in lotti usati dalla modalità `Auto` né il minimo tracciato per ES/NQ, né l'algoritmo di accorpamento temporale/di prezzo dei `Bursts` (in ATAS si può usare il tape/order flow nativo con soglie in lotti configurabili).
7. **Endpoint API per GEX VWAP e Timmy Trades**: non esistono endpoint pubblici documentati per `GEX VWAP` (andrebbe ricalcolato lato client dai nodi di `/v1/heatmap`, ma la formula esatta di pesatura di `Centre`/`Upper`/`Lower` non è pubblicata) né per `Timmy Trades`.
8. **Significato dell'etichetta `"fx 7/11"` nello screenshot**: nessuna menzione in tutta la documentazione e nei changelog.
9. **Formula proprietaria di Flux Field**: sebbene la serie sia esposta via `GET /v1/underlying/{ticker}/flux-field`, la formula di calcolo è proprietaria e su ES/NQ viene scalata da SPY/QQQ (solo RTH).

---

## Aggiornamento 7 dicembre 2026: Atlas sul piano Community

Verificato sulla guida (`https://www.skylit.ai/docs/guides/atlas`) e su `https://www.skylit.ai/llms-full.txt`, dopo che l'utente, che ha il piano Community, non vedeva nessuna etichetta sui nodi SPXW derivati su ES1.

- **`FATTO`**: *"Atlas is on every paid plan. Live dealer levels: Initiate on indexes, ETFs and futures; Pro on every symbol. Community sees the front expiration's levels after it expires."* Il piano Community quindi vede i livelli solo dopo la scadenza, non dal vivo. Questo corregge la tabella dei piani del §5, dove il Community risultava senza Atlas.
- **`FATTO`**: *"Node labels: Label the strongest live nodes..."*. Le etichette si accendono in Settings (`Shift+S`) > Exposure > **Node labels**.
- **`FATTO`** (riga del piano Heatseeker): *"Community OI-Model and Lite ...; Initiate adds the Core engine; Pro all six engines (OI-Model, Lite, Core, Genesis, Echelon, Pure) and Convergence."* Il menu GEX di Atlas mostra **Engine** (Lite sul Community) e **Convergence** (riservato al Pro).
- **`INFERENZA`**: le etichette nominano solo i nodi forti dal vivo. Sul Community i nodi dal vivo non ci sono, quindi non compare nessuna etichetta. Per averle serve almeno l'Initiate. Le condizioni esatte per le etichette sui nodi derivati sono `NON TROVATO`.
- **`FATTO`** (layout esportato da Atlas, `kind: skylit-atlas-layout`, `exportVersion: 1`): il file salva la disposizione dei riquadri (`arrangement: split-2-h`), il `paneSync`, Trinity (`symbols`, `velocityTimeframe`) e, per ogni riquadro, `expirationMode` (`current` = Front), `nodeFilterMode`/`nodeFilterValue` (`top_n`), `includeDerived`, `orbV2NodeLabels`, `orbV2DerivedNodeLabels` e gli indicatori (`vwap` con `band1On..band3On`). **Non** salva quali catene derivate sono accese (SPX, SPXW, SPY): quelle si scelgono dal menu GEX. Il 7 dicembre ne e' stata fatta una copia secondo le impostazioni di Garma (§2 del documento su Garma), salvata solo nei Download dell'utente: Front, Sync di intervallo, mirino e tempo, velocity a 10 minuti, bande del VWAP a 1, 2 e 3 deviazioni standard.
- **`FATTO`** (layout riesportato dall'utente il 7 dicembre): la soglia **P25** si scrive `nodeFilterMode: "pct_max"`, `nodeFilterValue: 25`, e l'intervallo di ogni riquadro sta in `panes[].interval` (in minuti). Trinity non ha un comando per togliere una colonna: si toglie da `sidebars.trinity.symbols` e si reimporta il layout.
- **`FATTO`** (motori di Heatseeker, da `https://www.skylit.ai/learn/which-skylit-engine` e `/learn/dealer-positioning-engines`, letti il 7 dicembre): **OI-Model** e' la mappa statica dell'open interest prima dell'apertura (*"Open interest alone cannot tell you whether dealers are long or short ... or how positioning rotates intraday"*). **Lite** e' la *"Fast Intraday View"*, aggiornata dal vivo; i suoi input non sono pubblicati (*"Internal engine architecture, inputs, weighting curves ... remain proprietary"*). Il Community ha entrambi dal 5 dicembre 2026; Core dall'Initiate; Genesis, Echelon e Pure col Pro. Numeri dichiarati da Skylit (3 nov-4 dic 2026, nessuna verifica indipendente): Lite cattura piu' minimi (SPXW dal 4,3% al 13,0%) con anticipo di 11-14 minuti; OI-Model ha anticipo di 38-96 minuti e i muri call sopra il prezzo tengono nell'88-91% dei casi su SPXW e SPY. Per ES e NQ nessuna indicazione. Uso pratico: OI-Model la mattina come mappa, Lite durante la cassa.
