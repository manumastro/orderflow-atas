# Audit automatico del repository

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Indice](indice-orientamento.md) › **Audit automatico del repository**

Il repository è composto da codice, documentazione corrente, rapporti, fonti e archivi importati. La mappa dei capitoli indica le responsabilità; i cataloghi mantengono accessibili le pagine originali senza spezzare percorsi runtime.

Eseguire da qualunque cartella:

```bash
python -I scripts/check-docs.py
python -I scripts/audit-repo.py
python -I scripts/audit-repo.py --strict
```

Il controllo ricorsivo di struttura numerata, unicità dei nomi e rinvii del manifest deve essere verde. L'audit globale enumera file Git, directory, link Markdown e riferimenti letterali a path nelle parti testuali (esclude la documentazione ATAS importata e contenuti binari). I riferimenti testuali sono candidati, non dipendenze dimostrate; i link irrisolti nel materiale storico sono segnalazioni da classificare, non autorizzano cancellazioni. `--strict` rende i link mancanti un errore; è il gate CI dopo la bonifica della baseline. Il controllo non apre fonti esterne, non carica dati locali e non esegue script del repository.

I cataloghi sono uno snapshot tracciato: aggiornare gli indici con i file nuovi. I nomi ripetuti delle schede per idea, rapporti per fase e SKILL.md sono intenzionali: rispettare le convenzioni dei consumatori, non rinominare per uniformità cosmetica.

CI: workflow documentazione/fixture Python, .NET XrayLive e test frontend, quando Actions è disponibile. Le DLL dell'indicatore e le prove con ATAS X, dati reali, rollover e workspace restano locali.
