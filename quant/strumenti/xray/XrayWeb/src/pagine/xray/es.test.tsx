import { describe, expect, it } from 'vitest';
import { screen, waitFor, within } from '@testing-library/react';
import { grafici } from '../../test/preparazione';
import { rendi, serverFinto } from '../../test/strumenti';
import { Es } from './Es';
import adesso from '../../api/esempi/xray-adesso.json';
import livelli from '../../api/esempi/xray-livelli.json';
import flusso from '../../api/esempi/xray-flusso.json';
import quattro from '../../api/esempi/quattro-domande-es.json';

// Il profilo ha una fixture nella suite originaria; qui il 404 verifica anche la gestione dell'assenza.
describe('Workspace ES', () => {
  it('un solo riepilogo, una sola scala e le viste integrate; mappa 0DTE richiesta', async () => {
    const chiamate = serverFinto({ '/api/adesso': adesso, '/api/livelli': livelli, '/api/flusso': flusso, '/api/quattro-domande': quattro });
    rendi(<Es />, '/es?giorno=2026-10-30');
    const mappa = await screen.findByRole('region', { name: 'Il prezzo e i livelli della giornata' });
    expect(within(mappa).getByRole('radio', { name: 'GEX per strike' })).toBeChecked();
    await screen.findByRole('region', { name: 'La scala dei prezzi' });
    expect(screen.queryByRole('region', { name: 'La scala dei livelli' })).not.toBeInTheDocument();
    expect(await screen.findAllByRole('region', { name: 'Regime' })).toHaveLength(1);
    expect(screen.getByRole('region', { name: 'Freno e acceleratore, prezzo per prezzo' })).toBeInTheDocument();
    expect(screen.getByRole('region', { name: 'Chi ha comprato delta oggi' })).toBeInTheDocument();
    await waitFor(() => expect(chiamate.some((c) => c.includes('/api/intervalli-strike') && c.includes('0dte'))).toBe(true));
    await waitFor(() => expect(within(mappa).getByText('Mappa non disponibile')).toBeInTheDocument());
  });
  it('disegna candele OHLC effettive del giorno e non una linea inventata', async () => {
    const ts = livelli.tempi[0]!;
    serverFinto({ '/api/adesso': adesso, '/api/livelli': livelli, '/api/flusso': flusso,
      '/api/quattro-domande': quattro,
      '/api/atlas/candele': { radice: 'ES', giorno: '2026-10-30', contratto: 'ESZ6', fonte: 'ATAS', quando: ts,
        troncato: false, errore: null, candele: [{ ts, open: 7600, high: 7602, low: 7599, close: 7601, volume: 5 }] } });
    rendi(<Es />, '/atlas?giorno=2026-10-30');
    await waitFor(() => {
      const serie = grafici.flatMap(g => g.opzioni.flatMap(o => (o as { series?: { type: string; data?: unknown[] }[] }).series ?? []));
      expect(serie.find(x => x.type === 'candlestick')?.data).toEqual([[ts, 7600, 7601, 7599, 7602]]);
    });
  });
});
