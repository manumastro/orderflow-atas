import { describe, expect, it } from 'vitest';
import { screen, within } from '@testing-library/react';
import { rendi, serverFinto } from '../../test/strumenti';
import { Trinity } from './Trinity';
import heat from '../../api/esempi/xray-heatmap.json';
import nq from '../../api/esempi/nq-gex.json';

describe('Trinity', () => {
  it('tre board, senza fingere disponibilità di SPY', async () => {
    serverFinto({ '/api/heatmap': heat, '/api/nq/gex': nq });
    rendi(<Trinity />, '/trinity');
    expect(await screen.findByRole('region', { name: 'SPX · OptionsDepth' })).toBeInTheDocument();
    expect(await screen.findByRole('region', { name: 'QQQ · Cboe → NQ' })).toBeInTheDocument();
    expect(screen.getByRole('region', { name: 'NDX · Cboe → NQ' })).toBeInTheDocument();
    expect(screen.getByText(/SPY non disponibile/)).toBeInTheDocument();
  });
  it('non proietta dati correnti NQ/QQQ/NDX nello storico', async () => {
    serverFinto({ '/api/heatmap': heat, '/api/nq/gex': nq });
    rendi(<Trinity />, '/trinity?giorno=2026-10-30');
    const qqq = await screen.findByRole('region', { name: 'QQQ · Cboe → NQ' });
    expect(await within(qqq).findByText(/non disponibile nello storico/)).toBeInTheDocument();
  });
});
