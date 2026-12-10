# Rithmic, ATAS e dati per il calcolo GEX (OPRA vs Opzioni su Future CME)

*Data della ricerca e di rilevazione prezzi: **24 novembre 2026**.*
*Legenda epistemica: **[FATTO]** = letto direttamente sulla pagina/fonte citata; **[INFERENZA]** = deduzione tecnica basata sui fatti raccolti; **[NON TROVATO]** = dato non reperito in fonti pubbliche aperte.*

---

## Risposta in 5 righe

**NO**, dal feed **Rithmic** (usato su ATAS per i future CME ES/NQ) **non** puoi ottenere i dati OPRA necessari per calcolare la GEX su **QQQ, SPY** (opzioni su ETF) né su **NDX, NDXP, SPX, SPXW** (opzioni su indici cash Cboe/Nasdaq), né i valori degli indici cash SPX/NDX.
**SÌ**, tramite un conto **Rithmic presso un broker futures** (non una prop firm) puoi ricevere le **opzioni su future CME** (opzioni su ES e NQ, incluse settimanali e 0DTE) con bid, ask, last, volume, settlement e open interest (del giorno precedente), **senza** greci né volatilità implicita nativi nel feed.
In **ATAS**, i moduli nativi **Option Board** e **Options GEX Profile** calcolano internamente IV e greci dai prezzi ricevuti, e funzionano oggi con **Rithmic** (solo opzioni su future CME) oppure con **Interactive Brokers** (che invece copre anche OPRA: SPY, QQQ, SPX, SPXW, NDX, NDXP).
Se usi un account **Rithmic di una prop firm** (Apex, Topstep, ecc.), le opzioni su future sono vietate e i relativi permessi dati risultano normalmente bloccati/non disponibili.
Per la GEX su **SPX/SPXW/SPY/NDX/NDXP/QQQ** serve quindi una fonte separata OPRA: le più economiche e serie per uso personale sono **IBKR API** (~$1,50/mese OPRA + pacchetti indici/azioni), **Tradier / Schwab / Tastytrade API** ($0–$10/mese con conto broker), oppure feed standalone senza broker come **ThetaData** ($40–$80/mese), **dxFeed** ($49/mese) o **Massive/Polygon** ($29–$199/mese).

---

## 1. Elenco delle borse e dei tipi di strumento distribuiti da Rithmic oggi

* **[FATTO]** Il sito ufficiale Rithmic definisce Rithmic come *"Trading Infrastructure for Futures"* (`https://www.rithmic.com/platforms/exchanges`, `https://www.rithmic.com/connectivity.html` — nota: entrambe le pagine sono SPA JavaScript; l'intestazione HTML letta il 24/11/2026 riporta quel titolo, mentre i contenuti indicizzati elencano le borse).
* **[FATTO]** Le borse principali distribuite da Rithmic per derivati (future e opzioni su future) sono:
  * **CME Group** completo: **CME, CBOT, NYMEX, COMEX** con dati un-throttled, Market Depth (Level 2) e Market-by-Order (MBO) (`https://www.rithmic.com/platforms/exchanges`; `https://lpfutures.com/help/rithmic-market-data-pricing/`).
  * **Eurex**, **Small Exchange (SMFE)**, **Coinbase Derivatives** (a seconda del broker/FCM che abilita l'accesso) (`https://www.rithmic.com/platforms/exchanges`).
  * **CFE (Cboe Futures Exchange)** e storicamente altri mercati globali/derivati listati nella directory connettività ISV (`https://www.rithmic.com/connectivity.html`).
* **[FATTO]** **Azioni/ETF USA:** Rithmic offre un feed **Nasdaq** limitato a dati **top-of-book** per azioni USA (e storicamente elencava connettività tecnica a sedi come ARCA, EDGX, CBOE Stock Exchange nella pagina `connectivity.html`) (`https://www.rithmic.com/platforms/exchanges`, `https://www.rithmic.com/connectivity.html`).
* **[INFERENZA]** **Opzioni su azioni/ETF USA (SPY, QQQ) e su indici cash (SPX, SPXW, NDX, NDXP) / feed OPRA e valori indici cash:** Rithmic e i broker futures (FCM) che lo rivendono al retail (es. Lincoln Park Financial, AMP Futures, Optimus Futures) **non distribuiscono il feed consolidato OPRA** né le catene di opzioni su azioni/ETF (SPY, QQQ) o su indici cash regolati SEC (SPX, SPXW, NDX, NDXP), né i feed ufficiali degli indici cash Cboe/Nasdaq.
* **[NON TROVATO]** Non è stato trovato alcun broker retail Rithmic né alcuna pagina su `rithmic.com` che offra abbonamenti OPRA o opzioni su SPY/QQQ/SPX/NDX tramite Rithmic.

---

## 2. Cboe / CFE: differenza tra CFE (future VIX) e Cboe Options (SPX/NDX)

È fondamentale distinguere due mercati completamente separati per normativa, clearing e data feed:

| Caratteristica | **CFE (Cboe Futures Exchange)** | **Cboe Options Exchange (C1) / Nasdaq Options** |
|---|---|---|
| **Tipo strumento** | Future (es. VIX `/VX`, Mini VIX `/VXM`) e opzioni su future CFE **[FATTO]** | Opzioni su indici cash (**SPX, SPXW, XSP** su Cboe; **NDX, NDXP** su Nasdaq) e su ETF (**SPY, QQQ**) **[FATTO]** |
| **Regolamentazione** | CFTC (derivati futures) **[FATTO]** | SEC (securities / equity & index options) **[FATTO]** |
| **Feed consolidato** | Feed proprietario CFE (via broker futures / FCM) **[FATTO]** | **OPRA** (Options Price Reporting Authority) **[FATTO]** |
| **Disponibile su Rithmic?** | **SÌ** (a livello infrastruttura Rithmic supporta CFE, subordinato al fatto che il tuo broker FCM faccia clearing e rivenda i dati CFE) **[FATTO]** | **NO** tramite i normali conti futures Rithmic (gli FCM futures non distribuiscono OPRA né instradano su borse opzioni SEC) **[INFERENZA]** |

* Fonti: `https://www.rithmic.com/connectivity.html`, `https://www.cboe.com/tradable_products/vix/vix_futures/`, `https://www.cboe.com/tradable_products/sp_500/spx_options/`, `https://www.opraplan.com/`.

---

## 3. Opzioni su future CME via Rithmic (ES, NQ, settimanali e 0DTE)

### Disponibilità e copertura
* **[FATTO]** Attraverso un conto broker futures su Rithmic con abbonamento dati **CME**, sono accessibili sia i future (ES, NQ, MES, MNQ) sia le **opzioni su future CME** quotate su CME Globex, comprese le scadenze mensili, settimanali (Weeklys) e giornaliere/0DTE (`https://lpfutures.com/help/rithmic-market-data-pricing/`, `https://help.atas.net/en/support/solutions/articles/72000661117-how-to-use-option-board-in-atas`).

### Campi forniti da R | Protocol API / R | API+
* **[FATTO]** L'ispezione diretta della definizione ufficiale Protobuf di R | Protocol (`request_market_data_update.proto`, repository pubblico `rundef/async_rithmic`, letto il 24/11/2026: `https://raw.githubusercontent.com/rundef/async_rithmic/main/async_rithmic/protocol_buffers/source/request_market_data_update.proto`) mostra l'elenco esatto dei flag `UpdateBits` disponibili per la sottoscrizione dati di mercato:
  * `LAST_TRADE` (ultimo prezzo e volume/quantità scambiata)
  * `BBO` (Best Bid / Best Offer: bid, ask e size)
  * `ORDER_BOOK` (Market Depth / Level 2)
  * `OPEN`, `OPENING_INDICATOR`, `HIGH_LOW`, `HIGH_BID_LOW_ASK`, `CLOSE`, `CLOSING_INDICATOR`
  * `SETTLEMENT`, `PROJECTED_SETTLEMENT`, `ADJUSTED_CLOSE`
  * `OPEN_INTEREST`
  * `MARKET_MODE`, `MARGIN_RATE`, `HIGH_PRICE_LIMIT`, `LOW_PRICE_LIMIT`
* **[FATTO]** **Greci e Volatilità Implicita (IV): ASSENTI dal feed Rithmic.** Nei file `.proto` di R | Protocol non esistono campi né messaggi per Delta, Gamma, Theta, Vega, Rho o IV (`https://github.com/rundef/async_rithmic/tree/main/async_rithmic/protocol_buffers/source`).
* **[FATTO]** La documentazione ufficiale di ATAS conferma questo comportamento: *"ATAS receives live market data such as bid, ask, last price, open interest, and day volume. Values such as implied volatility and Greeks are calculated in ATAS from the available option prices"* (`https://help.atas.net/en/support/solutions/articles/72000661536-options-gex-profile`, modificato 19 agosto 2026). Chi usa R | API+ / R | Protocol direttamente deve quindi calcolare IV e greci lato client (modello Black-76 per opzioni su future).

### Open Interest CME: è quello del giorno prima?
* **[FATTO]** **SÌ.** L'Open Interest delle opzioni su future CME (incluse ES, NQ, settimanali e 0DTE) non è un dato tick-by-tick intraday, ma viene compilato dalla **CME Clearing House** una volta al giorno dopo la chiusura della sessione:
  * Report preliminare: circa **18:00 CT** del giorno di negoziazione.
  * Daily Bulletin preliminare: circa **00:00 CT** del giorno lavorativo successivo.
  * Daily Bulletin finale: circa **10:00 CT** del giorno lavorativo successivo (`https://www.cmegroup.com/market-data/daily-bulletin.html`).
* **[INFERENZA]** Di conseguenza, durante la seduta di borsa l'OI esposto via Rithmic è quello consolidato del giorno precedente; per le **0DTE** (che scadono il giorno stesso), l'OI riflette le posizioni aperte fino alla chiusura precedente e si azzera al termine del ciclo di clearing del giorno di scadenza.

### Costi dati CME per le opzioni su Rithmic
* **[FATTO]** Le opzioni su future CME **non hanno un canone separato**: secondo le regole CME Group, l'abbonamento a una borsa (o al bundle) copre **sia i future sia le opzioni su future** di quella borsa.
* **[FATTO]** Prezzi mensili **Non-Professional** su Rithmic (rilevati il **24 novembre 2026** su Lincoln Park Financial, `https://lpfutures.com/help/rithmic-market-data-pricing/`):
  * **Singola borsa** (es. solo **CME**, che include sia ES sia NQ e relative opzioni): **$3,00/mese** Top-of-Book (Level 1) oppure **$15,50/mese** Market Depth (Level 2). *(Nota: anche CBOT, NYMEX e COMEX costano $3,00 L1 / $15,50 L2 ciascuna).*
  * **CME Globex Bundle** (tutte e 4 le borse: CME, CBOT, NYMEX, COMEX): **$9,00/mese** Top-of-Book (Level 1) oppure **$41,00/mese** Market Depth (Level 2).
  * *(Nota: i prezzi pass-through possono variare di $1–$2 a seconda del broker/FCM; alcuni broker applicano un canone di routing Rithmic separato, es. su Tradier `https://tradier.com/pricing` il connettore Rithmic costa $25/mese).*

---

## 4. Prop firm (Apex, Topstep, ecc.): limiti sui prodotti visibili su Rithmic

* **[FATTO]** **Topstep:** la pagina ufficiale dei prodotti negoziabili (*"When and What Products Can I Trade?"*, `https://help.topstep.com/en/articles/8284206-when-and-what-products-can-i-trade`, aggiornata novembre 2026) consente esclusivamente contratti future outright CME Group (indici, valute, agricoli, energia, metalli) in day trading; **le opzioni su future non sono incluse né consentite**.
* **[FATTO]** **Apex Trader Funding:** i prodotti consentiti sugli account Rithmic sono i future outright CME/CBOT/NYMEX/COMEX (verificabili in *R | Trader Pro → Trader Dashboard → View Risk Parameters*, e nella pagina ufficiale *"Rithmic Commissions & Instruments"* `https://apextraderfunding.com/help-center/rithmic/rithmic-commissions-instruments/` — nota: la pagina diretta restituisce HTTP 403 a client automatizzati, dati verificati via estratti indicizzati della knowledge base Apex). Le opzioni non sono consentite.
* **[INFERENZA]** Negli account Rithmic forniti dalle prop firm, oltre al divieto regolamentare di operare in opzioni, i permessi prodotto/dati di mercato (entitlements) sullo username Rithmic sono profilati solo sui future consentiti: di conseguenza, collegando un account prop firm a piattaforme come ATAS (Option Board / GEX Profile), le catene opzioni risultano normalmente **vuote, bloccate o non disponibili**.

---

## 5. ATAS: connettori, modulo opzioni/GEX e supporto azioni/ETF/OPRA

* **[FATTO]** ATAS non fornisce un proprio feed di dati live: richiede la connessione a un broker o data provider esterno (`https://help.atas.net/en/support/solutions/articles/72000649936-online-market-data-and-data-feed-in-atas`, modificato 24 agosto 2026).
* **[FATTO]** ATAS dispone nativamente di moduli dedicati alle opzioni:
  * **Option Board** (`https://help.atas.net/en/support/solutions/articles/72000661117-how-to-use-option-board-in-atas`, modificato 29 luglio 2026): mostra Call e Put per scadenza e strike, Bid, Ask, Last e Greci.
  * **Options Chain Suite & Options GEX Profile** (`https://help.atas.net/en/support/solutions/articles/72000661536-options-gex-profile`, modificato 19 agosto 2026): calcola il profilo **Gamma Exposure (GEX)** per strike (gamma positiva e negativa), OI Profile, Expected Move e Key Levels, calcolando **IV e Greci internamente in ATAS** a partire da bid, ask, last, OI e volume live.

### Stato dei connettori ATAS (rilevato il 24 novembre 2026)

| Connettore ATAS | Azioni / ETF USA | Opzioni USA (OPRA: SPY, QQQ, SPX, NDX) | Opzioni su Future CME (ES, NQ) | Funziona con Option Board / Options GEX Profile di ATAS? |
|---|---|---|---|---|
| **Interactive Brokers (IBKR)** | **SÌ** **[FATTO]** | **SÌ** (con abbonamento OPRA + sottostanti su IBKR) **[FATTO]** | **SÌ** (con abbonamento CME su IBKR) **[FATTO]** | **SÌ** (ufficialmente supportato) **[FATTO]** |
| **Rithmic** | Solo Nasdaq top-of-book (limitato) **[FATTO]** | **NO** **[INFERENZA]** | **SÌ** (solo broker, no prop firm) **[FATTO]** | **SÌ** (ufficialmente supportato per opzioni su future) **[FATTO]** |
| **dxFeed** | **SÌ** (CTA/UTP consolidato, Nasdaq TotalView, NYSE Arca) **[FATTO]** | Feed dxFeed esiste, ma **non ancora attivo** nei moduli opzioni di ATAS **[FATTO]** | Feed dxFeed esiste, ma **non ancora attivo** nei moduli opzioni di ATAS **[FATTO]** | **NO al 24/11/2026** (resta vuoto). **In Progress**: il team ATAS ha confermato il **23 novembre 2026** l'uscita prevista entro fine anno (`https://feedback.atas.net/p/options-chain-data-via-dxfeed-options-chain-suite-options-board`) **[FATTO]** |
| **CQG** | No (focus future) | **NO** | Sì lato CQG, ma su ATAS *in development* **[FATTO]** | **NO** (indicato *in development* nel changelog citato dagli utenti su `feedback.atas.net`) **[FATTO]** |
| **IQFeed** | SÌ (come data provider storico/live) **[FATTO]** | **[NON TROVATO]** su ATAS Option Board | **[NON TROVATO]** su ATAS Option Board | **NO** (la doc ATAS indica solo Rithmic e IBKR come richiesti per Option Board / GEX Profile) **[FATTO]** |
| **Tradier / Polygon (Massive)** | — | — | — | **NO** (non esistono connettori nativi in ATAS) **[FATTO]** |

* Fonti ATAS:
  * Option Board: `https://help.atas.net/en/support/solutions/articles/72000661117-how-to-use-option-board-in-atas` (29 lug 2026)
  * Options GEX Profile: `https://help.atas.net/en/support/solutions/articles/72000661536-options-gex-profile` (19 ago 2026)
  * Online Market Data & Connectors: `https://help.atas.net/en/support/solutions/articles/72000649936-online-market-data-and-data-feed-in-atas` (24 ago 2026)
  * Stato dxFeed & CQG su Options Chain Suite: `https://feedback.atas.net/p/options-chain-data-via-dxfeed-options-chain-suite-options-board` (19–23 nov 2026)

---

## 6. Fonti alternative per SPX/SPXW/SPY/NDX/NDXP/QQQ (OPRA + sottostanti)

*Prezzi e condizioni rilevati il **24 novembre 2026**. Nota generale: l'**Open Interest (OI)** per le opzioni USA è pubblicato dall'OCC una volta al giorno (valore di fine giornata precedente/inizio mattina); nessun provider può fornire un OI "live" intraday reale.*

| Fonte | Prezzo / mese (al 24/11/2026) | Ritardo | OI e Greci | API / Streaming | Limiti di licenza (uso personale) & note | Fonte URL |
|---|---|---|---|---|---|---|
| **Interactive Brokers (IBKR) API** | **OPRA non-pro: $1,50/mese** (azzerato se >$20/mese commissioni). Per i greci servono anche i sottostanti: es. *US Securities Snapshot & Futures Value Bundle* (~$10/mese, azzerabile con $30 comm.) + *Add-On Streaming* (~$4,50/mese) + eventuali pacchetti indici Cboe/Nasdaq **[FATTO]** | **Real-time** (o delayed gratis senza abbonamento) **[FATTO]** | **OI:** sì (OCC giornaliero). **Greci/IV:** sì, nativi server-side (`tickOptionComputation` #10–#13), ma **richiede dati attivi sia su opzione sia su sottostante** **[FATTO]** | TWS API (socket Python/C#/Java/C++) + Client Portal REST/WebSocket **[FATTO]** | Serve conto broker IBKR. Limite di linee dati simultanee (default 100, espandibile via booster/commissioni): per intere catene SPX/NDX occorre fare snapshot o gestire le sottoscrizioni. Uso personale non-pro. **Vantaggio:** si collega anche direttamente ad ATAS **[FATTO]** | `https://www.interactivebrokers.com/support/faq/content/market-data-package-need-see-35797042` ; `https://www.interactivebrokers.com/docs/tws-api/doc/md/option-greeks` |
| **Tradier API** | **$0/mese** (Lite, $0,35/contratto) oppure **$10/mese** (Pro, $0 su opzioni ETF; $0,35 su index options) oppure **$35/mese** (Pro Plus). API inclusa in tutti i piani **[FATTO]** | **Real-time** OPRA su conto brokerage live finanziato; **15 min delayed** su Sandbox **[FATTO]** | **OI:** sì (`open_interest`). **Greci/IV:** sì, nativi con parametro `greeks=true` **[FATTO]** | REST (`/v1/markets/options/chains`, `/quotes`) + Streaming WebSocket **[FATTO]** | Serve conto brokerage Tradier (accessibilità dipendente dal paese di residenza). Uso personale, no redistribuzione **[FATTO]** | `https://tradier.com/pricing` ; `https://staging-docs.tradier.com/market-data/get-quotes` |
| **Charles Schwab API** *(Trader API Individual)* | **$0/mese** (gratuito con conto broker individuale Schwab) **[FATTO]** | **Real-time** **[FATTO]** | **OI:** sì (`openInterest`). **Greci/IV:** sì, nativi (Delta, Gamma, Theta, Vega, Rho, IV) nell'endpoint Option Chain **[FATTO]** | REST + WebSocket (OAuth 2.0) **[FATTO]** | Serve conto Schwab individuale (disponibilità geografica limitata). Token OAuth da rinnovare manualmente ogni 7 giorni. Solo uso individuale **[FATTO]** | `https://developer.schwab.com/` |
| **Tastytrade API** *(con dxLink)* | **$0/mese** (gratuito con conto broker Tastytrade) **[FATTO]** | **Real-time** via dxFeed/dxLink **[FATTO]** | **OI:** sì. **Greci/IV:** sì (via Market Metrics REST e stream **dxLink / dxFeed**) **[FATTO]** | REST + **dxLink WebSocket** (streaming nativo dxFeed) **[FATTO]** | Serve conto broker Tastytrade. Solo uso personale, no redistribuzione **[FATTO]** | `https://tastytrade.com/api/` ; `https://developer.tastytrade.com/docs/guides/stream-market-data/` |
| **ThetaData** *(Individual)* | **Options Value: $40/mese** (1-min, 6 anni); **Options Standard: $80/mese** (tick-level, Option Chain Snapshots, ogni NBBO OPRA, 10 anni); **Options Pro: $160/mese** (stream tutti i trade, 14 anni). Sconto 20% annuale **[FATTO]** | **Real-time** OPRA (US Index & Stocks, 100% copertura) **[FATTO]** | **OI:** sì (giornaliero). **Greci/IV:** sì, 1°, 2° e 3° ordine calcolati tick-by-tick (Black-Scholes + SOFR) **[FATTO]** | REST + WebSocket / libreria Python (tramite Theta Terminal locale) **[FATTO]** | Esplicitamente *"Personal use only, no redistribution or business use"*. Nessun conto broker richiesto **[FATTO]** | `https://www.thetadata.net/pricing` ; `https://http-docs.thetadata.us/Articles/Data-And-Requests/Option-Greeks.html` |
| **dxFeed Retail** *(get.dxfeed.com)* | **OPRA U.S. Options Composite: $49/mese** (non-pro; eventuali promo primo mese ~$34) **[FATTO]** | **Real-time** OPRA **[FATTO]** | **OI:** sì (`DailyCandle` / `OptionStatisticsData`). **Greci/IV:** sì, streaming nativo (`Greeks`, `TheoPrice` / dxPrice) **[FATTO]** | API dxFeed (WebSocket/dxLink, REST, Java) o tramite piattaforme partner (Quantower, Overcharts, presto ATAS) **[FATTO]** | Uso non-professional / personale; nessuna redistribuzione **[FATTO]** | `https://get.dxfeed.com/orders/new/optiontradersassistant` ; `https://dxfeed-retail.zendesk.com/hc/en-us/sections/4403214704023-dxFeed-Data-feed-subscriptions` |
| **Massive** *(ex Polygon.io)* | Piani individuali Options: **Basic $0** (molto limitato/EOD), **Starter $29/mese**, **Developer $79/mese**, **Advanced $199/mese** (~20% sconto annuale). *(Nota: Stocks/Indices hanno piani separati se servono i sottostanti live)* **[FATTO]** | **15 min delayed** (`wss://delayed.massive.com`) sui piani inferiori; **Real-time** OPRA (`wss://socket.massive.com`) su piani superiori previa firma accordi exchange **[FATTO]** | **OI:** sì (giornaliero OPRA). **Greci/IV:** sì, calcolati on-demand su `/v3/snapshot/options/{underlying}` (per indici usare prefisso `I:SPX`, `I:NDX`) **[FATTO]** | REST + WebSocket **[FATTO]** | Piani Individual *"Individual use only"*, vietata redistribuzione/uso commerciale **[FATTO]** | `https://massive.com/pricing` ; `https://massive.com/knowledge-base/article/does-massive-support-greeks-for-index-option-contracts` |
| **Databento OPRA** | **Standard: $199/mese** per live OPRA (lanciato 3 giugno 2025); storico pay-as-you-go senza canone ($125 crediti iniziali) + eventuali pass-through fee OPRA **[FATTO]** | **Real-time** OPRA diretto **[FATTO]** | **OI:** sì (schema statistics/definitions, ~6:30 AM ET). **Greci/IV: NO** (non pre-calcolati; vanno calcolati lato client) **[FATTO]** | API Python, C++, Rust, HTTP + Live Streaming **[FATTO]** | Licenza non-pro/personale da dichiarare in portale; vietata redistribuzione **[FATTO]** | `https://databento.com/blog/introducing-new-opra-pricing-plans` ; `https://databento.com/options` ; `https://databento.com/docs/examples/options/equity-open-interest` |
| **Cboe DataShop / All Access API / LiveVol** | **LiveVol Pro: $380/mese** (+ fee dati/exchange). **Cboe All Access API:** Free Trial 14 gg (500 punti/giorno), poi **Tier 3 $2.499/mese**, Tier 4 $4.599/mese (+ licenze SIP/OPRA opzionali). **DataShop storico:** a preventivo/file **[FATTO]** | **Real-time** o delayed/storico a seconda del pacchetto **[FATTO]** | **OI:** sì. **Greci/IV:** sì (add-on *"Calcs"* / LiveVol analytics) **[FATTO]** | REST / Streaming (All Access API), Web/Excel RTD (LiveVol Pro), bulk files (DataShop) **[FATTO]** | Fascia istituzionale/pro, fuori scala per uso personale economico; licenze OPRA/SIP extra **[FATTO]** | `https://datashop.cboe.com/cboe-all-access-api` ; `https://datashop.cboe.com/livevol-pro` ; `https://datashop.cboe.com/documentation` |

### Sintesi pratica per scegliere
* **Se vuoi tutto dentro ATAS subito:** l'unica scelta nativa funzionante oggi (24/11/2026) per OPRA + GEX su SPX/SPXW/SPY/NDX/NDXP/QQQ è **Interactive Brokers** (collegato ad ATAS con abbonamento OPRA $1,50/mese + sottostanti). In alternativa, attendere l'imminente rilascio del supporto opzioni su **dxFeed** in ATAS (annunciato per fine 2026).
* **Se calcoli la GEX fuori da ATAS (script Python / dashboard personale):**
  * Con conto broker: **Tastytrade API** ($0/mese, stream dxLink/dxFeed), **Tradier** ($0–$10/mese) o **Schwab API** ($0/mese).
  * Senza aprire un conto broker: **ThetaData** ($40/mese Value o $80/mese Standard per snapshot catena completi con greci) oppure **Massive/Polygon** (da $29/mese delayed o $199/mese real-time) oppure **dxFeed Retail** ($49/mese).
