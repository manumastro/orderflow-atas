// Confronto di tre board con fonti separate. Nessuna normalizzazione incrociata né voto direzionale.
import { useMisura, useNuova } from '../../api/domande';
import type { GexFonte, RispostaHeatmap, RispostaNqGex } from '../../api/tipi';
import { Scheda } from '../../componenti/Scheda';
import { Esito, Vuoto } from '../../componenti/Esito';
import { Segmenti } from '../../componenti/Comandi';
import { TabellaHeat } from '../../componenti/TabellaHeat';
import { useFiltri } from '../../stato/contesto';
import { useScelte } from '../../stato/scelte';
import { num, sig, doppiaOra, etaLunga } from '../../formato';
import { rgbDi, inchiostroSu, segnoGamma } from '../../viz/grafici';
import './trinity.css';

type Ambito = '0dte' | 'tutte';
type Terza = 'gex-ndx' | 'gex-nq';
const identita = (x: number) => x;

export function Trinity() {
  const f = useFiltri();
  const [s, setS] = useScelte<{ ambito: Ambito; terza: Terza }>('trinity', { ambito: '0dte', terza: 'gex-ndx' });
  const spx = useMisura<RispostaHeatmap>('heatmap', { ...f.parametri, metrica: 'gex', ampiezza: 1 }, f.vivo, f.pronto);
  const nq = useNuova<RispostaNqGex>('nq/gex', { ambito: s.ambito === '0dte' ? '0dte' : undefined }, !f.passato);
  const data = nq.isPlaceholderData || f.passato ? undefined : nq.data;
  const panel = (id: string, titolo: string, fonte: 'catena' | 'cboe') => (
    <Scheda titolo={titolo} fonti={[fonte]} larghezza={4} breve="GEX aggregata per strike, in prezzi di NQ. Segno dei dealer supposto (convenzione A)."
      riserva="segno supposto" sotto="M$ per 1% di movimento. Scala di colore indipendente per board; non confrontare le intensità con OptionsDepth.">
      {f.passato ? <Vuoto>Solo ultima rilevazione: non disponibile nello storico.</Vuoto> :
        nq.isPlaceholderData ? <Vuoto>Aggiornamento della fonte…</Vuoto> :
        <Esito q={nq} rotta="nq/gex">{() => {
          const x = data?.fonti.find(v => v.id === id);
          return x ? <Board x={x} prezzo={data?.prezzoNQ ?? null} /> : <Vuoto>Fonte non disponibile.</Vuoto>;
        }}</Esito>}
    </Scheda>
  );
  return <>
    <div className="trinity-comandi">
      <div><h1>Trinity</h1><p className="nota">SPX · QQQ · {s.terza === 'gex-ndx' ? 'NDX' : 'NQ'}. Confronto visivo, non segnale. SPY non disponibile nelle fonti attuali.</p></div>
      <Segmenti<Ambito> etichetta="Ambito QQQ/NDX/NQ" valore={s.ambito} cambia={ambito => setS(p => ({ ...p, ambito }))}
        opzioni={[{ valore: '0dte', testo: '0DTE' }, { valore: 'tutte', testo: 'Tutte' }]} />
      <Segmenti<Terza> etichetta="Terza board" valore={s.terza} cambia={terza => setS(p => ({ ...p, terza }))}
        opzioni={[{ valore: 'gex-ndx', testo: 'NDX' }, { valore: 'gex-nq', testo: 'NQ CME' }]} />
    </div>
    <div className="griglia trinity">
      <Scheda titolo="SPX · OptionsDepth" fonti={['xray']} larghezza={4} breve="GEX stimata dei dealer per strike e gruppi di scadenze."
        riserva="stima OptionsDepth" sotto="Unità OptionsDepth. Strike SPX originali; nessun confronto quantitativo delle scale.">
        {spx.isPlaceholderData ? <Vuoto>Aggiornamento della board…</Vuoto> :
          <Esito q={spx} rotta="heatmap">{d => d.strike.length ?
            <><p className="nota">Rilevazione: {doppiaOra(d.ts)} · {f.passato ? 'storico' : 'ultima disponibile'}</p>
              <TabellaHeat dati={d} p={identita} unita="SPX" soloForti={false}/></> : <Vuoto>Nessuno strike disponibile.</Vuoto>}</Esito>}
      </Scheda>
      {panel('gex-qqq', 'QQQ · Cboe → NQ', 'cboe')}
      {panel(s.terza, s.terza === 'gex-ndx' ? 'NDX · Cboe → NQ' : 'NQ · catena CME', s.terza === 'gex-ndx' ? 'cboe' : 'catena')}
    </div>
    <p className="nota">Le board non sono sincronizzate al millisecondo; ogni fonte mostra il proprio orario. DEX, VEX, charm, volatilità, flussi e dettagli restano nelle viste di approfondimento.</p>
  </>;
}

function Board({ x, prezzo }: { x: GexFonte; prezzo: number | null }) {
  // Se non abbiamo il riferimento non inventiamo un centro; mostriamo gli strike disponibili.
  const strike = [...x.strike].filter(k => Number.isFinite(k.prezzo)).sort((a, b) => b.prezzo - a.prezzo);
  const vicini = prezzo == null ? strike : strike.filter(k => Math.abs(k.prezzo - prezzo) <= prezzo * 0.02);
  const max = Math.max(0, ...vicini.map(k => Math.abs(k.gex ?? 0)));
  const spot = prezzo == null ? -1 : vicini.findIndex(k => k.prezzo <= prezzo);
  return <>
    <p className="nota">{x.quando != null ? doppiaOra(x.quando) : 'Orario non dichiarato'} · {x.secondiFa != null ? etaLunga(x.secondiFa) : 'Età ignota'} · {x.scadenze ?? 'Scadenze non dichiarate'}</p>
    {x.nota && <p className="nota" role="status">{x.nota}</p>}
    <div className="trinity-livelli"><span>Zero {num(x.zeroGamma, 0)}</span><span>Call {num(x.callWall, 0)}</span><span>Put {num(x.putWall, 0)}</span></div>
    {!vicini.length ? <Vuoto>Nessuno strike nella finestra disponibile.</Vuoto> :
      <div className="tabella-scorre trinity-board">
        <table><thead><tr><th>Prezzo NQ</th><th>GEX · M$/1%</th></tr></thead><tbody>
          {vicini.map((k, i) => {
            const rgb = rgbDi(k.gex, max, segnoGamma);
            return <tr key={k.prezzo} className={i === spot ? 'trinity-spot' : undefined}>
              <td title={i === spot ? 'Prima riga sotto il prezzo NQ' : undefined}>{num(k.prezzo, 1)}</td>
              <td className={max > 0 && Math.abs(k.gex ?? 0) === max ? 'trinity-nodo' : undefined}
                style={rgb ? { background: `rgb(${rgb.join(',')})`, color: inchiostroSu(rgb) } : undefined}>
                {k.gex == null ? '—' : sig(k.gex, 2)}</td>
            </tr>;
          })}
        </tbody></table>
      </div>}
    <p className="nota">{x.conversione ? x.conversione.nota : 'Prezzi del contratto NQ'} · finestra ±2% se disponibile il prezzo.</p>
  </>;
}
