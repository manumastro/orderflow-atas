# Sorveglianza Del Tape: Dai Livelli Alla Lettura Sul Chart

> [AGENTS.md](../../../AGENTS.md) › [Documentazione](../../indice-docs.md) › [Capitolo](../indice-ricerca-e-studi.md) › [Indice](indice-procedure-archiviate.md) › **Sorveglianza Del Tape: Dai Livelli Alla Lettura Sul Chart**

**Archivio / fonte di ricerca, non istruzione operativa.** Il testo conserva la metodologia, le prove e le decisioni del periodo in cui è stato scritto. Dall'11 ottobre 2026 il metodo quantitativo istituzionale prevale; dal 16 ottobre le letture sono solo descrittive. Nessuna riapertura di studi, segnali o condizioni armate.

> **FASE CHIUSA, 20 settembre 2026.** Questo documento descrive la sorveglianza a **condizioni
> armate** — `scenari.py`, `sveglia_tape.py`, `sveglia_movimento.py`, `/accendi`, `/spegni` — che
> **non e' piu' l'impianto attivo**. Al suo posto c'e'
> [`il-contesto-vivo.md`](../../04-manuale-tecnico/atas-e-bridge/il-contesto-vivo.md): un processo solo, che non giudica e non avvisa,
> e tiene aggiornati i livelli vivi e il pannello.
>
> Resta qui come evidenza, e per **le sette prove che una condizione deve passare prima di essere
> armata**: se un giorno si riarma qualcosa, quelle valgono ancora. Non si estende e non si riapre
> senza richiesta esplicita.


Procedura standard di studio per una seduta. Chiude il cerchio fra le tre cose che finora stavano
separate: l'analisi che deriva i livelli, il chart che li disegna, e il tape che li mette alla
prova minuto per minuto.

La divisione dei ruoli e' il punto: **gli scenari li scrive l'analisi prima della seduta, il
motore li valuta, l'annotazione riporta la lettura sul chart.** Il giudizio non e' mai codice
fisso: e' un file che si riscrive ogni volta guardando il contesto di quel giorno.

Prerequisiti: [`profile-framing.md`](../../06-lettura-dal-vivo/procedure/profile-framing.md) per derivare i livelli,
[`livelli-sul-chart.md`](../../04-manuale-tecnico/atas-e-bridge/livelli-sul-chart.md) per come arrivano sul chart,
[`../giornate/come-si-scrive-una-giornata.md`](../../research/giornate/come-si-scrive-una-giornata.md) per dove
finisce il risultato.

## Il Giro Completo

```text
1. analisi          il profilo delle sedute passate produce i livelli del giorno
2. file             i livelli si scrivono in docs/research/giornate/livelli-AAAA-MM-GG.json
3. chart            bridge.py levels --file li spinge, l'indicatore li disegna
4. scenari          l'analisi scrive in scenari-AAAA-MM-GG.json cosa si aspetta, come condizioni
5. motore           scenari.py le valuta a ogni barra chiusa e, quando una scatta, annota da solo
6. sveglia          sveglia_tape.py resta acceso in parallelo per cio' che non avevamo previsto
7. lettura          l'analisi guarda con calma e, se conclude qualcosa di nuovo, annota a mano
8. giornata         a fine seduta il diario diventa la cronaca in AAAA-MM-GG.md
```

Il punto 2 e' la chiave: **il file dei livelli e' l'unica fonte**, letta sia da chi disegna sia da
chi sorveglia. Senza, le due cose divergono e il monitor guarda livelli diversi da quelli che vedi.

## 0bis. L'Avviso Arriva Prima Dell'Analisi

Chi opera non deve aspettare che l'agente scriva. Quando il tape fa qualcosa, `avviso.py` lo porta
in tre posti, e ognuno serve a un momento diverso:

| dove | a cosa serve |
|---|---|
| **notifica di sistema macOS**, con suono | compare sopra ad ATAS: e' l'unica che si vede **senza guardare** |
| `~/.fabio-avvisi.log` | `tail -f ~/.fabio-avvisi.log` in un terminale a fianco — la cronologia della seduta |
| stdout | resta come prima, ed e' cio' che legge l'agente |

**Cosa notifica e cosa no.** Le righe di presidio ordinario cominciano con due spazi e restano
solo a video: una notifica al minuto smette di essere un avviso. Arrivano sullo schermo gli
attraversamenti (`>>>` e `!!!`), gli avvicinamenti, l'apertura e la chiusura di un presidio, i
`GUARDA` della sveglia, gli **scenari che scattano** — col loro `verso` in testa — e gli
**scenari rotti**, con un suono diverso.

`--silenzioso` spegne le notifiche e lascia solo stdout.

L'avviso **non conclude**: e' la stessa riga grezza che vede l'agente, che arriva prima. La lettura
ragionata viene dopo e non toglie niente all'avviso.

---

## 0. Il Giro D'Orizzonte

Prima di tutto il resto, e prima di **ogni** risposta durante la seduta. Fino al 10
ottobre 2026 arrivava da solo: un hook `UserPromptSubmit` lo eseguiva a ogni messaggio e ne
infilava lo stdout nel contesto (`.claude/hooks/giro-orizzonte.sh`, mezzo secondo). Dall'11
ottobre l'hook e' spento, e si lancia a mano:

```bash
python3 FabioOrderFlow/tools/giro_orizzonte.py
```

Stampa in un colpo solo le otto cose che vanno guardate: bridge e contratto, "dove eravamo" dal
file della giornata, le correzioni gia' fatte oggi, il framing di ieri, **cosa e' gia' scattato
letto dal diario**, gli scenari armati col loro verso, il tape con le finestre a 15-30-60 minuti,
e il profilo della seduta globex in corso.

Esiste per una ragione sola: la regola *"guarda sempre il contesto completo"* non sopravvive se
costa sei comandi. Ne costa uno. L'obbligo e' in
[`CLAUDE.md`](../../../CLAUDE.md), sezione *"Il Giro D'Orizzonte, Prima Di Ogni Risposta"*.

---

## 1-2. I Livelli, In Un File Per Giornata

Un array JSON in `docs/research/giornate/livelli-AAAA-MM-GG.json`, un oggetto per livello:

```json
{
  "price": 29306,
  "label": "VAL lun · test 07:19 senza compratori",
  "color": "#81C784",
  "style": "solid",
  "width": 2,
  "note": "1.561 lotti con delta -31: nessuno ha comprato."
}
```

L'etichetta porta **la misura, non solo il nome**; la `note` non viene disegnata e tiene il
ragionamento per esteso. Le regole complete stanno in
[`livelli-sul-chart.md`](../../04-manuale-tecnico/atas-e-bridge/livelli-sul-chart.md).

Il file resta nel repository: e' il documento di cosa si guardava quel giorno, e serve a rileggere
la giornata sapendo quali livelli erano attivi.

## 3. Spingerli Sul Chart

```bash
python3 FabioOrderFlow/tools/bridge.py levels --file docs/research/giornate/livelli-2026-09-15.json
```

`POST /levels` **sostituisce l'intera lista**. E' voluto: il file e' la fonte, il chart ne e' il
riflesso.

## 4. Scrivere Gli Scenari Della Seduta

**E' il passo che conta.** Le condizioni non stanno nel programma: stanno in
`docs/research/giornate/scenari-AAAA-MM-GG.json`, e **le scrive l'analisi ogni volta**, guardando il
contesto di quel giorno — il posizionamento istituzionale, il profilo delle sedute passate, la
struttura della mattina, cosa ci si aspetta che succeda.

Il programma e' solo il motore. Cosi' il segnale che compare a schermo **non e' generico**: e' gia'
lo scenario che avevamo previsto, col nome che gli avevamo dato e con l'attesa scritta accanto.

```json
{
  "nome": "B1 - cede il bordo basso del range",
  "quando": "chiude_sotto(29236) and vol >= p95vol and delta <= -p95delta",
  "prezzo": 29236,
  "tipo": "rottura",
  "testo": "B1: perso il bordo basso della sega 29236-29285",
  "attesa": "prossimo appoggio 29224, poi il blocco 29175-29224 dove lunedi c'erano 18.540 lotti."
}
```

- **`nome`** identifica lo scenario nei log e nel diario.
- **`sigla`** e' cio' che compare sul chart, e **deve dirsi da sola**: `accetta`, `cede il bordo
  basso`, `entra nel vuoto`. Non lettere o codici — `? A2` su una riga non significa niente per chi
  guarda il grafico mentre opera. Quando la sigla finisce appesa al livello di quel prezzo, il
  prezzo dentro la sigla e' ridondante: su 29400 basta `? riprende`.
- **`quando`** e' una espressione valutata su un contesto ricco. Nessun accesso a moduli o
  builtin: solo le variabili documentate.
- **`testo`** compare sul chart appena la condizione scatta.
- **`attesa`** e' cosa ci aspettiamo dopo. Finisce nella misura dell'annotazione, quindi nel
  diario, e a fine giornata si puo' verificare se e' successo.
- **`una_volta`**, vero di default: uno scenario scatta una volta sola.

### Il contesto disponibile

`./scenari.py --variabili` lo elenca. Le famiglie sono sei, e coprono proprio cio' che una barra
singola non sa:

| Famiglia | Esempi |
|---|---|
| La barra | `o h l c vol delta pos ora` |
| Soglie della seduta | `p95vol p75vol p95delta`, ricalcolate a ogni giro |
| Finestre mobili | `d30 v30 dpct30` — il delta in percentuale del volume su 15, 30, 60 minuti |
| Struttura | `max3 min10 massimi_calanti(n) minimi_crescenti(n)` |
| Livelli e loro memoria | `chiude_sotto(p) tocca(p,d) test_vol(p) test_prec_vol(p)` |
| Accettazione e orologio | `minuti_sotto(p,n) vol_sopra_pct(p,n) dopo("15:30") ivb_alto` |

`test_prec_vol(p)` merita una riga a parte: confronta il passaggio in corso su un livello con quello
precedente sullo stesso livello. E' la lettura piu' utile che si possa fare — *"2.289 lotti contro i
1.561 di prima"* — e finora si poteva fare solo a mano.

### Le Prove Che Una Condizione Deve Passare Prima Di Essere Armata

**Ogni setup ha un sosia:** un movimento che produce gli stessi numeri e significa il contrario.
Una condizione non e' la *descrizione* del setup — e' il **test che lo separa dal suo sosia**. Se
non lo separa, scattera' sul sosia, e scattera' proprio quando il sosia e' piu' frequente del
setup.

Il 16 settembre `fade del VAH` era scritto
`h > 29335 and c < 29335 and pos <= 0.3 and vol >= p75vol and delta <= -p75delta`. Descrive
correttamente un rifiuto del bordo alto del valore. Descrive **altrettanto correttamente** una
rottura del bordo dall'alto verso il basso, che e' il suo esatto contrario. Alle 08:27 il prezzo,
che stava fuori dal valore da tutta la notte, e' semplicemente rientrato: la barra ha aperto a
29.340 sopra il bordo ed e' caduta dentro. Sul chart e' comparso `[SHORT · MEAN REVERTING]` su una
rottura. Nessuna delle quattro difese della sezione precedente poteva accorgersene: la condizione
non era **rotta**, era **sbagliata**, e le difese controllano solo che sia eseguibile.

Le prove sono sei, e **nessuna e' facoltativa**.

| | la prova | come si fa |
|---|---|---|
| 1 | **Da che parte arriva il prezzo** | ogni condizione su un livello vincola il lato di arrivo: `o` rispetto al livello, piu' `minuti_sotto(L, n)` per il contesto che precede. Senza, rifiuto e rottura sono indistinguibili |
| 2 | **Il sosia e' dichiarato** | si scrive in `attesa` qual e' il movimento che somiglia al setup e significa il contrario, e si verifica che la condizione sia **falsa** su di lui |
| 3 | **Il `verso` risale a una riga della fonte** | se non si sa dire da quale riga del dossier discende il permesso, il verso e' `NESSUN PERMESSO` e lo scenario resta una osservazione |
| 4 | **I nomi esistono** | `--controlla`, sempre, prima di armare |
| 5 | **La storia non la smentisce** | `--prova` sulla seduta e su quelle precedenti: si guarda **dove avrebbe scattato**. Se scatta dove non e' successo niente, separa male |
| 6 | **I tempi del setup sono dichiarati** | se la fonte descrive una sequenza — stoppino, assorbimento, flip — e la condizione la comprime in una barra, lo si scrive in `attesa`. Una approssimazione dichiarata si corregge; una taciuta diventa un segnale falso |
| 7 | **Il livello e' coperto nei due sensi** | la prova 1 vincola il lato di arrivo, e per questo **un livello attraversabile nei due sensi vuole due scenari**. Uno solo lascia scoperta la meta' opposta, e lo scopre il silenzio |

**La prova 7 e' nata da un silenzio.** Il 16 settembre 2026 avevo armato `il muro 29250 cede` con
`o < 29254 and c > 29254`: corretto per la prova 1, e cieco a meta'. Alle 22:23 il muro e' stato
rotto **al ribasso** e lo scenario non poteva scattare — non per un difetto della condizione, ma
perche' il secondo scenario non esisteva. La prova 1 impone di scegliere un lato; la prova 7 impone
di ricordarsi che ce n'e' un altro. **Se un livello puo' essere rotto dai due lati e ne interessa
solo uno, va scritto in `attesa` quale lato si sta ignorando e perche'**, o il silenzio verra'
letto come "non e' successo niente".

**Il 18 settembre 2026 le prove 1 e 7 sono state dichiarate passate senza essere eseguite.** Sul
massimo di ieri 4.423,30 di GCZ6 avevo due scenari, `perso 4423.3` e `tiene 4423.3`, e avevo
scritto che il livello era coperto nei due sensi. **Lo era nel senso sbagliato**: coprivano la
tenuta e la rottura, ma **entrambi presupponevano l'arrivo da sopra**, perche' erano stati scritti
quando il prezzo stava sopra. Quando il prezzo e' tornato a testarlo da sotto, il livello piu'
attraversato della giornata — sei passaggi in diciotto minuti — era **completamente scoperto**.

Sulla fascia 4.419 lo stesso errore ha prodotto il danno opposto: `rifiuto 4419` e' **scattato dal
lato sbagliato**, perche' il lato di arrivo stava scritto nel campo `attesa`, in prosa, e non nella
condizione. `tocca(4419.0, 1.5) and c < 4418 and pos <= 0.35` e' vera sia per il rifiuto da sotto
sia per la rottura da sopra: separa il rifiuto dalla ripresa, **non il rifiuto dalla rottura**.

**Il punto che vale la pena tenere non e' la regola, che era gia' scritta qui sopra alla prova 1 e
nominava `minuti_sotto(L, n)` per nome.** E' che l'avevo letta, avevo dichiarato la prova
soddisfatta, e non l'avevo eseguita: il campo `attesa` conteneva la frase *"LATO DI ARRIVO: si
arriva da SOTTO"* e quella frase mi aveva dato la sensazione di aver fatto la verifica.

**Due letture diverse di "coperto nei due sensi", e la seconda e' quella giusta:**

| | cosa chiede | bastava? |
|---|---|---|
| tenuta **contro** rottura | uno scenario per ciascun esito | no: e' quello che avevo |
| arrivo **da sotto** contro arrivo **da sopra** | uno scenario per ciascun **lato di provenienza**, per esito | si': sono quattro scenari su un livello attraversato nei due sensi |

**Come si esegue la prova, invece di dichiararla.** Si legge `quando` — solo `quando` — e ci si
chiede se contiene un termine che nomina il livello e guarda **indietro**: `minuti_sotto(L, 10)`,
oppure `o` confrontato con L. Se nella condizione non c'e', la prova non e' passata, qualunque cosa
dica `attesa`. **`attesa` documenta la verifica; non e' la verifica.**

**`NESSUN PERMESSO` non si scrive sul chart.** Il campo resta obbligatorio nel file — la prova 3
non cambia — ma e' di gran lunga il valore piu' frequente, e stamparlo in testa a ogni etichetta
riempie il grafico di scritte che dicono tutte la stessa cosa e nessuna aiuta a decidere. Il verso
compare sul chart **solo quando concede qualcosa**: `LONG`, `SHORT`. Vale anche per l'avviso
sonoro. Richiesta dell'utente, 16 settembre 2026, ed e' la stessa regola del *"un livello non e'
mai il fine"* di `CLAUDE.md`: cio' che sta sul chart deve cambiare una decisione.

**Un setup a piu' tempi non e' una barra.** Il mean reverting del dossier ha tre passi ordinati e
due su tre non bastano. Una condizione su singola barra ne e' una approssimazione utile perche'
arriva subito, non perche' sia equivalente: il suo compito e' **far guardare**, e per questo il
`verso` di uno scenario a barra singola dice cosa sarebbe lecito *se la sequenza c'e'*, non che
c'e'.

**Quando una condizione si rivela sbagliata**, non basta correggerla: si toglie dal chart e dal
diario cio' che ha scritto, perche' resta li' a dire il falso — e si scrive nel file della giornata
**perche'** separava male, che e' l'unica parte riutilizzabile domani.


### Uno Scenario Rotto Deve Gridare, Non Spegnersi

Il 16 settembre `fade del VAH` conteneva `p75delta`, un nome che il contesto non forniva. Finche'
il prezzo e' rimasto sotto il bordo, `h > 29335 and delta <= -p75delta` era falso **al primo pezzo**
e Python non ha mai valutato il secondo. Alla prima barra sopra il bordo l'espressione ha sollevato
`NameError`, e il motore — che allora trattava un errore come uno scatto — l'ha marcato consumato.

Si e' spento da solo, in silenzio, **nel minuto esatto in cui il fade si stava innescando**:
stoppino a 29.357,75, 628 lotti assorbiti, flip a -56. La sequenza c'era tutta e non l'ha vista
nessuno.

Da qui quattro difese, tutte necessarie perche' coprono momenti diversi:

| difesa | quando agisce | cosa impedisce |
|---|---|---|
| `--controlla` | prima di armare, a mano | di armare uno scenario gia' rotto |
| controllo a ogni caricamento | all'avvio e a ogni modifica del file | che una correzione fatta di corsa ne rompa uno |
| lo scenario rotto **non viene armato** | al caricamento | che muoia piu' tardi, quando serve |
| l'errore **non consuma** lo scenario | a ogni barra | che si veda una volta sola e poi mai piu' |

E quando qualcosa e' rotto lo si scrive **sul chart**, non solo nel log:

    !! SCENARIO NON ARMATO  fade del VAH: nome inesistente: p75delta

piu' una riga rossa `SCENARIO ROTTO: ...` fra le annotazioni. Una riga di log si perde fra le
altre; una riga sul grafico sta dove si guarda davvero.

**Perche' il controllo e' statico.** Valutare l'espressione su una barra non basta: `and`
corto-circuita, e un nome inesistente nel ramo destro resta invisibile finche' il sinistro e'
falso. Cioe' resta invisibile **esattamente fino al momento in cui lo scenario conta**. Il
controllo legge l'albero sintattico e confronta i nomi con quelli del contesto, che ricava
costruendo un contesto finto: cosi' l'elenco non puo' divergere da quello vero.


### Armarli

```bash
python3 FabioOrderFlow/tools/scenari.py --giorno 2026-09-15 --from 2026-09-15T07:00
```

Quando una condizione scatta, il motore **annota da solo**: il testo va sul chart e nel diario,
insieme ai numeri della barra e all'attesa. Non aspetta la lettura ragionata — quella arriva dopo,
ma intanto sullo schermo c'e' scritto cosa e' successo.

### Cambiarli Mentre Girano

Durante una seduta gli scenari si riscrivono spesso: il prezzo si sposta, un livello cambia ruolo,
uno scenario si rivela scritto male. **Il file viene riletto appena cambia**, senza riavviare
niente, e il motore dice cosa e' cambiato:

```text
[scenari ricaricati] 10 attivi: +E - ritorno sulla mensola, -D, ~B1
```

`+` aggiunto, `-` tolto, `~` condizione modificata. Due dettagli che rendono la cosa usabile:

- **Correggere un `quando` riarma lo scenario.** Uno scenario gia' scattato e' identificato da nome
  *piu'* condizione, quindi se aggiusti la soglia torna in gioco. Se invece vuoi solo cambiare il
  testo, lo scenario resta scattato.
- **Un JSON rotto a meta' salvataggio non ferma la sorveglianza**: il motore avvisa e tiene la
  versione precedente.

Aspettarsi un riavvio a ogni correzione e' il modo migliore per non correggerli.

### Come Si Tengono Accesi: Monitor, Non Processi In Background

**I due sorveglianti si lanciano come `Monitor`, non come comando in background.** Sono due cose
diverse e la differenza e' l'unica che conta: un comando in background scrive su un file e
**nessuno sveglia l'agente**; un `Monitor` trasforma ogni riga di stdout in una notifica che lo
riporta in vita. Il 16 settembre ho riavviato i monitor come comandi in background: l'utente
continuava a vedere le notifiche di sistema a schermo, io non partivo piu', e ci sono voluti due
suoi messaggi per accorgersene.

```text
Monitor(
  command:     cd <repo> && python3 -u FabioOrderFlow/tools/sveglia_tape.py \
               --livelli docs/research/giornate/livelli-AAAA-MM-GG.json --from AAAA-MM-GGTHH:MM \
               --storia 600 2>&1 \
               | grep -E --line-buffered 'sveglia attiva|BASE CORTA|ATTRAVERSAT|PRESIDIO FINE|VOLUME|DELTA|GUARDA|ANOMAL|Error|Traceback'
  description: sveglia tape NQZ6: attraversamenti e presidi sui livelli chiave
  timeout_ms:  1800000
)

Monitor(
  command:     cd <repo> && python3 -u FabioOrderFlow/tools/scenari.py \
               --giorno AAAA-MM-GG --from AAAA-MM-GGTHH:MM 2>&1 \
               | grep -vE --line-buffered '^\[attesa\]' \
               | grep -E --line-buffered 'SCATTA|ROTTO|scenari attivi|Error|Traceback'
  description: scenari AAAA-MM-GG NQZ6: scatti e scenari rotti
  timeout_ms:  1800000
)
```

Quattro vincoli che il filtro deve rispettare:

- **`-u` su python e `--line-buffered` su ogni `grep`.** Senza, le righe restano nel buffer e la
  notifica arriva minuti dopo il fatto, o non arriva.
- **Il filtro comprende sempre `Error|Traceback`.** Un monitor che cerca solo gli eventi buoni
  resta zitto se il processo muore, e il silenzio e' identico a "non e' successo niente".
- **`timeout_ms` al massimo (30 minuti), e si riarma alla scadenza.** Arriva un avviso di
  scadenza: quello e' il promemoria, non un evento di mercato.
- **`[attesa]` si toglie prima**, altrimenti ogni barra diventa una notifica e il monitor viene
  spento d'ufficio per troppi eventi.

#### I Due Spazi Zittiscono L'Utente, Non L'Agente: Il Filtro E' L'Unico Silenziatore Del Monitor

**`mostra()` ha un silenziatore, e non copre il `Monitor`.** Le righe che cominciano con due spazi
— il presidio ordinario, il presidio breve non significativo — non vengono mandate in notifica di
sistema, e il docstring dice perche': *"una notifica al minuto smetterebbe di essere un avviso"*.
Quel meccanismo funziona, e protegge chi opera.

**Ma un `Monitor` non legge le notifiche di sistema: legge stdout.** E su stdout la riga c'e'
comunque, due spazi o no. I due lettori hanno due silenziatori diversi, e **il `grep` e' l'unico
che l'agente ha**:

| chi legge | cosa lo sveglia | chi lo silenzia |
|---|---|---|
| l'utente | la notifica di sistema | i due spazi dentro `mostra()` |
| l'agente | **ogni riga di stdout** | **solo il `grep` del `Monitor`** |

Per questo il pattern del tape contiene `PRESIDIO FINE` e **non** `PRESIDIO`: il prefisso corto
farebbe passare ogni barra di presidio ordinario, cioe' proprio le righe che `mostra()` aveva
declassato apposta.

**Il caso, 18 settembre 2026.** Avevo armato tutti e tre i sorveglianti a mano, con `2>&1` e niente
`grep`. Dalle 12:11 alle 12:15 il prezzo e' rimasto dentro 1,5 punti dal VAH di ieri, e la sveglia
mi ha risvegliato **cinque volte in cinque minuti** con la stessa riga di presidio, mentre il
volume scendeva da 215 a 54 lotti — cioe' mentre il contenuto informativo di ogni riga scendeva
verso zero. Nessuna delle cinque diceva niente che non fosse gia' nel giro d'orizzonte.

**Cosa costa davvero.** Non e' il fastidio: e' che **il rumore non nasconde il silenzio, nasconde
il prossimo avviso vero.** Cinque risvegli identici addestrano a non leggere il sesto, e il sesto
puo' essere l'attraversamento.

**La regola.** Il filtro non e' un abbellimento del comando: e' **parte del sorvegliante**. Un
`Monitor` armato senza `grep` e' un sorvegliante diverso da quello documentato, anche se lo script
e' lo stesso. Quando si arma a mano invece che copiando da qui, si controlla la pipe prima del
`--from`.

### `--from` Dice Da Quando, `--storia` Dice Su Cosa Si Misura

La sveglia grida quando una barra e' **fuori scala**, e "fuori scala" e' un percentile: p95 del
volume e p95 del delta, ricalcolati a ogni giro sulle barre che ha in mano. Finche' `--from`
serviva solo a dire da quando sorvegliare, andava bene. Ma la stessa opzione decideva anche da
dove scaricare le barre, e quindi **su quante barre si calcolavano le soglie**.

Il 16 settembre ho riavviato la sveglia alle 11:30 a seduta in corso. Da quel momento la sua base
statistica erano 35 barre, il suo p95 di delta era molto piu' alto del vero, ed e' rimasta **muta
per 36 minuti** — durante il nuovo massimo di seduta a 29.392 e la vendita piu' grossa della
giornata, due barre a delta −53 e −57 che con la base piena sarebbero state entrambe fuori scala.
Nessun errore, nessun processo morto: la soglia era semplicemente irraggiungibile. **Un monitor
tarato male non si distingue da un mercato tranquillo.**

Le due cose ora sono separate:

| | cosa decide |
|---|---|
| `--from` | da quale barra comincia la **sorveglianza**: gli eventi prima non si annunciano |
| `--storia` | quanti minuti di barre **prima** di `--from` entrano nel calcolo dei percentili, e in nient'altro (default 480) |

Due difese, perche' un default giusto non basta:

- **La riga di avvio dichiara la base**: `p95 volume 224, p95 delta 48 su 357 barre da 04:10`. Si
  legge, e se il numero e' piccolo si vede subito.
- **Sotto `MIN_BASE` = 120 barre la sveglia grida `### BASE CORTA`** invece di partire in
  silenzio. Il filtro dei `Monitor` deve comprendere `sveglia attiva|BASE CORTA`, altrimenti
  l'avvertimento resta a video e non arriva a chi deve agire.

**La regola generale, che vale oltre questo strumento:** quando una soglia e' relativa alla
finestra osservata, la finestra della **misura** non puo' coincidere con la finestra
dell'**attenzione**. Se coincidono, riavviare lo strumento lo rende cieco proprio nel momento in
cui lo si e' riavviato perche' serviva.

### Un Presidio Che Non Dice Niente Non Deve Suonare

Il presidio riassume cosa e' successo mentre il prezzo stava sul livello. Se ci e' stato una
barra sola su 24 lotti, il riassunto non descrive un fatto: descrive il prezzo che sfiora il
livello mentre il libro e' vuoto. Il 16 settembre, nella pausa pranzo, con due livelli chiave a
14 punti di distanza ne sono usciti tre di fila — 2 barre, 1 barra, 2 barre — e ognuno era una
notifica a chi opera.

**Regola:** un `PRESIDIO FINE` con **meno di 3 barre**, **zero attraversamenti** e **volume medio
sotto il p25** della seduta si declassa a `  presidio breve (non significativo)`. I due spazi
iniziali sono la convenzione che `mostra()` usa per tenere una riga a video senza mandarla in
notifica: l'evento resta nel log e verificabile, ma non interrompe nessuno.

Le tre condizioni sono in **and**, ed e' voluto: un presidio corto ma con un attraversamento e' il
caso piu' interessante che ci sia, e uno corto su volume grosso e' un rifiuto violento. Si tace
solo quando mancano tutte e tre le ragioni per parlare.

### Se ATAS Ha Piu' Di Un Chart, Va Detto Quale

Il bridge parla con il chart registrato. Se ATAS ne ha registrati **due** — basta aprirne uno
nuovo, il 16 settembre alle 12:27 si e' aggiunto MCLV6 — ogni richiesta che non dica quale viene
rifiutata con `2 charts are registered: repeat the request with ?chart=<id|instrument>`.

Il sintomo inganna: i sorveglianti stampano `[bridge non raggiungibile]` e il giro d'orizzonte
scrive che il bridge e' spento. **Non lo e': e' ambiguo.** La verifica che distingue i due casi
costa un comando, e la risposta contiene gia' la lista dei chart:

```bash
curl -s http://127.0.0.1:8787/health
```

Tutti gli strumenti accettano `--chart NQZ6`, e l'hook
[`giro-orizzonte.sh`](../../../.claude/hooks/giro-orizzonte.sh) lo passa da una variabile `CHART`
in cima al file. **Al rollover del contratto si cambia li'**, in un posto solo.

### `--from` E' In UTC, E Un Orario Nel Futuro Rende Muto Il Motore

Il bridge parla UTC. `--from 2026-09-16T12:35` non sono le 12:35 di chi guarda il chart: sono le
**14:35 CEST**, e se sono le 13:00 quell'orario e' **nel futuro**. Il bridge risponde con zero
barre, il motore degli scenari non ha niente da valutare e **tace** — e il silenzio e'
indistinguibile da «nessuno scenario e' scattato».

E' successo il 16 settembre 2026 sul crude: il monitor degli scenari e' rimasto fermo mezz'ora, e
in quella mezz'ora `cede il minimo di oggi` sarebbe scattato sulla barra piu' violenta della
seduta — 532 lotti, delta −422, il −79% del volume. La verifica a posteriori:

```
SCATTA  cede il minimo di oggi  |  12:59 103.26 vol 532 delta -422 30m -17.6%
```

**La sveglia non se n'e' accorta perche' `--storia` l'ha salvata per caso**: allargando la
finestra indietro di 600 minuti aveva barre comunque. Gli scenari, che non hanno `--storia`, no.

Due difese:

- **`scenari.py` grida `### NESSUNA BARRA`** quando la finestra e' vuota, dicendo l'ora UTC
  corrente, una volta sola per non allagare il monitor. Il filtro dei `Monitor` deve comprendere
  `NESSUNA BARRA`.
- **Si scrive l'ora in UTC e la si controlla**, non si converte a mente. `date -u +%H:%M` costa
  meno di mezz'ora di cecita'.

**La regola generale**: uno strumento di sorveglianza che non ha dati deve dirlo. Un monitor che
tace perche' non gli e' arrivato niente e uno che tace perche' non sta guardando **devono suonare
diversi**, altrimenti la seconda condizione non si scopre mai.

### `--from` Di `scenari.py` Decide Anche Dov'E' L'IVB

**`scenari.py` non ha un `--storia`: la finestra chiesta al bridge con `--from` e' anche l'unica
storia su cui calcola l'IVB.** Se `--from` cade dopo le 16:00, le barre 15:30-16:00 non arrivano,
`ivb_alto` e `ivb_basso` restano `None`, e **ogni scenario che li nomina si rompe** con un
`TypeError` — proprio quelli del gate, che sono i piu' importanti della giornata.

Il 16 settembre e' successo alle 17:00, nel minuto esatto in cui il gate si apriva: avevo riavviato
il motore con `--from 14:55` per non rivalutare la storia, e i tre scenari del gate hanno stampato
`SCENARIO ROTTO` invece di `GATE AL RIALZO`. Il permesso long l'ho verificato a mano sui dati.

**Regola: riavviando `scenari.py` a seduta in corso, `--from` deve cadere prima dell'inizio
dell'IVB** — le 15:30 per gli indici, le 15:00 per il crude — ogni volta che il file degli scenari
nomina `ivb_alto` o `ivb_basso`. Rivalutare la storia costa qualche secondo; perdere il gate costa
la giornata.

E' la stessa forma dell'errore di `--from`/`--storia` sulla sveglia: **un parametro che sembra dire
"da quando guardare" e invece decide anche "su cosa si misura"**. Quando un parametro ha due
significati, il secondo si scopre quando ha gia' fatto danno.

## Una Annotazione Senza Prezzo Non Deve Cancellare Il Chart

`POST /levels` **sostituisce l'intera lista** e rifiuta il batch se un solo livello ha `price <= 0`.
`scenari.py` annota gli scenari rotti con `--prezzo 0`, perche' quell'avviso non sta a un prezzo:
il risultato era HTTP 400 e **il chart restava senza nessun livello**, strutturali compresi.

`annota.py` ora scarta i livelli senza prezzo prima di spingere, li elenca a video e manda il
resto. L'annotazione resta nel diario, semplicemente non si disegna. La regola generale: **una
annotazione non puo' far sparire un livello** — se non e' disegnabile, si dice e si va avanti.

## La Notifica Si Perde, Il Log No

**Non tutte le notifiche dei Monitor svegliano l'agente.** Il 16 settembre l'utente lo ha fatto
notare, ed e' verificabile nella trascrizione: alcuni eventi sono arrivati troncati a meta' riga
(`>>> ATTRAVERSATO` senza niente dopo, `[bridge non raggiungibile` senza la chiusura), altri non
sono arrivati affatto mentre comparivano regolarmente in `~/.fabio-avvisi.log`.

**Non e' una cosa che si aggiusta nello strumento**: la consegna delle notifiche la decide
l'harness. Quello che si puo' fare e' non dipenderne.

Ogni evento passa da `avviso.py`, che lo scrive in `~/.fabio-avvisi.log` **prima** che la notifica
parta. Il log e' quindi la fonte di verita', la notifica e' solo la strada piu' veloce. L'hook
`giro-orizzonte.sh` legge il log e ne mette il contenuto nella sezione 9 del giro d'orizzonte, che
arriva a ogni messaggio.

**L'orario nel log e' ORA LOCALE, quello delle barre e' UTC.** `avviso.py` marca ogni riga con
l'ora della macchina; il bridge, `--from` e i timestamp delle candele sono in UTC. D'estate in
Italia sono **due ore di scarto**, e le due scale compaiono a pochi centimetri l'una dall'altra
nella stessa sezione 9.

Il 18 settembre 2026 questo mi e' costato una diagnosi sbagliata: il log diceva `13:24`, l'ora di
mercato era `11:24`, e ho concluso che il grafico dell'oro fosse fermo da **due ore** mentre
stampava in tempo reale. Sopra ci ho scritto nel diario che non c'erano dati.

**Quando si confronta un orario del log con un orario di barra, si converte prima.** E quando si
scrive un orario in una analisi, si dichiara il fuso: `11:24Z` oppure `13:24 locali`, mai `13:24`.

**La sezione 9 mostra tutto il non letto, non una coda fissa.** Il primo tentativo usava
`tail -12`: durante una fase concitata dodici righe sono otto minuti, e tutto quello che era
successo prima spariva. Ora un segnalibro in `~/.fabio-avvisi.letto` tiene il numero di righe gia'
mostrate, e a ogni messaggio si stampa **esattamente cio' che e' arrivato da allora** — con il
conteggio nell'intestazione, cosi' si vede se sono tre righe o trenta.

Tre casi che il segnalibro gestisce, e che vanno lasciati com'e':

- **log ruotato o svuotato**: il segnalibro sarebbe oltre la fine del file, quindi riparte da zero;
- **prima esecuzione della sessione**: non si riversano ore di log, ci si ferma a 15 righe;
- **nessun avviso nuovo**: la sezione lo **dice**, invece di sparire. Una sezione assente e una
  sezione vuota si assomigliano troppo, e "non e' successo niente" deve suonare diverso da "non
  sto guardando" — la stessa regola che vale per la sveglia muta.

**Resta un buco, e va conosciuto:** l'hook gira quando l'utente scrive. Se nessuno scrive per
venti minuti, per venti minuti nessuno legge il log. La notifica dei Monitor copre quel caso
quando arriva, ma non si puo' contarci. **Durante una fase decisiva la sorveglianza non sostituisce
la presenza.**

## Riaccendere Tutto: `/accendi`

```bash
python3 FabioOrderFlow/tools/comandi_sorveglianti.py --chart NQZ6
```

Stampa le tre righe **gia' tarate sulla sessione in corso**, con `--from` all'ora attuale, e dice
chi sta gia' girando. Non accende niente: i sorveglianti si accendono come `Monitor`, e un
`Monitor` lo apre l'agente.

**Perche' uno strumento invece di ricordarsele.** Le soglie sono parametri della sessione e
sbagliarle e' **silenzioso in tutte e due le direzioni**: `--strappo 8` e' un movimento a Londra e
rumore sulla cash, `--vol-viva 160` e' una barra grossa a Londra e un quarto di barra normale a New
York. Un sorvegliante tarato sulla sessione sbagliata non da' errore — parla troppo o non parla, e
in entrambi i casi si smette di ascoltarlo. Le tre tarature stanno nel dizionario `TARATURE` dentro
lo strumento, ognuna con accanto i percentili da cui viene.

**`--from` e' sempre adesso.** Riarmare lasciando `--from` all'apertura fa rimasticare ore gia'
viste: gli avvisi arrivano tutti insieme, per fatti finiti, e coprono quello vero. La sola cosa che
guarda indietro e' `--storia`, che dice **su quante barre** calcolare le soglie di "fuori scala" —
quello deve guardare indietro, o lo strumento riparte cieco.

**Il quarto sorvegliante non si accende a comando ma a orario.** `permesso_di_fatto.py` ha bisogno
dei bordi dell'IVB 13:30-14:30Z: prima non e' calcolabile, e inventarli produce un permesso che
sembra misurato e non lo e'. Lo strumento stampa la riga solo dopo le 14:30Z.

**Non si accende sopra a un sorvegliante gia' vivo.** Gli avvisi arriverebbero doppi e non si
saprebbe piu' quale dei due dica la verita' su quale barra. Per questo l'ultima sezione stampata e'
chi sta girando: prima `/spegni`, poi si riaccende.

---

## Spegnere Tutto: `/spegni`

**Un sorvegliante che si crede spento e non lo e' fa piu' danno di uno acceso.** Continua a
interrogare il bridge, fa suonare notifiche che nessuno legge, e al riarmo successivo gli avvisi
arrivano **doppi** — a quel punto non si sa piu' quale dei due dica la verita' su quale barra.

Il comando [`/spegni`](../../../.claude/commands/spegni.md) fa i tre passi nell'ordine giusto:
`TaskStop` su ogni monitor, poi lo script che uccide gli orfani, poi la riga nel diario. **Il
terzo passo non e' burocrazia:** senza, il prossimo giro d'orizzonte dira' che i sorveglianti sono
accesi e nessuno se ne accorgera' finche' non serviranno.

```bash
bash FabioOrderFlow/tools/spegni_sorveglianti.sh          # spegne e VERIFICA
bash FabioOrderFlow/tools/spegni_sorveglianti.sh --lista   # dice cosa gira, non tocca niente
```

Lo script **stampa cosa trova prima di ucciderlo e ricontrolla dopo**, e se resta qualcosa esce
con 1 invece di dichiarare il successo: *"spento"* senza la verifica e' un'affermazione, non un
fatto. Un processo bloccato su una richiesta al bridge puo' ignorare il TERM finche' il timeout non
scade, e per quello c'e' il secondo giro col KILL.

**Il difetto che il primo test ha trovato, e che vale la pena ricordare.** La versione iniziale
cercava i processi col solo nome dello strumento. Ma la riga di comando della **shell che lancia
lo script** contiene quel nome: il pattern trovava la shell chiamante e la uccideva. `/spegni` si
e' suicidato al primo colpo, exit 144. Ora si uccide solo un processo che sta davvero eseguendo
`python`, e la shell corrente e la sua genitrice sono escluse per pid. **Uno script che spegne
deve essere provato contro un processo vero**: provato a vuoto avrebbe stampato *"nessun
sorvegliante in esecuzione"* e sarebbe sembrato giusto.

---

## Sospendere E Riprendere La Sorveglianza

Quando si fa una pausa **non si spengono i sorveglianti: si staccano**. La seduta continua, e
quello che succede nella pausa e' esattamente cio' che serve al rientro.

```bash
# sospendere: TaskStop sui due monitor, poi rilanciarli staccati e silenziosi
nohup python3 -u FabioOrderFlow/tools/sveglia_tape.py --livelli <livelli> --from <ora> \
      --silenzioso > ~/.fabio-sveglia-AAAA-MM-GG.log 2>&1 &
nohup python3 -u FabioOrderFlow/tools/scenari.py --giorno AAAA-MM-GG --from <ora> \
      > ~/.fabio-scenari-AAAA-MM-GG.log 2>&1 &
```

`--silenzioso` toglie le notifiche di sistema della sveglia, che in pausa sono rumore; **agli
scenari non si toglie**, perche' uno scenario che scatta va visto subito anche a sessione ferma, e
annota comunque da solo sul chart.

**Al rientro si leggono i log prima di dire qualunque cosa**, si fermano gli staccati con `pkill`,
e si riarmano i `Monitor`. Il 16 settembre la pausa di venti minuti conteneva la prima aggressione
in vendita della giornata — 214 lotti, delta -130 — e senza rileggere il log sarebbe stata persa.

**Prima di scrivere una riga di lettura si aggiorna "Dove eravamo" nel file della giornata.** Una
pausa e' il momento in cui il contesto si perde piu' facilmente.

### La Notifica Non E' L'Unica Rete: Il Log Entra Nel Giro D'Orizzonte

Il risveglio dell'agente dipende da quando l'harness consegna la notifica, e **quella consegna non
e' garantita**. Per questo `avviso.py` scrive ogni evento in `~/.fabio-avvisi.log` e
[`.claude/hooks/giro-orizzonte.sh`](../../../.claude/hooks/giro-orizzonte.sh) ne mette gli **ultimi
12 con l'orario** nella sezione 9 del giro d'orizzonte.

Cosi' gli eventi entrano nel contesto **a ogni messaggio dell'utente**, che la notifica sia
arrivata o no. Sono due reti indipendenti e servono entrambe:

| | sveglia l'agente | sopravvive a una notifica persa |
|---|---|---|
| `Monitor` | si', all'istante | no |
| sezione 9 del giro d'orizzonte | no, serve un messaggio | si' |

**Quello che nessuna delle due fa: far partire l'agente da solo mentre l'utente tace.** Se non
arriva un messaggio e la notifica non viene consegnata, l'analisi non parte — e questo va detto
all'utente invece di lasciarglielo scoprire.

### Cosa Si Vede Sul Chart

Due cose, e basta:

1. **I livelli**, che sono l'informazione permanente della giornata.
2. **Le annotazioni**, cioe' le letture gia' fatte e gli scenari **che sono scattati**.

Gli scenari *in attesa* — quelli scritti e non ancora avvenuti — sono **spenti per default**. Si
accendono con `--con-attesi` quando servono, ma non e' lo stato normale: una riga per ogni scenario
previsto riempie il chart di cose che non stanno succedendo, e i livelli si perdono in mezzo. A
schermo serve sapere dove sono i livelli, e vedere comparire qualcosa **quando qualcosa accade**.

### Due tavolozze che non devono competere

I colori vivi — verde, rosso, azzurro, arancio — sono **riservati alle annotazioni**, dove
significano un segnale: reclaim, rottura, assorbimento, rifiuto.

I livelli strutturali usano **tinte smorzate e fredde**: dicono di che zona del profilo fanno
parte, non cosa sta succedendo adesso. Il nodo dei venditori in bruno, quello dei compratori in
verde grigio, il collo e i vuoti in tinte neutre.

La distinzione non e' estetica. Con la stessa tavolozza per entrambi, un livello verde perche'
lunedi' i compratori ci avevano assorbito si legge come un segnale rialzista di adesso — e il 15
settembre 29.275 era verde mentre faceva da **resistenza**. Il colore di una zona descrive il
passato; il colore di un'annotazione descrive il presente.

## 4bis. La Sveglia, Per Cio' Che Non Avevamo Previsto

```bash
python3 FabioOrderFlow/tools/sveglia_tape.py --livelli docs/research/giornate/livelli-2026-09-15.json \
    --from 2026-09-15T07:30
```

Gli scenari coprono quello che ci aspettiamo. `sveglia_tape.py` gira in parallelo e copre il resto:
dice **soltanto** che e' il momento di guardare, con i numeri grezzi, su condizioni volutamente
grossolane — un livello attraversato, un livello toccato con volume oltre il p95, una barra fuori
scala. Non conclude niente, e non scrive sul chart.

I due si completano: se una giornata scatta solo sulla sveglia e mai sugli scenari, vuol dire che
gli scenari erano scritti male, ed e' un'informazione che vale la pena registrare nella giornata.

### Il Presidio: Restare In Ascolto Su Un Livello Chiave

Una sveglia che suona all'attraversamento arriva sempre tardi: quando suona, la cosa e' successa.
Per i livelli **chiave** `sveglia_tape.py` fa tre cose in piu':

| | quando | cosa stampa |
|---|---|---|
| `AVVICINAMENTO` | il prezzo entra nel raggio di `--avviso` (default 15 punti) | che sta arrivando, e da quale lato |
| `PRESIDIO` | entrato nel raggio di `--presidio` (default 8 punti) | **ogni barra**, finche' resta li' |
| `PRESIDIO FINE` | uscito dalla fascia | durata, volume, delta in percentuale, escursione, e se ha attraversato o e' uscito dal lato d'arrivo |

Un livello e' chiave se ha `"chiave": true` nel file dei livelli, o in mancanza se il suo `width`
e' 2 o piu': lo spessore sul chart e' gia' il modo in cui l'analisi dichiara cosa conta.

**Fuori dal presidio la sveglia resta rada** — attraversamenti, tocchi con volume, barre pesanti,
col silenziatore di dieci minuti per livello. Dentro, si vede tutto: e' li' che si decide.

**Dentro il presidio ogni barra si somiglia, e l'attraversamento si perde fra le altre.** Per
questo il cambio di lato non e' una riga come le altre:

    >>> ATTRAVERSATO VAH notte 29335 ora SOTTO (passaggio n.2) | ...

**E non si aspetta la chiusura.** Su un livello un minuto e' tutto: la sveglia guarda anche la
barra **in formazione** e grida appena attraversa, una volta per cambio di lato:

    !!! ORA ATTRAVERSA VAH notte 29335 -> SOTTO [BARRA NON CHIUSA, puo' rientrare] ...

**Due freni, perche' un avviso che suona sempre non e' un avviso.** Per dichiarare un cambio di
lato servono **1,5 punti oltre il livello** (isteresi, `--isteresi`): dentro quella fascia il prezzo
puo' ballare quanto vuole e non succede niente. E comunque **al massimo due grida per barra**: se
il prezzo balla sul livello, la notizia e' che ci balla, e quella si legge alla chiusura. Senza
questi due freni, alle 10:16 del 16 settembre la sveglia ha suonato due volte in un minuto per due
punti di escursione.

**L'isteresi vale su entrambe le barre, e per una sera non e' stato vero.** Fino al 16 settembre
`--isteresi` governava solo la barra **viva**: sulla barra **chiusa** il lato era `close > p`
contro `close < p`, senza banda. Il risultato, quella notte sul POC composito 29.262 col libro
assottigliato dopo la chiusura cash: quattro `ATTRAVERSATO` in sei minuti su 99-378 lotti e delta
fra -28 e +7, l'ultimo su una chiusura a **29.262,00 esatti**, cioe' sul livello. Alzare
`--isteresi` da 1,5 a 4 non aveva cambiato niente, perche' il parametro non arrivava dove serviva.
Ora dentro la banda la barra chiusa resta un `PRESIDIO`, che e' cio' che e'. **Un parametro che
governa meta' del problema fa credere di aver regolato lo strumento quando non lo si e' toccato.**

La marcatura `BARRA NON CHIUSA` non e' decoro. Il 16 settembre alle 10:11 il prezzo e' sceso a
29.327,50, sotto il VAH, e io l'ho letta come rottura: la barra ha chiuso a **29.336,50, sopra il
bordo, con delta +14**. Una barra viva puo' tornare indietro, e **un conteggio di accettazione si
fa solo su barre chiuse**. Per la stessa ragione `giro_orizzonte.py` marca l'ultima barra e
calcola le finestre a 15-30-60 minuti escludendola.

Il riassunto di chiusura e' la parte che serve davvero, perche' e' l'unica misura di un test che
una barra singola non puo' dare. Il 16 settembre, sul muro 29.400: *7 barre, vol 1.171, delta
-6,2%, escursione 29.378-29.395,50, esce a 29.382 sotto* — e il massimo, 29.395,50, dice che il
livello non era mai stato toccato.

**Il presidio non conclude niente**, come il resto dello strumento: dice da che parte il prezzo e'
entrato e da che parte e' uscito, non se il livello "ha tenuto". Quello dipende da cosa succede
dopo, e lo scrive l'analisi.

### La Magnitudine Misura L'Intensita' Del Passaggio, Non La Sua Tenuta

Il riassunto di `PRESIDIO FINE` stampa il delta in percentuale del volume della fascia, e la scala
che si e' usata finora e' **sotto il 5% = consumato, sopra il 20% = deciso**. La parola "deciso"
dice **quanto era squilibrato l'attraversamento mentre avveniva**, e **non dice niente su quanto
duri**.

**Il caso che lo ha prodotto.** Il 18 settembre 2026 su GCZ6, sul massimo di ieri 4.423,30:

```text
  11:05  C 4.418,30  vol 607  delta -142   rottura ribassista, presidio -23,4%
  11:06  C 4.420,70  vol 201  delta  -45   minimo 4.416,80, chiude in cima al corpo
  11:07  C 4.423,30  vol  95  delta  +23   recupero completo, ESATTAMENTE sul livello
```

**−23,4% su 607 lotti era l'unica misura sopra il 20% di tutta la giornata**, cioe' la piu' decisa
che il presidio avesse visto — ed e' stata **annullata per intero in due barre**. Nella stessa
sessione quel livello e' stato attraversato **sei volte in diciotto minuti**, e nessun lato ha
tenuto piu' di quattro barre.

**Quindi, quando si legge un `PRESIDIO FINE`:**

| la magnitudine dice | la magnitudine NON dice |
|---|---|
| quanto era squilibrato il libro **nel momento** dell'attraversamento | che il prezzo restera' dall'altra parte |
| se e' passato qualcuno o solo il prezzo | che l'attraversamento sia un'accettazione |

La tenuta e' una misura **diversa e successiva**: si chiama accettazione, si conta in minuti chiusi
da un lato piu' quota di volume, e un `PRESIDIO FINE` non la calcola. **Una rottura con magnitudine
alta e accettazione zero e' una liquidazione, non una rottura** — e sono proprio le due cose che
dal riassunto di presidio si somigliano.

L'errore da cui nasce questa sezione e' mio: il 18 settembre ho letto il 20% come se dicesse anche
la durata, e ho lasciato che confermasse una lettura che il minuto dopo era gia' falsa.

### Prima Di Leggere Una Rottura, Si Conta Se Oggi Le Rotture Tengono

**La domanda viene prima del setup e riguarda il regime, non la condizione:** *sul livello piu'
conteso di questa seduta, quanti attraversamenti ci sono stati e quante barre ha tenuto il lato
vincente?*

| il conteggio dice | cosa ne segue |
|---|---|
| pochi attraversamenti, il lato vincente tiene | una rottura e' un segnale di continuazione: si legge come tale |
| molti attraversamenti, nessun lato oltre poche barre | **una rottura e' il punto in cui la parte opposta prende profitto**: il verso e' il fade dei bordi |

**Il caso.** Il 18 settembre 2026 su GCZ6 il massimo di ieri 4.423,30 e' stato attraversato **sei
volte in diciotto minuti, senza che nessun lato tenesse piu' di quattro barre**. Nell'ora
successiva ho dato **quattro letture direzionali, tutte su rotture, tutte fallite** — due stoppate,
una annullata in due barre, una col bersaglio mai raggiunto. Vendere e comprare gli stessi bordi
avrebbe funzionato tutte e quattro le volte.

Il conteggio era gia' scritto nel file della giornata, **da me, un'ora prima**, e l'avevo messo li'
come cronaca invece che come premessa.

**Perche' le sette prove non bastano a evitarlo.** Le prove verificano che una condizione **separi
il setup dal suo sosia**. Non verificano che il setup **significhi qualcosa oggi**: una condizione
puo' essere perfetta, passare tutte e sette, e descrivere un evento che in questa seduta non
anticipa niente. La prova e' sulla condizione; questa domanda e' sul mercato.

**Non e' una regola di mean reverting.** Il fade dei bordi ha la sua fonte e i suoi vincoli nel
dossier (Tier 02·A, righe 139-196) e questa sezione non li tocca. Dice solo che **il conteggio
degli attraversamenti va guardato prima di dare una direzione su una rottura**, e che se dice
"nessuno tiene", una lettura di rottura va data solo quando il regime cambia — cioe' quando un lato
comincia a tenere.

### Il Bersaglio Non Si Mette Oltre Una Fascia Con Delta Contrario

**Regola: se fra ingresso e primo bersaglio c'e' una fascia del profilo con delta contrario
superiore al p90 del profilo stesso, il bersaglio e' quella fascia — non quello che c'e' oltre.
Se la fascia sta troppo vicino all'ingresso perche' il trade abbia senso, non si entra.**

E' una regola su cosa si arma e dove si mette il target, non una lettura: si applica **prima**, con
il profilo in mano, e non dipende da cosa fa il tape dopo.

**Il caso.** Sempre il 18 settembre, LONG sulla ripresa di 4.423,30 alle 11:02. Fra l'ingresso e il
bersaglio dichiarato c'era la fascia **4.425-4.430, delta −300 su 4.639 lotti**, e **l'avevo
misurata e nominata come ostacolo nel momento stesso dell'ingresso**. Il trade e' stato stoppato
per 4,7 punti senza mai arrivarci.

Una fascia cosi' non e' "resistenza" in senso grafico: e' **inventario gia' venduto li'**, cioe'
gente che a quel prezzo ha una ragione per agire di nuovo. Il prezzo ci passa attraverso solo
consumandola, e consumarla e' un evento che si vede — non un'assunzione che si fa entrando.

**Come si esegue, in tre righe:**

1. si guarda il profilo della finestra dichiarata fra ingresso e bersaglio;
2. si prende il **p90 del delta assoluto per fascia** di quel profilo;
3. la prima fascia oltre quella soglia **con segno contrario alla direzione** diventa il bersaglio.

Vale anche quando la fascia sta sopra il bersaglio: allora non cambia niente, e averlo verificato
costa una misura.

---

## 4ter. La Sveglia Del Movimento, Per Cio' Che Succede Lontano Dai Livelli

```bash
python3 FabioOrderFlow/tools/sveglia_movimento.py --chart NQZ6 --strappo 8 --intervallo 2
```

`sveglia_tape.py` guarda la **mappa**: attraversamenti, presidi, tocchi con volume. E' il
sorvegliante giusto quando il prezzo arriva dove ci aspettavamo qualcosa, e per questo resta acceso.
Ma ha un punto cieco **strutturale, non accidentale**: fra un livello e l'altro non parla, perche'
non ha niente da dire.

**Il 17 settembre 2026 quel punto cieco e' costato.** Fra 29.485 e 29.517 non c'era nessun livello
disegnato. Per **quattordici minuti** — durante i quali uno short e' arrivato a bersaglio, si e'
fermato e si e' girato di venti punti contro — la sorveglianza e' stata muta. Non per un difetto
del programma: per come era stata pensata la copertura. Se n'e' accorto l'utente prima
dell'agente, ed e' l'esatto contrario di cio' per cui i sorveglianti esistono.

**Questo programma guarda il movimento, non la mappa.** Non sa dove sono i livelli. Dice che il
prezzo ha percorso `--strappo` punti da dove stava l'ultima volta che ha parlato. Il segnale e'
**geometrico**, quindi funziona in mezzo al nulla, su un livello che nessuno aveva previsto, e
anche quando la mappa della giornata e' sbagliata — che e' proprio il caso in cui gli altri due
sorveglianti tacciono tutti e due.

| | quando | cosa dice |
|---|---|---|
| `STRAPPO SU` / `STRAPPO GIU` | escursione di `--strappo` punti dall'estremo | quanti punti, da che prezzo, **in quanti secondi**, il volume e il delta a 5 minuti |
| `BARRA VIVA` | la barra **in formazione** supera `--vol-viva` lotti o `--delta-viva` di delta | i numeri della barra prima che chiuda, una volta per barra |
| `CALMA` | `--calma` minuti senza nessuno strappo (0 = mai) | dentro quanti punti si sta stando fermi |

**L'estremo e' mobile, e non e' un dettaglio.** Con un'ancora fissa una gamba di 30 punti produce
tre avvisi nella stessa direzione e **nessuno** quando si gira. Tenendo il massimo e il minimo da
quando si e' parlato l'ultima volta, l'inversione e' il **primo** segnale che arriva — ed e'
precisamente il momento in cui una posizione aperta va difesa. Il 17 settembre quel momento e'
passato in silenzio due volte, a 29.517 e a 29.485.

**Legge la barra viva, e lo dichiara.** Aspettare la chiusura M1 significa scoprire con
cinquantanove secondi di ritardo un movimento che ne dura tre. Ogni riga porta `[BARRA VIVA]` o
`NON CHIUSA`: il numero puo' ancora cambiare, e chi legge deve saperlo. Vale qui la stessa regola
del presidio — **un conteggio di accettazione si fa solo su barre chiuse**, un avviso no.

**Un movimento su poco volume resta un movimento, ma va detto.** Alle 10:45 del 17 settembre lo
strappo e' scattato su otto punti fatti con **17, 28 e 32 lotti**: la pausa fra Londra e New York.
Sopprimerlo sarebbe stato sbagliato — e' esattamente il filtro di troppo che stamattina e' costato
quattordici minuti — ma lasciarlo indistinguibile da uno strappo vero insegna a ignorare gli
avvisi, che e' lo stesso danno per un'altra strada. La riga porta quindi **`[SOTTILE N lotti]`**
quando il volume percorso sta sotto `--vol-strappo` (default 250). **Si marca, non si toglie.**

**Le soglie sono parametri della sessione.** Otto punti su NQ a Londra sono un movimento; sulla
cash di New York sono rumore, perche' il libro e' sei volte piu' spesso
([`la-sessione-di-londra.md`](la-sessione-di-londra.md)). Come gli altri due sorveglianti, **si
riarma al cambio di sessione**. E come negli scenari, `--vol-viva` e' un **pavimento assoluto** e
non un percentile: un percentile si assottiglia insieme al libro e di notte scatta su niente.

**I tre sorveglianti coprono tre domande diverse**, e nessuno sostituisce gli altri:

| | risponde a |
|---|---|
| `scenari.py` | e' successo **quello che avevamo previsto**? |
| `sveglia_tape.py` | e' successo qualcosa **su un livello che conta**? |
| `sveglia_movimento.py` | **si e' mosso**, dovunque fosse? |

---

## 5. Annotare La Lettura

Quando l'analisi ha concluso qualcosa, `annota.py` la mette **sul chart e nel diario**:

```bash
python3 FabioOrderFlow/tools/annota.py --prezzo 29275 --tipo rifiuto \
    --testo "29275 ora resistenza: spinta piu' pesante dell'ora, respinta" \
    --misura "384 lotti e delta +78, max 29274,75, chiude 29255,50"
```

- **`--testo`** e' cio' che si legge sul chart: la conclusione, breve.
- **`--misura`** sono i numeri che la sostengono. Non viene disegnata, torna sul `GET` e finisce nel
  diario. E' la regola 4 del [percorso](../../00-orientamento/percorso-del-progetto.md) applicata alla lettera: la
  soglia, o il numero, sta accanto al risultato che produce.
- **`--tipo`** sceglie solo il colore: rottura rosso, reclaim verde, assorbimento azzurro, rifiuto
  arancio, attesa grigio, nota giallo. Non cambia il significato, che sta nel testo.

Sul chart l'annotazione e' una linea **punteggiata con `!` davanti**, distinguibile a colpo d'occhio
dai livelli strutturali che sono `solid` o `dash`. Ne restano le ultime sei; `--elenco`, `--togli N`
e `--pulisci` gestiscono il resto.

### Una lettura che ne supera un'altra

Durante una seduta la stessa domanda viene letta piu' volte, e le letture si contraddicono per
costruzione. Alle 11:51 del 15 settembre: *"sale sopra il VAL, accettazione non ancora matura"*.
Alle 12:09: *"accettazione sopra il VAL"*. Se la prima resta disegnata, il chart dice due cose
opposte alla stessa altezza, e quella vecchia e' semplicemente falsa.

Le letture sullo stesso argomento si legano con `--tema`, una stringa qualunque purche' uguale:

    ./annota.py --tema "VAL 29306" --prezzo 29336 --testo "accettazione non ancora matura"
    ./annota.py --tema "VAL 29306" --prezzo 29306 --testo "accettazione sopra il VAL"

La seconda marca la prima con `superata_da`. Effetto: **sparisce dal chart, resta nel diario.**

La distinzione e' il punto. Cancellarla sarebbe comodo e sbagliato: a fine giornata resterebbero
solo le letture giuste, che non dimostrano niente perche' sono state selezionate dopo. La lettura
delle 11:51 era corretta nel merito — mancavano i minuti, non il prezzo — e sapere *quando* si e'
capito cosa e' l'unica misura di metodo che la giornata produce. `--elenco` le mostra con un punto
a margine e l'ora di chi le ha superate; `--rianima N` ne rimette una sul chart se serve.

Gli scenari portano il tema nel loro file, e quando scattano lo passano all'annotazione:

    {"nome": "accettazione sopra il VAL di lunedi", "tema": "VAL 29306", ...}
    {"nome": "rifiutato il rientro nel valore",     "tema": "VAL 29306", ...}

Cosi' due scenari che descrivono esiti opposti dello stesso livello non possono restare entrambi
sul chart: il secondo che scatta spegne il primo. Raggruppa per **argomento**, non per direzione —
`VAL 29306`, `muro 29400`, `bordo basso`, `IVB` — perche' e' l'argomento a essere unico, mentre le
letture che ne danno sono molte e successive.

### Se uno scenario e' scattato si legge, non si deduce

Le righe `SCATTA` del motore arrivano raggruppate e con ritardo: il 15 settembre uno scatto sulla
barra delle 13:19 e' comparso alle 13:27, e uno delle 13:26 alle 13:33. Il ritardo non e' negli
strumenti — il bridge risponde in 0,18 secondi e il motore gira ogni 20 — ma nella consegna.

L'errore che ne e' seguito: ho **dedotto** dai dati che uno scenario non fosse scattato, e ho
scritto sul diario che il filtro sul volume lo aveva tenuto fermo. Era scattato da otto minuti e
l'annotazione era gia' nel file.

    ./annota.py --elenco          # l'unica fonte sincrona

Il diario e' scritto dal motore nel momento in cui scatta. Le notifiche dicono **cosa** e'
successo, non **quando** lo si viene a sapere. Prima di affermare che qualcosa non e' scattato, si
guarda l'elenco.

### Il riavvio non deve riscrivere quello che c'e' gia'

Il motore si riavvia spesso: cambiare gli scenari durante una seduta e' la norma, e cambiare il
codice capita. L'elenco di cio' che e' gia' scattato **non puo' vivere solo in memoria**: una
condizione ancora vera al riavvio scatterebbe di nuovo sulla prima barra utile, e il chart
prenderebbe un doppione.

Il diario e' gia' il posto dove sta scritto cosa e' scattato, quindi e' da li' che si rilegge.
L'annotazione porta `scenario` e `condizione`, e la chiave e' la coppia: cosi' **correggere un
`quando` continua a riarmare lo scenario apposta**, che e' il comportamento voluto, mentre un
riavvio a scenari invariati non ripete niente.

    [dal diario] 1 scenari gia' scattati oggi, non si ripetono

Il 15 settembre il doppione si e' visto davvero: l'accettazione sopra il VAL, scattata alle 12:09,
e' stata riscritta alle 12:17 dal motore riavviato. Rimossa con `--togli`, e l'originale rimesso
sul chart con `--rianima` — il meccanismo del tema l'aveva spenta trattando la copia come una
lettura successiva.

### La Lettura Dal Vivo E Il Diario Sono Due Cose Diverse

Si scrivono nello stesso momento e hanno due destinatari opposti.

**La lettura dal vivo** va a chi ha il grafico davanti a mercato aperto. Tre parti — stato,
misura, discriminante — e nient'altro. Forma e regole in `CLAUDE.md`, sezione *Come Si Scrive Una
Lettura Dal Vivo*.

**Il diario** (`--misura` di `annota.py`, e il file della giornata) va a chi rilegge a mercato
chiuso, settimane dopo, per capire **se il metodo funzionava**. Li' dentro va tutto: le soglie, i
confronti, i numeri che allora sembravano irrilevanti, e soprattutto le letture che si sono
rivelate sbagliate.

Un esempio dal 16 settembre. La lettura dal vivo:

> Ha bucato ma non ha accettato: una sola barra chiusa sopra 29.358,50. Venti minuti a +9,7% di
> delta, ma gli ultimi dieci a +3,0%: ogni spinta rende la meta' della precedente. Sopra 29.372,50
> il bersaglio cambia; un'altra chiusura sul minimo come alle 08:08 e sono tre rifiuti.

Il diario, per la stessa barra, tiene anche: i nove passaggi storici sul livello, i tre falliti
oltre i 45 minuti, il precedente delle 05:21 con +27% di delta e -17 di risultato, il p95 del
momento, e il fatto che mancavano 49 minuti a Londra.

**Accorciare il primo e' un miglioramento. Accorciare il secondo e' perdere il lavoro.**

### Il diario non e' un sottoprodotto

Ogni annotazione finisce in `docs/research/giornate/annotazioni-AAAA-MM-GG.json` con l'ora, il
prezzo e la misura. **E' il materiale con cui a fine seduta si scrive la giornata**, ed e' l'unico
modo per rileggere una lettura sapendo quando e' stata fatta e su quali numeri — invece di
ricostruirla a posteriori, quando si ricordano solo quelle che avevano ragione.

## Cosa Questi Strumenti Non Fanno

- **Non derivano livelli.** Li leggono da un file prodotto dall'analisi.
- **Non concludono.** La sveglia mostra fatti, l'annotazione registra una lettura umana.
- **Non toccano ordini ne' posizioni.** L'unica scrittura e' `POST /levels`, che disegna e basta.
- **Non sono segnali operativi.**

E' la stessa divisione dei ruoli dei livelli: **l'indicatore disegna, il client trasporta, la
derivazione resta nell'analisi.**

## Un Vincolo Tecnico Che E' Costato Un Errore

Il campo `bar` restituito dal bridge **e' un indice di posizione, non un identificatore**: riparte
quando ATAS ricarica l'indicatore. Una prima versione di questo strumento ci teneva l'elenco delle
barre gia' valutate, e il 15 settembre alle 10:29, quando il chart e' passato da `04336da9` a
`1e003f54`, ha rivalutato tutta la mattina emettendo quattro segnali falsi.

Per riconoscere una barra si usa `time`, e non si valuta mai una barra piu' vecchia dell'ultima
gia' vista.

## Il `tipo` Di Uno Scenario Deve Esistere In `annota.py`

**Difetto trovato il 16 settembre 2026, quindici minuti prima del comunicato della Fed, con sei
scenari su sei muti.**

`scenari.py` passa il campo `tipo` dello scenario ad `annota.py` come `--tipo`, e quel parametro ha
un vocabolario **chiuso**:

```text
assorbimento   attesa   nota   reclaim   rifiuto   rottura
```

Qualunque altro valore fa uscire `annota.py` con exit 2. Lo scenario **scatta lo stesso** — la
notifica arriva, il log la registra — ma **sul chart non compare niente**. Avevo scritto `gate`,
`osservazione` e `invalidazione`, che descrivono bene la funzione dello scenario e non esistono
come `--tipo`: tutti e sei gli scenari della serata erano incapaci di annotare, e il primo a
scattare (`permesso revocato`, chiusura M30 delle 19:29) ha fallito in silenzio.

**Perche' non l'hanno visto le difese.** `--controlla` verifica che la **condizione** sia
eseguibile, non che i metadati siano spendibili a valle. E' la stessa distinzione della sezione
*"Le Prove Che Una Condizione Deve Passare"*: le difese automatiche vedono l'eseguibilita', non la
correttezza — e qui non vedevano nemmeno un pezzo dell'eseguibilita', perche' stava in un altro
programma.

**La regola:** il `tipo` di uno scenario si sceglie **dal vocabolario di `annota.py`**, non dalla
funzione che il livello ha nell'analisi. Quella funzione — permesso, bersaglio, invalidazione,
posizionamento — vive nei campi `implica`, `attesa` e nell'etichetta del livello, dove non ha
vincoli.

```text
gate IVB, rottura di un bordo, perdita del valore   ->  rottura
un livello che respinge                             ->  rifiuto
volume alto e delta piatto                          ->  assorbimento
ripresa di un livello perso                         ->  reclaim
osservazione, bersaglio, tutto il resto             ->  nota
```

**La correzione strutturale.** `scenari.py` stampava solo il nome dell'eccezione
(`[annotazione non spinta: CalledProcessError]`) perche' scartava lo `stderr` del sottoprocesso: il
messaggio non diceva **cosa** fosse andato storto, e l'ho scoperto solo riproducendo il comando a
mano. Ora lo cattura e stampa l'ultima riga dell'errore vero. **Un fallimento silenzioso in un
sorvegliante e' peggio del fallimento**, perche' somiglia al funzionamento.

Il filtro del monitor deve quindi includere `non spinta` fra i pattern, o l'avviso non arriva
comunque:

```bash
grep -E --line-buffered 'SCATTA|ROTTO|DECAD|non spinta|NESSUNA BARRA|scenari attivi|IVB|...'
```
