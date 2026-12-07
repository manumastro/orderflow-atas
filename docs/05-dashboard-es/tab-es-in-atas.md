# Tab ES nativa in ATAS X

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Dashboard ES](indice-dashboard-es.md) › **Tab ATAS**

La richiesta del 7 dicembre distingue due prodotti: una tab direttamente nel workspace ATAS X e il terminale web Atlas/Trinity. La tab ATAS usa gli indicatori nativi Options X-Ray già rilevati nel repository, non un browser incorporato. Non introduce esecuzione o feed nuovi.

## Layout proposto

Un chart ES M1, candele, heatmap di esposizione per strike, Key Levels, Expected Move Bands e Surface Profile sul pannello principale; sotto delta opzioni, Hedge Pressure e volatilità implicita. La configurazione riusa le impostazioni degli indicatori già salvati sullo stesso contratto, altrimenti i loro default. Il posizionamento effettivo, i colori e le modalità interne (GEX, scadenze, gruppi) devono essere verificati in ATAS. Non è lecito affermare che tutti i pannelli siano compatibili sulla build installata prima di una prova.

## Generazione sicura

Dal root, inventario del workspace realmente salvato:

```powershell
python FabioOrderFlow/tools/workspace_es_atlas.py --da "Fabio workspace" --mostra
```

Scegliere finestra e tab del contratto ES attuale, verificandolo su ATAS (gli ID storici del dicembre 2026 non sono una fonte per il rollover). Passare `--finestra <indice>`, `--tab <indice>`, `--contratto-es <ContractId>` e `--nome "Fabio ES Options"`. Senza `--scrivi` si ottiene un'anteprima. Con ATAS chiuso aggiungere `--scrivi`: crea un nuovo file .aws, non altera l'originale. Aprire manualmente la copia; per ritornare basta riaprire l'originale. Non esportare i workspace locali nel repo (possono contenere impostazioni riservate).

Lo script conserva tutte le finestre e le tab esistenti, aggiunge una sola tab nella finestra scelta, rifiuta duplicati e nomi di output esistenti, non clona Fabio Data Bridge sullo stesso contratto. Nessun ID di contratto cablato. Il bridge ES M1 originale resta necessario per le candele del web.

## Verifiche

```powershell
python -m unittest discover -s FabioOrderFlow/tools -p test_workspace_es_atlas.py
```

Fixture sintetiche per isolamento, rifiuto contratto errato, duplicati e riuso delle impostazioni. Il nome dello strumento va verificato localmente: ContractId da solo non dimostra che sia ES. Accettazione sul PC: aprire copia, verificare chart e tutti gli indicatori, verificare che non siano stati alterati NQ/ES originali, confrontare prezzi e livelli con l'altra tab e con XrayWeb, salvare foto locali e risultati. Non eseguire ordini; non riaprire le strategie chiuse.
