# Piano corrente — Orderflow ATAS

> [AGENTS.md](AGENTS.md) › [Documentazione](docs/indice-docs.md) › **Piano**

## Priorità — consolidamento riorganizzazione e terminale ES/NQ (7/12/2026)

Mandato: repository organizzato sul modello NativeXS, tab ES dentro ATAS X, XrayWeb con Atlas e Trinity usando le fonti già autorizzate. Nessun trading automatico, nuovo feed o estensione dei backtest. L'utente chiede pubblicazione del sorgente su main prima del consolidamento locale; nessun deploy remoto.

| Pacchetto | Stato sorgente | Dove riprendere |
|---|---|---|
| R0 governance, AGENTS/CLAUDE, PLAN, indici | introdotti | [audit](docs/00-orientamento/audit-e-migrazione.md) |
| R1 migrazione documentale | quattro fonti trasferite, rinvii, cataloghi completi | [mappa](docs/00-orientamento/mappa-migrazione.md) |
| R2 agenti/skill | mappa e istruzioni di area; revisione semantica restante | [mappa agenti](docs/04-manuale-tecnico/mappa-agenti-e-skill.md) |
| R3 codice/dipendenze | inventario, audit e CI; refactor ulteriori solo dopo prove | [mappa codice](docs/04-manuale-tecnico/mappa-del-codice.md) |
| R4 Atlas/Trinity e tab ES | implementazioni sorgente e fixture; verifica visiva e live pendente | [specifica web](docs/05-dashboard-es/specifica-dashboard-es.md), [ATAS](docs/05-dashboard-es/tab-es-in-atas.md) |
| R5 consolidamento | CI/checkout, test, confronto con ATAS, correzioni e misura; stato corrente nel checkpoint | [stato e ripresa](docs/00-orientamento/stato-e-ripresa.md) |

Il passaggio al PC riguarda compilazione, verifica visuale e installazione controllata della tab su una COPIA del workspace. Non presentare il merge del sorgente come una prova tecnica. Le prove e gli impedimenti vanno nel checkpoint, non in conversazione.

Precisazione dell'8 dicembre: per R4, la tab nativa ES M1 deve avere solo candele e palline dell'indicatore esistente, senza heatmap, linee o pannelli secondari. [Procedura vincolante](docs/05-dashboard-es/tab-es-in-atas.md). Atlas e Trinity web restano invariati.
