import { describe, expect, it } from 'vitest';
import { screen, waitFor, within } from '@testing-library/react';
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
    expect(screen.getAllByRole('region', { name: 'Regime' })).toHaveLength(1);
    expect(screen.getByRole('region', { name: 'Freno e acceleratore, prezzo per prezzo' })).toBeInTheDocument();
    expect(screen.getByRole('region', { name: 'Chi ha comprato delta oggi' })).toBeInTheDocument();
    await waitFor(() => expect(chiamate.some((c) => c.includes('/api/intervalli-strike') && c.includes('0dte'))).toBe(true));
    await waitFor(() => expect(within(mappa).getByText('Mappa non disponibile')).toBeInTheDocument());
  });
});
