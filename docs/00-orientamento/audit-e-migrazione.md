# Audit e migrazione

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Indice](indice-orientamento.md) › **Audit e migrazione**

## Modello di riferimento

NativeXS: albero di 793 voci, radice AGENTS/CLAUDE/PLAN, capitoli numerati, registro decisioni, stato riprendibile, manuale, regole di documentazione e script di sincronizzazione/controllo. Si adotta il modello organizzativo, non le direttive tecniche o i contenuti privati di quel progetto.

## Inventario di Orderflow ATAS

| Area | File tracciati (baseline) | Ruolo |
|---|---:|---|
| `.claude` | 36 | regole, skill e agenti |
| `.gitattributes` | 1 | configurazione/ingresso |
| `.gitignore` | 1 | configurazione/ingresso |
| `.mcp.json` | 1 | configurazione/ingresso |
| `CLAUDE.md` | 1 | configurazione/ingresso |
| `da-dove-si-comincia.md` | 1 | configurazione/ingresso |
| `docs` | 1265 | ricerca e riferimento importato ATAS |
| `fabio_course` | 21 | fonti storiche |
| `FabioOrderFlow` | 65 | estensioni, bridge e strumenti |
| `prop` | 15 | conoscenza esecuzione e rischio |
| `quant` | 291 | metodo, framework, studi e strumenti |
| `scripts` | 1 | utility |
| `studio` | 91 | pipeline e rapporti globali |

1130 file sono in docs/atas, 135 in docs/research. Non trattare le pagine API importate come documentazione interna. Il problema principale è la navigabilità tra aree, non la quantità assoluta di file.

## Migrazione per gate

| Fase | Intervento | Criterio di completamento |
|---|---|---|
| R0 | Inventario e nuovo indice, AGENTS/CLAUDE, PLAN, registro, stato, script | link risolti e istruzioni identiche |
| R1 | Migrazione fisica documentale a piccoli lotti | grafo dei link e riferimenti di codice, 0 riferimenti nuovi rotti, vecchie fonti raggiungibili, cronaca integra |
| R2 | Revisione agenti, skill, regole, script e configurazioni | nessuna regola persa, compatibilità dei comandi e un solo punto autorevole |
| R3 | Mappa delle responsabilità del codice e test | build e test baseline, spostamenti solo quando riducono dipendenze; API e formati preservati |
| R4 | Dashboard ES (in parallelo a R1–R3) | vedi specifica, confronto con fonti e prove visuali |
| R5 | Revisione finale del repo | inventario riconciliato, controlli, deploy locale solo autorizzato, handoff |

Non spostare in blocco `quant/`, `studio/`, `FabioOrderFlow/` o `.claude/`: contengono percorsi runtime, comandi e contratti. Prima cercare anche riferimenti in C#, Python, TS, shell, JSON e istruzioni agenti. Una vista documentale ordinata è il primo passo, non la migrazione fisica completa.

## Secondo lotto — 7 dicembre

Cataloghi completi delle pagine di ricerca storica, paper, studi e rapporti; mappa dei sorgenti e delle skill; istruzioni AGENTS di area per agenti non Claude; audit automatico e CI. Scelta implementativa: non rinominare file di dati, rapporti per fase, schede di studio o progetti con dipendenze runtime. Gli archivi e l'API ATAS importata restano separati. Non equivale a revisione semantica di ogni sorgente. Gli spostamenti ulteriori sono condizionati all'audit dei consumatori e a un beneficio concreto.

## Lotto finale documentale — 8 dicembre 2026

Trasferite 53 fonti canoniche in aggiunta alle quattro iniziali, inclusi metodo quantitativo, studio agentico, lettura dal vivo, fonti storiche, manuale e dashboard. Rinvii e mappa macchina preservano i vecchi percorsi. Aggiunti capitolo 06, indici di sottocartella, ambiente locale, stato compatto con cronaca separata, decisioni D-007/D-008. Verifica ricorsiva e audit globale in CI. Le dipendenze runtime e le evidenze storiche restano dove sono; non si cambia codice per estetica. Non si dichiara una revisione semantica di ogni funzione.
