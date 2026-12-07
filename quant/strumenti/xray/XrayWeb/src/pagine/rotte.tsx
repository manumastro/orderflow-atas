// Le pagine e i gruppi della navigazione (5 novembre 2026: undici pagine, Livelli e Nel tempo diventano
// "Livelli nel tempo"). Ogni pagina dice quali filtri usa: la barra del contesto spegne gli altri, con la
// ragione scritta. Ogni gruppo porta la sua riserva: breve nella chip, intera nel piede.

import type { ComponentType } from 'react';
import {
  IconChartBar,
  IconChartCandle,
  IconChartHistogram,
  IconChartLine,
  IconCrystalBall,
  IconGauge,
  IconGridDots,
  IconNotes,
  IconPlugConnected,
  IconStack2,
  IconWaveSine,
  type Icon,
} from '@tabler/icons-react';
import { Adesso } from './xray/Adesso';
import { Es } from './xray/Es';
import { Trinity } from './trinity/Trinity';
import { AtlasNq } from './atlas/AtlasNq';
import { PerStrike } from './xray/PerStrike';
import { HeatMap } from './xray/HeatMap';
import { Deriva } from './xray/Deriva';
import { Livelli } from './xray/Livelli';
import { Previsione } from './xray/Previsione';
import { Volatilita } from './volatilita/Volatilita';
import { NqQqq } from './nq/NqQqq';
import { Fonti } from './fonti/Fonti';
import { Lettura } from './lettura/Lettura';

/** Il nome del sito: si cambia qui, in una riga (D19). */
export const MARCHIO = 'Orderflow · Options';
export const WORKSPACE_IDS = ['xray', 'nq'] as const;

export type GruppoId = 'lettura' | 'xray' | 'volatilita' | 'nq' | 'fonti';

export interface Gruppo {
  id: GruppoId;
  titolo: string;
  sotto: string;
  icona: Icon;
  /** la parola della barra in basso del telefono */
  breve: string;
  /** la riserva intera: il piede della pagina */
  riserva: string;
  /** la riserva breve: la chip della barra del contesto */
  riservaBreve: string;
}

export interface Filtri {
  giorno: boolean;
  istante: boolean;
  prezzi: boolean;
}

export interface Pagina {
  percorso: string;
  titolo: string;
  gruppo: GruppoId;
  Componente: ComponentType;
  filtri: Filtri;
  /** una riga nel mega-menu ("la giornata minuto per minuto") */
  breve: string;
  /** la frase dell'Intro di prima, nella "i" della pagina */
  spiega: string;
  icona?: Icon;
}

export const GRUPPI: Gruppo[] = [
  {
    id: 'lettura',
    titolo: 'Lettura',
    sotto: 'il punto della situazione, scritto dall’agente su richiesta',
    icona: IconNotes,
    breve: 'Lettura',
    riserva:
      'Scritta dall’agente su richiesta, dai dati di questa pagina e del chart di ATAS: è il punto della situazione, non un segnale. Nessuna regola operativa è approvata, e nessun livello delle opzioni è provato su NQ.',
    riservaBreve: 'descrive, non dà segnali',
  },
  {
    id: 'xray',
    titolo: 'Atlas',
    sotto: 'la stima di OptionsDepth sui market maker di SPX',
    icona: IconChartHistogram,
    breve: 'Atlas',
    riserva:
      'Candele M1 da ATAS quando disponibili. ES: stima OptionsDepth su SPX, prezzi convertiti con la base ES−SPX; NQ: GEX della catena CME con segno supposto. Nessun livello è provato; orari New York.',
    riservaBreve: 'fonti dichiarate · livelli non provati',
  },
  {
    id: 'volatilita',
    titolo: 'Volatilità',
    sotto: 'la paura del mercato, da quattro fonti',
    icona: IconWaveSine,
    breve: 'Volat.',
    riserva:
      'La volatilità implicita è il prezzo dell’assicurazione, non una previsione del movimento. Ricostruita da noi su ES e NQ, stimata da X-Ray, pubblicata dal Cboe: le fonti si confrontano, nessuna è provata come segnale. Orari di New York.',
    riservaBreve: 'prezzo dell’assicurazione · non previsione',
  },
  {
    id: 'nq',
    titolo: 'Trinity',
    sotto: 'le board SPX, QQQ e NDX/NQ da fonti distinte',
    icona: IconChartCandle,
    breve: 'Trinity',
    riserva:
      'SPX: stima OptionsDepth in prezzi SPX. QQQ e NDX/NQ: GEX ricostruita in prezzi NQ, convenzione A (segno supposto). Le unità e gli orari differiscono, nessuna equivalenza né allineamento validato. Le board NQ, QQQ e NDX sono solo l’ultimo dato.',
    riservaBreve: 'fonti e unità distinte · non provato',
  },
  {
    id: 'fonti',
    titolo: 'Fonti',
    sotto: 'lo stato di ogni fonte',
    icona: IconPlugConnected,
    breve: 'Fonti',
    riserva: 'Ogni fonte dice quando è arrivato l’ultimo dato. Un dato vecchio si dichiara, non si legge come dato di adesso.',
    riservaBreve: 'un dato vecchio si dichiara',
  },
];

const tutti: Filtri = { giorno: true, istante: true, prezzi: true };
const nessuno: Filtri = { giorno: false, istante: false, prezzi: false };

export const PAGINE: Pagina[] = [
  {
    percorso: 'lettura',
    titolo: 'Lettura',
    gruppo: 'lettura',
    Componente: Lettura,
    filtri: nessuno,
    breve: 'il punto della situazione, scritto dall’agente',
    spiega:
      'Il punto della situazione, scritto dall’agente quando glielo chiedi (“vedi ora”, “aggiorna la lettura”). Si aggiorna da solo appena l’agente ne scrive una nuova. Descrive, non dà segnali.',
    icona: IconNotes,
  },
  {
    percorso: 'atlas',
    titolo: 'Atlas ES',
    gruppo: 'xray',
    Componente: Es,
    filtri: tutti,
    breve: 'candele ES, mappa, livelli, profilo e flussi',
    spiega: 'Panoramica di ES con i dati SPX di OptionsDepth: mappa temporale GEX, scala dei prezzi, profilo gamma, regime e flussi. I dati mancanti si dichiarano; il grafico storico mostra la seduta archiviata, non un replay certificato.',
    icona: IconChartCandle,
  },
  {
    percorso: 'atlas-nq',
    titolo: 'Atlas NQ',
    gruppo: 'xray',
    Componente: AtlasNq,
    filtri: { giorno: true, istante: false, prezzi: false },
    breve: 'candele NQ con zero gamma e muri storici CME',
    spiega: 'Candele reali M1 del contratto NQ da ATAS e livelli temporali della catena CME. Il segno dei dealer è supposto; non è un replay certificato.',
    icona: IconChartCandle,
  },
  {
    percorso: 'adesso',
    titolo: 'Adesso',
    gruppo: 'xray',
    Componente: Adesso,
    filtri: tutti,
    breve: 'le quattro domande, adesso',
    spiega:
      'Dove sta il prezzo rispetto alle zone in cui le coperture dei market maker frenano o accelerano il movimento, e chi è posizionato come.',
    icona: IconGauge,
  },
  {
    percorso: 'strike',
    titolo: 'Per strike',
    gruppo: 'xray',
    Componente: PerStrike,
    filtri: tutti,
    breve: 'l’esposizione di una scadenza, strike per strike',
    spiega:
      'L’esposizione dei market maker (o il delta di un gruppo) su ogni strike, attorno al prezzo. Una barra lunga vicina al prezzo è uno strike che pesa.',
    icona: IconChartBar,
  },
  {
    percorso: 'heatmap',
    titolo: 'Heat map',
    gruppo: 'xray',
    Componente: HeatMap,
    filtri: tutti,
    breve: 'strike per scadenza, con il numero nella cella',
    spiega:
      'Tutte le scadenze (o tutti i gruppi) insieme, strike per strike: si vede subito dove si concentra il peso e se le scadenze dicono la stessa cosa.',
    icona: IconGridDots,
  },
  {
    percorso: 'livelli',
    titolo: 'Livelli nel tempo',
    gruppo: 'xray',
    // Livelli e Nel tempo uniti (fase 2, P2): lo sfondo della mappa e' un comando del grafico
    Componente: Livelli,
    filtri: tutti,
    breve: 'flip e muri durante la giornata, sul prezzo',
    spiega:
      'I livelli chiave di OptionsDepth: i flip (dove il regime cambia) e i picchi (dove il freno o l’acceleratore sono più forti), come si sono mossi durante la giornata, con il prezzo sopra.',
    icona: IconStack2,
  },
  {
    percorso: 'deriva',
    titolo: 'Deriva',
    gruppo: 'xray',
    Componente: Deriva,
    filtri: tutti,
    breve: 'la giornata minuto per minuto',
    spiega:
      'La giornata minuto per minuto: come si sono mossi insieme il prezzo, il regime, la gamma dei market maker e il delta scambiato dai gruppi. Passa il mouse su un pannello: il cursore si muove su tutti.',
    icona: IconChartLine,
  },
  {
    percorso: 'previsione',
    titolo: 'Previsione',
    gruppo: 'xray',
    Componente: Previsione,
    filtri: tutti,
    breve: 'cosa prevede OptionsDepth per il resto della seduta e per domani',
    spiega:
      'Come OptionsDepth si aspetta che cambino freno e acceleratore nelle prossime ore (o nella prossima seduta), se le posizioni restano quelle di adesso. Cambia col tempo che passa e con la charm, non con chi apre o chiude.',
    icona: IconCrystalBall,
  },
  {
    percorso: 'volatilita',
    titolo: 'Volatilità',
    gruppo: 'volatilita',
    Componente: Volatilita,
    filtri: { giorno: true, istante: false, prezzi: false },
    breve: 'il meteo: quanto costa assicurarsi',
    spiega:
      'Quanto il mercato paga per assicurarsi contro i movimenti, su Nasdaq 100 e S&P 500: da quattro fonti messe una sopra l’altra, per vedere se dicono la stessa cosa.',
    icona: IconWaveSine,
  },
  {
    percorso: 'trinity',
    titolo: 'Trinity',
    gruppo: 'nq',
    Componente: Trinity,
    filtri: { giorno: true, istante: true, prezzi: false },
    breve: 'SPX, QQQ e NDX/NQ affiancati',
    spiega: 'Tre board GEX con fonti distinte; SPX per scadenza, QQQ e NDX/NQ in prezzi NQ, aggregate. QQQ/NDX/NQ solo ultimo dato; non è una misura di allineamento validata.',
    icona: IconGridDots,
  },
  {
    percorso: 'nq',
    titolo: 'NQ · QQQ',
    gruppo: 'nq',
    Componente: NqQqq,
    filtri: nessuno,
    breve: 'la vista Exposure di NQ',
    spiega:
      'La gamma dei dealer su NQ vista da tre fonti: le opzioni NQ che riceve ATAS, e le catene pubbliche di QQQ e NDX del Cboe, tutte portate in prezzi di NQ.',
    icona: IconChartCandle,
  },
  {
    percorso: 'fonti',
    titolo: 'Fonti',
    gruppo: 'fonti',
    Componente: Fonti,
    filtri: nessuno,
    breve: 'la diagnosi delle fonti',
    spiega: 'Da dove viene ogni numero della pagina, e quanto è fresco. Un dato vecchio si dichiara, non si legge come dato di adesso.',
    icona: IconPlugConnected,
  },
];

/** I vecchi indirizzi che rimandano a una pagina nuova, con la stessa query (D9). */
export const REINDIRIZZI: Record<string, string> = { tempo: 'livelli', es: 'atlas' };

/** La pagina di un percorso, anche di uno vecchio (tempo -> livelli). */
export const paginaDi = (percorso: string): Pagina | undefined => {
  const p = REINDIRIZZI[percorso] ?? percorso;
  return PAGINE.find((x) => x.percorso === p);
};

export const gruppoDi = (id: GruppoId): Gruppo => GRUPPI.find((g) => g.id === id) ?? GRUPPI[1]!;
