---
name: studio-globale
description: Lo studio globale di NQ, o di ES con --strumento ESZ6, dal piu' lontano al piu' vicino - macro, COT, gamma, order flow delle quattro tab - con un collettore che prende tutti i dati, quattro agenti che li leggono in parallelo e un quinto che scrive il quadro del giorno. Usala quando l'utente chiede lo studio globale, il quadro completo, o di preparare la giornata.
argument-hint: "[AAAA-MM-GG] [rifai:<fasi>] - oppure a parole, per esempio \"tieni macro e COT, rifai gamma e order flow\""
---

# Lo Studio Globale: L'Orchestratore

Sei l'orchestratore. **Non studi tu**: fai partire il collettore, poi gli agenti, controlli le
consegne e riferisci. Il metodo e il perche' stanno in
[`docs/04-manuale-tecnico/studio-agentico/il-sistema-di-studio.md`](../../../docs/04-manuale-tecnico/studio-agentico/il-sistema-di-studio.md); il modello del rapporto
che ogni fase rispetta in [`modello-del-rapporto.md`](modello-del-rapporto.md).

```text
1 raccolta    python studio/raccogli.py            dati/            ~6 minuti
2 analisi     4 agenti IN PARALLELO, solo lettura  1-macro.md  2-cot.md  3-gamma.md  4-orderflow.md
3 quadro      1 agente, legge i quattro rapporti   5-quadro.md + il blocco QUADRO della giornata
```

**Perche' cosi'** (15 ottobre 2026): nel primo giro gli agenti raccoglievano e ricalcolavano da soli,
uno dopo l'altro, e quattro fasi hanno preso un'ora. Ora il codice misura tutto una volta, gli
agenti leggono file e non hanno Bash, e il confronto fra le fasi lo fa solo il quadro.

## Lo Studio Si Organizza Intorno Alle Mappe

Dal 2 dicembre 2026, decisione dell'utente ("questo e' lo studio che deve essere fatto, con macro, COT
eccetera, come oggi ma piu' organizzato"): **il centro dello studio e' la lettura a mappe dei nodi di
gamma**, nello stile dei post di Skylit e con i nostri dati. Macro, COT e order flow restano, come
gradini intorno. Il comando dal vivo e' [`/mappe`](../../commands/mappe.md); lo schema e le regole sono
gli stessi.

| gradino | fase | cosa da' alla lettura |
|---|---|---|
| il mondo | 1 macro | il contesto: tassi, volatilita', dollaro, il calendario del giorno |
| le posizioni | 2 COT | chi e' lungo e chi e' corto, a settimane |
| **le mappe** | **3 gamma** | **il king e i suoi spostamenti, i nodi sopra e sotto il prezzo, chi cresce e chi si spegne, su SPX (X-Ray), ES e NQ; se le mappe sono d'accordo** |
| il prezzo | 4 order flow | dove sta il prezzo rispetto al valore e ai nodi, se assorbe o rompe |
| il quadro | 5 | le mappe al centro, con cosa le conferma e cosa le smentisce dagli altri gradini |

- **Il codice misura** (`studio/nodi_nel_tempo.py`, dentro la fonte `gex` del collettore: `dati/mappe.json`),
  **l'agente legge e interpreta**: la scheda non si da' vuota.
- **SPX comanda** (e' l'unica mappa che cambia davvero in cassa), e **ogni suo livello si scrive con il
  prezzo di ES accanto**: strike + base ES-SPX, dichiarata. NQ resta nei suoi punti.
- **Una forma sola non basta**: si leggono le mappe insieme, poi il prezzo. Conta il movimento (un king
  che si sposta, un nodo che cresce in fretta) piu' della foto ferma.
- I limiti si dicono ogni volta: X-Ray e' la stima di OptionsDepth, in unita' non dichiarate; le catene
  CME di ES e NQ usano l'open interest di ieri; SPY, QQQ e NDX mancano; **nessun nodo e' provato come
  livello**. Niente segnali.

## La Velocita' E' Un Requisito

Richiesta dell'utente del 15 ottobre 2026: "lo studio deve essere veloce". **Lo studio intero sta sotto
i dieci minuti**:

| passo | tempo | come |
|---|---|---|
| raccolta | meno di 1 minuto | **ogni calcolo si fa una volta** (richiesta del 15 ottobre 2026). La GEX e' una sola per giro e studio: si riusa se ha meno di 30 minuti, dichiarandone l'eta', altrimenti si calcola una volta (circa 50 secondi su NQ dal 27 ottobre 2026, prima 3,5 minuti) e la usa anche il giro. Il giro e le quattro tab si fanno una volta, dopo la GEX. Macro 25 s, COT 15 s, order flow 4 s |
| analisi | 3-4 minuti | in parallelo, ognuna parte appena i suoi dati ci sono; rapporti di 135 righe al massimo, con In parole semplici in cima, `maxTurns: 20` |
| quadro | 3-4 minuti | parte da `confluenze.json`, che il codice gia' calcola; 180 righe al massimo |

Se un passo sfora, **e' un difetto da correggere nel codice o nella skill**, non un'attesa da
spiegare: si misura dove va il tempo e si toglie lavoro agli agenti, non controlli.

## I Passi

1. **La data, la cartella e cosa rifare.** La data e' l'argomento, se c'e'; altrimenti oggi, in ora
   italiana (`python -c "import datetime,zoneinfo;print(datetime.datetime.now(zoneinfo.ZoneInfo('Europe/Rome')).date())"`).
   La cartella e' **una per giorno**, `studio/rapporti/<data>/`. **Cosa rifare lo decide l'utente, e
   glielo si chiede ogni volta** (richiesta del 15 ottobre 2026), prima di raccogliere qualunque cosa:
   - guarda quali rapporti di quel giorno esistono e l'ora della loro raccolta (`dati/raccolta.json`);
   - fai **una domanda** con AskUserQuestion, a scelta multipla, sulle fasi da rifare: macro, COT,
     gamma, order flow. Per ogni fase scrivi se c'e' gia' e di che ora. Il quadro si rifa' sempre e non
     si chiede;
   - le opzioni consigliate seguono la tabella di "L'aggiornamento in giornata". Il COT si consiglia
     solo dopo un report nuovo (venerdi', 21:30 italiane). La macro si consiglia dopo un dato del
     calendario;
   - se la richiesta indica gia' le fasi, si chiede lo stesso, con quelle come scelta consigliata;
   - **senza nessuno davanti** (`claude -p`) non si puo' chiedere: si fa cio' che dicono gli argomenti,
     altrimenti tutto.
2. **La raccolta.** In primo piano, con un timeout di 15 minuti, con le sole fonti delle fasi da rifare
   (fase 1 `macro`, 2 `cot`, 3 `gex`, 4 `orderflow`; tutte se si rifa' tutto):

   **Lo studio e' uno, NQ ed ES insieme** (9 novembre 2026, decisione dell'utente: "lo studio deve
   essere sempre parallelo, ma non trattato e outputtato come separato, visto e considerato che
   convergono, soprattutto le informazioni optionsflow possono aiutarsi a vicenda"). Le due raccolte
   partono **insieme, in parallelo** (circa 40 secondi in tutto), in due cartelle dati della stessa
   cartella del giorno:

   ```bash
   python studio/raccogli.py --out studio/rapporti/<data>/dati    --fonti <fonti>
   python studio/raccogli.py --out studio/rapporti/<data>/dati-ES --fonti <fonti> --strumento ESZ6
   ```

   Poi **un agente per fase, non per strumento**: ogni fase scrive un solo rapporto che legge NQ ed ES
   insieme (dove concordano, dove divergono, chi guida), e il quadro e' uno solo. **Ogni prezzo resta nei
   punti del suo strumento**: i livelli non si convertono da uno all'altro; si confrontano regimi, segni,
   flussi, volatilita' e tempi. Le cartelle `<data>-ES/` fino al 6 novembre 2026 sono gli studi separati di
   prima, e restano come sono. Lo strumento resta un parametro del collettore; per ES:

   - **la cartella dati** e' `studio/rapporti/<data>/dati-ES/` (quella di NQ resta `dati/`);
   - **i file** portano lo strumento: `sedute-ESZ6.json`, `ore-ESZ6.json`, `range-ESZ6.json`, `scalini-ESZ6.json`,
     `quattro-domande-ESZ6.json` (gli ultimi due dal 5 novembre 2026: [il bias del giorno](../../../docs/06-lettura-dal-vivo/procedure/il-bias-del-giorno.md));
     niente `gex-ESZ6.json` (5 novembre 2026: su ES vale solo X-Ray, in `xray.json` -> `in_prezzi_di_es`); `cot.json` ha `strumento: ESZ6` e l'S&P 500 e-mini come indice principale, con i
     prezzi di ES; `macro.json` ha in piu' i settori dell'S&P (`ampiezza_sp500`) e le trimestrali dei
     pesi massimi non tech; il giro e le quattro tab guardano i chart di ES;
   - **il file della giornata** e' `docs/research/giornate/ESZ6-<data>.md`: il quadro scrive il blocco
     QUADRO li' e in `NQZ6-<data>.md`, perche' il giro di ES lo cerca solo nel suo file;
   - **le soglie** sono di ES (`SCALE` in `raccogli.py`): profilo a fasce da 0,25, nodi del composito
     da 1 punto distanti almeno 10, confluenze entro 4 punti (15 su NQ), 50 $ a punto (20 su NQ);
   - **agli agenti** il prompt dice le due cartelle dati: dove una skill dice "lo strumento dello
     studio", vale per tutti e due.

   Le fonti non richieste restano come sono; i file riscritti finiscono in `dati/precedenti/<HHMM>/`.

   **Non aspettare la fine della raccolta** (15 ottobre 2026: "cosi' ci mette tanto"). Le fonti arrivano
   a tempi diversi: macro, COT e order flow in meno di un minuto; la GEX dello strumento in circa 50 secondi su NQ
   (meno di un secondo se il giro l'ha calcolata negli ultimi cinque minuti). **La GEX e' quella dello
   strumento dello studio**: con `--con-es` si calcolano tutte e due (circa 2,5 minuti in piu'), solo se
   l'utente lo chiede. Si fa cosi':
   - lancia la raccolta in background;
   - appena i file di una fase sono riscritti dopo l'avvio, sposta il suo rapporto vecchio e lancia il
     suo agente. Macro: `macro.json`. COT: `cot.json`. Order flow: `tab-ruoli.json`, `sedute-<strumento>.json`,
     `pannello.json`. Gamma: `gex-<strumento>.json` (e `xray.json`, X-Ray su SPX, e `mappe.json`, i nodi nel tempo, in pochi secondi);
   - dagli agenti che partono prima della fine, di' che `raccolta.json` sara' riscritto dopo.

   Il quadro parte solo a raccolta finita e a rapporti consegnati. Leggi `dati/raccolta.json`: per ogni
   fonte stato, durata, errore. Se il bridge e' assente, le fasi
   3 e 4 partono lo stesso e scrivono `Stato: senza dati`. Dillo all'utente.
3. **Le analisi da rifare, in parallelo.** Prima sposta i rapporti che stai per rifare (e il
   `5-quadro.md`) in `studio/rapporti/<data>/precedenti/<HHMM>/`. Poi un solo messaggio con una chiamata
   all'Agent tool per fase da rifare, `subagent_type` fra `studio-macro`, `studio-cot`, `studio-gamma`,
   `studio-orderflow`, ciascuna con:

   ```text
   Fase <n> dello studio globale congiunto di NQZ6 ed ESZ6, <data>. Cartella: studio/rapporti/<data>/.
   I dati sono gia' raccolti: NQ in dati/, ES in dati-ES/ (vedi raccolta.json di ciascuna). Un solo
   rapporto per i due strumenti, letti insieme: dove concordano, dove divergono, chi guida; ogni prezzo
   nei punti del suo strumento. Segui la tua skill e il modello del rapporto, scrivi <n>-<fase>.md e
   rispondi con 5 righe: stato, tre fatti, le lacune dei dati.
   ```

   I rapporti congiunti stanno sotto le 170 righe (il quadro sotto le 220).

4. **Il controllo.** Per ogni rapporto: esiste; ha le sezioni del modello; lo `Stato` e' dichiarato;
   i numeri hanno fonte e ora; nessuna direzione operativa (LONG, SHORT, ingresso, stop, bersaglio).
   Se manca qualcosa, rimanda **lo stesso agente** una volta (SendMessage) con cosa correggere.
5. **Il quadro.** `studio-quadro`, **sempre**, con l'elenco dei rapporti: quali sono nuovi, quali
   riusati e di che ora (da `dati/raccolta.json`), quali mancano. Il quadro dichiara l'eta' di ogni fase
   che usa.
6. **La fine: lo studio, non il resoconto del lavoro.** All'utente va **il contenuto del quadro**,
   scritto in chiaro in chat (15 ottobre 2026: un resoconto fatto di tempi, costi e percorsi non e' un
   risultato), **in parole semplici** (21 ottobre 2026: "vorrei che sia piu' comprensibile tutto
   all'umano"), **raccontato e con pochi numeri** (10 dicembre 2026: "ci sono tanti numeri mentre deve
   essere una cosa piu' discorsiva"). Nell'ordine:
   - la sezione **In parole semplici** di `5-quadro.md`, com'e': il punto, il racconto dal piu' ampio
     al piu' vicino, cosa guardare, cosa farebbe cambiare idea, quanto e' provato;
   - l'eta' dei dati di ogni fase, in una riga.

   La tabella delle mappe e quella dei livelli non vanno in chat: stanno nel quadro, sezioni tecniche.

   Il testo si prende da `5-quadro.md`, senza aggiungere niente. Le sezioni tecniche (gli agganci, le
   convenzioni, le lacune) restano nel file e nell'artifact: in chat si dice dove sono. Poi, in due
   righe: le fasi parziali e le lacune piu' gravi, il tempo, il percorso del quadro. **Nessun commit**:
   lo decide l'utente.
7. **Il sito o l'artifact, solo se l'utente lo chiede** (vedi "La pubblicazione" sotto).

## La Pubblicazione, Su Richiesta

Per difetto lo studio si da' in chat. Se l'utente chiede di vederlo **nel sito** o **in un artifact**,
si pubblica lo studio **del giorno attuale**: si aggiorna quello che c'e', o si crea se manca.

- **Il sito** (`quant/sito/sito.py`, http://127.0.0.1:8790) legge `studio/rapporti/` a ogni pagina: non
  c'e' niente da rigenerare. Se non risponde, avvialo in background (`python quant/sito/sito.py`).
  Poi dai il link `http://127.0.0.1:8790/#/giorno/<data>`. Il sito mostra il quadro, le quattro fasi
  e i quadri sostituiti.
- **L'artifact** e' uno per giorno.
  1. `python studio/pagina_del_giorno.py <data>` scrive
     `studio/rapporti/<data>/dati/studio-<data>.html`, con i cinque rapporti e i quadri sostituiti.
  2. Se `studio/rapporti/<data>/dati/artifact.txt` contiene un indirizzo, l'artifact di quel giorno
     esiste gia'. Lo si legge (`action: "read"`) e si ripubblica con `url` uguale a quell'indirizzo.
  3. Se `artifact.txt` non c'e', si pubblica il file senza `url` (icona `chart`) e si scrive
     l'indirizzo restituito in `artifact.txt`.

  Il codice impagina e non riscrive: la pagina contiene il testo dei rapporti com'e'. Per ogni fase
  mette in cima **In parole semplici** e sotto, chiuso, il rapporto tecnico (21 ottobre 2026).

## L'Aggiornamento In Giornata

Macro e COT cambiano poco in una giornata (il COT una volta a settimana); gamma e order flow cambiano
di minuto in minuto. Per questo l'utente puo' chiedere di **rifare solo una parte**, e la scelta
**dipende dalla sua richiesta**, non dall'orchestratore:

| la richiesta | fasi da rifare | `--fonti` |
|---|---|---|
| niente di particolare, "studio globale", "rifai tutto" | 1 2 3 4, poi 5 | `macro,cot,orderflow,gex` |
| "tieni macro e COT", "senza rifare macro e COT", "aggiorna gamma e order flow" | 3 4, poi 5 | `orderflow,gex` |
| "solo l'order flow", "aggiorna le tab" | 4, poi 5 | `orderflow` |
| `rifai:3,4` (o qualunque elenco di fasi) | quelle, poi 5 | le loro fonti |

Le regole dell'aggiornamento:

- **Si riusa solo cio' che esiste per quel giorno.** Se l'utente chiede di tenere macro e COT ma
  `1-macro.md` o `2-cot.md` di quel giorno non ci sono, lo dici e li fai: un quadro senza macro non e'
  un aggiornamento, e' un buco.
- **Il COT fa eccezione: si riusa da un giorno all'altro** finche' non esce un report nuovo (il
  venerdi' alle 21:30 italiane), perche' il report e' lo stesso (richiesta del 16 ottobre 2026). Si
  copia `2-cot.md` dell'ultimo studio nella cartella di oggi e il quadro ne dichiara la data; la
  raccolta di `cot` costa 15 secondi e si puo' rifare, l'agente no.
- **Il riuso si dichiara**: nel resoconto all'utente e nel quadro, con l'ora della raccolta di ogni fase
  riusata ("macro delle 10:45, COT al 6 ottobre").
- **Il quadro si rifa' sempre**, perche' e' l'unico che confronta le fasi: una fase nuova puo' confermare
  o smentire una vecchia.
- **Niente si cancella**: rapporti e dati sostituiti vanno in `precedenti/<HHMM>/`, cosi' si puo'
  rileggere com'era il quadro alle 10:45 e com'e' alle 15:00.

## Le Regole Che Valgono Per Tutte Le Fasi

- **Prima la persona** (21 ottobre 2026: "vorrei che sia piu' comprensibile tutto all'umano"). Ogni
  rapporto si apre con **In parole semplici**, dal piu' ampio al piu' vicino (a gradini nelle fasi, raccontata nel quadro); come
  si scrive sta in [`modello-del-rapporto.md`](modello-del-rapporto.md). Vale per il resoconto in
  chat e per l'artifact: in cima va la parte per la persona, il dettaglio tecnico sotto.
- **L'utente sta imparando le opzioni** (16 ottobre 2026: "lo sto ancora imparando"). Quando si parla di
  opzioni, nel resoconto in chat come nelle risposte dal vivo, si scrive per chi impara: ogni termine
  (GEX, zero gamma, call wall, put wall, max pain, 0DTE, OI, pinning) si spiega in parole semplici la prima
  volta che compare; si dice **cosa significa per il prezzo**, non solo il numero; si dice **quanto e'
  provato** (su NQ niente lo e': i paper sono su S&P e su singoli titoli) e cosa non sappiamo (il segno
  dei dealer). I rapporti restano tecnici; la spiegazione semplice va all'utente.
- **Descrizione, non regola.** Nessuna fase produce un ingresso, uno stop o una direzione, e
  nemmeno la lettura dal vivo: dal 16 ottobre 2026 fa il punto della situazione usando questi studi
  (`docs/06-lettura-dal-vivo/procedure/come-si-risponde-dal-vivo.md`).
- **I dati esterni sono contesto.** Macro e COT vengono da fuori ATAS su richiesta dell'utente (15
  ottobre 2026): servono a descrivere, mai a un backtest. NQ 2025-2026 dal bridge e' lettura dal vivo,
  non `quant/dati`: il fuori campione del metodo quantitativo non si tocca.
- **Una misura che manca e' una lacuna del collettore**: il rapporto la dichiara, e la si aggiunge a
  `studio/raccogli.py`. Gli agenti non la rifanno a mano.
- **I file grezzi** stanno in `studio/rapporti/<data>/dati/`, fuori da git.
