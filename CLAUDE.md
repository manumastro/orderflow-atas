# orderflow-atas — istruzioni comuni

AGENTS.md è la fonte comune per tutti gli agenti. CLAUDE.md è una copia byte-identica generata da `scripts/sync-agent-instructions.py`; non modificarla separatamente. Leggere prima [PLAN.md](PLAN.md), [indice documentale](docs/indice-docs.md), [stato e ripresa](docs/00-orientamento/stato-e-ripresa.md), [workflow](docs/00-orientamento/workflow-e-consegne.md) e [registro decisioni](docs/03-decisioni/registro-decisioni.md). Le regole sottostanti e quelle specifiche restano vincolanti; il piano corrente non cambia il metodo quantitativo.

Questo file tiene **solo cio' che vale in ogni sessione**. Il resto sta nei documenti, e
**una riga qui non basta mai per agire**: dice che c'e' un obbligo e dove sta scritto come si
assolve. Se stai per applicare una regola di cui hai letto solo la riga qui, apri prima il
documento. **La conversazione non e' una fonte, e la memoria nemmeno.**

## Le Tre Decisioni

Dall'11 ottobre 2026.

1. **Lo scope e' il metodo quantitativo istituzionale**, costruito come framework dalla A alla Z:
   idea, regole, codice, backtest, validazione. La fonte del metodo e' il transcript di Matteo
   Conte (`quant/metodo/fonti/`); le idee vengono dai paper. **Il corso di Fabio non comanda piu'**: e' una
   fonte di idee e un supporto, e un'osservazione del live diventa regola solo passando la pipeline.
2. **Lo strumento e' NQ, e solo NQ; i dati vengono solo da ATAS.** Altri strumenti e altre fonti
   si aggiungono su richiesta esplicita. **ES** dal 14 ottobre 2026, su richiesta, per lo
   studio delle opzioni (gli indicatori X-Ray di ATAS disegnano solo su ES). Dal 7 dicembre 2026, su richiesta, anche riorganizzazione e dashboard ES per presentare il contesto e i dati esistenti; non estende backtest o trading a ES. **Macro e COT** da fonti
   pubbliche (World Monitor, CFTC) dal 15 ottobre 2026, su richiesta, solo come **contesto** dello
   studio globale: mai in un backtest. **Le opzioni QQQ e NDX** dal file pubblico del Cboe, e VIX e VXN
   ufficiali da Yahoo, dal 2 novembre 2026 (e il prezzo di QQQ, dal 5 novembre), su richiesta, solo come
   **contesto** nella pagina X-Ray.
3. **Si arriva fino alla validazione.** Nessun ordine e nessuna esecuzione automatica: l'esecuzione
   si progetta quando il framework e' maturo, su richiesta esplicita. **La velocita' e' un
   requisito**: il framework e' in C# .NET 10, non in Python.

```text
1  quant/metodo/fonti/, quant/paper/            transcript; paper per filone       <- la fonte
2  docs/01-metodo-quantitativo/pipeline/la-metodologia-istituzionale.md la metodologia come da transcript  <- comanda, cita 1 al minuto
3  docs/01-metodo-quantitativo/il-metodo-quantitativo.md la mappa e le aggiunte dichiarate
   docs/01-metodo-quantitativo/pipeline/<n>-*.md                        come il framework realizza la fase n
4  quant/studi/<idea>/                          un'idea dalla A alla Z, con le fasi numerate
```

`quant/` ha sei aree: **metodo** (fonti grezze e rinvii ai capitoli canonici), **framework** (il codice C# riusabile), **paper**
(la biblioteca), **studi** (le idee), **strumenti** (i programmi che portano dati e non sono il
framework: il lettore di X-Ray), piu' **registro** e **dati**. Fra 2 e 3 vince 2: un'aggiunta
del framework non cambia la metodologia, la completa e lo dice.

## Workspace ES e terminale opzioni

**D-007 (8 dicembre):** ES M1 nativa = solo candele e palline dell'indicatore esistente. Nessuna heatmap, linea o pannello aggiuntivo; web invariato. Il Type e le impostazioni reali si verificano sul PC.

Dal 7 dicembre 2026 la tab ES si realizza nativamente in ATAS X e XrayWeb si organizza intorno ad Atlas e Trinity con i dati già autorizzati. Leggere [tab nativa](docs/05-dashboard-es/tab-es-in-atas.md) e [dashboard](docs/05-dashboard-es/indice-dashboard-es.md). Nessun accesso a nuovi feed, nessun ordine, nessun cambio del metodo quantitativo. Non sovrascrivere il workspace dell'utente; applicazione e verifica locale dopo il consolidamento.

## Gli Obblighi Del Metodo

Cinque, uno per riga. **Ciascuno si assolve aprendo il suo documento**, non fidandosi di questa riga.

| | | documento |
|---|---|---|
| **1** | **Nessuna strategia senza la sua scheda** (`quant/studi/<idea>/1-idea.md`): paper, finding, perche', cosa la ucciderebbe, varianti dichiarate prima di provarle. Il paper non si copia. | [come-si-scrive-un-idea](docs/01-metodo-quantitativo/pipeline/1-come-si-scrive-un-idea.md) |
| **2** | **Il fuori campione si guarda una volta**, a regole congelate (`valida --fuori`). La divisione si fissa una volta per simbolo e non si sposta. Ogni prova passa dal registro. | [come-si-valida](docs/01-metodo-quantitativo/pipeline/5-come-si-valida.md) |
| **3** | **Ogni risultato contro il modello nullo, e la significativita' per giornata**, mai per operazione. Un risultato senza nullo non e' un risultato. | [come-si-valida](docs/01-metodo-quantitativo/pipeline/5-come-si-valida.md), [il-backtest](docs/01-metodo-quantitativo/pipeline/4-il-backtest.md#le-statistiche) |
| **4** | **Ogni numero porta le sue convenzioni**: costi, slittamento, ambiguita', campione, varianti provate. I risultati negativi si scrivono come quelli positivi. | [il-backtest](docs/01-metodo-quantitativo/pipeline/4-il-backtest.md#le-convenzioni-di-esecuzione) |
| **5** | **Il framework si valida prima delle strategie**: dopo ogni modifica al motore o alla validazione, i test e la prova sul mercato sintetico (sulla passeggiata casuale non passa niente). | [il-framework-si-valida-prima](docs/01-metodo-quantitativo/pipeline/5-il-framework-si-valida-prima.md) |

## Il Metodo Agentico

Dal 15 ottobre 2026 lo studio si fa anche **con agenti, uno per fase, ognuno con la sua skill**, e un
orchestratore che li mette in fila: `/studio-globale` (macro, COT, gamma, order flow, quadro) e
`/studio-paper` (cerca, scarica, leggi, verifica, sintesi). **Un lavoro nuovo di questo tipo si
costruisce con le dodici regole** di [la-metodologia-agentica](docs/04-manuale-tecnico/studio-agentico/la-metodologia-agentica.md) (la
prima: il codice raccoglie e misura, l'agente legge); i sistemi, le fonti, come si lanciano e le
lezioni del primo giro in [il-sistema-di-studio](docs/04-manuale-tecnico/studio-agentico/il-sistema-di-studio.md).

**Quando l'utente chiede una lettura del mercato dal vivo** ("vedi ora", "rifai giro"), si fa **il punto
della situazione con tutti gli studi, non si danno segnali** (niente LONG, SHORT, NIENTE, ingressi o
stop; 16 ottobre 2026), e valgono gli obblighi della lettura discrezionale, tutti:
[gli-obblighi-della-lettura-dal-vivo](docs/06-lettura-dal-vivo/procedure/gli-obblighi-della-lettura-dal-vivo.md).

## Regole Di Lavoro

- **Contesto condiviso fra agenti**: ogni agente aggiorna i documenti canonici e il passaggio di consegne nel repository; non lascia decisioni o stato operativo solo nella propria memoria o conversazione. La regola comune e' in [AGENTS.md](AGENTS.md); la cronaca Skylit/ATAS del 24 novembre e' in [sessioni](docs/research/sessioni/2026-11-24-skylit-atas-e-passaggio-agenti.md).
- **Livelli gamma e options flow, su NQ e su ES** (24 novembre 2026): si applicano la procedura e le priorita' di
  [come-si-leggono-le-opzioni-dal-vivo](docs/01-metodo-quantitativo/dati-e-opzioni/come-si-leggono-le-opzioni-dal-vivo.md#integrazione-obbligatoria-nodi-sul-workspace-skylit-24-novembre-2026):
  i nodi piu' forti e pertinenti sul chart, anche lontani dal prezzo, non solo muri e zero gamma; fonti, tempi,
  scadenze, visibilita' e conversioni verificati; i dati che mancano si dicono.
- **Nessuna regola operativa e' approvata.** Superare i cancelli dice che la prova non ha smentito
  la strategia, non che la strategia va usata.
- **Le fasi chiuse restano chiuse**: il modello 40R come modello (le sue lezioni di metodo sono
  dentro il framework), la sorveglianza a condizioni armate, la strada del sottoagente. Non si
  riaprono senza richiesta esplicita.
- **Gli orari sono sempre dinamici** (27 ottobre 2026): ogni orario di sessione si scrive nel fuso
  del suo mercato (la cassa 09:30-16:00 di New York, il giorno CME dalle 17:00 di Chicago, la London
  dalle 08:00 di Londra) e si converte in UTC per la data della seduta, mai un UTC fisso. Un solo
  punto per linguaggio, `LeSedute.cs` e `sedute.py`:
  [gli-orari-si-scrivono-nel-fuso-del-mercato](docs/04-manuale-tecnico/atas-e-bridge/gli-orari-si-scrivono-nel-fuso-del-mercato.md).
- **Quando una regola cambia, si cambia nel documento che la tiene**, e qui resta al massimo la
  riga che ci rimanda: due copie della stessa regola divergono senza che nessuno se ne accorga.
- **Per ogni fase sostanziale** aggiorna il documento canonico e aggiungi una riga datata a
  `FabioOrderFlow/progress.txt`.
- **Registra i risultati negativi** come quelli positivi, e dichiara soglie, convenzioni e
  orizzonti accanto al numero che producono.
- **X-Ray si legge dai file, non a occhio** (30 ottobre 2026): `XrayLive` decifra la cache di ATAS
  e pubblica in `quant/dati/xray/` la stima di OptionsDepth su SPX (segno dei market maker, livelli,
  delta scambiato per gruppo, che e' un flusso). Entra nel giro, nella fase 3 dello studio e in
  `/xray`; su NQ e' solo contesto. Lo stesso processo serve la pagina **http://127.0.0.1:8790/**
  (il server calcola, la pagina disegna; `XrayGui` e' solo gestione), che dal 2 novembre mette a
  confronto, ognuna con la sua fonte dichiarata, X-Ray, la catena CME di ATAS (VIX e VXN ricostruiti, GEX
  di NQ), il Cboe (QQQ, NDX) e gli indici ufficiali. **Su ES e SPX prevale X-Ray (OptionsDepth), come sul
  chart di ATAS, ed e' l'unica GEX che si mostra, in prezzi di ES** (5 novembre 2026): la regola e' in
  x-ray-in-vivo, "Come si legge". Cosa sono: [x-ray-in-vivo](docs/01-metodo-quantitativo/dati-e-opzioni/x-ray-in-vivo.md);
  **come si leggono insieme, in cassa e nello studio**: [come-si-leggono-le-opzioni-dal-vivo](docs/01-metodo-quantitativo/dati-e-opzioni/come-si-leggono-le-opzioni-dal-vivo.md).
- **L'MCP di ATAS si usa, ma mai per gli ordini** (12 novembre 2026): AI Connect di ATAS X da' foto
  dei chart, numeri degli indicatori e comando del workspace; i dati di studi e backtest restano sul
  bridge. Ordini, replay e connessioni sono vietati in `.claude/settings.json`; il token sta in
  `ATAS_MCP_TOKEN`, mai nel repo. Prima di toccare un chart se ne salva il modello. La regola:
  [l-mcp-di-atas](docs/04-manuale-tecnico/atas-e-bridge/l-mcp-di-atas.md).
- **L'utente sta imparando le opzioni**: quando se ne parla, ogni termine si spiega in parole semplici,
  con cosa significa per il prezzo e quanto e' provato. La regola: `.claude/skills/studio-globale/SKILL.md`,
  "Le regole che valgono per tutte le fasi".
- **Scrivi per una persona e per un agente**: termine tecnico spiegato alla prima occorrenza,
  frasi brevi, nessuna decisione importante lasciata solo nella conversazione. **Prima la persona**
  (21 ottobre 2026): rapporti, quadro, artifact e letture dal vivo si aprono con la parte in parole
  semplici, e il tecnico sta sotto. Come si scrive: `.claude/skills/studio-globale/modello-del-rapporto.md`.
- **Ogni file di documentazione ha un nome descrittivo.** Niente `README.md`; l'ingresso e'
  `docs/indice-docs.md`; `da-dove-si-comincia.md` resta la mappa storica. `docs/atas/` è riferimento importato; `docs/research/`, `quant/studi/`, `quant/paper/` e `studio/rapporti/` conservano evidenze e contratti runtime. La documentazione canonica vive nei capitoli numerati, non nei rinvii storici. Seguire [le regole documentali](docs/00-orientamento/regole-documentazione.md), aggiornare PLAN/stato/decisioni ove pertinente e verificare `python -I scripts/check-docs.py`.
- **Non accumulare output intermedi**: i file grezzi vanno nella scratchpad di sessione, e le prove
  sul mercato sintetico usano `QUANT_REGISTRO`, `QUANT_RISULTATI` e `QUANT_DATI` in una cartella
  temporanea, mai il registro vero.

## Dove Sta Il Resto

**Prima di lavorare qui, leggi** [`docs/01-metodo-quantitativo/pipeline/la-metodologia-istituzionale.md`](docs/01-metodo-quantitativo/pipeline/la-metodologia-istituzionale.md)
(la metodologia, fase per fase), [`docs/01-metodo-quantitativo/il-metodo-quantitativo.md`](docs/01-metodo-quantitativo/il-metodo-quantitativo.md)
(come il framework la realizza, i cancelli, come si usa) e [`da-dove-si-comincia.md`](da-dove-si-comincia.md)
(la mappa). I dati: [`docs/01-metodo-quantitativo/dati-e-opzioni/i-dati-da-atas.md`](docs/01-metodo-quantitativo/dati-e-opzioni/i-dati-da-atas.md).

Le regole che valgono solo su una parte del repository si caricano da sole in Claude Code quando si tocca quella
parte; gli altri agenti le aprono tramite gli AGENTS di area, e stanno in [`.claude/rules/`](.claude/rules/): il framework quantitativo, i dati e il
bridge, l'indicatore e il deploy, il file della giornata, il file delle regole dei livelli, la
metodologia agentica (skill, agenti, `studio/`).
