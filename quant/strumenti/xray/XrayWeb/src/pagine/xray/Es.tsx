// Workspace ES: i calcoli restano nel server e nelle viste esistenti.
// Adesso fornisce sintesi, scala, profilo e flussi; Livelli aggiunge la mappa temporale.
import { Adesso } from './Adesso';
import { Livelli } from './Livelli';

export function Es() {
  return <Adesso graficoPrincipale={<Livelli integrato />} />;
}
