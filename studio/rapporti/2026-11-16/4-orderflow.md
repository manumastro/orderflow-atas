# Fase 4 · L'Order Flow Delle Quattro Tab · 16 novembre 2026 (NQZ6 ed ESZ6)

**Stato**: parziale (manca la tab 4: barre range non registrate nel bridge su tutti e due; il pannello di ES non ha livelli; la cassa non era aperta).
**Dati**: `dati/` (NQ) e `dati-ES/` (ES): `in-breve.json`, `pannello.json`, `quattro-tab.txt`, `giro.txt`, `sedute-*.json` (solo POC e valori), `ore-ESZ6.json` (solo la volatilita'), `range-*.json` (vuoti). Raccolta delle 15:24 italiane (`raccolta.json`, tutte le voci "ok"), sei minuti prima della cassa di New York (15:30 italiane, 14:30 UTC). Errori della raccolta: nessuno.

**In una riga**: tutti e due i future stanno sotto il valore degli ultimi mesi; NQ e' sceso sotto il valore di venerdi' e ES no, e l'indicatore misura su tutti e due un mercato laterale e lento.

## In Parole Semplici

**Il punto**: NQ e ES scendono insieme, ma NQ scende il doppio ed e' gia' uscito dalla zona dove venerdi' si e' scambiato di piu'; ES ci sta ancora dentro. Adesso, pochi minuti prima dell'apertura di New York, tutti e due si muovono poco e senza grandi ordini.

**Dal piu' ampio al piu' vicino**

1. **I mesi**: tutti e due stanno sotto la fascia dove si e' scambiato il 70% del volume degli ultimi mesi.
   → Il prezzo e' "a sconto" rispetto a dove il mercato ha costruito il valore; NQ molto piu' di ES.
2. **Le settimane**: la candela mensile e quella settimanale sono in pausa; il giorno di venerdi' e' uno scalino giu'.
   → Le tre scale non vanno d'accordo; e' una descrizione, non una previsione (provato: non prevede il verso).
3. **I giorni**: da mercoledi' il valore di ogni seduta scende; venerdi' e' sceso staccandosi da giovedi'.
   → NQ ha due "buchi" di poco scambio, sopra e sotto il prezzo; ES ha valori attaccati l'uno all'altro.
4. **La notte**: tutti e due hanno fatto il minimo alle 13 italiane e poi sono risaliti un po'.
   → NQ e' tornato nella zona di valore di martedi' 10; ES sta sul prezzo piu' scambiato di venerdi'.
5. **Adesso**: l'indicatore dice "choppy" su tutti e due, cioe' il prezzo va avanti e indietro senza strada.
   → Velocita' bassa e nessun lotto grande: il mercato aspetta l'apertura.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.715-27.800 | il bordo basso e il prezzo piu' scambiato di venerdi' | NQ rientra nel valore di venerdi' |
| NQ circa 27.613 | il bordo basso del valore di martedi' 10 | sotto c'e' un buco fino a circa 27.360 |
| ES circa 7.526-7.541 | il bordo basso e il prezzo piu' scambiato di venerdi' | ES esce dal valore di venerdi' come NQ |
| ES circa 7.600 / NQ circa 28.095 | il bordo alto del blocco dei giorni bassi | rientro nella parte di valore di inizio settimana |

**Quando**: 15:30 apertura della cassa di New York · domani 17/11 dopo le 22:00 trimestrale NVDA.
**Quanto e' provato**: i valori, il regime e la velocita' sono misurati dall'indicatore e dal collettore; che il buco attiri il prezzo e' una regola del live di Fabio, non provata su NQ; gli scalini sono stati provati e smentiti come previsione.

**Le parole**: **valore** = la fascia di prezzo dove si e' scambiato il 70% del volume; **POC** = il prezzo piu' scambiato; **cassa** = la seduta ufficiale di New York, 15:30-22:00 italiane; **delta** = acquisti aggressivi meno vendite aggressive (**CVD** se sommato nel tempo); **buco (vuoto)** = fascia fra il valore di una seduta e quello di un'altra dove quasi non si e' scambiato; **choppy** = laterale, avanti e indietro.

## I Fatti

**Tab 1 · Composito** (prezzi del proprio strumento; fonte `in-breve.json`, `orderflow`)

| misura | NQZ6 | ESZ6 |
|---|---|---|
| prezzo, pannello 15:24 | 27.688,25 | 7.537,50 |
| composito tab 1, 90 barre daily di 24 ore dal 13/07, grezzo | 28.035-30.260, POC 29.517,50 | 7.580-7.815, POC 7.767,50 |
| idem aggiustato al rollover (scarto prima dell'11/09) | 28.005-30.260, POC 29.817,50 (+299,25) | 7.645-7.865, POC 7.762,50 (+67,75) |
| composito di sola cassa "90" | 52 sedute dal 03/09: 28.828-31.616, POC 29.735 | 31 sedute dal 02/10: 7.619,75-7.869, POC 7.754 |
| composito di sola cassa 20, dal 19/10 | 28.227-30.113, POC 29.840 | 7.590-7.807,25, POC 7.754 |
| zona (20 e 90 sedute, tab 1) | discount, discount, discount | discount, discount, discount |
| scalini (ultima candela chiusa) | mese pausa (ottobre: massimo piu' alto, chiude sotto: visitato, non accettato; ultimo scalino su al 30/09), settimana pausa (dentro la precedente; ultimo scalino giu' al 06/11), giorno scalino giu' (13/11): misti; niente ping-pong | mese pausa (visitato sopra e sotto, ingloba settembre; ultimo scalino su al 31/08), settimana pausa (ultimo giu' al 06/11), giorno scalino giu' (13/11): misti; niente ping-pong |

**Tab 2 · Settimana**: il valore di cassa di ogni seduta (`sedute-*.json`; shift alla lettera del live)

| seduta | NQ valore · POC · shift · delta | ES valore · POC · shift · delta |
|---|---|---|
| gio 05/11 | 26.829-27.361 · 26.900 · giu', staccato | 7.388,25-7.537,75 · 7.406 · giu', staccato |
| ven 06/11 | 27.113-27.306 · 27.175 · nessuno | 7.415,75-7.454,50 · 7.426 · nessuno |
| lun 09/11 | 27.800-28.095 · 27.940 · su, staccato · -1.302 | 7.541,75-7.600 · 7.569,50 · su, staccato · -15.579 |
| mar 10/11 | 27.613-27.861 · 27.800 · giu' · -3.379 | 7.503,50-7.538 · 7.518 · giu', staccato · +8.983 |
| mer 11/11 | 28.370-28.695 · 28.526 · su, staccato · -6.961 | 7.614-7.661 · 7.648,25 · su, staccato · -7.482 |
| gio 12/11 | 28.213-28.491 · 28.350 · giu' · -3.689 | 7.603,25-7.649,75 · 7.615,50 · giu' · +16.346 |
| ven 13/11 | 27.714-28.022 · 27.803 · giu', staccato · +987, chiude sopra il valore (28.038) | 7.526-7.575,75 · 7.541,25 · giu', staccato · +9.689, chiude sopra (7.584,75) |

**Tab 3 · Seduta**

| misura | NQZ6 | ESZ6 | fonte |
|---|---|---|---|
| notte (00:00-15:30 italiane): apertura, massimo, minimo | 28.062,50 · 28.279,25 · 27.554 | 7.577,25 · 7.614,25 · 7.520 | `oggi_notte` |
| notte: valore · POC · volume · delta | 27.612-27.955 · 27.780 · 210.471 · -3.295 | 7.529,25-7.569,50 · 7.557 · 249.532 · -2.010 | `oggi_notte` |
| dalla chiusura di cassa di venerdi' | -349,75 punti (-1,25%) | -47 punti (-0,62%) | `rendimento_dalla_chiusura_di_ieri`, 15:24 |
| rispetto al valore di venerdi' | sotto, di circa 26 punti; il framing torna a mar 10 (27.613-27.861), dentro | dentro (7.526-7.575,75), sotto il POC 7.541,25 | `giro.txt`, tab 3 |
| struttura oraria (H1) | massimi e minimi decrescenti; swing: 28.279,25 (00h), 27.853,25 (09h) / 27.658 (07h), 27.554 (13h) | massimi e minimi decrescenti; 7.614,25 (00h), 7.570,75 (09h) / 7.537,75 (07h), 7.520 (13h) | `giro.txt` |
| delta orario 10h-15h | -496, -167, -569, -214, -483, +23 | -738, -153, -132, -842, +408, +229 | `giro.txt` |
| mezz'ore 13:30-15:00: range | 154, 110, 61, 57 | 26, 18, 13, 10 | `quattro-tab.txt` |
| tape, ultimi 60 minuti chiusi | delta +92 (+0,5%), range 27.601-27.698,25 | delta +1.091 (+3,4%), range 7.524,25-7.541,75 | `giro.txt`, tape |
| CVD dalla chiusura di ieri | -3.295 (-1,6%) su 210.471 lotti; CVD al 3% del suo range, prezzo al 19% | non sul pannello | `pannello.json` |
| **regime** (indicatore) | **CHOPPY**: ultime 30 barre 14:55-15:24, efficienza 0,16 (netto 65,25 su strada 404), 3 rotture rientrate | **CHOPPY**: 14:55-15:24, efficienza 0,11 (netto 7,50 su strada 66,75), 4 rotture rientrate | `pannello.json` |
| velocita' (proxy, non la speed of tape) | barra aperta 73 lotti, percentile 0 su 60 ("morta"); barra chiusa 15:23: 261 lotti, 42° | barra aperta 167 lotti, percentile 0; barra chiusa 15:23: 545 lotti, 61° | `pannello.json` |
| grandi lotti, 10 barre | 0 da 60+ lotti | 0 da 234+ lotti | `pannello.json` |
| veti del pannello | 2: libro sottile (nessun grande lotto, velocita' al percentile 0); regime choppy | nessuno stampato | `pannello.json` |
| livello in gioco | massimo cash con VAL notte, 27.695-27.698,25, 10 punti sopra, arrivato da sotto | nessun livello depositato | `pannello.json` |
| volatilita' realizzata 4/24/48 ore (5 minuti, annua) | 25,0 / 27,1 / 27,1 | 15,6 / 14,7 / 14,7 | `ore-*.json` |

Il giro, raccolto subito dopo, da' su NQ efficienza 0,15 e velocita' "normale" (300 lotti, 53°): la barra in formazione cambia da sola, e vale il pannello delle 15:24.

**Tab 4 · Esecuzione**: nessun dato. `range-NQZ6.json` e `range-ESZ6.json` vuoti, "TAB 4 (Range) non registrata nel bridge".

## Cosa Dicono Per NQ (E Per ES)

- **La posizione nella curva** (`i-tre-modelli-del-live-q1.md`, sezione 10, `[5 · 55:05]`): tutti e due in discount. Per il framing vale il composito di sola cassa, non le barre di 24 ore (`profile-framing.md`, passo 1). NQ sta circa 540 punti sotto il VAL del composito di cassa a 20 sedute; ES circa 52. **NQ e' molto piu' in basso nella curva.**
- **Il valore scende** (passo 2): mercoledi' su e staccato, poi giovedi' e venerdi' giu', venerdi' staccato. Sui due strumenti la sequenza degli shift e' la stessa; diverge solo martedi' 10, staccato su ES e non su NQ.
- **I blocchi** (passo 3, `[1 · 24:02]`). NQ: blocco basso 27.613-28.095 (09, 10 e 13/11 si sovrappongono), POC 27.800 e 27.803 a 3 punti l'uno dall'altro, una mensola di due sedute; blocco alto 28.213-28.695 (11-12/11). ES: blocco basso 7.503,50-7.600 (09, 10, 13/11), blocco alto 7.603,25-7.661.
- **I vuoti** (passo 6, fra il VAH di una seduta e il VAL di un'altra). NQ: **28.095-28.213** (circa 118 punti fra i due blocchi) e **27.361-27.613** (fra il 05/11 e il 10/11, circa 250 punti). ES: fra i blocchi solo 7.600-7.603,25; sotto, il valore largo del 05/11 (fino a 7.537,75) tocca quello del 10/11: **nessun vuoto**. **Divergenza di struttura**: NQ ha lasciato buchi, ES ha costruito valore continuo.
- **I POC delle rotture** (passo 4, `[1 · 24:35]`): venerdi' 13/11 ha creato la rottura in giu' su tutti e due, POC NQ 27.803, ES 7.541,25. Lunedi' 09/11 aveva creato quella in su: NQ 27.940, ES 7.569,50.
- **Il delta delle sedute diverge**: su NQ quattro delle cinque sedute hanno delta negativo; su ES tre su cinque positivo (+16.346 giovedi'). Venerdi' tutti e due chiudono sopra il proprio valore con delta positivo. **Osservazione**, senza una regola che la legga.
- **Chi guida**: NQ. Ha perso il doppio in percentuale dalla chiusura di venerdi' ed e' uscito dal valore di venerdi'; ES no. Nell'ultima ora ES ha delta positivo (+1.091) con il prezzo fermo in 17 punti; NQ e' piatto (+92). **Osservazione**: delta senza progresso del prezzo, nessuna misura di assorbimento nei dati.
- **La notte**: minimi alle 13 italiane su tutti e due (NQ 27.554 sotto il VAL di martedi' 10, ES 7.520 sotto il VAL di venerdi'), poi rientro. Il live chiama il VAL "una strada" (`[1 · 1:19:30]`): per ora il bordo e' stato visitato, non accettato oltre. Il range delle mezz'ore si restringe da 154 a 57 punti (NQ) e da 26 a 10 (ES): **il ritmo si spegne**.
- **Il regime dichiarato**: CHOPPY su tutti e due, come lo misura l'indicatore (finestra 14:55-15:24). E' il regime pre-apertura, a velocita' al percentile 0: si rilegge dopo le 15:30.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 28.213-28.695, POC 28.350 e 28.526 | blocco alto 11-12/11 | rientro nel valore di meta' settimana: vorrebbe dire rottura di venerdi' smentita |
| NQ 28.095-28.213 | vuoto fra i blocchi | zona di transito, non di sosta (`profile-framing.md`, passo 6) |
| NQ 28.022 · 27.803 · 27.714 | VAH, POC (rottura), VAL di venerdi' | rientro nel valore di venerdi' (permesso); 27.803 e' la mensola con il 27.800 del 10/11 |
| NQ 27.613 · 27.554 | VAL di martedi' 10 (framing); minimo della notte | sotto, il vuoto fino a 27.361 (VAH del 05/11) |
| NQ 27.306-27.361, POC 27.175 e 26.900 | valori del 05-06/11 | i primi POC sotto il prezzo |
| ES 7.603,25-7.661, POC 7.615,50 e 7.648,25 | blocco alto 11-12/11 | come per NQ: rientro nel valore di meta' settimana |
| ES 7.575,75 · 7.541,25 · 7.526 | VAH, POC (rottura), VAL di venerdi' | il prezzo e' qui dentro: 7.526 e' il bordo da cui NQ e' gia' uscito |
| ES 7.518 · 7.503,50 | POC e VAL di martedi' 10 | il bordo basso del blocco; sotto, valore largo del 05/11 (fino a 7.537,75), niente vuoto |
| 16/11 15:30 | apertura della cassa | regime e velocita' da rileggere; i livelli "cash" del pannello prima di quest'ora non valgono |
| 17/11 prima delle 15:30 · dopo le 22:00 | trimestrali HD · NVDA (`giro.txt`, eventi) | NVDA pesa su NQ piu' che su ES |

## Cosa Non Sappiamo

- **lacuna del collettore: la tab 4** (barre range): `range-*.json` vuoti, `barre_range` vuoto, "non registrata nel bridge". Niente verso, durata e delta delle ultime barre range.
- **lacuna del collettore: il pannello di ES** ha solo regime e velocita': nessun livello depositato, nessuna riga del valore, nessun CVD, nessun veto.
- **lacuna del collettore: il composito di cassa "90"** ha 52 sedute su NQ e 31 su ES, non 90. Su NQ 6 sedute sono prima del rollover e il file non dice se sono aggiustate. Il suo VAH, 31.616, coincide con il massimo di ottobre (31.616,50): da verificare.
- **Due misure dello stesso livello** (non si sceglie): il VAL della notte e' 27.612 in `sedute` e 27.695 nel pannello; il POC della notte 27.780 contro 27.885; la sessione europea ha POC 27.658 nella riga "London" e 27.815 fra i livelli "POC Europa".
- **Livelli "cash" prima della cassa**: alle 15:24 il pannello di NQ mostra POC 27.658, VAL 27.628, VAH 27.673, massimo 27.698,25, minimo 27.612. La cassa apre alle 15:30. **Ipotesi**: una finestra di cassa all'orario estivo (13:30 UTC). Da verificare nell'indicatore; qui non si usano.
- La velocita' e' un proxy (lotti per barra), non la speed of tape. Nessuna misura di assorbimento ai bordi.
- Il file della giornata `NQZ6-2026-11-16.md` non esiste: nessun quadro di framing e COT per oggi.

## Per Il Quadro

1. **NQ guida la discesa, ES no**: NQ -1,25% e fuori dal valore di venerdi', ES -0,62% e dentro. Confrontare con la gamma: NQ sotto lo zero di tutte le scadenze (28.304) e dello 0DTE (27.960); ES nel regime "acceleratore" di X-Ray, con l'acceleratore piu' forte a 7.548 in prezzi di ES, a 10 punti dal prezzo.
2. **Confluenze NQ** (`confluenze.json`): 27.700-27.714 (strike 27.700 e VAL di venerdi'); 28.095-28.106 (VAH del 09/11, VAL della settimana del report COT del 03/11, zero gamma a 7 giorni: proprio il bordo basso del vuoto); 28.200-28.213 (call wall a 7 giorni e VAL del 12/11); 28.491-28.500 (VAH del 12/11 e call wall 0DTE). Il put wall 28.000 sta a 22 punti dal VAH di venerdi' (28.022).
3. **Confluenze ES**: 7.589,75-7.600 (VAL del 03/11, data del report COT, e VAL del composito di cassa a 20); 7.678,82-7.682,50 (flip di X-Ray e bordi del 22-23/10); 7.748-7.754,50 (freno piu' forte di X-Ray, POC dei compositi di cassa, POC della settimana del report COT del 03/11).
4. **Delta delle sedute di ES positivo, di NQ negativo**: coerente con il posizionamento COT dei due strumenti (report del 03/11)? Il regime dell'indicatore e' CHOPPY su tutti e due, misurato prima delle 15:30.
