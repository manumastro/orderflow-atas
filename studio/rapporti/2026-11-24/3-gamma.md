# Gamma e nodi — 24 novembre 2026

## Aggiornamento su richiesta: file di nodi sul grafico, 16:11–16:13 Italia

**Precisazione richiesta dall'utente, 16:15:** ES 7100 e' anch'esso un nodo negativo importante: alle 15:31 era terzo per forza nella fonte ES totale (−179,92 M$/1%) e secondo nell'ES 0DTE (−120,91), poco sotto ES 7150. Alle 16:14 era quinto su ES totale (−120,81, circa 76% del king ES 7050) e quarto su ES 0DTE (−71,87). ES totale e' una delle fonti predefinite del M30; l'ES 0DTE no. La presenza numerica e le impostazioni sono verificate, non la posizione visiva dell'etichetta sullo schermo. ES 7100 non va confuso con SPXW 7100, che e' un altro strike su un altro sottostante.

L'utente chiede esplicitamente una lettura dei nodi stile Skylit e delle reazioni del prezzo, ad esempio SPXW 7175 e l'area ES 7150. ES M30: impostazioni effettive `Fonti` vuoto = SPXW, SPX, ES; `NodiPerCandela=5`, quindi non tutte le righe disponibili nell'API sono necessariamente visibili. SPXW e SPX sono strike SPX, non prezzi ES: `/api/es/gex-confronto` indica base 13,25, ma l'indicatore calcola la propria mediana per timeframe, quindi conversioni solo indicative.

SPXW alle 16:11: 7200 −8,31 (king, circa ES 7213,25), 7280 +6,093 (7293,25), 7250 +5,313 (7263,25), 7295 +4,5192 (7308,25), 7175 +4,4462 (7188,25; circa 54% del king). SPX mensile: 7250 +14,5107 (7263,25, king), 7300 −9,574 (7313,25), 7000 −6,2139 (7013,25), 7325 +5,98 (7338,25), 7095 +4,2072 (7108,25). ES tutte: 7050 −165,11, 7350 −157,23, 7150 −148,98, 7000 −135,48, 7100 −127,42 M$/1%; il vicino ES 7175 −94,55 non e' fra i primi cinque dell'ultima colonna. Fonti con unita' diverse, da non sommare.

Alle 15:31 la candela ES M1 ha minimo 7152,25, seguita da rialzo fino a 7240,75 alle 16:00. Alla stessa ora ES 7150 era il quarto nodo totale e il king ES 0DTE (−124,12 M$/1%, quest'ultima fonte non e' tra le predefinite del M30). La coincidenza non prova che il nodo abbia causato il rialzo. SPXW 7140 negativo era tra i nodi dell'epoca ma solo sesto nell'API: posizione e visualizzazione sul chart dipendono da timeframe, base e selezione. Nodi qui letti dall'API e impostazioni MCP: nessuna verifica fotografica delle etichette e del loro prezzo su ciascun chart.

**Fotografia parziale prima dell'apertura USA**, 15:24–15:27 Italia (09:24–09:27 New York). Prezzi e livelli cambiano: dopo le 15:30 verificare nuovamente spot SPX, base e fonti. Raccolte in `gamma-aggiornata-NQ/` e `gamma-aggiornata-ES/`; pagina X-Ray, schede NQ · QQQ e SPX · X-Ray > Adesso, e rotta `/api/nodi`. I nodi API sono quelli disponibili alla sorgente, non una verifica visuale delle impostazioni correnti di ogni chart.

## Livelli principali

NQZ6 bridge 26.282,25 alle 15:27; catena CME, convenzione A, open interest precedente:

| Livello | Lettura |
|---|---|
| 26.000 | put wall totale e 0DTE; anche king dei nodi NQ totali e 0DTE, gamma netta rispettivamente circa −98,75 e −29,46 milioni di dollari per 1% nella colonna delle 15:27. E' lo stesso dato visto in piu' forme, non conferma indipendente. |
| 26.200 | nodo negativo vicino al prezzo: circa −16,43 totale e −9,47 0DTE. |
| 26.500 | nodo totale negativo, circa −41,22, sopra il prezzo. |
| 26.619 | zero gamma 0DTE, stimato, dalla GEX viva; la GEX totale 0DTE al momento e' negativa. |
| 27.000 | call wall totale e 0DTE; lo 0DTE presenta qui anche un nodo positivo, circa +21,29. |
| 27.754 | zero gamma totale nella GEX viva; calcolo separato gex.py alle 15:27: 27.734. Istanti e costruzione diversi. |

La GEX viva NQ alle 15:26 segnala totale −439 e 0DTE −61,1 milioni per 1%: modello di copertura potenzialmente amplificante, non previsione di direzione. Il segno dealer e' assunto, non osservato. Gex.py: 0DTE 476/480 opzioni quotate, ma la mensile 18/12 solo 149/456, percio' totale e zero meno robusti. La pagina segnala errori catena per le misure di volatilita' e QQQ: non equipararli a un errore totale della GEX viva, che risulta aggiornata, ma richiedono verifica. Il confronto OI con una raccolta precedente ha copertura diversa e non prova nuove posizioni.

ESZ6 circa 7.172–7.175 nel premarket; X-Ray su SPX alle 15:24 usa spot 7.235,97 fermo alla chiusura precedente e base ES−SPX 15,75 del 23/11. La pagina mostra:

| Livello ES indicativo | Lettura |
|---|---|
| 7.244–7.246 | VAL di cassa del 23/11 circa 7.244 e picco negativo del profilo X-Ray circa 7.246. Confluenza approssimativa da ricontrollare in cassa con la base aggiornata. |
| 7.116 | muro positivo 0DTE X-Ray, convertito con base precedente. |
| 7.086–7.091 | zona muro positivo prossima scadenza e muro negativo 0DTE X-Ray, conversione indicativa. |

La stima X-Ray nel premarket indica gamma negativa al prezzo, nessun flip vicino tracciato e 0DTE negativo. Non e' un segno misurato direttamente sui dealer ES. Nodi X-Ray 0DTE piu' forti in strike SPX nella colonna 15:24: 7.100 positivo, 7.075 negativo; livello SPX mensile 7.250 positivo. I pallini aggregano strike e scadenze specifiche: non sono il picco del profilo gamma per prezzo. La catena CME ES segnala fra i nodi vicini 7.150 negativo e 7.175 negativo 0DTE; e' una fonte distinta da X-Ray e non si sommano i valori.

## Integrazione con il workspace

L'indicatore e' presente su NQ ed ES M1/M30 secondo l'overview del workspace e la cronaca del 24/11; controllare le fonti effettivamente selezionate e, quando possibile, le etichette a schermo. Incrociare nodi con OVNH/OVNL, sessioni, VWAP e valore precedente: un livello vicino e' un'area da osservare, non un segnale. Questa fotografia non verifica tutte le confluenze. I timestamp freschi di X-Ray non rendono vivo lo spot prima delle 15:30; base e livelli convertiti vanno ricalcolati dopo l'apertura. Nessuna validazione statistica dei livelli come supporto/resistenza.
