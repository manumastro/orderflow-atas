---
description: La lettura "a mappe" dei nodi di gamma adesso (king, spostamenti, crescita) su SPX, ES e NQ, in parole semplici
---

La lettura dei nodi di gamma nello stile dei post di Skylit, con i nostri dati (2 dicembre 2026, su
richiesta dell'utente). **Il codice misura, l'agente legge e interpreta**: la scheda la riempi tu, non la
si da' vuota all'utente. E' una lettura dal vivo: il punto della situazione, **niente segnali** (niente
LONG, SHORT, ingressi, stop), con gli obblighi di
`docs/06-lettura-dal-vivo/procedure/gli-obblighi-della-lettura-dal-vivo.md`. Le parole e le soglie di Skylit sono in
`docs/research/fonti-skylit/`; cosa sono i nodi sul chart in `docs/04-manuale-tecnico/atas-e-bridge/i-nodi-di-gamma-sul-chart.md`.

1. **Le fonti sono vive?** `curl -s http://127.0.0.1:8790/api/fonti`: X-Ray e le due `gex-*`. Se il
   server non risponde, X-Ray e' spento: dillo, si accende solo se lo chiede l'utente. Dopo un riavvio il
   primo giro delle catene CME dura circa 10 minuti.
2. **Le misure** (oggi; `--giorno AAAA-MM-GG` per una seduta passata, `--tutta` prima della cassa):

   ```bash
   python studio/nodi_nel_tempo.py --radice ES --passo 10 --ultime 4 --fonti "SPXW,SPX tutte,ES"
   python studio/nodi_nel_tempo.py --radice NQ --passo 10 --ultime 4
   ```

   Danno il king e ogni suo spostamento, la mappa a ogni passo (nodi sopra e sotto il prezzo, segno,
   forza in % del king, crescita in 10 minuti) e chi e' cambiato di piu' nella seduta.
3. **Il prezzo**: il giro d'orizzonte gia' stampato (valore di ieri, livello in gioco, regime, delta).
4. **La lettura**, in quest'ordine, breve:
   - **In una riga**: cosa c'e' sopra, cosa c'e' sotto, dove sta il king e cosa sta facendo.
   - **SPX (comanda)**: king, segno, fermo o spostato, cresce o cala; i nodi sopra e sotto con la loro
     forza; la forma (tetto positivo, negativi sopra che fanno da calamita, pavimento, vuoto).
   - **NQ** e **ES (catena)**: lo stesso, in due righe ciascuno.
   - **Le mappe sono d'accordo?** 3 su 3, 2 su 3, o ognuna per conto suo; in dubbio vale SPX.
   - **Il prezzo sui nodi**: dove sta rispetto al valore di ieri, cosa ha appena toccato, se assorbe o rompe.
   - **Cosa e' cambiato** dall'ultima lettura della sessione, se c'e'.
   - **Cosa farebbe cambiare la lettura**: quale spostamento del king, quale nodo che si spegne.
   - **Quanto e' solido**: l'eta' di ogni fonte, le mappe che mancano, se siamo nella prima mezz'ora.

Regole della lettura:
- **parole semplici**, ogni termine spiegato alla prima occorrenza: nodo positivo = li' chi vende le
  opzioni frena il prezzo; negativo = lo fa correre. **Il segno non dice la direzione.**
- soglie di Skylit, dichiarate come loro: sotto il 20-30% del king un nodo conta poco (vuoto), sopra il
  30% e' un ostacolo; un nodo che cresce in fretta o un king che si sposta contano piu' della foto ferma;
  **una forma sola non basta**, si leggono le mappe insieme e poi il prezzo;
- **le fonti, ognuna col suo limite**: SPX e' la stima di OptionsDepth (X-Ray), l'unica che cambia
  davvero in cassa, in unita' non dichiarate; le catene CME di ES e NQ usano l'open interest di ieri, i
  nodi cambiano col prezzo e non coi contratti nuovi; SPY, QQQ e NDX mancano. I segni possono differire
  da quelli di Skylit: modelli diversi;
- **ogni livello di SPX si scrive con il suo prezzo di ES accanto** (richiesta dell'utente, 2 dicembre 2026): lo script lo stampa fra parentesi quadre, strike + base ES-SPX (mediana degli ultimi minuti comuni), e la base si dichiara;
- **nessun nodo e' provato come livello**: si dice ogni volta.
