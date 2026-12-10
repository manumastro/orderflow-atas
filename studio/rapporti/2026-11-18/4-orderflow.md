# Fase 4 · Order Flow · 2026-11-18

**Stato**: parziale (manca la tab 4: barre range non registrate per nessuno dei due; il pannello di ES e' quasi vuoto; i livelli "di ieri" del chart NQ M1 non sono affidabili, storico di 1 giorno)
**Dati**: `dati/` (NQZ6) e `dati-ES/` (ESZ6): `in-breve.json` (orderflow), `pannello.json`, `quattro-tab.txt`, `giro.txt`, `confluenze.json`, `ore-*.json`, `range-*.json`. Seconda raccolta, `raccolta.json` "2026-11-18 15:22 ora italiana" (pannello e sedute 15:21, giro 15:22; tutte le fonti "ok"); la prima raccolta in `dati/precedenti/1521/` non e' usata. La cassa di New York non era ancora aperta (apre alle 15:30 italiane): `oggi_cassa` e' vuota, oggi c'e' solo la notte.

**In una riga**: cinque giorni di valore in discesa e staccato su tutti e due; stanotte NQ e' rimbalzato sopra il valore di ieri, ES e' rimasto sul suo bordo alto; al momento della raccolta il mercato era in bilancia su entrambi.

## In Parole Semplici

**Il punto**: la settimana e' stata di vendite su tutti e due, con ogni giorno scambiato piu' in basso del precedente. Stanotte NQ e' risalito piu' di ES e guida il rimbalzo, ma su ES gli acquisti aggressivi non sono riusciti a sollevare il prezzo: i due non raccontano la stessa storia.

**Dal piu' ampio al piu' vicino**

1. **I tre mesi**: tutti e due stanno sotto la zona dove si e' scambiato di piu' negli ultimi 90 giorni.
   → Il prezzo e' "a sconto" rispetto al suo valore recente: il grosso degli scambi e' molto piu' in alto.
2. **Le settimane**: il mese e la settimana sono in pausa, solo il giorno ha fatto un altro gradino in giu'.
   → La struttura lunga non e' allineata con quella breve: e' una descrizione, non dice cosa succede dopo.
3. **I giorni**: da venerdi' 13 a martedi' 17 ogni giorno ha scambiato in una fascia piu' bassa e separata dalla precedente, su tutti e due.
   → Chi vende ha spostato il valore in basso tre volte di fila, senza mai tornare dentro il giorno prima.
4. **La notte**: NQ e' risalito sopra la fascia di ieri (circa +0,5%), ES e' fermo sul bordo alto della sua (circa +0,1%).
   → NQ guida il rimbalzo; ES no. Ieri ES ha fatto il minimo delle ultime 20 sedute, NQ no.
5. **Adesso (15:21)**: tutti e due in bilancia, il prezzo va avanti e indietro senza direzione; su NQ gli scambi sono pochi e lenti.
   → L'indicatore misura un mercato che aspetta l'apertura delle 15:30, non uno che spinge.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 27.117 / ES circa 7.372 | il bordo alto della fascia piu' scambiata di ieri | NQ ci tornerebbe dentro; ES e' gia' li', e sopra comincerebbe ad accettare prezzi piu' alti |
| NQ circa 27.240-27.270 / ES circa 7.424-7.434 | la fascia di lunedi' (bordo basso e prezzo piu' scambiato) | il primo valore dei giorni scorsi da riconquistare, sopra il vuoto lasciato da martedi' |
| NQ circa 26.975 / ES circa 7.348 | il prezzo piu' scambiato di ieri | un ritorno li' cancellerebbe il rimbalzo della notte |

**Quando**: 15:30 apertura della cassa · 20:00 verbali della Fed (impatto alto)
**Cambia idea se**: NQ torna dentro la fascia di ieri e ES ci scende dentro (il rimbalzo si spegne); oppure ES accetta sopra 7.372 con NQ sopra 27.240 (i due si riallineano verso l'alto).
**Quanto e' provato**: le fasce di valore, il saldo fra compratori e venditori e il regime sono misurati dall'indicatore; il loro significato per il prezzo viene dal metodo del live, non da uno studio. Gli "scalini" sono stati provati su NQ 2017-2024 e non prevedono il verso.

**Le parole**: **valore** = la fascia dove passa il 70% degli scambi della seduta; **prezzo piu' scambiato** (POC) = il prezzo con il volume piu' alto; **staccato** = la fascia di oggi non tocca quella di ieri; **delta** = acquisti aggressivi meno vendite aggressive; **bilancia** = il prezzo oscilla senza fare strada; **vuoto** = prezzi fra due giorni dove si e' scambiato poco.

## I Fatti

**Tab 1, composito** (fonte `in-breve.json` orderflow, raccolta 15:21-15:22; punti di ciascuno strumento)

| | NQZ6 | ESZ6 |
|---|---|---|
| ultimo (15:21) | 27.218 | 7.371,75 |
| tab 1, 90 barre Daily di 24 ore (grezzo) | valore 27.860-30.260, POC 29.517,5 -> discount | 7.570-7.825, POC 7.767,5 -> discount |
| tab 1, aggiustato al rollover | +299,25: 27.785-30.255, POC 29.817,5 -> discount | +67,75: 7.640-7.885, POC 7.762,5 -> discount |
| cassa 20 sedute (dal 21/10) | 26.659-29.011, POC 28.314 -> **fair value** | 7.544-7.807,25, POC 7.690 -> **discount** |
| cassa "90" (54 sedute NQ dal 03/09, 33 ES dal 02/10) | 28.619-31.616, POC 29.735 -> discount | 7.597,5-7.869, POC 7.754 -> discount |
| posizione nel range di 20 sedute (`giro.txt`) | 22% (min 26.366,5, max 30.178) | 13% (min 7.308 = ieri, max 7.819,5) |
| scalini (mese / settimana / giorno) | pausa / pausa / scalino giu -> misti | pausa / pausa / scalino giu -> misti |
| mese di ottobre | massimo piu' alto, chiude sotto il massimo di settembre: visitato, non accettato | visitati sia sopra sia sotto settembre, chiude dentro |
| ping-pong | nessuno: il 17/11 e' uno scalino | nessuno |
| volatilita' realizzata 20 giornate | 36,7 | 23,7 |

**Tab 2, settimana: il valore di cassa di ogni giorno** (`sedute-*.json`, cassa 15:30-22:00 italiane)

| giorno | NQ valore, POC, delta | ES valore, POC, delta | valore |
|---|---|---|---|
| mer 11 | 28.370-28.695, 28.526, -6.961 | 7.614-7.661, 7.648,25, -7.482 | su, staccato |
| gio 12 | 28.213-28.491, 28.350, -3.689 | 7.603,25-7.649,75, 7.615,5, +16.346 | giu |
| ven 13 | 27.714-28.022, 27.803, +987 (chiude sopra) | 7.526-7.575,75, 7.541,25, +9.689 (chiude sopra) | giu, staccato, shift |
| lun 16 | 27.240-27.530, 27.270, -6.817 | 7.424,25-7.494,75, 7.434, +7.374 | giu, staccato, shift |
| mar 17 | 26.759-27.117, 26.975, -3.067 | 7.322,25-7.372,5, 7.348,5, +16.645 | giu, staccato, shift |

Delta delle barre Daily di 24 ore (tab 1): NQ negativo tutti i giorni dal 12 (lun 16 -10.585); ES positivo tutti i giorni (mar 17 +18.236).

**Tab 3, seduta** (notte = dalle 00:00 alle 15:30 italiane, `oggi_notte`; pannello alle 15:21)

| | NQZ6 | ESZ6 |
|---|---|---|
| notte: estremi, valore, POC | 27.093-27.609,75; 27.174-27.388; POC 27.219 | 7.362,25-7.434,75; 7.375,75-7.413; POC 7.400 |
| notte: delta su volume | -1.391 su 214.651 | -71 su 287.921 |
| prezzo e valore di ieri | sopra di 100,75 (VAH 27.117) | dentro, sul bordo alto (VAH 7.372,5) |
| dalla chiusura di ieri | +133,5 (+0,49%) | +8,25 (+0,11%) |
| London (pannello) | prezzo sotto il valore London 27.267-27.405, POC 27.289 | non misurato (pannello vuoto) |
| struttura H1, ultimi due swing | massimi e minimi crescenti | massimi e minimi decrescenti |
| delta orario 13h, 14h, 15h | -1.293, +227, -383 | -374, -1.482, -567 |
| CVD dalla chiusura di ieri | -1.867 (-0,7%) su 259.937 lotti; CVD all'1% del suo range, prezzo al 31% | non misurato |
| regime (30 barre 14:52-15:21) | BALANCE, efficienza 0,24 (netto 83 su strada 352,5), 0 rotture rientrate | BALANCE, efficienza 0,25 (netto 16,5 su 64,75), 1 rottura rientrata |
| velocita' (proxy, `pannello.json` 15:21) | "morta", 20° percentile; barra chiusa 15:20 al 51°; 0 big trade da 60+ | "normale", 47°; barra chiusa al 64°; 0 big trade da 250+ |
| velocita' (`giro.txt` 15:22) | "normale", 31° percentile | "normale", 63° percentile |
| livello in gioco | mensola di 4 minimi + POC notte 27.220, prezzo 2 sotto, arrivato da sopra | nessun livello depositato |
| veti | 1: nessun big trade e velocita' al 20° percentile, libro sottile | nessuno misurato |
| volatilita' realizzata 4 / 24 / 48 ore | 17,7 / 40,1 / 36,2 | 12,0 / 24,3 / 22,1 |

**Tab 4, esecuzione**: non registrata nel bridge per nessuno dei due; `range-NQZ6.json` e `range-ESZ6.json` vuoti. Il tape M1 15:17-15:21: NQ 27.210-27.231, delta per barra fra -38 e +11; ES 7.371,25-7.374,5, fra -43 e +47 (`giro.txt`).

## Cosa Dicono Per NQ (ed ES)

1. **Dove concordano: il valore si e' spostato in basso tre volte, staccato.** Venerdi', lunedi' e martedi' hanno VAL e VAH piu' bassi del giorno prima e non si sovrappongono: e' lo **shift** del live `[1 · 22:13 - 24:08]`, e non c'e' blocco da unire (passo 3 del framing). Su tutti e due il prezzo e' in discount rispetto al composito di 90 giorni (tab 1, sezione 10 di `i-tre-modelli-del-live-q1.md`), dove il live dice che "e' basso nella curva" `[5 · 1:01:05]`.
2. **Dove divergono: il delta.** Su NQ il delta di cassa e' negativo nei giorni di discesa (lun -6.817, mar -3.067): prezzo e aggressori nello stesso verso. Su ES il delta e' positivo in tutte e tre le sedute di shift (mar +16.645) mentre il valore scende: gli acquisti aggressivi sono stati assorbiti da venditori passivi. **Osservazione**: nessuno studio del repository misura cosa segua a questa divergenza.
3. **Chi guida: NQ, in tutti e due i versi.** Dal POC dell'11 al POC del 17 NQ perde circa il 5,4%, ES circa il 3,9%. Stanotte NQ recupera +0,49% contro +0,11%, ha minimi e massimi orari crescenti (ES decrescenti) e sta sopra il valore di ieri, mentre ES e' sul suo VAH. Ma ieri ES ha fatto il minimo delle 20 sedute (7.308) e NQ no (26.658,5 contro 26.366,5 di inizio novembre): sui minimi NQ ha tenuto meglio. **Osservazione**, con la notizia nel calendario: trimestrale NVDA dopo le 22:00 del 17/11.
4. **Il composito di 20 sedute separa i due.** NQ e' in fair value (27.218 dentro 26.659-29.011), ES in discount (sotto 7.544): il valore di 20 sedute di NQ e' piu' largo perche' include il minimo di inizio novembre.
5. **I vuoti** (passo 6 del framing, fra il VAH di una seduta e il VAL della successiva): NQ 27.117-27.240 (mar/lun), 27.530-27.714 (lun/ven), 28.022-28.213 (ven/gio); ES 7.372,5-7.424,25, 7.494,75-7.526, 7.575,75-7.603,25. La notte ha gia' scambiato dentro il primo vuoto su tutti e due (NQ valore notturno 27.174-27.388, ES 7.375,75-7.413): non e' piu' un vuoto pulito.
6. **Il regime, come lo misura l'indicatore**: BALANCE su tutti e due alle 15:21, efficienza circa 0,25. Per il framing, dentro il valore e in bilancia vale il modello mean reverting, dal bordo al POC (passo 5). NQ ha il veto del libro sottile e il CVD all'1% del suo range con il prezzo al 31%: il prezzo ha tenuto meglio del saldo degli aggressori dalla chiusura di ieri. E' misurato prima dell'apertura: il regime si rilegge dopo le 15:30.
7. **Gli scalini** sono misti su tutti e due (mese e settimana in pausa, giorno scalino giu): descrizione della struttura, non previsione (`quant/studi/scala-dei-tre-tempi`, smentito su NQ 2017-2024).

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 27.803 / ES 7.541,25 | POC del 13/11, la seduta che ha aperto la serie di valori staccati (il "POC della rottura", `[1 · 24:35]`) | il primo livello che il live dice si ritrova sulla via del ritorno: dice se lo shift si chiude |
| NQ 27.530-27.714 / ES 7.494,75-7.526 | vuoto lun/ven | zona di transito: attraversata in fretta o respinta al bordo |
| NQ 27.289 (London POC), 27.270 (POC lun) / ES 7.434 (POC lun) | pannello; `sedute-*.json` | riconquista del valore di lunedi'; ES 7.434 coincide con l'acceleratore piu' forte di X-Ray 7.434,75 (`confluenze.json`) |
| NQ 27.240 / ES 7.424,25 | VAL di lunedi' | bordo basso del valore di lunedi': la "strada" del live `[1 · 1:19:30]` |
| NQ 27.219-27.220 / ES 7.400 | POC della notte (NQ: anche la mensola in gioco) | il centro della notte: in bilancia, il punto verso cui il modello mean reverting riporta |
| NQ 27.117 / ES 7.372,5 | VAH di ieri | dentro o fuori il valore di ieri: per ES e' il prezzo di adesso |
| NQ 26.975 / ES 7.348,5 | POC di ieri | ritorno al centro di ieri: annulla il rimbalzo notturno |
| NQ 26.759 / ES 7.322,25 | VAL di ieri | sotto, nuovo valore piu' basso: lo shift continua |
| NQ 26.366,5 / ES 7.308 | minimo delle 20 sedute | ES l'ha fatto ieri; per NQ e' ancora lontano |
| 18/11 15:30 | apertura della cassa | si riempie `oggi_cassa`, si rilegge il regime |
| 18/11 20:00 | verbali del FOMC del 28/10 (impatto alto) | evento dentro la cassa |
| 19/11 14:30 | Philly Fed e sussidi | prima dell'apertura di domani |

## Cosa Non Sappiamo

- **Lacuna del collettore: la tab 4 (Range)** non e' registrata nel bridge per nessuno dei due strumenti; `range-*.json` vuoti: niente verso, durata e delta delle barre range, niente metro "veloce o lenta".
- **Lacuna del collettore: il pannello di ES** dice solo "nessun livello depositato": niente valore London, CVD, livello in gioco, veti; il regime e la velocita' di ES vengono dalle righe di analisi.
- **Lo storico del chart NQ M1 della tab 3 e' di 1 giorno** (dal 17/11, prima 40). Si vede nei livelli del pannello: "VAH cash ieri" 27.160 e "VAL cash ieri" 26.669 contro 27.117 e 26.759 di `sedute-NQZ6.json`; "max cash ieri" 27.424 contro 27.351; "VAL notte" 27.093 (e' il minimo della notte) e "VAH notte" 27.428 contro 27.174 e 27.388 di `oggi_notte`; "max cash" 27.326 e "min cash" 27.210 etichettati cassa prima dell'apertura. Nel rapporto valgono `sedute-NQZ6.json` per le sedute chiuse; le righe VALORE "PD CASH" e "LUNEDI CASH" del pannello coincidono con le sedute. Mancano sul chart il framing piu' indietro di due sedute.
- **Il composito di cassa "90"** ha 54 sedute per NQ e 33 per ES, non 90: si sta riempiendo con l'archivio.
- **Due istanti diversi**: il pannello delle 15:21 da' a NQ velocita' "morta" (20° percentile) e il veto; il giro delle 15:22 la da' "normale" (31°). La barra era in formazione: si citano tutte e due.
- `raccolta.json` dice 15:22, non le 15:24 indicate dall'orchestratore; gli scalini ci sono (`scalini-*.json`).
- Il senso del delta positivo di ES con il prezzo in discesa (assorbimento) e' un'interpretazione del metodo, non provata.

## Per Il Quadro

1. **Gamma contro valore**: il muro put 27.000 di NQ e' a 25 punti dal POC di ieri 26.975; il VAL di lunedi' 27.240 e' a 10 punti dallo strike pesante 27.250; il VAL di ieri 26.759 e' vicino allo strike 26.750. Su ES il POC di lunedi' 7.434 coincide con l'acceleratore piu' forte di X-Ray. Il regime di gamma dice acceleratore, l'order flow dice bilancia: chi ha ragione dopo le 15:30?
2. **COT contro discount**: tutti e due sono nella parte bassa della curva di 90 giorni; e' coerente con il posizionamento dei grandi speculatori nel report COT della fase 2?
3. **Macro contro la divergenza NQ/ES**: il rimbalzo notturno di NQ (+0,49%) contro ES (+0,11%) dopo la trimestrale NVDA, e Waller alle 13:20 (ora 13 di NQ -1.293 di delta): la fase 1 spiega perche' guida NQ?
4. **Il delta positivo di ES** in tre giorni di shift giu: compatibile con coperture o assorbimento istituzionale descritti dalle altre fasi?
