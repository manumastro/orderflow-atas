# Fase 3 · La Gamma · 13 novembre 2026 (NQZ6 ed ESZ6)

**Stato**: parziale (la GEX viva di NQ e' ferma da circa 18 ore e mezza e non si usa; X-Ray e' fresco, ma prima della cassa il suo spot di SPX e' la chiusura di ieri)
**Dati**: `dati/in-breve.json` (gamma), `dati-ES/in-breve.json` (gamma), letture puntuali di `dati/gex-NQZ6.json` e `dati/macro.json`. Raccolta delle 15:01 italiane (`raccolta.json`), nessun errore. Freschezza: catena CME di NQ (`gex.py`) dalle 14:58 alle 15:01 italiane, open interest di ieri; X-Ray, lettore vivo (ultimo giro 6 secondi prima, 0 errori, nessuna famiglia ferma), numeri delle 14:58-14:59 italiane, cioe' 2-3 minuti; spot SPX 7.593,55 = chiusura del 12/11, fermo fino alle 15:30; superficie "observed" di oggi dalle 10:00 italiane; GEX viva di NQ all'ultimo minuto del 12/11 alle 20:25 italiane (66.911 secondi); VIX e VXN ricostruiti del 12/11 alle 20:22; Cboe (QQQ, NDX) alla chiusura del 12/11; VXN ufficiale del 12/11 alle 22:15, VIX ufficiale delle 14:46 di oggi.

**In una riga**: su NQ i dealer, se messi come si suppone di solito, frenano; su ES la stima di X-Ray li vede dalla parte che accelera; su tutti e due il mercato si muove piu' di quanto le opzioni prezzano.

## In Parole Semplici

**Il punto**: NQ ed ES oggi non dicono la stessa cosa. Su NQ la copertura dei dealer, con il segno supposto, smorza i movimenti; su ES la stima di un fornitore dice che li allunga. Nessuna delle due letture e' provata, e su NQ la copertura e' piccola rispetto agli scambi del future.

**Dal piu' ampio al piu' vicino**

1. **La paura**: il VXN (la paura sul Nasdaq) e' a 28,5, alta; il VIX (sullo S&P) a 17,8, normale.
   → Su tutti e due i prezzi si sono mossi nelle ultime 20 sedute piu' di quanto le opzioni prezzano oggi.
2. **I dealer su NQ** (chi vende le opzioni e si copre col future): con il segno supposto il prezzo sta circa 140 punti sopra lo zero gamma.
   → Sopra lo zero, in teoria, i dealer comprano sui ribassi e vendono sui rialzi: freno.
3. **I dealer su ES** (stima di X-Ray, su SPX): il prezzo sta circa 40 punti sotto il flip.
   → Sotto il flip, in teoria, i dealer inseguono il prezzo: acceleratore. Il contrario di NQ.
4. **Quanto conta su NQ**: per un movimento dell'1% i dealer dovrebbero scambiare circa 400 future, contro piu' di mezzo milione scambiati in una cassa.
   → E' poco: la gamma delle opzioni sul future NQ e' un vento leggero, non un muro.
5. **Oggi**: le opzioni che scadono stasera pesano quasi tutta la gamma di NQ della settimana, e il muro delle call a 28.500 sta a 9 punti dal bordo alto del valore di ieri.
   → E' un posto dove guardare come reagisce il prezzo, non un livello che tiene per forza.

**I prezzi da guardare**

| prezzo | cos'e' | se ci arriva |
|---|---|---|
| NQ circa 28.500 | il muro delle call, vicino al bordo alto del valore di ieri | col freno, in teoria, il movimento si esaurisce; nessuno studio lo prova |
| NQ circa 28.226-28.282 | la zona dove il segno supposto della gamma cambia | sotto, la lettura di NQ passerebbe ad acceleratore, come ES |
| ES circa 7.687 | il flip di X-Ray | sopra, la stima di ES passerebbe a freno, come NQ |
| ES circa 7.548 | dove l'acceleratore di X-Ray e' piu' forte | e' la zona dove la stima dice che la copertura spinge di piu' |

**Quando**: 15:30 apertura della cassa di New York (X-Ray riparte con il prezzo vero di SPX) · 22:00 scadono le opzioni di oggi
**Cambia idea se**: NQ scende sotto 28.226-28.282, o ES sale sopra 7.687 (le due letture tornerebbero d'accordo); X-Ray, con il prezzo vero dopo le 15:30, cambia regime.
**Quanto e' provato**: i numeri della catena sono misurati; il segno dei dealer su NQ e' supposto, su ES e' stimato da un fornitore con un metodo non pubblicato. Che freno e acceleratore allarghino o stringano la giornata, sui nostri dati di ES, non si vede ancora; nessuno studio prova i muri come supporti.

**Le parole**: **dealer** = chi vende le opzioni e si copre comprando o vendendo il future; **gamma** = quanto deve ricoprirsi il dealer quando il prezzo si muove; **zero gamma** o **flip** = il prezzo dove la copertura passa da freno ad acceleratore; **muro** = lo strike dove pesa di piu' la copertura; **implicita** = il movimento che le opzioni prezzano; **realizzata** = quello che c'e' stato.

## I Fatti

**NQ, catena CME** (`gex.py`, 14:58-15:01 italiane, open interest di ieri, 20 $ a punto; future 28.420 alle 15:00:45, bridge M1 28.419, differenza 1 punto; distanze dal bridge). GEX in milioni di $ per un movimento dell'1%.

| orizzonte | GEX A | GEX B | zero gamma A | prezzo rispetto allo zero | call wall | put wall |
|---|---|---|---|---|---|---|
| tutte | +219 | −2.201 | 28.282 | sopra, 137 punti (0,48%) | 28.500 | 28.100 |
| entro 7 giorni | +287 | −1.819 | 28.223 | sopra, 196 punti (0,69%) | 28.500 | 28.100 |
| 0DTE (scade oggi) | +241 | −1.466 | 28.226 | sopra, 193 punti (0,68%) | 28.500 | 28.100 |

- Convenzione A (fornitori, SqueezeMetrics): dealer lunghi di call, corti di put. Convenzione B [GPP]: corti di tutto; la GEX e' negativa ovunque e dice solo dove pesa: tutte 28.500, 30.000, 28.100; 0DTE 28.500, 28.375, 28.100.
- Strike pesanti (GEX netta A, OI call/put): 28.500 +82 (707/238); 28.375 +46 (295/60); 27.500 −38 (330/1.795); 28.725 +37 (297/6); 28.100 −34 (172/460); 30.000 +23 (2.157/1.241).
- Scadenze: la piu' pesante della settimana e' oggi, 13/11 (OI 14.764, GEX A +241 su +287); poi 20/11 (3.715, −16) e 16/11 (3.012, +30). La trimestrale del 18/12 ha l'OI piu' grande (18.734, GEX A −63).
- Volatilita' al prezzo e mossa attesa: 13/11 40,3%, 325 punti fino alle 22:00; 16/11 21,6%, 582; 20/11 28,4%, 1.141; 18/12 24,5%, 2.159.
- Realizzata di NQ (`in-breve`, rendimenti a 5 minuti): 4 ore 18,0%, 24 ore 26,7%, 48 ore 25,6%; 20 sedute 36,4%.
- Scala (`in-breve`, gia' calcolata): A 386 future per l'1% (284 punti), 0,07% del volume medio di cassa (534.238, 20 sedute); B 3.873 future, 0,72%.
- Completezza: quotate su opzioni 473/480 (13/11), 469/480 (16/11), 450/480 (17/11), poi 47/480 (18/11), 45/480 (20/11), 69/416 (18/12); OI non stabile su 25/11, 27/11, 11/12, 18/12; scadenza 07/12 saltata (0 quotate su 152). Volume dalla mezzanotte italiana (giorno CME).

**ES, X-Ray** (OptionsDepth su SPX, 14:58-14:59 italiane, unita' del fornitore; in prezzi di ES con la base ES−SPX 21,9 della seduta del 12/11; ES 7.645,25).

| misura | valore | in parole |
|---|---|---|
| gamma al prezzo | −103 | acceleratore |
| flip (zeri) | 7.687,35 (+42, 0,55%) e 7.826,68 | sopra il primo, freno |
| freno piu' forte / acceleratore piu' forte | 7.768,4 (+123) / 7.548,4 (−97) | dove la stima pesa di piu' |
| GEX dei market maker: 0DTE / 16-11 / 20-11 | −26,4 / +9,2 (entro l'1%: −10,2) / −31,7 | acceleratore, freno lontano, acceleratore |
| flip della prossima seduta (16/11) | 7.684,7; 7.772,8; 7.798,93 | quasi gli stessi di oggi |

- DEX accumulato oggi (delta scambiato, un flusso; positivo = ha comprato delta), 0DTE / tutte: retail −864 / +1.676; clienti professionali +751 / +1.098; firm +93 / −762; broker −17 / −300. Pressione 0DTE 53,9 (68,9 trenta minuti prima), verso non documentato.

**Volatilita'**: VXN ufficiale 28,55 (12/11 sera, fascia tesa), realizzata 20 sedute 36,4, implicita meno realizzata −7,8; skew 7,2, put care; breve contro mese −1,5, piatta. VIX ufficiale 17,8 (14:46), realizzata 23, implicita meno realizzata −5,2; skew 8,2, put care. Movimento atteso di un giorno: NQ 511 punti, ES 86 punti (`quattro_domande` -> meteo).

## Cosa Dicono Per NQ

**1. Il regime di NQ (convenzione A).** Tutte le scadenze, la settimana e lo 0DTE dicono freno: GEX positiva e prezzo sopra lo zero di 0,5-0,7%. Nessun segnale opposto dentro NQ. Il regime dice quanto, non dove ([come-si-leggono-le-opzioni-dal-vivo](../../../quant/metodo/come-si-leggono-le-opzioni-dal-vivo.md), punto 3). Lo 0DTE fa quasi tutta la GEX della settimana: cambia col prezzo e col tempo, non con posizioni nuove, e va riletto dopo le 15:30.

**2. La convenzione B.** Se i dealer fossero corti di tutto [GPP], NQ sarebbe acceleratore ovunque, e la copertura peserebbe di piu' a 28.500 e 28.100. Il segno vero non si conosce: su SPX 1996-2001, sommando call e put, i dealer risultavano corti di gamma quasi ovunque [GPP]; su SPX con i dati Cboe di solito lunghi [VAPG]. Su NQ nessuno l'ha misurato.

**3. La GEX viva non si legge.** Il suo ultimo minuto e' del 12/11 alle 20:25 italiane, con lo 0DTE di ieri e l'open interest dell'11/11. Diceva acceleratore (−228, zero 28.484). Le quattro domande di NQ (`quattro-domande-NQZ6.json`) prendono il regime e i muri da li': **non sono di oggi**, e qui si sostituiscono con `gex.py`. Che a prezzi quasi uguali il segno sia passato da −228 a +219 dice quanto conta la scadenza del giorno e l'OI nuovo: e' il modello, non un movimento dei dealer.

## X-Ray

- **Freschezza**: lettore vivo, numeri di 2-3 minuti, nessuna famiglia ferma. X-Ray e' stato riacceso alle 14:58 dopo un giorno fermo: la superficie di oggi parte dalle 10:00 italiane, quindi e' stata ripresa dallo storico del fornitore, ma se ci siano minuti mancanti fra le 10:00 e le 14:58 i dati non lo dicono.
- **Prima della cassa**: lo spot di SPX e' la chiusura di ieri (7.593,55). La gamma al prezzo usa ES meno la base di ieri; la GEX per scadenza usa lo spot fermo. E' una lettura del mattino, da rifare dopo le 15:30.
- **Segno stimato**: acceleratore al prezzo, sullo 0DTE e sulla scadenza del 20/11; freno solo sul totale del 16/11, che entro l'1% e' anch'esso negativo.
- **Livelli in ES**: flip 7.687 e 7.827, freno piu' forte 7.768, acceleratore piu' forte 7.548. Il primo flip e' 13 punti sopra il muro alto del ping-pong di ES (7.674,75).
- **Il flusso**: sullo 0DTE il retail ha venduto delta e i clienti professionali ne hanno comprato, con ES sopra la chiusura di ieri (+0,38%). E' la forma tipica (retail contro il prezzo in 33 sedute su 35, professionali col prezzo in 32 su 35) e non predice il pomeriggio per nessun gruppo ([x-ray-in-vivo](../../../quant/metodo/x-ray-in-vivo.md), "Come si leggono").
- **Riserva**: stima di un fornitore, su SPX, metodo non pubblicato, non provata. Le sue unita' non si confrontano con la GEX di NQ: conta il segno.

## NQ Ed ES Insieme

| domanda | NQ | ES | concordano? |
|---|---|---|---|
| regime al prezzo | freno (A, 0,48% sopra lo zero) | acceleratore (X-Ray, 0,55% sotto il flip) | **no** |
| 0DTE | freno (+241 A) | acceleratore (−26,4) | **no** |
| scadenza del 20/11 | −16 A (pesa poco, 45 quotate su 480) | −31,7 | si', debole |
| implicita meno realizzata | −7,8 | −5,2 | si': si muovono piu' del prezzato |
| skew | put care | put care | si' |
| paura a 30 giorni | VXN 28,55, tesa | VIX 17,8, normale | no: la paura sta sul Nasdaq |
| flusso | GEX viva ferma: non confrontabile | retail vende, pro comprano delta 0DTE | non si sa |

- La divergenza dei regimi puo' venire dalle fonti, non dai mercati: NQ e' una supposizione (A), ES una stima. In convenzione B anche NQ sarebbe acceleratore, e i due concorderebbero.
- Le distanze sono simili (circa mezzo punto percentuale dal punto di cambio) ma di verso opposto: basta un movimento di circa 0,5% al ribasso perche' NQ passi ad acceleratore, o al rialzo perche' ES passi a freno.
- Chi guida: **nessun paper misura chi guida fra ES e NQ**; nei paper le differenze fra indici sono differenze di partecipanti ([opzioni-fra-indici](../../../quant/paper/ricerche/2026-11-09-opzioni-fra-indici.md), "Dove si contraddicono"). Dalla chiusura di ieri ES +0,38%, NQ +0,11%: un'**osservazione**, non una misura di guida.

## Le Quattro Domande

- **Regime**: NQ freno (`gex.py`, non la GEX viva ferma), ES acceleratore: segnali opposti fra i due. Ipotesi D: su 42 sedute di ES il regime 0DTE delle 9:35 non ha allargato la giornata (0,55 contro 0,74 del movimento atteso, p 0,24, verso opposto al video). Non provato.
- **Meteo**: implicita meno realizzata −7,8 su NQ e −5,2 su ES, sotto −2 tutte e due: il mercato si muove piu' del prezzato (soglia convenzionale, non provata). Skew put care su entrambi.
- **Muri sul bordo del valore**: NQ, call wall 28.500 a 9 punti dal VAH di ieri (28.491), con freno in A; zero gamma 0DTE e della settimana (28.223-28.226) a 10-13 punti dal VAL di ieri (28.213). ES: nessun livello entro 6 punti da un bordo. Ipotesi E: un caso solo dal 23/10, non provata.
- **Grilletto**: e' l'order flow, non le opzioni.

## I Livelli E Le Date

| prezzo o data | da dove viene | a cosa serve arrivarci |
|---|---|---|
| NQ 30.000 | strike con l'OI di call piu' grande (2.157), soprattutto trimestrale | posizionamento lontano, fuori dal movimento atteso di oggi |
| NQ 28.725 | strike pesante, quasi solo call (+37) | posizionamento sopra il valore |
| NQ 28.500 | call wall di tutti gli orizzonti, peso B massimo, a 9 punti dal VAH di ieri | dove si guarda l'esaurimento col freno o lo sfondamento con l'acceleratore (ipotesi E) |
| NQ 28.375 | strike pesante (+46 su tutte le scadenze, convenzione A; nello 0DTE pesa in convenzione B), vicino al POC della notte (28.365) | posizionamento dentro il valore |
| NQ 28.223-28.282 | zero gamma A (settimana e 0DTE 28.223-28.226, tutte 28.282) | sotto, il regime supposto passa ad acceleratore |
| NQ 28.100 | put wall di tutti gli orizzonti, put 460 | posizionamento; 86 punti sopra il muro basso del ping-pong |
| NQ 27.500 | strike con l'OI di put piu' grande vicino (1.795) | posizionamento, fuori dalla mossa di oggi |
| ES 7.826,7 / 7.768,4 | secondo flip / freno piu' forte (X-Ray) | sopra 7.768 la stima e' di nuovo dove la copertura frena di piu' |
| ES 7.687,4 | primo flip (X-Ray), vicino al POC di cassa del 22/10 (7.690) | sopra, ES passa a freno nella stima |
| ES 7.548,4 | acceleratore piu' forte (X-Ray) | dove la stima dice che la copertura spinge di piu' |
| oggi 15:30 | apertura della cassa | X-Ray con lo spot vero; si rilegge il regime |
| oggi 22:00 | scadenza dello 0DTE | la gamma di NQ della settimana scende quasi a zero (resta +46 su 287) |
| 20/11 | terzo venerdi', scadenza mensile; su SPX alle 15:30 italiane | finestra dell'ipotesi C [BTW], dal giovedi' sera 19/11; non provata |

Nessun paper prova zero gamma, muri o strike pesanti come supporti o resistenze (opzioni-gamma-es, finding 6).

## Cosa Non Sappiamo

- Il segno dei dealer su NQ (supposto, A) e su SPX (stimato da OptionsDepth): la divergenza fra i due regimi puo' essere tutta nella convenzione.
- I paper, come ipotesi: [BB] gamma alta dei dealer, giorno dopo piu' calmo, ma sugli indici il segno e' assunto; [BDLM] il momento dell'ultima mezz'ora sui future S&P c'e' solo con gamma negativa (su NQ c'e' in generale, t 7,97); [VAPG] effetto mediano piccolo. Niente di questo dice cosa fa NQ oggi.
- La trimestrale di dicembre, la scadenza con piu' OI, ha 69 opzioni quotate su 416 e l'OI ancora in crescita: la sua GEX (−63) e quella di "tutte" sono parziali. Le settimanali dal 18/11 hanno meno del 10% di quotazioni.
- La scala dice che la copertura sulle opzioni CME di NQ e' piccola (0,07-0,72% del volume); la copertura delle opzioni su QQQ e NDX non e' qui dentro.
- lacuna del collettore: la GEX viva di NQ ferma dal 12/11 alle 20:25 italiane e' passata alle quattro domande di NQ (regime, muri, prezzo 28.415,25 di ieri) senza un avviso di eta'.
- lacuna del collettore: VIX e VXN ricostruiti dalla catena fermi al 12/11 sera; manca una lettura di oggi da confrontare con gli ufficiali.
- lacuna del collettore: per X-Ray riacceso alle 14:58 non c'e' la prima colonna dell'archivio di oggi ne' il conto dei minuti mancanti; il DEX accumulato puo' contenere la colonna anomala della partenza.
- lacuna del collettore: il flusso per gruppo contro lo storico ("a quest'ora", "oltre il prezzo", `/api/flusso`) non e' in `dati/`; il DEX grezzo dice soprattutto come si e' mosso il prezzo.
- lacuna del collettore: la GEX di QQQ e NDX dal Cboe non e' in `dati/` (ci sono solo le volatilita' a 30 giorni, di ieri).

## Per Il Quadro

- **I regimi divergono**: NQ freno (A, 28.282 lo zero), ES acceleratore (X-Ray, 7.687 il flip). Confrontare con chi ha guidato nell'order flow della mattina; da rileggere dopo le 15:30 con X-Ray sullo spot vero.
- **Muri sul bordo del valore, col regime**: NQ call wall 28.500 a 9 punti dal VAH di ieri 28.491, freno in A (in B acceleratore); NQ zero gamma 0DTE 28.223-28.226 a 10-13 punti dal VAL 28.213. Ipotesi E, non provata.
- **Strike pesanti contro COT e valore**: NQ 28.500, 28.375 (POC della notte 28.365), 28.100, 27.500, 30.000; ES 7.687 (POC di cassa del 22/10), 7.768 (VAL di cassa del 21/10).
- **Meteo**: implicita sotto la realizzata su NQ (−7,8) e ES (−5,2), VXN teso contro VIX normale: coerente con la macro (paura concentrata sul Nasdaq)?
