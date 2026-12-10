# Da Dove Si Comincia: orderflow-atas

> La navigazione corrente è [docs/indice-docs.md](docs/indice-docs.md). Questo documento conserva la mappa di avvio e la storia; i capitoli numerati sono canonici. La [mappa di migrazione](docs/00-orientamento/mappa-migrazione.md) risolve i vecchi percorsi.

> Ingresso corrente: [indice documentale](docs/indice-docs.md), [piano](PLAN.md) e [istruzioni comuni](AGENTS.md). Questa mappa mantiene i percorsi originali. Il mandato del 7 dicembre include la dashboard ES di contesto, senza estensione del trading o dei backtest.

Dall'11 ottobre 2026: **il metodo quantitativo istituzionale**, costruito come framework dalla A
alla Z, su NQ e con i dati di ATAS. Prima di allora, lo studio del corso di order flow di Fabio
'Fabervaale' Valentini, che resta come fonte di idee e come supporto alla lettura dal vivo.

Il repository non contiene un sistema di trading. Contiene un **metodo**: un'idea presa da un paper
diventa regole, codice, backtest e validazione, e si registra tanto cio' che regge quanto cio' che
non regge. Nessuna regola operativa e' stata approvata.

## Le Tre Decisioni Che Governano Tutto

**Lo scope e' il metodo quantitativo.** Idea, regole, codice, backtest, validazione, dal transcript
di Matteo Conte in [`quant/metodo/fonti/`](quant/metodo/fonti/). Il corso di Fabio non comanda piu': e' una fonte
di idee.

**La ricerca quantitativa resta su NQ e sui dati ATAS autorizzati.** ES è autorizzato come dashboard di contesto (SPX/OptionsDepth); non estende il perimetro di backtest o trading. Le eccezioni e i dettagli correnti sono in [AGENTS.md](AGENTS.md).

**Si arriva fino alla validazione.** Niente ordini, niente esecuzione automatica, finche' il
framework non e' maturo e l'utente non lo chiede. La velocita' e' un requisito: il framework e' in
C# .NET 10.

## Da Dove Si Comincia

| Serve | File |
|---|---|
| **La metodologia istituzionale**, esattamente come da transcript, fase per fase | [`docs/01-metodo-quantitativo/pipeline/la-metodologia-istituzionale.md`](docs/01-metodo-quantitativo/pipeline/la-metodologia-istituzionale.md) |
| **Il framework**: come realizza ogni fase, le aggiunte, i cancelli, come si usa | [`docs/01-metodo-quantitativo/il-metodo-quantitativo.md`](docs/01-metodo-quantitativo/il-metodo-quantitativo.md), la mappa: una cartella per fase |
| **I dati da ATAS**: cosa da', fin dove, cosa e' collegato, il piano | [`docs/01-metodo-quantitativo/dati-e-opzioni/i-dati-da-atas.md`](docs/01-metodo-quantitativo/dati-e-opzioni/i-dati-da-atas.md) |
| **Le idee**: uno studio per idea in `quant/studi/`, e come si scrive la scheda | [`docs/01-metodo-quantitativo/pipeline/1-come-si-scrive-un-idea.md`](docs/01-metodo-quantitativo/pipeline/1-come-si-scrive-un-idea.md) |
| **I rapporti** delle validazioni: in ogni studio, `quant/studi/<idea>/5-validazione/risultati/`; il registro delle prove | [`quant/studi/`](quant/studi/), [`quant/registro/`](quant/registro/) |
| **Lo studio fatto da agenti**: lo studio globale (macro, COT, gamma, order flow) e lo studio dei paper, una fase per agente | [`docs/04-manuale-tecnico/studio-agentico/il-sistema-di-studio.md`](docs/04-manuale-tecnico/studio-agentico/il-sistema-di-studio.md), il metodo in [`docs/04-manuale-tecnico/studio-agentico/la-metodologia-agentica.md`](docs/04-manuale-tecnico/studio-agentico/la-metodologia-agentica.md) |
| *La lettura discrezionale, supporto:* **gli obblighi** quando si chiede una lettura dal vivo | [`docs/06-lettura-dal-vivo/procedure/gli-obblighi-della-lettura-dal-vivo.md`](docs/06-lettura-dal-vivo/procedure/gli-obblighi-della-lettura-dal-vivo.md) |
| **La fonte storica del corso**: i tre modelli, il vocabolario, il regime, la sessione, il COT, il framing | [`docs/02-ricerca-e-studi/fonti-e-metodi-storici/i-tre-modelli-del-live-q1.md`](docs/02-ricerca-e-studi/fonti-e-metodi-storici/i-tre-modelli-del-live-q1.md) |
| **I setup**: la libreria dei pattern, ingresso, stop, bersaglio | [`docs/02-ricerca-e-studi/fonti-e-metodi-storici/i-pattern-di-esecuzione.md`](docs/02-ricerca-e-studi/fonti-e-metodi-storici/i-pattern-di-esecuzione.md) |
| **La gestione**: break even, parziali, conto in R, size. Nel live e' l'edge | [`docs/02-ricerca-e-studi/fonti-e-metodi-storici/la-gestione-della-posizione.md`](docs/02-ricerca-e-studi/fonti-e-metodi-storici/la-gestione-della-posizione.md) |
| **Come si e' arrivati qui**: le strade chiuse, il COT, il Data Bridge | [`docs/00-orientamento/percorso-del-progetto.md`](docs/00-orientamento/percorso-del-progetto.md) |
| **Come si fa** una analisi, procedura per procedura | [`docs/02-ricerca-e-studi/procedure-archiviate/mappa-storica-delle-procedure.md`](docs/02-ricerca-e-studi/procedure-archiviate/mappa-storica-delle-procedure.md) |
| **Cosa si guarda prima di rispondere**: il giro d'orizzonte e il quadro | [`docs/06-lettura-dal-vivo/procedure/il-giro-d-orizzonte.md`](docs/06-lettura-dal-vivo/procedure/il-giro-d-orizzonte.md) |
| **Come si risponde dal vivo**: direzione, forma, livelli come porte, termini | [`docs/06-lettura-dal-vivo/procedure/come-si-risponde-dal-vivo.md`](docs/06-lettura-dal-vivo/procedure/come-si-risponde-dal-vivo.md) |
| **Come l'agente legge e comanda ATAS**: dati, interfaccia, file del workspace, foto delle tab | [`docs/04-manuale-tecnico/atas-e-bridge/come-l-agente-vede-e-comanda-atas.md`](docs/04-manuale-tecnico/atas-e-bridge/come-l-agente-vede-e-comanda-atas.md) |
| **L'MCP di ATAS** (AI Connect, dall'11 novembre 2026): cosa da', i divieti, la prova della RAM | [`docs/04-manuale-tecnico/atas-e-bridge/l-mcp-di-atas.md`](docs/04-manuale-tecnico/atas-e-bridge/l-mcp-di-atas.md) |
| **Stato condiviso Skylit/ATAS del 24 novembre** e passaggio tra agenti | [`docs/research/sessioni/2026-11-24-skylit-atas-e-passaggio-agenti.md`](docs/research/sessioni/2026-11-24-skylit-atas-e-passaggio-agenti.md) |
| **Il workspace ATAS**: quattro tab, cosa mostra ciascuna e perche' | [`docs/04-manuale-tecnico/atas-e-bridge/il-workspace-a-tab.md`](docs/04-manuale-tecnico/atas-e-bridge/il-workspace-a-tab.md) |
| **Chi calcola i livelli** e con quale vocabolario | [`docs/04-manuale-tecnico/atas-e-bridge/i-livelli-li-calcola-l-indicatore.md`](docs/04-manuale-tecnico/atas-e-bridge/i-livelli-li-calcola-l-indicatore.md) |
| **Build e deploy**, e cosa un `git pull` non porta | [`docs/04-manuale-tecnico/build-e-deploy.md`](docs/04-manuale-tecnico/build-e-deploy.md) |
| **Cosa e' gia' stato analizzato**, giorno per giorno | [`docs/research/giornate/`](docs/research/giornate/) |
| Le regole operative per lavorare nel repository | [`CLAUDE.md`](CLAUDE.md) |
| Le regole che valgono solo su una parte del repo, e si caricano da sole quando la si tocca | [`.claude/rules/`](.claude/rules/) |
| Quali fonti esistono e quale batte quale | [`fabio_course/mappa-delle-fonti.md`](fabio_course/mappa-delle-fonti.md) |

## Le Fasi Chiuse

La fase sistematica sul **modello 40R** e' stata misurata su un mese di NQ e **chiusa**: 49-51% con
obiettivo 1:1, indistinguibile dal modello nullo che entra senza nessuna condizione. Conservata come
evidenza in [`docs/research/archivio-modello-40r/`](docs/research/archivio-modello-40r/), non va
riaperta senza richiesta esplicita. Le sue lezioni di metodo (il nullo, la statistica per giornata,
il look-ahead, i limiti eseguiti al tocco) sono dentro il framework quantitativo.

I **recorder di agosto 2026** stanno in
[`docs/research/archivio-2026-08/`](docs/research/archivio-2026-08/).

Gli **strumenti diversi da NQ** — oro (GCZ6, MGCZ6), crude (MCLV6), ES — restano in
`docs/research/giornate/` come evidenza di giornate reali e di errori reali. Non si estendono come strategie; ES ha una dashboard di contesto autorizzata il 7 dicembre.

## Struttura

```text
quant/                     il metodo quantitativo        <- lo scope
quant/metodo/              COME si fa: la metodologia, il transcript, una pagina per fase
quant/framework/           CON COSA: il codice C#, un progetto per livello, e la riga di comando
quant/paper/               DA DOVE: la biblioteca, paper/<filone>/<paper>/ (analisi e PDF)
quant/studi/               COSA: un'idea per cartella, con le fasi numerate (1-idea.md, 2-regole/, ...)
quant/registro/            le prove fatte e la divisione dentro/fuori campione, in git
quant/dati/                l'archivio dei dati di ATAS, fuori da git
quant/sito/                il sito locale: python quant/sito/sito.py, poi http://127.0.0.1:8790
fabio_course/fabio_q1/     le trascrizioni del live Q1  <- fonte di idee e supporto alla lettura dal vivo
fabio_course/ivbaaa/       il dossier illustrato        <- riferimento
docs/research/metodo/      le procedure attive
docs/research/giornate/    una analisi per giornata di mercato
docs/research/sessioni/    profili di sessione e descrizioni settimanali
docs/research/cot/         contesto istituzionale: COT e Tradingster
docs/research/archivio-*/  le fasi chiuse, conservate come evidenza
docs/atas/                 documentazione tecnica dell'API ATAS (indice.md; ai-connect/ per l'MCP)
FabioOrderFlow/            le estensioni ATAS e gli strumenti di analisi
prop/                      esecuzione: mercato guida, sizing, fee, regole delle prop
```

## Avvio Rapido

```bash
# il framework quantitativo
cd quant/framework && dotnet build -c Release && dotnet test Quant.Test -c Release
Quant.Cli/bin/Release/net10.0/quant.exe aiuto

# build e deploy delle estensioni ATAS
cd FabioOrderFlow/src && ./deploy.sh

# caricare Fabio Data Bridge su un chart, poi
python3 FabioOrderFlow/tools/bridge.py health
```
