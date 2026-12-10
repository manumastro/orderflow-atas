# Istruzioni condivise per gli agenti

Prima di lavorare leggi [CLAUDE.md](CLAUDE.md) e [da-dove-si-comincia.md](da-dove-si-comincia.md); applica anche le regole pertinenti in `.claude/rules/`. Le istruzioni e i documenti canonici del repository valgono per Codex, Claude, Antigravity/agy e qualsiasi altro agente.

Il repository e' la memoria condivisa: durante e alla fine di ogni fase sostanziale aggiorna il documento canonico pertinente, le decisioni, i risultati e i limiti verificati e una riga datata in `FabioOrderFlow/progress.txt`. Se il lavoro resta incompleto, lascia stato attuale, problemi aperti e prossimo passo riproducibile. Non affidare informazioni necessarie esclusivamente alla chat, alla memoria privata di un agente o a file temporanei. Non inserire credenziali, token, dati sensibili o file pesanti nella documentazione condivisa.

Per il lavoro Skylit/ATAS del 24 novembre 2026, inizia dalla [cronaca condivisa](docs/research/sessioni/2026-11-24-skylit-atas-e-passaggio-agenti.md) e verifica lo stato vivo prima di agire.

Quando l'utente chiede livelli gamma o options flow, per **NQ e ES** applica la procedura e le priorita' in [come si leggono le opzioni dal vivo](quant/metodo/come-si-leggono-le-opzioni-dal-vivo.md#integrazione-obbligatoria-nodi-sul-workspace-skylit-24-novembre-2026): includi i nodi piu' forti e pertinenti sul chart, anche distanti dal prezzo, non solo muri e zero gamma. Verifica fonti, tempi, scadenze, visibilita' e conversioni; segnala i dati non disponibili.
