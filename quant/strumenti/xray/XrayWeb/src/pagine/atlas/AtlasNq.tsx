// Atlas NQ: candele vere, livelli storici della catena CME e approfondimento live separato.
import { Link, useLocation } from 'react-router';
import { useMisura, useGexTempo } from '../../api/domande';
import type { RispostaCandeleAtlas } from '../../api/tipi';
import { Esito, Vuoto } from '../../componenti/Esito';
import { Scheda } from '../../componenti/Scheda';
import { useFiltri } from '../../stato/contesto';
import { doppiaOra } from '../../formato';
import { GexNelTempo } from '../nq/GexNelTempo';
import { Grafico } from '../../componenti/Grafico';
import { assePrezzi, asseTempo, griglia, zoomTempo } from '../../viz/grafici';
import type { Opzioni } from '../../viz/echarts';
import { C } from '../../tema/colori';

export function AtlasNq() {
  const f = useFiltri();
  const { search } = useLocation();
  const qc = useMisura<RispostaCandeleAtlas>('atlas/candele', { radice: 'NQ', giorno: f.giorno }, f.vivo, f.pronto);
  const qt = useGexTempo('NQ', f.giorno);
  const candele = !qc.isPlaceholderData && qc.data && qc.data.giorno === f.giorno && !qc.data.troncato ? qc.data.candele : undefined;
  const gex = !qt.isPlaceholderData && qt.data?.giorno === f.giorno ? qt.data : undefined;
  const opzioni = (larghezza: number): Opzioni | null => {
    if (!candele?.length) return null;
    const min = Math.min(...candele.map(c => c.low)), max = Math.max(...candele.map(c => c.high));
    const margine = Math.max(1, (max - min) * .05);
    return { animation: false, grid: griglia(larghezza, { sotto: 34 }),
      xAxis: asseTempo(candele[0]!.ts, candele.at(-1)!.ts + 60_000),
      yAxis: assePrezzi(min - margine, max + margine), dataZoom: zoomTempo(),
      series: [{ type: 'candlestick', name: 'NQ M1 · ATAS',
        dimensions: ['tempo', 'open', 'close', 'low', 'high'], encode: { x: 'tempo', y: ['open', 'close', 'low', 'high'] },
        data: candele.map(c => [c.ts, c.open, c.close, c.low, c.high]),
        itemStyle: { color: C.freno, color0: C.acceleratore, borderColor: C.freno, borderColor0: C.acceleratore } }] };
  };
  return <div className="griglia">
    <Scheda titolo="Atlas NQ · prezzo e livelli" fonti={['catena']} larghezza={12} riserva="segno dealer supposto"
      breve="Le candele M1 chiuse vengono dal bridge; i livelli nel tempo dalla catena CME (convenzione A).">
      <p className="nota" role="status">{candele?.length ? `ATAS ${qc.data?.contratto ?? 'NQ'} · ultima chiusura ${doppiaOra(candele.at(-1)!.ts + 60_000)}` :
        qc.isFetching ? 'Candele in arrivo' : 'Candele ATAS non disponibili: eventuale linea di riferimento della GEX'}</p>
      {gex && gex.punti.length >= 2 ? <GexNelTempo d={gex} candele={candele} /> : candele?.length ?
        <><p className="nota">Livelli storici non disponibili: solo candele, nessuna esposizione inventata.</p>
        <Grafico opzioni={opzioni} altezza="alto" etichetta="Candele NQ M1"/></> :
        <Esito q={qc} rotta="atlas/candele">{() => <Vuoto>Nessuna candela chiusa o GEX temporale disponibile.</Vuoto>}</Esito>}
      <p className="nota">L'intera seduta archiviata non è un replay point-in-time certificato. Il riferimento del contratto è quello del chart ATAS effettivo.</p>
    </Scheda>
    <Scheda titolo="Approfondimenti NQ" fonti={['catena', 'cboe']}>
      <p className="nota">La catena, QQQ e NDX hanno solo l'ultimo snapshot per strike. Non inserirlo su una seduta storica.</p>
      <Link to={{ pathname: '/nq' }}>Profili GEX e livelli correnti NQ</Link>
      <Link to={{ pathname: '/trinity', search }}>Confronto Trinity</Link>
    </Scheda>
  </div>;
}
