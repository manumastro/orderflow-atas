# Specifica dashboard ES

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Indice](indice-dashboard-es.md) › **Specifica dashboard ES**

## Obiettivo

Workspace unico, scuro e leggibile, ispirato alla densità e gerarchia dei terminali come Skylit, senza affermare di riprodurne i motori o i dati. ES è il prezzo visualizzato, SPX/OptionsDepth la fonte delle opzioni. Riutilizzare server, cache, API, componenti, palette semantiche e controlli globali (giorno, istante, ES/SPX, live). Non introdurre feed o formule nuove.

## Prima implementazione

Nuova rotta `#/es` nel gruppo SPX · X-Ray: le sei tessere di Adesso (prezzo, regime, flip, meteo, muri, pressione), grafico temporale con overlay GEX per strike 0DTE predefinito e controlli esistenti, scala dei prezzi e scadenze accanto, profilo gamma e flusso per gruppo sotto. Le pagine Per strike, Heat map, Livelli nel tempo, Deriva e Previsione restano raggiungibili dalla stessa navigazione. I dati sono richiesti dalle rotte esistenti; il frontend non calcola una nuova esposizione. La mappa assente o in aggiornamento è indicata, non scambiata per gamma zero. L'overview mantiene una sola scala dei prezzi e un solo set di tessere.

## Contratti da preservare

- `gex__mm_*` posizioni stimate per strike; `observed__gamma` superficie rispetto al prezzo; DEX per gruppo è un flusso, non posizione. Hedge Pressure: verso e unità ignoti finché non verificati. Non mescolare scale o fonti.
- Il prezzo fuori cassa è dichiarato; conversione ES/SPX usa la base esistente; mostrare età, errori, assenza e riserve. Storico: il grafico temporale mostra la seduta archiviata e il cursore, non è un replay point-in-time certificato. Nessun uso per backtest senza prevenzione del look-ahead.
- Nessun segnale, probabilità, indicazione di entrata o uscita non validati. Titoli stabili per lettura dell'agente, accessibilità anche senza colore. Colori esistenti, niente nuove dipendenze.

## Completamento successivo

| Area | Prossimo lavoro | Fonte/criterio |
|---|---|---|
| Mappa | densità/contrasto, zoom, livello selezionato, prestazioni | ECharts esistente; test visuali con dati veri |
| GEX/VEX/charm | selezione rapida per strike e scadenza, confronto senza mescolare unità | X-Ray e viste esistenti |
| Regime e flusso | storico coerente con istante e disponibilità; DEX e pressione separati | API e note di provenienza |
| Contesto ES | volatilità, expected move, COT/macro e order flow come contesto distinto | fonti già autorizzate; niente dati inventati |
| Replay | verificare cutoff e assenza di look-ahead su ogni query | fixture con futuro deliberato; confronto minuto per minuto |

## Gate di accettazione

`npm run build`, `npm test`, `npm run lint`; browser 1600×900, 1200×1920 verticale, 390×844; grafico principale leggibile nella prima schermata; nessun overflow orizzontale, duplicazione KPI o errore non gestito; confronto numerico con Adesso e Livelli per lo stesso giorno/istante, ES/SPX; test mappa assente e cambio filtri, dati obsoleti, storico e live. Eseguire `prova_pagina.py` con server XrayLive e dati locali. Prima di dichiarare completato verificare anche la leggibilità a occhio; nessun deploy implicito.
