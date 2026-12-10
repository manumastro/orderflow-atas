# Fase 4 · Order Flow · 2026-11-13 · NQZ6 ed ESZ6

**Stato**: fatto, con lacune: la tab 4 (barre range) manca per tutti e due; il pannello di ES non ha valore, CVD, livelli ne' veti.
**Dati**: `dati/` (NQ) e `dati-ES/` (ES): `in-breve.json` (orderflow), `pannello.json`, `quattro-tab.txt`, `giro.txt`, `range-*.json` (vuoti), `ore-ESZ6.json` (solo la volatilita'), `raccolta.json`. Raccolta alle **15:01 italiane** (14:01 UTC), 29 minuti prima della cassa. Errori: nessuno, tutte le voci "ok". Pannello e giro sono due foto dello stesso minuto a pochi secondi: dove differiscono vale `pannello.json`, e la differenza e' scritta. Il PPI USA delle 14:30 era gia' uscito.

**In una riga**: tutti e due stanno dentro il valore delle ultime due sedute, la notte ha riempito il mezzo del profilo di ieri, e l'S&P e' piu' forte del Nasdaq; l'indicatore misura bilancia su NQ e mercato a strappi su ES.

## In Parole Semplici

**Il punto**: Nasdaq e S&P sono fermi dentro la zona dove si e' scambiato di piu' mercoledi' e giovedi'. Nessuno dei due e' uscito. L'S&P sta piu' in alto nella sua zona e ha avuto compratori stanotte; il Nasdaq sta a meta' e ha avuto piu' venditori aggressivi.

**Dal piu' ampio al piu' vicino**

1. **I tre mesi**: il Nasdaq e' sotto la zona di valore di questi mesi, l'S&P e' appena sul suo bordo basso.
   → Il Nasdaq e' sceso di piu': sta "a sconto" sulla sua storia recente, l'S&P no.
2. **La settimana**: il valore e' salito a scatti, su e giu' a giorni alterni; mercoledi' e giovedi' si sovrappongono.
   → Le due sedute sono un blocco solo: i suoi bordi sono quelli che contano.
3. **La notte**: tutti e due hanno scambiato nel mezzo del profilo di ieri, dove ieri il volume era poco.
   → Quella zona non e' piu' vuota: la notte l'ha riempita.
4. **Adesso (15:01)**: l'indicatore dice "bilancia" sul Nasdaq e "a strappi" sull'S&P; la barra appena aperta e' quasi vuota.
   → Nessuna direzione misurata prima dell'apertura delle 15:30.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| circa 28.500 Nasdaq, circa 7.650 S&P | il bordo alto del valore di ieri | il prezzo esce dalla zona di giovedi' verso l'alto |
| circa 28.530 Nasdaq, circa 7.648 S&P | il prezzo piu' scambiato mercoledi', il giorno del salto | e' il primo posto che il mercato ritrova dopo un salto: l'S&P ci e' gia' sopra di poco |
| circa 28.210 Nasdaq, circa 7.600 S&P | il bordo basso del blocco di due giorni | sotto, il valore di mercoledi' e giovedi' non tiene piu' il prezzo |

**Quando**: 15:30 apertura della cassa di New York · 16:00 mezz'ora dopo, quando il live aspetta che il prezzo si stabilizzi
**Cambia idea se**: una barra oraria di cassa chiude fuori dal blocco di due giorni, o il Nasdaq raggiunge la forza dell'S&P
**Quanto e' provato**: i bordi e il regime sono misurati dall'indicatore; che il prezzo torni al prezzo piu' scambiato e' un modello del corso, non provato su NQ.

**Le parole**: **valore** = la fascia dove passa il 70% del volume di una seduta; **bordo alto / basso** = i due estremi di quella fascia; **prezzo piu' scambiato** (POC) = il punto con piu' volume; **delta** = compratori aggressivi meno venditori aggressivi; **cassa** = 15:30-22:00 italiane.

## I Fatti

**Tab 1, il composito** (`in-breve.json`, `orderflow`; solo cassa salvo dove detto; prezzo alle 15:01)

| | NQZ6 (prezzo 28.418) | ESZ6 (prezzo 7.645) |
|---|---|---|
| cassa, 20 sedute dal 16/10 | valore 28.322-30.113, POC 29.840: fair value, 96 sopra il VAL | valore 7.606,5-7.807,25, POC 7.754: fair value, 38 sopra il VAL |
| cassa, regola dei 90 (`sedute`) | **51** sedute dal 3/9: 28.987-31.488, POC 29.735: **discount** | **30** sedute dal 2/10: 7.637-7.869, POC 7.754: fair value, **8 sopra il VAL** |
| tab 1, 90 barre di 24 ore | grezzo 28.110-30.260 POC 29.517,5; aggiustato (+299,25 prima dell'11/9) 28.090-30.260 POC 29.817,5: fair value | grezzo 7.585-7.815 POC 7.767,5 fair value; aggiustato (+67,75) 7.645-7.860 POC 7.762,5: **discount** di mezzo punto |
| nodi del composito 20 (fasce da 5) | 29.840 (0,63%), **28.310 (0,52%)**, 29.495 | 7.754 (0,86%), 7.735, 7.690 |

**Gli scalini** (`orderflow.scalini`, ultima candela chiusa, barre giornaliere CME): uguali sui due. Mese **pausa** (ottobre: massimo piu' alto, chiusura sotto il massimo di settembre: visitato, non accettato; su ES anche il minimo). Settimana **scalino giu'** (2-6/11). Giorno **pausa** (NQ: 12/11 dentro l'11/11; ES: massimo piu' alto ma chiusura sotto, visitato non accettato). Insieme: **misti**. **Ping-pong** da 1 giornata dopo lo scalino su dell'11/11: NQ 28.013,75-28.652,25, ES 7.572-7.674,75; la notte e' rimasta dentro su tutti e due.

**Tab 2, la settimana** (`ultime_5_sedute`, cassa 15:30-22:00 italiane, shift alla lettera del live)

| giorno | NQ valore · POC · delta | ES valore · POC · delta | shift (tutti e due) |
|---|---|---|---|
| ven 6 | 27.113-27.306 · 27.175 · -4.837 | 7.415,75-7.454,5 · 7.426 · +17.790 | nessuno |
| lun 9 | 27.800-28.095 · 27.940 · -1.302 | 7.541,75-7.600 · 7.569,5 · -15.579 | su, staccato |
| mar 10 | 27.613-27.861 · 27.800 · -3.379 | 7.503,5-7.538 · 7.518 · +8.983 | giu' (ES staccato) |
| mer 11 | 28.370-28.695 · **28.526** · -6.961 | 7.614-7.661 · **7.648,25** · -7.482 | su, staccato |
| gio 12 | 28.213-28.491 · 28.350 · -3.689 | 7.603,25-7.649,75 · 7.615,5 · +16.346 | giu' |

Tutte e cinque chiudono dentro il proprio valore, tranne il 6 (sotto) e, su ES, il 10 (sopra).

**Tab 3, la notte e il profilo di ieri** (`oggi_notte`: dalle 00:00 italiane, 18:00 di New York; `profilo_di_ieri`, fasce da 10 sopra il 2%)

| | NQZ6 | ESZ6 |
|---|---|---|
| notte: apertura, max, min, ultimo | 28.399,25 · 28.607,75 · 28.243,25 · 28.418 | 7.620,25 · 7.669,25 · 7.598,5 · 7.645 |
| notte: valore, POC | 28.300-28.516, POC 28.365 | 7.620-7.663, POC 7.633 |
| notte: volume, delta | 159.690, **-1.086** | 215.032, **+1.560** |
| forma della notte | piatta: ogni fascia 2-5%, picchi 28.360 (4,9%) e 28.410 (4,3%) | a campana: 7.630-7.640 il 25%, 7.640-7.650 il 18% |
| profilo di ieri | due nodi: 28.270-28.400 (POC) e 28.470-28.540; 28.400-28.470 sotto il 2% per fascia | due nodi: 7.610-7.620 (29,3%) e 7.650-7.660 (17,4%); in mezzo 8,7-10,5% |
| dalla chiusura di cassa di ieri | +30,25, **+0,11%** | +28,75, **+0,38%** |
| volatilita' realizzata 4h / 24h / 48h (5 min, annua) | 18,0 / 26,7 / 25,6 | 10,9 / 14,2 / 13,6 |

Struttura oraria (`giro.txt`, H1, 72 ore): su tutti e due gli ultimi due swing hanno **massimi e minimi decrescenti**. La mezz'ora del PPI (14:30) ha avuto il volume piu' alto delle ultime due ore: NQ 21.501 lotti, range 204, delta +257; ES 43.981, range 33, delta +835 (`quattro-tab.txt`).

**Tab 3, il pannello dell'indicatore alle 15:01** (`pannello.json`, finestra 14:32-15:01 italiane)

| | NQZ6 | ESZ6 |
|---|---|---|
| regime | **BALANCE**: efficienza 0,17 (netto 105,50 su strada 603,50), 1 rottura rientrata | **CHOPPY**: efficienza 0,11 (netto 12,25 su strada 110,75), 1 rottura rientrata |
| velocita' (proxy, non la speed of tape) | barra aperta: 20 lotti, 0° percentile su 60; **barra chiusa 15:00: 386 lotti, 59°** | barra aperta: 54 lotti, 0°; **barra chiusa 15:00: 849 lotti, 64°** |
| big trade in 10 barre | 0 da 60+ lotti | 0 da 234+ lotti |
| valore | dentro London 28.310-28.467 (POC 28.418), dentro la cassa di ieri, dentro mercoledi' | "nessun livello depositato" |
| CVD dalla chiusura di ieri | -1.089 (-0,6%) su 178.167 lotti; CVD al 27% del suo range, prezzo al 47% | non stampato |
| in gioco | POC cash 28.416 (13,1%) con VAH Europa 28.422, un punto sotto, arrivato da sopra | nessuno |
| veti | **1**: nessun big trade e velocita' al 0° percentile, "libro sottile" | non stampati |

Pochi secondi dopo, nel giro, la stessa barra aveva 291 lotti (39°) su NQ e 633 (53°) su ES: il veto di NQ nasce da una barra appena aperta. Le righe operative del pannello (size, modo di operare) non si riportano: questo rapporto descrive.

**Tab 4, l'esecuzione**: `barre_range` vuoto e `range-*.json` = `{}` per tutti e due; "TAB 4 (Range) non registrata nel bridge". Al posto, il tape M1 (`giro.txt`, barre chiuse): NQ 15 minuti delta -256 su 8.932, 60 minuti +198 su 27.350; ES 15 minuti -45 su 18.641, 60 minuti +1.382 su 57.682.

## Cosa Dicono Per NQ (ed ES)

1. **La posizione nella curva diverge** (sezione 10 di `i-tre-modelli-del-live-q1.md`, `[5 · 55:05]`). Sul composito di cassa NQ e' in discount (sotto il VAL di 51 sedute), ES e' sul VAL del suo (30 sedute). Sui 20 giorni tutti e due sono in fair value ma bassi nella curva. Il live usa la posizione nella curva come veto ("buying from the top is not a smart idea" `[6 · 1:13:50]`): oggi nessuno dei due e' in alto.
2. **Il blocco di due giorni comanda** (`profile-framing.md`, passo 3, `[1 · 24:02]`). 11 e 12 si sovrappongono: NQ 28.213-28.695, ES 7.603,25-7.661. Il prezzo e' dentro su tutti e due, e il giro dice "niente framing piu' indietro". Il 12 e' uno shift giu' alla lettera, ma resta dentro il blocco.
3. **Dove sta nel blocco**: ES e' in alto, 3 punti sotto il POC dell'11 (la seduta della rottura, `[1 · 24:35]`) e 5 sotto il VAH di ieri. NQ e' a meta', 108 punti sotto il POC dell'11 e 73 sotto il VAH di ieri. Per il passo 5 tutti e due sono "dentro il valore, mercato in bilancia", il caso che il live legge come ritorno dal bordo al POC; nessuno e' sul bordo.
4. **Il mezzo di ieri non e' un vuoto** (la correzione di `profile-framing.md`, "sotto il VAL c'e' uno scaffale"). Ieri tutti e due avevano due nodi con un mezzo sottile; la notte ha costruito proprio li' (NQ 28.410-28.420 al 4,3%, ES 7.630-7.640 al 25%). L'ultima cosa costruita sta li', quindi non e' una zona di transito.
5. **Il vuoto vero, solo su NQ**: fra il VAH del 9 (28.095) e il VAL del 12 (28.213), 118 punti fra i due blocchi. Su ES il buco corrispondente e' di 3,25 punti (7.600-7.603,25): non c'e'. Il 12 ha visitato quella fascia su NQ (minimo di cassa 28.044,5), ma il profilo sotto il 2% non e' nei dati: e' un vuoto fra blocchi, non misurato fascia per fascia.
6. **Chi guida: ES.** ES fa +0,38% dalla chiusura, NQ +0,11%. La notte di ES ha delta +1.560, quella di NQ -1.086, e il CVD di NQ (27% del range) sta sotto il prezzo (47%). E' la stessa firma delle sedute: NQ ha delta di cassa negativo in tutte e cinque mentre il valore saliva, ES alterna. **Osservazione**: su NQ i venditori aggressivi non hanno ottenuto, chi compra lo ha fatto con ordini fermi; nessuno studio prova che questo dica il verso dopo.
7. **Il regime come lo misura l'indicatore**: NQ BALANCE, ES CHOPPY, sulla stessa finestra di 30 barre. La differenza e' piccola (efficienza 0,17 contro 0,11, una rottura rientrata ciascuno). La velocita' "morta" e il veto di NQ vengono da una barra aperta da secondi; la barra chiusa delle 15:00 sta intorno al 60° percentile su tutti e due. Prima della cassa il regime descrive la notte, non la seduta (sezione 7: "dopo una esplosione direzionale ci si aspetta il chop" `[4 · 1:05]`).
8. **Gli scalini**: descrizione, non previsione (smentiti su NQ 2017-2024, `quant/studi/scala-dei-tre-tempi`). Ottobre ha visitato sopra settembre senza accettare; il giorno e' in ping-pong da una sola giornata.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.652,25 · ES 7.674,75 | muro alto del ping-pong (massimo del 12, 24 ore) | una giornata che chiude oltre rompe il ping-pong (regola del collettore) |
| NQ 28.695 · ES 7.661 | VAH dell'11, bordo alto del blocco di due giorni | fuori dal blocco verso l'alto: fine della lettura "dentro il valore" |
| NQ 28.526 · ES 7.648,25 | POC dell'11, la seduta della rottura | il primo punto ritrovato dopo un salto `[1 · 24:35]`; ES e' a 3 punti |
| NQ 28.491 · ES 7.649,75 | VAH della cassa di ieri | bordo del valore di ieri; su NQ coincide con il muro call 28.500 (fase 3) |
| NQ 28.418 · ES 7.633 | POC London (NQ, pannello) · POC della notte (ES) | dove la notte ha costruito: il mezzo riempito del profilo di ieri |
| NQ 28.350 · ES 7.615,5 | POC della cassa di ieri | il ritorno al POC del modello di bilancia |
| NQ 28.300-28.322 | VAL della notte, VAL del composito 20, nodo 28.310 | scaffale sotto il prezzo: tre misure nello stesso posto |
| NQ 28.213 · ES 7.603,25 | VAL di ieri, bordo basso del blocco | "il VAL e' una strada" `[1 · 1:19:30]`: sotto, il blocco non tiene piu' |
| NQ 28.095-28.213 | vuoto fra il VAH del 9 e il VAL del 12 | zona di transito, non di sosta (passo 6); su ES non c'e' |
| NQ 28.013,75 · ES 7.572 | muro basso del ping-pong | come il muro alto, verso il basso |
| NQ 27.940 / 27.800 · ES 7.569,5 / 7.518 | POC del 9 (rottura precedente) e del 10 | la scala dei POC sotto il blocco |
| oggi 15:30 · 16:00 | apertura della cassa · mezz'ora dopo (`[3 · 22:42]`) | da li' le misure di cassa di oggi (`oggi_cassa` ora e' vuoto) |

## Cosa Non Sappiamo

- **Lacuna del collettore: la tab 4.** `barre_range` vuoto, `range-NQZ6.json` e `range-ESZ6.json` = `{}`, "TAB 4 (Range) non registrata nel bridge": ritmo, durata e delta delle barre range non si leggono per nessuno dei due.
- **Lacuna del collettore: il pannello di ES** stampa regime e velocita' ma "nessun livello depositato": niente valore London, cassa di ieri, CVD, livello in gioco, veti.
- **Lacuna del collettore: il composito di cassa a 90** ha 51 sedute su NQ e 30 su ES; e per NQ `prima_del_rollover: 6` non dice se quelle sei sedute sono aggiustate (+299,25).
- **Lacuna del collettore: il profilo sotto il 2%.** `profilo_da_10` omette le fasce sotto il 2%: il vuoto NQ 28.095-28.213 non si misura fascia per fascia.
- **Due fonti, numeri diversi, non scelti**: nel pannello di NQ "VAH cash ieri" 28.527 e "POC cash ieri" 28.320, contro 28.491 e 28.350 di `sedute` (che la riga "PD CASH" dello stesso pannello conferma); "POC Europa" 28.365 e "VAH Europa" 28.422 contro London 28.310-28.467 POC 28.418; sul chart "POC notte" 28.520 e "VAL notte" 28.359 contro la notte di `sedute` (POC 28.365, VAL 28.300). Su ES il profilo del giro (da 22:00 di ieri) ha POC 7.615-7.620, la notte di `sedute` (da 00:00) 7.633. **Lacuna del collettore: le finestre dei livelli dell'indicatore** non sono nei dati.
- Le fasce da 10 punti pesano diverso: 10 punti di ES sono circa lo 0,13% del prezzo, 10 di NQ circa lo 0,035%. Le forme dei due profili non si confrontano fascia per fascia.
- Il regime e' misurato su 30 barre prima della cassa; il pannello lo ridichiara a ogni barra.

## Per Il Quadro

1. **COT, report di martedi' 3/11** (prossimo, martedi' 10/11): il VAL di cassa del 3/11 su NQ, 28.296, cade sul VAL della notte (28.300) e sul nodo del composito 28.310, 120 punti sotto il prezzo. Il POC del 10/11 (NQ 27.800, ES 7.518) e' la data del prossimo report: oggi sta sotto il blocco, nella scala dei POC.
2. **Gamma NQ**: il muro call 28.500 sta 9 punti sopra il VAH di ieri (28.491); il muro put 28.100 sta sul VAH del 9 (28.095), cioe' sul bordo alto del vuoto; lo zero gamma A entro 7 giorni e 0DTE (28.223-28.226) sta sul VAL di ieri, bordo basso del blocco. La GEX viva della pagina (zero 28.484) e' ferma da 18 ore: quale vale lo dice la fase 3.
3. **Gamma ES (X-Ray)**: il flip 7.687,35 cade sul POC di cassa del 22/10 (7.690); il freno piu' forte 7.768,4 sul VAL del 21/10 e vicino ai nodi del composito (7.754, 7.768); l'acceleratore piu' forte 7.548,4 sta dentro il valore del 9/11. Regime gamma "acceleratore" contro regime d'order flow "choppy": da confrontare, nessuno dei due e' provato come previsione.
4. **Chi guida**: ES piu' forte (+0,38% contro +0,11%, delta della notte di segno opposto). La macro e la gamma lo spiegano, o e' una divergenza solo della notte?
