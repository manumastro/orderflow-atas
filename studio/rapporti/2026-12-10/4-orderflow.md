# Fase 4 · Order Flow · 2026-12-10

**Stato**: parziale (ES senza scalini, senza composito Daily, senza tab 2 M30 e senza livelli sul pannello; tab 4 Range assente su entrambi)
**Dati**: `dati/` (NQZ6) e `dati-ES/` (ESZ6): `in-breve.json`, `pannello.json`, `giro.txt`, `ore-*.json`, `range-*.json`, `raccolta.json`. Raccolta alle 15:25 ora italiana, prima dell'apertura della cassa (15:30). Bridge di ATAS, ora di mercato 15:24-15:25. Errori: `scalini-ESZ6` ("manca il chart Daily di ES nel bridge"); `range-*.json` vuoti.

**In una riga**: dopo la Fed di ieri sera la notte ha tolto a NQ oltre 700 punti e ha riportato entrambi sotto il valore dei giorni scorsi; ora i due mercati girano in tondo, lenti, e l'indicatore li misura entrambi "choppy".

## In Parole Semplici

**Il punto**: NQ ed ES aprono la cassa sotto la zona dove si e' scambiato di piu' negli ultimi due-tre giorni. Il calo in percentuale e' piu' forte su NQ, ma e' ES ad essere sceso piu' in basso nella sua storia recente. Adesso nessuno dei due ha una direzione: l'indicatore dice "mercato a zig-zag".

**Dal piu' ampio al piu' vicino**

1. **Le settimane**: NQ sta nella parte bassa del suo ultimo trimestre; ES sta appena sotto la zona di valore del suo ultimo mese.
   → Entrambi sono "a sconto" rispetto a dove si e' scambiato di piu' di recente, non in alto.
2. **I giorni**: martedi' e mercoledi' NQ aveva costruito valore piu' in alto; ES invece scendeva da giovedi' 3.
   → Nella settimana NQ era il piu' forte; stanotte lo ha restituito.
3. **La notte**: NQ e' andato da circa 27.060 a circa 26.320 (oltre 700 punti); ES da circa 7.300 a circa 7.170.
   → Il minimo di NQ si e' fermato a pochi punti dal minimo di ieri: visitato, non rotto.
4. **Adesso (15:24)**: l'indicatore misura "choppy" su tutti e due, con il volume per barra basso.
   → In 30 minuti il prezzo ha fatto tanta strada per tornare quasi dove era: nessuno spinge.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 26.560-26.590 | il buco fra il valore di lunedi' e quello di martedi' | si vede se il prezzo ci passa veloce verso il blocco di martedi'-mercoledi' |
| NQ circa 26.310 | il minimo di ieri, il bordo basso della "scatola" degli ultimi due giorni | una chiusura sotto romperebbe la scatola |
| ES circa 7.210 | il bordo basso del valore di lunedi'-mercoledi' | si vede se ES torna dentro il valore della settimana o resta sotto |
| ES circa 7.200 | il prezzo piu' scambiato della notte e del 25 novembre | e' il centro del valore a cui ES e' tornato |

**Quanto e' provato**: profili, regime e velocita' sono misure dell'indicatore. Che il "buco" si attraversi in fretta e' una lettura del live di Fabio, non provata. Gli "scalini" del giornaliero sono stati smentiti come previsione su NQ.

**Le parole**: **valore** = la fascia di prezzi dove si e' fatto il 70% degli scambi della seduta; **prezzo piu' scambiato** (POC) = il prezzo con piu' volume; **cassa** = la seduta di Wall Street, 15:30-22:00 italiane; **choppy** = prezzo che va su e giu' senza arrivare da nessuna parte; **delta** = acquisti aggressivi meno vendite aggressive.

## I Fatti

**Tab 1 · Composito** (fonte `in-breve.json`, `orderflow.composito_*`; sola cassa salvo dove detto)

| | NQZ6 (prezzo 26.522,25, 15:24) | ESZ6 (prezzo 7.188,50, 15:24) |
|---|---|---|
| composito di cassa 20 sedute | valore 26.158-27.744, POC 26.600 -> **fair value** | valore 7.192-7.442,75, POC 7.415 -> **discount** (3,5 punti sotto il VAL) |
| composito di cassa "90" | 69 sedute dal 03/09: 27.339-31.616, POC 29.735 -> **discount** | solo 25 sedute dal 05/11: 7.156-7.512,25, POC 7.415 -> fair value |
| composito Daily 24 ore (tab 1) | 26.830-30.300, POC 29.517,50; aggiustato al rollover (+299,25 prima dell'11/09): 27.745-31.615 -> discount | **manca** (nessun Daily di ES nel bridge) |
| scalini (ultima candela chiusa) | mese scalino giu, settimana pausa, giorno pausa: **misti** | **mancano** |
| ping-pong del giornaliero | dal 08/12, 2 giornate dopo lo scalino giu del 07/12: muri 26.310 e 27.049,50 | manca |

Per NQ la settimana 30/11-04/12 ha fatto un massimo piu' alto (27.792,75) ma ha chiuso sotto il massimo di prima: **visitato, non accettato**. Il giorno 09/12 ha fatto un minimo piu' basso (26.310) e ha chiuso sopra: visitato, non accettato.

**Tab 2 · Le sedute di cassa** (`ultime_5_sedute`, shift alla lettera del live)

| giorno | NQ valore · POC · delta · shift | ES valore · POC · delta · shift |
|---|---|---|
| 03/12 | 27.495-27.762 · 27.655 · -2.931 · su | 7.386-7.427,75 · 7.409,75 · -3.438 · giu |
| 04/12 | 26.896-27.076 · 26.965 · staccato giu (da `giro.txt`) | 7.302,5-7.340,5 · 7.306,25 · +19.994 · giu, staccato |
| 07/12 | 26.407-26.558 · 26.493 · -232 · giu, staccato | 7.210,25-7.248,75 · 7.231,75 · +7.562 · giu, staccato |
| 08/12 | 26.589-26.744 · 26.730 · +13 · su, staccato | 7.240-7.270,5 · 7.268,5 · -7.877 · su |
| 09/12 | 26.669-26.911 · 26.750 · -1.305 · su | 7.222,75-7.292,5 · 7.246,5 · +3.403 · nessuno (allargato) |

Tutte le sedute chiudono dentro il proprio valore. Il framing dell'indicatore (`giro.txt`, 15:25): NQ e' sotto il valore delle ultime due sedute e **torna a lunedi' 07, dentro, sopra il POC**; ES e' sotto il valore delle ultime due sedute e **torna a mercoledi' 25/11 (7.034-7.213,75, POC 7.200), dentro**.

**Tab 3 · La notte e adesso** (`oggi_notte`: dalle 00:00 italiane alle 15:30; la cassa di oggi non e' ancora aperta, `oggi_cassa` nullo)

| | NQZ6 | ESZ6 |
|---|---|---|
| notte: apertura -> estremi | 27.014,5; max 27.058; min 26.323,75 | 7.285; max 7.302; min 7.169 |
| notte: valore · POC · delta | 26.493-26.706 · 26.600 · +241 su 194.223 | 7.190,5-7.228 · 7.200 · -1.182 su 310.214 |
| dalla chiusura di ieri (15:24) | -363,5 punti, **-1,35%** | -76 punti, **-1,05%** |
| London (pannello) | 26.526-26.670, POC 26.577; prezzo sotto | **manca** |
| struttura H1, ultimi due swing | massimi decrescenti, minimi crescenti | massimi e minimi decrescenti |
| CVD dalla chiusura di ieri (pannello 15:24) | +584 (+0,2%) su 245.798 lotti; CVD al 63% del suo range, prezzo al 28% | **manca** (pannello senza livelli) |
| volatilita' realizzata 4h / 24h / 48h (`ore-*`, 5 minuti, annua) | 33,3 / 36,8 / 31,4 | 24,1 / 24,6 / 19,9 |

Profilo della notte: NQ distribuito in modo piatto fra 26.500 e 26.680 (2,3-5,3% per fascia da 10); sopra 26.680 sotto il 2%. ES concentrato fra 7.200 e 7.230 (59% in tre fasce), con 7.240-7.280 sotto il 2% e 7.170-7.190 sottile (7,8%).

NQ, mezz'ora delle 14:30 italiane (08:30 di New York): da 26.724,25 a 26.543,50, range 344, 27.618 lotti, delta +144 (`giro.txt`, tab 2).

**Il regime e la velocita', come li misura l'indicatore** (`pannello.json` 15:24; `giro.txt` 15:25)

| | NQZ6 | ESZ6 |
|---|---|---|
| regime | **CHOPPY**: ultime 30 barre 14:55-15:24, efficienza 0,01 (netto 3,75 su strada 656,75), 6 rotture rientrate | **CHOPPY**: 14:55-15:24, efficienza 0,02 (netto 2,50 su strada 126,75), 3 rotture rientrate |
| alle 15:25 | efficienza 0,00, 5 rotture rientrate | efficienza 0,01, 3 rotture rientrate |
| velocita' barra in formazione | morta, 382 lotti, 29° percentile su 60 barre (alle 15:25: normale, 61°) | morta, 736 lotti, 27° (alle 15:25: morta, 2°) |
| barra chiusa | 15:23: 352 lotti, 24° percentile | 15:23: 559 lotti, 10° (15:24: 872, 37°) |
| big trade in 10 barre | 0 da 60+ lotti | 0 da 204+ lotti |
| veti dell'indicatore | tre: prezzo a meta' del range delle ultime 30 barre (34% fra 26.477,50 e 26.610); libro sottile; regime choppy | non stampati (nessun livello depositato) |
| livello in gioco | nessuno alle 15:24; le due porte 26.543 (VAL Europa, +20,75) e 26.509 ("VAL cash in sviluppo", -13,25) | nessuno |

La velocita' e' un **proxy** (lotti per barra), non la speed of tape del live.

**Tab 4 · Esecuzione**: le barre range **non ci sono** (`range-*.json` vuoti; "TAB 4 (Range) non registrata nel bridge" su entrambi). Il ritmo si legge solo dal M1: tape NQ 15:21-15:25 fra 26.491 e 26.530, ES fra 7.183,5 e 7.190,25; delta a 30 minuti NQ +335 (+2,5%), ES +1.555 (+5,5%).

## Cosa Dicono Per NQ E ES

1. **Dove concordano.** Entrambi aprono la cassa sotto il valore di ieri, dentro un valore piu' vecchio, in regime choppy con velocita' bassa e nessun big trade. Il live: dentro il valore, con il mercato in bilancia, vale il modello di ritorno al POC; sul bordo, con il valore che si sposta, la rottura (profile-framing, passo 5). Oggi il prezzo e' dentro: e' la prima situazione, ma con la cassa non ancora aperta e il veto "a meta' del range" su NQ.
2. **Dove divergono.** In percentuale NQ e' sceso di piu' (-1,35% contro -1,05%) e la notte gli ha dato un range di oltre 700 punti. Ma nel framing ES e' piu' in basso: e' sotto il blocco unito 07-09/12 (7.210,25-7.292,5) e torna al 25/11; NQ torna solo a lunedi' 07. La struttura oraria dice lo stesso: NQ ha minimi crescenti, ES minimi decrescenti. Nei compositi a 20 sedute ES e' in discount, NQ in fair value. **Osservazione**: nella settimana NQ era salito di piu' (valore su 08 e 09/12, mentre ES scendeva dal 03/12), e stanotte ha ridato quella forza.
3. **Chi guida.** Per l'ampiezza del movimento della notte, NQ. Per la posizione nel valore, ES e' il piu' debole. Nessuna misura del collettore confronta i due in modo diretto: e' una lettura, non un numero.
4. **Il CVD di NQ non segue il prezzo**: e' al 63% del suo range con il prezzo al 28%, e la notte ha delta +241 su 194 mila lotti nonostante 700 punti di discesa. **Osservazione**: chi ha spinto giu' non lo ha fatto con aggressione netta misurata; su ES la notte ha delta -1.182.
5. **I vuoti** (fra il VAH di una seduta e il VAL di un'altra). NQ: 26.558-26.589 (lun 07 -> mar 08, staccato); 27.076-27.495 (ven 04 -> gio 03). ES: 7.248,75-7.302,5 (lun 07 -> ven 04); 7.340,5-7.386 (ven 04 -> gio 03). Il live: il vuoto e' "the first level that the market will aggressively want to rebalance" (profile-framing, passo 6). Nella notte di ES la fascia 7.240-7.280 e' sottile, ma e' una sola seduta: non si chiama vuoto (profile-framing, "sotto il VAL c'e' uno scaffale").
6. **Il POC della seduta che ha creato la rottura** (live `[1 · 24:35]`): NQ 26.493 (lun 07, staccato giu), che coincide con il VAL della notte; ES 7.231,75 (lun 07, staccato giu).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 27.049,50 | muro alto del ping-pong (max 09/12); la notte l'ha superato a 27.058 e non ha tenuto | una chiusura giornaliera sopra chiude il ping-pong verso l'alto |
| NQ 26.589-26.911 | blocco unito mar 08 + mer 09, POC 26.730 e 26.750 | rientrarvi dice che la notte e' stata rifiutata |
| NQ 26.558-26.589 | vuoto fra lun 07 e mar 08 | transito: si vede se il prezzo lo attraversa o si ferma al bordo |
| NQ 26.493 | POC di lun 07 (la seduta della rottura) e VAL della notte | il centro del valore a cui il framing e' tornato |
| NQ 26.407 | VAL di lun 07 | perderlo mette il prezzo sotto tutto il valore della settimana |
| NQ 26.310 | muro basso del ping-pong (min 09/12); min notte 26.323,75 | una chiusura giornaliera sotto rompe il ping-pong verso il basso |
| NQ 26.158 | VAL del composito di cassa a 20 sedute | sotto, NQ passa in discount anche a 20 sedute |
| ES 7.302,5 / 7.248,75 | bordi del vuoto fra ven 04 e lun 07 | transito, se ES risale nel blocco |
| ES 7.210,25-7.292,5 | blocco unito 07-09/12, POC 7.231,75 / 7.268,5 / 7.246,5 | rientrarvi dice che la notte e' stata rifiutata |
| ES 7.200 | POC della notte e del 25/11, il valore a cui torna il framing | il centro del valore di riferimento |
| ES 7.192 | VAL del composito di cassa a 20 sedute | sopra, ES torna fair value a 20 sedute |
| ES 7.169 | minimo della notte (swing H1 delle 02h) | sotto, la struttura oraria di ES continua a scendere |
| 10/12 15:30 | apertura della cassa | i profili di oggi cominciano: tutto sopra e' pre-cassa |
| 09/12 20:00 e 22:00 | FOMC; trimestrale Broadcom (ieri sera) | il contesto della notte |

## Cosa Non Sappiamo

- La cassa di oggi non e' aperta: regime e velocita' sono misurati sulla notte e cambiano in fretta (fra 15:24 e 15:25 la velocita' di NQ e' passata dal 29° al 61° percentile).
- I livelli "cash" del pannello di NQ (POC 26.578, VAH 26.632, VAL in sviluppo 26.509) sono contati dalle 22:00 di ieri, non dalla cassa: alle 15:24 la cassa non era aperta. Il nome e' dell'indicatore; non lo reinterpreto.
- Lo stesso numero da due fonti: il pannello di NQ da' per la cassa di ieri VAH 26.917, POC 26.761, VAL 26.697; `sedute-NQZ6` da' 26.911, 26.750, 26.669. Per le sedute chiuse vale `sedute`.
- Il composito "90" di ES ha 25 sedute, quello di NQ 69: non sono ancora i 90 giorni del live.
- La mezz'ora da 344 punti di NQ alle 14:30 italiane non ha un evento nel calendario del collettore.
- **lacuna del collettore**: scalini e ping-pong di ES (manca il chart Daily di ES nel bridge); composito Daily di ES (tab 1).
- **lacuna del collettore**: tab 2 M30 di ES, e London di ES.
- **lacuna del collettore**: pannello di ES senza livelli depositati, quindi niente CVD dalla chiusura, niente veti e niente livello in gioco per ES.
- **lacuna del collettore**: barre range (tab 4) non registrate nel bridge per NQ ed ES; `range-*.json` vuoti, nessun metro "veloce o lenta".

## Per Il Quadro

- **Gamma**: NQ sta fra il call wall 26.500, a ridosso del POC di lun 07 (26.493), e lo zero gamma 0DTE 26.823 / tutte 26.949, dentro il blocco 08-09/12. Il call wall 0DTE 26.900 sta a 11 punti dal VAH di ieri (26.911). Su ES l'acceleratore piu' forte di X-Ray, 7.257,15, cade nel blocco 07-09/12 (VAL 27/11 7.257). L'indicatore misura choppy mentre la gamma dice acceleratore: da confrontare.
- **COT** (report 01/12 e 24/11): NQ 26.000-26.004 (put wall e VAL della settimana del report 01/12); 26.131 e 26.158-26.161 sotto il prezzo. ES 7.197,5-7.200 (VAL della settimana del report 01/12, POC del 25/11 e della notte) e 7.181,75 (VAL del 24/11).
- **Chi guida**: NQ piu' ampio di notte, ES piu' basso nel valore. Il quadro decide se la macro (FOMC di ieri, Broadcom) spiega la differenza.
- **CVD di NQ in salita con il prezzo in discesa** (63% contro 28%): da leggere accanto al flusso delle opzioni per gruppo di X-Ray.
