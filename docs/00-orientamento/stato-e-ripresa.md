# Stato e ripresa

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Indice](indice-orientamento.md) › **Stato e ripresa**

## Checkpoint corrente — 8 dicembre 2026

Baseline main: `a748e98b66116f110d1cf3fd1502d56852cf6974`. Primo ciclo riorganizzazione/Atlas/Trinity integrato in `34241add`; precisazione ES M1 sole palline in `a748e98b`. Il secondo ciclo trasferisce 53 documenti oltre ai 4 precedenti: pipeline quantitativa, dati/opzioni, lettura dal vivo, procedure storiche, manuale ATAS, studio agentico e lettore web. I vecchi percorsi rimangono rinvii, non copie. Vedi [mappa](mappa-migrazione.md), [audit](audit-e-migrazione.md), [decisioni](../03-decisioni/registro-decisioni.md).

La CI remota del primo ciclo ha superato 96 test web, 46 XrayLive, 56 Quant, 4 generatore e build/lint; i successivi 6 test del generatore e i controlli documentali vanno verificati sull'HEAD finale. Non si dichiara un test passato senza log. Cronaca dei checkpoint precedenti: [archivio](stato-storico-2026-12-07.md).

## Prossimo gate: consolidamento locale

- Verificare checkout e HEAD, stato locale e eventuali cambi non pubblicati, ambiente reale e disponibilità dati ([ambiente](ambiente-e-fonti-locali.md)).
- Eseguire i controlli documentali e le prove del repository; verificare riferimenti e istruzioni locali.
- ATAS: identificare l'indicatore reale delle palline, configurare solo candele ES M1 e palline in una copia, conservare bridge e tab esistenti. [Procedura](../05-dashboard-es/tab-es-in-atas.md).
- XrayWeb: verificare Atlas ES/NQ e Trinity con sorgenti reali, tempi, prezzi, assenze, mobile/desktop. [Specifiche](../05-dashboard-es/specifica-dashboard-es.md).
- Aggiornare questo stato con log, commit, esiti e blocchi. Nessun ordine o nuova fonte; nessuna modifica alle strategie chiuse.

Il repo remoto non consente di provare DLL, workspace o mercato sul PC. Il prompt di consolidamento è un passaggio separato richiesto dall'utente, non una nuova attività avviata qui.
