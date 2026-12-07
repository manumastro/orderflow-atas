# Orderflow ATAS — documentazione

> [AGENTS.md](../AGENTS.md) › [Documentazione](indice-docs.md) › **Orderflow ATAS — documentazione**

L'ingresso unico per persone e agenti. Prima leggere [PLAN.md](../PLAN.md), poi il capitolo pertinente. I documenti originali restano le fonti canoniche; gli indici sono una mappa, non una seconda copia delle regole.

| Capitolo | Area | Scopo |
|---|---|---|
| 00 | [Orientamento](00-orientamento/indice-orientamento.md) | Obiettivi, responsabilità, stato, regole e migrazione |
| 01 | [Metodo quantitativo](01-metodo-quantitativo/indice-metodo-quantitativo.md) | Metodologia, dati, regole, backtest e validazione |
| 02 | [Ricerca e studi](02-ricerca-e-studi/indice-ricerca-e-studi.md) | Paper, studi, rapporti e archivio storico |
| 03 | [Decisioni](03-decisioni/indice-decisioni.md) | Mandato corrente, decisioni e proposte |
| 04 | [Manuale tecnico](04-manuale-tecnico/indice-manuale-tecnico.md) | ATAS, bridge, build, automazioni, agenti |
| 05 | [Dashboard ES](05-dashboard-es/indice-dashboard-es.md) | X-Ray, dati, architettura e interfaccia |

La documentazione tecnica ATAS in [atas/](atas/) è un riferimento importato, non una regola del progetto. I documenti storici di [research/](research/) mantengono percorsi e collegamenti durante la migrazione. Non confondere ricerca, metodologia approvata, istruzioni operative e output di seduta.

## Fonti di verità

| Domanda | Fonte |
|---|---|
| Priorità attuale | [PLAN.md](../PLAN.md) |
| Ripresa | [stato e ripresa](00-orientamento/stato-e-ripresa.md) |
| Regole comuni | [AGENTS.md](../AGENTS.md); CLAUDE è una copia sincronizzata |
| Decisioni | [registro](03-decisioni/registro-decisioni.md), con rinvio alla fonte originaria |
| Metodo di ricerca | [metodologia istituzionale](../quant/metodo/la-metodologia-istituzionale.md) e pagine delle fasi |
| Dati X-Ray | [X-Ray in vivo](../quant/metodo/x-ray-in-vivo.md) |
| Prove | registro quantitativo, studio e rapporto originali |

Controllo strutturale: `python -I scripts/check-docs.py`. Non certifica la validità dei risultati quantitativi.
