# Specifica Atlas e Trinity — XrayWeb

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Dashboard ES](indice-dashboard-es.md) › **Specifiche web**

## Obiettivo e separazione

Il mandato del 7 dicembre 2026 richiede due prodotti: [tab ES nativa in ATAS X](tab-es-in-atas.md) e XrayWeb come terminale di contesto con due workspace principali, Atlas e Trinity. Riferimento funzionale (non replica dei modelli, dati o software commerciali): [Atlas field guide](https://www.skylit.ai/docs/guides/atlas), [Heatseeker/Trinity](https://www.skylit.ai/docs/guides/heatseeker), consultati il 7 dicembre 2026. Non acquisire API Skylit, dark pool, flow premium per trade, classificazioni proprietary o SPY inesistenti nelle fonti del progetto.

Precisazione 8 dicembre: la tab ATAS ES M1 è soltanto candele e palline dell'indicatore già in uso; questa modifica non riduce le funzioni del web. Vedi [tab nativa](tab-es-in-atas.md).

## Atlas

- `#/atlas` (ES): candele OHLCV reali M1 chiuse da ATAS sul grafico centrale quando disponibili; livelli storici, flip, picchi e heatmap GEX 0DTE per default; selettori gamma, charm, GEX/VEX, scadenze, ampiezza, intervallo, zoom. Il profilo gamma, scala prezzi, regime, volatilità, pressione e flusso per gruppo riusano le viste originali. Se manca il bridge o la base, il riferimento X-Ray è una linea dichiarata, non candela sintetica. Se si sceglie SPX, non mostrare candele ES come SPX.
- `#/atlas-nq`: prezzo reale M1 NQ con zero gamma, muri temporali e GEX aggregata 0DTE/tutte della catena CME; senza storico GEX, solo candele; senza candele, riferimento GEX dichiarato. I profili NQ, QQQ e NDX correnti sono approfondimenti separati, non proiettati nel passato.
- Le candele arrivano da `/api/atlas/candele?radice=ES&giorno=AAAA-MM-GG` attraverso il bridge esistente; solo GET, un chart M1 del contratto identificato (non continuo), scarta ultima barra potenzialmente aperta, valori non validi, tempi fuori seduta. Contratto, orario, stato e troncamento dichiarati; cache 12 secondi. Nessun accesso diretto del browser alla porta 8787.
- I prezzi delle opzioni SPX vengono convertiti con la base ES-SPX esistente, non sono il prezzo scambiato. L'asse mostra l'intera seduta disponibile, non un replay point-in-time certificato. La base giornaliera può usare informazioni successive all'istante: mai usare questa vista per backtest.

## Trinity

`#/trinity`: tre board, SPX OptionsDepth (strike e gruppi di scadenze, unità OptionsDepth), QQQ Cboe e NDX Cboe (o NQ catena CME) in prezzi NQ, aggregazione selezionabile 0DTE/tutte, milioni USD per 1% di movimento, segno dealer supposto convenzione A. Le ultime due board non hanno la matrice per scadenza né lo storico per strike disponibile nel contratto API: mostrare solo l'aggregato effettivo, non fabbricare colonne. SPY non disponibile; nessuna normalizzazione incrociata o voto di allineamento validato. Orario, età, origine, conversione, livelli e assenze espliciti. Nello storico solo la board SPX può essere interrogata all'istante; le altre due dichiarano indisponibilità e non mostrano snapshot correnti.

## Navigazione

Due workspace top-level; Lettura, Volatilità e Fonti nel menu Strumenti, approfondimenti nei rispettivi gruppi. Rotte `adesso`, `strike`, `heatmap`, `livelli`, `deriva`, `previsione`, `nq`, `volatilita`, `lettura`, `fonti` restano stabili; `es` → `atlas`, `tempo` → `livelli`. Non perdere link agentici. Il cambio di filtri non mostra dati di una chiave precedente come attuali.

## Dati e limiti

GEX è esposizione gamma stimata, DEX per gruppo è flusso cumulato, VEX è vanna sperimentale, Hedge Pressure ha verso/unità non dichiarati se non verificati. Non mescolare unità o segni. La tab ATAS e il web sono descrittivi e non producono segnali, ordini o previsioni direzionali validate. Il progetto preserva gli esiti negativi e i gate quantitativi.

## Verifiche di accettazione

1. `dotnet test quant/strumenti/xray/XrayLive.Test -c Release`: candele valide, rifiuto chart ambiguo, cambio contratto, truncation, cache.
2. In XrayWeb: `npm ci`, `npm run build`, `npm test`, `npm run lint`; test candele reali da fixture, assenza mappa, tre board, storico senza snapshot futuri, regressioni dei vecchi percorsi.
3. `python quant/strumenti/xray/scripts/prova_pagina.py` con server XrayLive e dati locali. Browser desktop 1600×900, 1200×1920 verticale e 390×844 mobile; controllare zoom, assenze, fonti, cambi filtro, tempo e corrispondenza prezzi/strike. La prova reale e la resa candlestick ECharts sono da validare sul PC.
4. Per ATAS: procedura tab nativa, confronto con il chart esistente, no workspace sovrascritti. Le fixture non dimostrano licenza o disponibilità effettiva dei singoli indicatori.
