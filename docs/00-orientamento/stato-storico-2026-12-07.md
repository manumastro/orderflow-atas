# Cronaca della migrazione — 7 e 8 dicembre 2026

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Orientamento](indice-orientamento.md) › **Cronaca**

**Archivio dei checkpoint precedenti.** Lo stato operativo è [stato e ripresa](stato-e-ripresa.md).

## Checkpoint iniziale — 7 dicembre 2026

Baseline esaminata: `aa6028eb7f393af98ea9f774f17fe82e5fb0464c` di main. Albero Git: 1.982 voci, non troncato. L'audit ha letto istruzioni, mappa, regole NativeXS, struttura, routing XrayWeb, componenti Adesso/Livelli, API, test e strumenti di lettura. Non è stato letto ogni sorgente né verificata la macchina Windows.

Pacchetto iniziale: navigazione documentale a capitoli senza spostamenti, istruzioni comuni sincronizzate, controllo strutturale e nuova vista ES su API esistenti. Modifiche in branch di revisione; nessun deploy. Stato test: da verificare su checkout locale, specialmente npm build/test/lint e browser con dati reali.

Ripresa: eseguire `python -I scripts/check-docs.py`; in XrayWeb `npm ci`, `npm run build`, `npm test`, `npm run lint`; poi prove desktop 1600×900, verticale 1200×1920 e telefono 390×844, live e storico. Confrontare ES/SPX, fonte, orari e valore con viste originali. Se un test fallisce, conservare l'evidenza, correggere e ripetere. Solo dopo passare alla migrazione fisica dei documenti con mappa dei riferimenti e al completamento della dashboard.

Piano e gate: [PLAN](../../PLAN.md), [audit](audit-e-migrazione.md), [specifica ES](../05-dashboard-es/specifica-dashboard-es.md).

## Secondo checkpoint — migrazione iniziale

Quattro documenti sono ora nei capitoli 00 e 04, con rinvii dai percorsi precedenti. Verificate le incoerenze di precedenza del corso e della procedura di riavvio; memoria di orientamento ridotta a puntatore. Vedi [mappa di migrazione](mappa-migrazione.md). R1 parziale; nessun trasferimento dei dati, del codice o della documentazione ATAS importata. Build, lint, test e prova visiva ES ancora pendenti.

## Tab ES nativa

Aggiunto il generatore non distruttivo e le fixture sintetiche. Nessun workspace locale letto, nessuna tab installata. [Procedura](../05-dashboard-es/tab-es-in-atas.md). Accettazione visiva su ATAS pendente.

## Checkpoint Atlas/Trinity — 7 dicembre 2026

Sorgenti pubblicati sul branch di revisione: generatore tab nativa con prove sintetiche, API candele M1 del bridge, Atlas ES e NQ, Trinity SPX/QQQ/NDX o NQ con limitazioni esplicite, navigazione primaria e vecchie rotte compatibili, test frontend e server; cataloghi, audit e istruzioni di area. Fonte: [specifica web](../05-dashboard-es/specifica-dashboard-es.md), [ATAS](../05-dashboard-es/tab-es-in-atas.md), [mappa codice](../04-manuale-tecnico/mappa-del-codice.md). CI aggiunta; il suo esito va verificato, nessun build locale o visuale qui. Il repository remoto non contiene il workspace reale. Non è stata fatta una revisione semantica esaustiva di ogni sorgente. Consolidare le prove sul PC con dati veri, non inventare disponibilità di SPY o VEX storico NQ.

## Verifica CI — 7 dicembre 2026

La prima esecuzione remota sul commit `ff53c163` ha compilato XrayWeb, superato 46 test XrayLive, 56 test Quant e 4 test del generatore ATAS; controllo struttura 30 pagine senza errori. Il test web di integrazione ES leggeva il riepilogo prima della risposta asincrona: 95/96 passati, corretto in `76fa48ed`. L'audit globale ha individuato 12 link relativi errati nei rapporti archiviati, riparati senza cambiare il contenuto analitico. Il controllo globale è ora bloccante in CI. Consultare l'esito CI del commit finale; la prova visiva e il confronto con dati ATAS reali rimangono gate locali, non eseguiti da GitHub.

## Precisazione 8 dicembre 2026 — ES M1 solo palline

Il layout nativo a sette indicatori è superato. Il generatore ora conserva soltanto l'indicatore delle palline selezionato dalla configurazione locale verificata, senza inventare il Type o le impostazioni. Il consolidamento sul PC deve verificare candele normali e sole palline, senza heatmap, linee o altri pannelli; lasciare Atlas/Trinity web e gli altri chart invariati. [Procedura](../05-dashboard-es/tab-es-in-atas.md).
