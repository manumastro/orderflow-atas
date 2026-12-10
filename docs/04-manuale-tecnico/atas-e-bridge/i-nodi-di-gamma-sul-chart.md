# I Nodi Di Gamma Sul Chart

> [AGENTS.md](../../../AGENTS.md) › [Documentazione](../../indice-docs.md) › [Capitolo](../indice-manuale-tecnico.md) › [Indice](indice-atas-e-bridge.md) › **I Nodi Di Gamma Sul Chart**

Seguito 24 novembre: su richiesta il profilo fisso NQ M30 e' completamente opaco (RGB 130, 180, 245; alpha 255), verificato via MCP; il periodo rimane LastWeek.

Seguito 24 novembre: su richiesta reso ulteriormente evidente il profilo fisso NQ M30 con `ProfileColor` `230, 130, 180, 245`; periodo rimasto `LastWeek`. Impostazione confermata via MCP.

Seguito 24 novembre: l'utente ha chiesto di ripristinare solo il colore del profilo NQ M30, diventato rosso. Riportato `ProfileColor` a `180, 108, 148, 214`; backup `Backup NQ M30 prima ripristino colore`. Al momento il profilo NQ M30 e' impostato su `LastWeek`, cambiato rispetto alla verifica precedente `CurrentMonth`; non e' stato modificato perche' la richiesta riguardava il colore. Verificare il periodo prima di usarlo in una lettura.

24 novembre, profili: su richiesta l'istogramma dei profili fissi di NQ ed ES M1 e M30 e' stato reso piu' visibile (colore 180,108,148,214 invece di 90,108,148,214; linee POC e value area piu' chiare; `ShowBelowChart=false`, gia' presente). Su entrambi M1 il periodo e' `LastWeek`, su M30 `CurrentMonth`: dati effettivi MCP del 24/11 rispettivamente 15/11 23:00–20/11 21:59 UTC e 01/11 23:00–24/11 in corso UTC. L'immagine del solo ES M1 conferma profilo azzurro a sinistra; M30 e NQ verificati per impostazioni, non fotograficamente. Backup con disegni: `Backup profili 24-11 NQ M1`, `ES M1`, `NQ M30`, `ES M30`. Le modifiche sono sui chart del workspace aperto; persistenza dopo riavvio non verificata.

Aggiornamento 24 novembre 2026: `Fabio workspace ID unici` risolve gli ID duplicati e NQ M1 ha i nodi. Le heatmap e i profili sono stati ricolorati; i modelli `Backup pulizia 24-11 ...` conservano lo stato precedente e `Pulito Skylit ...` quello aggiornato. Il bridge continua a calcolare le zone di valore ma non ne disegna piu' i livelli M1: `Nodi di gamma` legge `/ruolo` dal bridge e disegna VAH, POC e VAL con le etichette dei livelli di sessione. Se il bridge non risponde compare un avviso e i livelli vecchi vengono rimossi. Le etichette degli indicatori esterni possono sovrapporsi. Il pannello del bridge e la sua legenda sono nascosti; il profilo composito Daily resta visibile in azzurro. L'indicatore limita il disegno al pannello del prezzo.

24 novembre, seguito: le etichette dei livelli di valore evitano le altre etichette di valore, sessione, sigma e VWAP; se spostate sono collegate al prezzo dalla linea. Non possono evitare le etichette disegnate da indicatori esterni. Su NQ M1 la prova MCP `daysToLoad: 25` ha cambiato il valore predefinito, ma il workspace conserva `CustomDaysCount: 40` e le barre restano circa 54.500: la prova non ha ridotto lo storico effettivo, quindi non misura il risparmio di RAM.

Dal 24 novembre 2026, su richiesta dell'utente: la schermata "Atlas" di Skylit, rifatta dentro ATAS con
i dati che abbiamo gia'. Questo documento dice cosa si vede, da dove viene ogni cosa, come si accende e
cosa manca. **E' una descrizione di dove sta la gamma, non un segnale**: nodi e muri non sono provati
come livelli ([come-si-leggono-le-opzioni-dal-vivo](../../01-metodo-quantitativo/dati-e-opzioni/come-si-leggono-le-opzioni-dal-vivo.md)).

## In Parole Semplici

- Chi vende opzioni (i *dealer*) si copre comprando e vendendo il future. Ad alcuni prezzi quella
  copertura e' molto concentrata: sono i **nodi**.
- Sul chart ogni nodo e' una **fila di pallini**, uno per candela. **Piu' grande e piu' luminoso = piu'
  forte.** Il piu' forte di una fonte e' il **king**.
- **Il colore dice il segno, non la direzione.** Azzurro: gamma positiva, i dealer comprano i cali e
  vendono i rialzi, il prezzo tende a rallentare. Bianco: gamma negativa, seguono il movimento, il prezzo
  tende a correre. Un nodo positivo non e' "rialzista".
- L'etichetta a sinistra dice la forza e la fonte: `54% · SPXW 7140` e' un nodo che vale il 54% del
  king di SPXW; il king porta il suo valore (`-$9.3M · NQ 25000`).

## Cosa C'e' Sul Chart

| elemento | cos'e' | da dove |
|---|---|---|
| file di pallini | i nodi nel tempo, per fonte | il server X-Ray, rotta `/api/nodi` |
| etichette a sinistra | il king con il valore, gli altri in % del king | lo stesso quadro dei pallini |
| `OVNH`, `OVNL` | massimo e minimo della notte, 18:00-09:30 di New York | le candele |
| `ASIA`, `LNDN`, `NYAM`, `NYPM` High e Low | 20:00-00:00, 02:00-05:00, 09:30-11:00, 13:30-16:00 di New York; la retta si ferma quando il prezzo la attraversa | le candele |
| `Day`, `Wk`, `Mo` ±1σ e ±2σ | il movimento atteso, fissato alla chiusura prima (ieri; l'ultima della settimana scorsa; l'ultima scadenza mensile) | chiusura × volatilita' × √(sedute/252), con VIX (ES) o VXN (NQ) |
| VWAP (giallo) | il VWAP del giorno CME (riparte alle 18:00 di New York). L'EMA (rosa) e' spenta dal 24 novembre, su richiesta: si riaccende mettendo il periodo nell'impostazione *EMA* | le candele |
| bolle | i trade aggressivi piu' grossi | l'indicatore di ATAS *Adaptive big trades* |

Gli orari sono di New York, convertiti per data da `LeSedute.cs`.

## Le Fonti Dei Nodi

Ogni fonte resta separata e ha il suo nome sull'etichetta. Il valore e' la GEX netta dello strike, call
piu' put, con il segno.

| chart | fonte | cos'e' | limite |
|---|---|---|---|
| ES | `SPXW` | X-Ray (OptionsDepth): GEX dei market maker su SPX, scadenza di oggi | unita' non dichiarata dal fornitore: sul king si scrive il numero nudo, senza dollari |
| ES | `SPXW+1`, `SPX` | X-Ray: la scadenza dopo e la mensile | arrivano solo con *Options X-Ray: Implied Volatility* su un chart ES: dal 24/11 e' nel modello, nascosto |
| ES | `SPX tutte` | la somma delle tre | come sopra |
| ES | `ES`, `ES 0DTE` | catena CME via ATAS: tutte le scadenze fino a 70 giorni, e quella di oggi | open interest di ieri; milioni di $ per 1% |
| NQ | `NQ`, `NQ 0DTE` | catena CME via ATAS | open interest di ieri; **lo storico parte dal 24 novembre** (prima si salvava solo il riassunto) |

Predefinite: su ES `SPXW, SPX, ES`; su NQ `NQ, NQ 0DTE`. Si cambiano nell'impostazione *Fonti*.

**Da SPX a ES.** Gli strike di X-Ray sono in SPX. L'indicatore li porta su ES sommando la differenza
ES − spot, presa come mediana sulle candele di cassa della giornata: dentro una giornata ogni strike
resta su una retta sola. Prima della cassa vale la differenza della seduta prima.

**Fuori dalla cassa** X-Ray non si aggiorna: l'ultimo quadro resta disegnato (20 ore, impostazione
*Tieni l'ultimo quadro*). Lo 0DTE di ieri e' scaduto: di notte e' un ricordo di dove stava, non una
posizione viva.

## Cosa Non E' Uguale A Skylit

| in Skylit | qui | perche' |
|---|---|---|
| su NQ: QQQ, NDX, NDXP in tempo reale | la catena CME delle opzioni su NQ | X-Ray copre solo SPX; Rithmic non distribuisce le opzioni su ETF e indici (OPRA) |
| su ES: SPY | manca | nessuna fonte |
| valori in dollari dal loro modello | X-Ray: numero senza unita'; catena: milioni di $ per 1% | modelli diversi: stessa lettura, numeri diversi |
| σ dalla loro volatilita' (SVX) per orizzonte | VIX o VXN a 30 giorni per tutti e tre | approssimazione, scritta in basso a destra sul chart |
| Timmy Trades | *Adaptive big trades* di ATAS | soglie diverse, senza il numero dei lotti nella bolla |
| Initial Balance con i Fibonacci, pannello Trinity, heatmap laterale | non fatti | fuori dalla prima versione |

Le definizioni di Skylit, le impostazioni di Garma e la ricerca su Rithmic sono in
[`docs/research/fonti-skylit/`](../../research/fonti-skylit). La parita' piena su NQ richiederebbe i dati di Skylit
via API (piano Developer, 349 $ al mese al 24 novembre 2026), non un feed OPRA.

## Come Si Accende

1. **Il server X-Ray deve girare** (`XrayLive --serve`, porta 8790): e' lui che da' i nodi.
2. **Su ogni chart serve anche *Fabio Data Bridge***: e' la strada per cui la catena CME arriva al
   server. Nei due modelli e' gia' sul chart con il disegno spento. Senza, i nodi di NQ non arrivano.
3. **Sul chart ES ci sono anche i tre indicatori X-Ray che portano dati** (*Implied Volatility*, *Flow*,
   *Hedge Pressure*: [x-ray-in-vivo](../../01-metodo-quantitativo/dati-e-opzioni/x-ray-in-vivo.md)), sul pannello del prezzo
   e resi invisibili: colori trasparenti, serie spente, tooltip spento. I dati arrivano lo stesso
   (verificato il 24/11: `SPXW+1` e `SPX` si sono riempite). Di *Implied Volatility* restano una scritta
   in alto a sinistra e tre etichette in % sull'asse: non hanno un'impostazione per toglierle.
4. Nella configurazione iniziale separata, tab `NODI DI GAMMA`: NQ a sinistra, ES a destra, 3 minuti,
   10 giorni di storico, con modelli `Nodi di gamma NQ` e `Nodi di gamma ES`. Nel successivo
   `Fabio workspace ID unici` l'indicatore e' stato aggiunto anche ai chart M1 e M30 NQ ed ES;
   verificare sempre workspace e modelli effettivamente aperti.

Il codice:

| pezzo | dove |
|---|---|
| l'indicatore *Nodi di gamma* | `FabioOrderFlow/src/Observation/NodiDiGamma.cs`, DLL `FabioNodiDiGamma` (a parte dal Data Bridge) |
| la rotta `/api/nodi` | `quant/strumenti/xray/XrayLive/Server/Nodi.cs` |
| l'archivio al minuto dei nodi della catena | `quant/dati/volatilita/<giorno>/nodi-NQ.jsonl`, `nodi-ES.jsonl` (`GexViva.RigaNodi`) |
| la volatilita' alle chiusure | `Yahoo.ChiusureGiornaliere` (^VIX, ^VXN) |

Deploy: `cd FabioOrderFlow/src && ./deploy.sh` copia entrambe le DLL.

## Due Cose Scoperte Facendolo

- **Un deploy sposta il bridge di porta.** ATAS ricarica tutti gli indicatori, la nuova istanza trova la
  8787 ancora occupata e passa alla 8788. Il server X-Ray aveva l'indirizzo fisso e restava senza
  catena. Ora legge la porta annunciata in `~/.fabio-data-bridge.json`
  (`XrayLive/Server/IndirizzoDelBridge.cs`); un indirizzo dato con `--bridge` non si tocca.
- **Il binario del server era sbagliato dal 20 novembre**: `XrayLive.dll` in `bin/Release` era una
  build di 31 KB senza server, e la pagina sulla 8790 non partiva. Ricompilato il 23 novembre. La causa
  non e' nota.

## Limiti

- Nessuna prova: non e' passato dalla pipeline e non e' una regola operativa.
- I colori e le grandezze dei pallini sono tarati a occhio sui fotogrammi dei video di Garma (azzurro e
  bianco su fondo nero): Skylit non pubblica la sua formula.
- A zoom molto stretto (meno di 4 pixel per candela) i pallini diventano trattini.
- La base ES − SPX di oggi e' quella di ieri fino alla prima candela chiusa della cassa.
