# Macro — 25 novembre 2026 — NQ ed ES

## Mercati collegati a NQ: premercato 15:19–15:21 Italia

Yahoo chart v8 con pre/post-market: SMH 405,53 (−4,97% rispetto alla chiusura del 24/11 426,75), SOXX 122,10 (−5,07%), NVDA 146,30 (−5,84%), AMD 384,41 (−6,98%), MU 575,52 (−8,62%), AVGO 287,00 (−4,68%); MSFT 480,50 (−3,15%), GOOGL 264,18 (−5,33%), AMZN 242,60 (−3,84%), META 579,81 (−1,70%), AAPL 351,55 (−0,71%). QQQ 617,33 (−3,25%), SPY 703,73 (−2,09%), RSP 212,04 (−0,90%, ultimo 15:13). Il premarket puo' essere meno liquido o ritardato e va riletto dopo l'apertura 15:30. Variazioni calcolate sulla chiusura giornaliera del 24/11; `chartPreviousClose` del grafico Yahoo 5m restituiva invece il 23/11, non usarlo per calcolare il giorno. NQ=F 25.442 (−3,17%) ed ES=F 7.072 (−2,02%) alle 15:11; VIX 31,57 e Treasury 10 anni 4,836% alle 15:06. Fonte aggiuntiva: [Reuters, premercato](https://new.streetinsider.com/Reuters/Nasdaq%2Bfutures%2Bslide%2Bover%2B2%25%2Bas%2BAI%2Blosses%2Bdeepen%3B%2Binflation%2Bdata%2Bin%2Bfocus/27397793.html).

Lettura: il calo e' piu' intenso nei chip rispetto a QQQ, che e' piu' debole di SPY; il calo del decennale accompagna comunque la debolezza azionaria, quindi non basta invocare tassi in rialzo. Sono osservazioni e non dimostrazioni causali. [SMH](https://finance.yahoo.com/quote/SMH/), [NVDA](https://finance.yahoo.com/quote/NVDA/), [QQQ](https://finance.yahoo.com/quote/QQQ/).

**Fotografia circa 15:11 italiane, prima dell'apertura cash USA.** Raccolte macro NQ ed ES in `dati/` e `dati-ES/`, iniziate alle 15:11; i singoli dati hanno orari diversi. Barre dei future da ATAS M1. Questa e' la fase macro, non include un'analisi completa di gamma o order flow.

## In parole semplici

L'inflazione PCE continua a essere alta e il PIL e' stato rivisto molto al rialzo. Insieme possono rendere piu' difficile un rapido allentamento della politica monetaria, ma non determinano da soli la prossima decisione della Fed. I future erano gia' deboli prima delle pubblicazioni e sono scesi dopo l'uscita contemporanea di piu' dati: non attribuire la discesa al solo PCE.

## Uscite delle 14:30 Italia

| Dato | Uscito | Confronto |
|---|---|---|
| PCE totale ottobre annuo | 3,8% | settembre 3,6%; consenso 3,8% |
| PCE core ottobre annuo | 3,3% | settembre 3,1%; consenso indicativo 3,2%, altre stime 3,2–3,3 |
| PIL reale USA 3T, seconda stima | +4,3% annualizzato | prima stima +3,4%; consenso circa +3,5% |
| Reddito personale ottobre | +0,7% mensile | la spesa reale risulta ferma; tasso di risparmio al 4,1% |

Fonti: [AP sul PCE e PIL](https://apnews.com/article/31fab1e32dda1ad3a29c192f620d5733), [Axios sul PIL e redditi](https://www.axios.com/2026/11/25/economy-gdp-inflation-ai), [consenso U.S. Bank](https://www.usbank.com/content/dam/usbank/en/documents/pdfs/corporate-and-commercial-banking/econ-weekly-pdf-11-20-26.pdf). I risultati numerici di sussidi e beni durevoli non sono stati confermati in modo indipendente e non si riportano.

## Reazione e quadro di mercato

ATAS, confronto fra chiusura della candela 14:29 e minimo entro 14:37: NQZ6 **25.567,25 → 25.431,25** (−136 punti), ESZ6 **7.084,75 → 7.062,25** (−22,5). Sono estremi entro la finestra, non una misura di causalita'; alle 14:30 sono usciti piu' rapporti. Alle 15:11 la candela in formazione indicava NQ circa 25.437,50 ed ES 7.071,00.

Yahoo: alle 15:00 NQ=F 25.405,75 (−3,31%) ed ES=F 7.065,50 (−2,11%), prezzi indicativi. VIX 31,30 alle 14:55 contro chiusura precedente 26,36; Treasury 10 anni indicativo 4,840% alle 14:55 contro 4,904% nel feed precedente. DXY 103,993, WTI 82,40 e oro 3.506,90 alle 15:00. I rendimenti scendono nonostante inflazione e PIL, quindi non si deve presumere una reazione lineare ai dati.

Volatilita' Nasdaq VXN 36,42 e VIX9D/VIX3M 26,68/25,47 sono fermi alla chiusura del 24/11, non sono valori odierni. Fear & Greed CNN 11,4 contro 29,9 una settimana fa: sentiment, non segnale di inversione. Curva Treasury del 24/11: 3 mesi 4,36%, 2 anni 4,63%, 10 anni 4,91%, 30 anni 5,30%; differenziale 10–2 +0,28 punti.

Ieri QQQ −1,99%, SMH −7,26%, Nvidia −5,86%, contro RSP equipesato +0,54%: debolezza particolarmente concentrata nei semiconduttori e tecnologia, non lettura della seduta di oggi. [AP](https://apnews.com/article/6cc4e580290aadf304ee316d6d46dd81). HYG 76,43 alla chiusura di ieri, percentile annuo 0,4 nel collettore, indica credito fragile; non e' una quotazione odierna.

## Resto della giornata

- 15:30 Italia: apertura azionaria USA.
- 16:00: vendite nuove case USA, consenso raccolto circa 645.000 annualizzate.
- Beige Book Fed: **orario non univoco**. [Chicago Fed](https://www.chicagofed.org/research/data/data-release-calendar) indica 15:00 ET / 21:00 Italia; altri calendari indicano 14:00 ET / 20:00 Italia. Verificare prima dell'uscita.
- 26 novembre Thanksgiving: cassa USA chiusa e orari futures modificati; 27 novembre cassa abbreviata. Controllare l'orario specifico CME.

## Limiti

Il calcolo automatico Fed Funds stampa 117,1% per un rialzo di 25 punti base: **non e' una probabilita' valida** e non va usato. Il contesto macro non prova livelli o direzione e non sostituisce la lettura delle opzioni e dei volumi. Le fonti Yahoo possono essere ritardate; si riportano gli orari. I dati percentuali giornalieri di ETF e titoli sono del 24/11.
