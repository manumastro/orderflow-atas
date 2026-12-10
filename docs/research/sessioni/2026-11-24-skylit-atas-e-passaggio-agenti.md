# 24 novembre 2026: Skylit in ATAS e passaggio fra agenti

## Ripresa 25 novembre

Aggiornamento successivo, circa 14:38: il primo giro X-Ray e' terminato, `http://127.0.0.1:8790/api/fonti` risponde e X-Ray e' `ok` con dato aggiornato a pochi secondi. Le GEX ES e NQ sono al primo caricamento delle scadenze, `in corso`; verificarne il completamento prima dell'analisi dei nodi CME.

Su richiesta avviato il task XrayLive alle 14:33 italiane. Il processo e' partito senza finestra; al controllo delle 14:38 il primo giro era ancora in corso (indice `quant/dati/xray/index.tsv` in crescita), il log riportava 22 giornate chiuse compresse e la pagina sulla 8790 non rispondeva ancora. `status.json` riportava ancora il 24/11 e non prova freschezza odierna. Prossimo passo: verificare completamento del primo giro, pagina `/api/fonti` e freschezza X-Ray/GEX; non usare i dati di ieri come vivi. ES M1 contiene gli indicatori X-Ray Implied Volatility, Flow e Hedge Pressure.

Questo documento registra decisioni, modifiche e limiti della giornata. Le impostazioni correnti di ATAS vanno rilette prima di intervenire: l'utente puo' cambiarle in qualsiasi momento. Le regole e le procedure canoniche rimangono nei documenti collegati, non in questa cronaca.

## Obiettivo e decisioni

L'utente vuole un workspace ATAS pulito, ispirato ad Atlas di Skylit, conservando gli elementi utili del Fabio workspace. NQ ed ES sono entrambi richiesti. EMA 21 spenta. Le GEX sono dati osservativi, non segnali operativi; non inviare ordini, non attivare replay e non toccare connessioni. Le fonti e i limiti sono descritti in [i nodi di gamma](../metodo/i-nodi-di-gamma-sul-chart.md) e [fonti Skylit](../fonti-skylit/).

La conversazione Claude Code relativa a questo lavoro e' stata trovata localmente nella sessione `ac3798d7-4451-4f94-9f01-44410bf03339` del progetto: puo' offrire il contesto, ma le decisioni operative vanno mantenute qui e nei documenti del repo, non solo nella cronologia privata.

## Workspace e MCP

- Workspace aperto al controllo delle 14:19 italiane: `Fabio workspace ID unici`. Le finestre NQ, ES e heatmap esistono; i moduli hanno ID distinti. Prima cloni diversi avevano lo stesso ID e l'MCP comandava il primo chart. La copia e' stata derivata dal file di recupero, cambiando solo tre ID duplicati; sono state conservate copie e modelli di backup. Gli ID dei moduli e indicatori sono temporanei: chiedere sempre `workspace_get_overview` e `module_get_details`.
- MCP `atas` globale di Codex: Streamable HTTP `http://127.0.0.1:4823/mcp`, autenticato tramite `ATAS_MCP_TOKEN`. Claude ha `.mcp.json`; gli script possono usare `FabioOrderFlow/tools/atas_mcp.py`. Il token non va scritto in documenti, comandi pubblicati o repository. Le istruzioni e i permessi si leggono dal server; [procedura MCP](../metodo/l-mcp-di-atas.md).
- La copia del workspace su disco e' locale ad ATAS e non viaggia con git. I modelli prima della pulizia si chiamano `Backup pulizia 24-11 ...`, quelli successivi `Pulito Skylit ...`, e per gli M30 `Prima nodi M30 NQ/ES` e `Nodi M30 NQ/ES`. Salvare un modello con disegni e indicatori prima di modificare un chart. Il salvataggio di un modello non salva il workspace completo.

## Implementazione e stato verificato

- Claude ha creato `FabioOrderFlow/src/Observation/NodiDiGamma.cs`, DLL `FabioNodiDiGamma`, e la rotta X-Ray `/api/nodi`. L'indicatore e' sui chart NQ ed ES M1 e M30. Le serie X-Ray *Implied Volatility*, *Flow* e *Hedge Pressure* sono presenti sul chart ES M1 per i dati. Non presumere che altri indicatori siano ancora presenti: leggere il chart.
- Il Data Bridge resta necessario per i dati e calcola le zone di valore; su M1 l'indicatore Nodi legge il suo `/ruolo` tramite il file di discovery e disegna PD, sessioni precedenti e London/NY VAH, POC e VAL. Se il bridge non risponde le etichette vengono cancellate e compare un avviso. I pannelli informativi e la legenda del bridge sono stati nascosti; il composito Daily resta, ricolorato. I livelli non sono ricalcolati con la metodologia proprietaria di Skylit.
- L'area del disegno Nodi e' limitata al pannello del prezzo, per non invadere il CVD. Le etichette di valore cercano spazio evitando quelle di sessione, sigma e VWAP e collegano con una linea l'etichetta spostata al prezzo effettivo. Non possono evitare etichette di altri indicatori; le schermate M30 restano affollate. La pulizia completa di tutti gli indicatori e pannelli non e' stata verificata come finita.
- Colorati profili, rettangoli e cluster nei grafici accessibili; il Daily mostrava un profilo arancione originato anche dalle impostazioni cluster. Non presumere l'uniformita' di tutti gli elementi: verificare visivamente.
- Le fonti gamma effettive sono X-Ray SPX su ES e catena CME su ES/NQ, con convenzioni e ritardi diversi da Skylit. Mancano dati Skylit completi NDX/NDXP/QQQ e SPY, Trinity e altre funzioni della piattaforma. Lo storico per strike NQ comincia il 24 novembre. Le sigma da VIX/VXN sono approssimazioni, non SVX di Skylit.

## Memoria, heatmap e GPU

- Dopo il riavvio con 14 giorni per entrambi gli M1, il bridge ha riportato circa 18.700 barre per ciascuno invece di 54.500. PD, venerdi' e London erano disponibili su entrambi. Meno storia limita la ricerca di framing: non dare per garantite tutte le 12 sedute ricercabili dal codice. Una chiamata MCP `daysToLoad: 25` aveva modificato solo il default, mentre `CustomDaysCount: 40` restava attivo: verificare barre e configurazione effettiva.
- Prima del riavvio ATAS ha raggiunto circa 22,6 GiB di working set e 25,9 GiB privati; dopo il riavvio una misura era 7,3 GiB di working set. Non sono prove di attribuzione causale. Una prova del 12 novembre aveva associato circa 2 GB a X-Ray Big Trades ma non aveva isolato bene le heatmap; dettagli nella [prova RAM](../metodo/l-mcp-di-atas.md#la-prova-della-ram). Non trattare memoria privata e RAM fisica come la stessa cosa.
- Le heatmap NQ/ES sono state riaperte piu' volte. L'utente ha notato bolle diverse dopo la preferenza Windows per GPU ad alte prestazioni; ha poi confermato che tornando alla selezione automatica il problema pare risolto. E' un riscontro dell'utente, non un test controllato. Il renderer ATAS risultava Vulkan; non dedurre la GPU fisica dal solo ID.
- Su richiesta esplicita sono stati eliminati, ad ATAS chiuso, i file di cache heatmap NQZ6/ESZ6 `.hmd`, `.idx` e `.lod` in `%APPDATA%/ATAS X/Cache_v2/Heatmap`, senza toccare altri archivi. Dopo la riapertura file nuovi sono ricomparsi: le due heatmap al controllo delle 14:19 hanno ancora `LoadOrderBookHistory=true`. Non promettere che lo storico resti vuoto; non cancellare di nuovo dati senza nuova richiesta.
- Modelli heatmap originali `Backup Codex Heatmap NQ/ES`, modelli blu `Skylit Codex Heatmap NQ/ES`. L'ultimo stato dei moduli va verificato: il modello ripristina impostazioni ma non garantisce zoom o posizione temporale precedenti. La finestra di aggregazione delle bolle misurata nei backup era 2.959797; colori modificati in Skylit, non aggregazione.

## Da fare alla ripresa

1. Rileggere MCP, workspace e indicatori attivi; verificare lo stato dei servizi e le impostazioni correnti prima di modificare.
2. Risolvere la congestione visiva degli M30 senza cancellare indicatori o dati alla cieca; distinguere etichette dell'indicatore Skylit da quelle degli indicatori ATAS esterni.
3. Per la RAM fare un confronto controllato e riproducibile dopo stabilizzazione, isolando una variabile alla volta; non affermare che la GPU o le heatmap siano la causa senza misure.
4. Tenere aggiornati documenti canonici e `FabioOrderFlow/progress.txt` dopo ogni fase sostanziale; distinguere fatto osservato, ipotesi e lavoro non verificato.
