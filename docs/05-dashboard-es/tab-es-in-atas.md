# Tab ES nativa in ATAS X — solo palline M1

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Dashboard ES](indice-dashboard-es.md) › **Tab ATAS**

La precisazione dell'8 dicembre 2026 sostituisce il layout a più indicatori del 7 dicembre. **ES M1: candele e soltanto le palline di gamma tipo Atlas, come già disegnate dall'indicatore dell'utente.** Nessuna heatmap, Key Levels separato, Expected Move, Surface Profile, linee/etichette, pannelli di flusso, Hedge Pressure o volatilità. Non cambiare gli altri chart e non semplificare Atlas/Trinity web per questa richiesta.

## Identificazione locale

In Atlas web le palline sono i punti dei picchi gamma positivi/negativi di `/api/livelli`, con dimensione dipendente dal peso (Livelli.tsx). Non sono i Big Trades. L'identità e le impostazioni esatte dell'indicatore ATAS che l'utente dice di avere già non sono accertabili dal sorgente remoto. Non usare un tipo X-Ray a caso né inventare proprietà di una DLL. Sul PC identificare l'indicatore sul chart, verificarne la modalità sole palline e salvare la configurazione sul contratto ES corretto. Se disegna anche altro, spegnerlo dalle impostazioni effettive prima di riutilizzarlo; se non è possibile, fermarsi e documentare il limite. Nessuna modifica alla formula, fonte, soglia o scala dell'indicatore già usato.

## Generazione sicura

```powershell
python FabioOrderFlow/tools/workspace_es_atlas.py --da "Fabio workspace" --mostra
```

L'inventario mostra finestra, tab, contratto, timeframe e Type completo degli indicatori, senza Settings. Scegliere un chart ES con candele normali (non footprint), verificarne il contratto corrente, poi passare `--finestra <indice>`, `--tab <indice>`, `--contratto-es <ContractId>`, `--indicatore "<Type completo verificato>"` e `--nome "Fabio ES Options"`. Se esistono configurazioni differenti del tipo, passare anche `--fonte-finestra <indice>` e `--fonte-tab <indice>` della configurazione verificata. Senza `--scrivi` è un'anteprima. Con ATAS chiuso, `--scrivi` crea un file .aws nuovo; `--sostituisci` permette di rimpiazzare la tab ES OPTIONS già generata nella nuova copia, non nel file originale. Aprire manualmente la copia; per ritornare basta riaprire l'originale.

Il generatore conserva gli altri chart, il bridge ES M1 originale e le impostazioni dell'unico indicatore selezionato. Nessun default se manca l'indicatore, nessuna duplicazione del bridge, un solo pannello principale. Non esportare i workspace locali nel repo.

## Verifiche

```powershell
python -m unittest discover -s FabioOrderFlow/tools -p test_workspace_es_atlas.py
```

Fixture sintetiche per isolamento, unicità di pannello/indicatore, rifiuto di assenze/ambiguità/bridge, sostituzione del vecchio layout. Sul PC verificare visivamente che si vedano solo candele M1 e palline, confrontando le rilevazioni con l'indicatore originale. Non confondere l'assenza di palline dovuta a dati mancanti con gamma zero. Il test delle fixture non certifica il rendering o le impostazioni della DLL. Nessun ordine o deploy automatico.
