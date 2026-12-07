# Regole della documentazione

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Indice](indice-orientamento.md) › **Regole della documentazione**

Una fonte di verità per fatto, regola e decisione. Le istruzioni comuni sono in AGENTS.md; CLAUDE.md è la copia byte-identica generata da `scripts/sync-agent-instructions.py`. Le skill e le regole specifiche di Claude restano operative; non replicarle in altri file.

- Ogni capitolo numerato ha un unico indice descrittivo, link alle pagine dirette e riferimenti alle fonti canoniche. Le pagine nuove iniziano con titolo e breadcrumb. Un argomento per pagina; intorno a 300 righe suddividere per funzione o periodo senza alterare la cronaca.
- PLAN contiene le priorità e i gate, non i dettagli tecnici. Stato e ripresa indica l'ultimo checkpoint e le verifiche pendenti. Il registro conserva decisioni datate con provenienza; una proposta resta proposta.
- Non duplicare i documenti esistenti né trasformare note storiche in istruzioni correnti. Una correzione aggiunge evidenza e aggiorna la fonte autorevole. Nomi descrittivi, niente README nei capitoli nuovi. L'API ATAS importata e gli archivi preesistenti sono esclusi dalla migrazione automatica.
- Conservare dati, paper, risultati negativi, registri e rapporti; non spostare codice, file locali o documenti referenziati senza inventario dei consumatori, riscrittura dei riferimenti, test e compatibilità. Gli output grezzi restano locali e soggetti alle licenze. Non pubblicare credenziali, cache o dati di mercato non redistribuibili.
- Evidenze: data, fonte, commit/build, fuso, campione, convenzioni, ipotesi e limite. Distinguere fatti, calcoli, inferenze e proposte. Fonte assente, unità ignota o test non eseguito devono essere dichiarati.

Prima di pubblicare: `python -I scripts/sync-agent-instructions.py --check` e `python -I scripts/check-docs.py`. Il controllo iniziale copre i capitoli nuovi e le istruzioni comuni; si estenderà ai documenti migrati, non al materiale importato. I test strutturali non sostituiscono build, test e validazione scientifica.

I vecchi percorsi possono contenere brevi pagine di rinvio (eccezione di compatibilità), elencate nella [mappa di migrazione](mappa-migrazione.md). Non sono fonti autonome e non duplicano il testo canonico. Conservare cronaca e riferimenti storici nei log.

I cataloghi dei documenti co-localizzati con studi, paper e report non sono nuove fonti: aggiornare il catalogo quando si aggiunge materiale. Le schede 1-idea.md, analisi.md, SKILL.md e i nomi per fase sono convenzioni dei consumatori, non duplicati di istruzioni. Eseguire anche [l'audit globale](audit-automatico.md).
