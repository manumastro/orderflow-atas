# Workflow e consegne

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Indice](indice-orientamento.md) › **Workflow e consegne**

## Pacchetti e responsabilità

La ricerca quantitativa, l'ingestione, la dashboard e l'analisi di seduta sono flussi distinti. Una dashboard migliore non valida una strategia e una ricerca non autorizza ordini.

1. Leggere AGENTS, PLAN, stato e indice dell'area. Verificare branch/HEAD, stato locale e lavoro altrui prima di modificare; un solo integratore per checkout. Non fare reset, clean distruttivo o force push.
2. Definire risultato atteso e prova che lo decide; riusare evidenze già acquisite. Completare pacchetti coerenti senza richiedere un nuovo prompt per ogni attività ordinaria nel mandato. Se un dato manca, continuare altri pacchetti indipendenti e registrare il limite.
3. Modificare la fonte canonica una volta. Aggiornare test, indici, documentazione del contratto e la riga datata in `FabioOrderFlow/progress.txt` secondo le regole esistenti.
4. Prima della consegna: verificare cambi rispetto alla baseline, test realmente eseguiti, condizioni, risultati negativi, difetti noti e regressioni. Nessuna promozione di una strategia, nessun deploy o accesso a nuovi dati oltre il mandato.

## Consegna riprendibile

Aggiornare [stato e ripresa](stato-e-ripresa.md) con branch/commit, pacchetto concluso, file e prove, risultato verificato, blocchi, prossimi interventi con criterio di accettazione. Segnalare ciò che richiede il PC Windows, ATAS, bridge o archivio locale. Non presentare una review statica o una fixture come prova live. Le scelte tecniche ordinarie nella riorganizzazione sono delegate; nuove fonti, cambi strategici e trading automatico non sono impliciti nel mandato.

## Collaborazione tra agenti e ambiente locale

Un unico piano nel repo; nessuna memoria parallela di regole. L'agente remoto modifica sorgenti e documenti e verifica la CI; l'agente locale verifica checkout, build installate, licenze, feed e rendering ATAS. Il passaggio di consegne deve riferire un commit preciso, i log, i file toccati e i gate ancora aperti. Il secondo agente non riparte da zero e non cambia lo scope senza una decisione registrata. Per le risorse che non sono nel clone, leggere [ambiente e fonti locali](ambiente-e-fonti-locali.md).
