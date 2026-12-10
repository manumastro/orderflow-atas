# Ambiente e fonti locali

> [AGENTS.md](../../AGENTS.md) › [Documentazione](../indice-docs.md) › [Orientamento](indice-orientamento.md) › **Ambiente**

Inventario documentato, non verifica del PC. Il clone GitHub contiene sorgenti, fixture e documentazione; **non** contiene la sessione ATAS attiva né la configurazione reale degli indicatori.

| Risorsa | Posizione / contratto |
|---|---|
| ATAS X e DLL installate | Windows, build e directory effettive da verificare; [build e deploy](../04-manuale-tecnico/build-e-deploy.md) |
| Workspace ATAS | `%APPDATA%/ATAS X/Workspaces2/*.aws`, non versionare; [tab ES](../05-dashboard-es/tab-es-in-atas.md) |
| Bridge | `http://127.0.0.1:8787/`, chart e ruoli reali, [contratto](../04-manuale-tecnico/atas-e-bridge/contratto-data-bridge.md) |
| XrayLive / XrayWeb | `http://127.0.0.1:8790/`, [lettore e server](../05-dashboard-es/x-ray-lettore-e-dashboard.md) |
| Dati di mercato locali | `quant/dati/`, per strumento, sessione e famiglia, [dati](../01-metodo-quantitativo/dati-e-opzioni/i-dati-da-atas.md) |
| Opzioni OptionsDepth | archivio X-Ray locale, [semantica e riserve](../01-metodo-quantitativo/dati-e-opzioni/x-ray-in-vivo.md) |
| Toolchain | Python, .NET 10, Node/npm; build e prove della CI non sostituiscono ATAS |
| Agenti | AGENTS/CLAUDE del clone, skill e configurazioni locali; non importare istruzioni di altri repo |

Per trasferire una macchina: [procedura](../04-manuale-tecnico/portare-il-repo-su-un-altra-macchina.md). Non inventare percorsi assoluti o stato delle cache; inventariare dal PC. Non copiare segreti, workspace, dati di mercato non redistribuibili o configurazioni private nel repository. Non sovrascrivere il workspace: prima copia, poi confronto, poi eventuale scelta dell'utente.

L'indicatore delle palline ES M1 deve essere quello già presente sul PC, verificato e salvato nella modalità richiesta; non sostituirlo con una DLL ipotetica.
