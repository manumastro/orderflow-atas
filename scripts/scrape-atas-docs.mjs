// Scarica la documentazione per sviluppatori di ATAS (https://docs.atas.net) in docs/atas/.
//
// Dal novembre 2026 il sito e' DocFX (prima era Doxygen, sotto /en/, e questo script lo leggeva da
// navtreedata.js, che non esiste piu'). Due parti:
//   guide/  gli articoli, presi gia' in markdown dagli indirizzi che il sito elenca in /llms.txt;
//   api/    il riferimento delle classi, una pagina per tipo, dalla sitemap, convertito da HTML.
// Riscrive solo guide/ e api/: ai-connect/ (dall'MCP di ATAS) e gli archivi restano.
//
//   node scripts/scrape-atas-docs.mjs [cartella di uscita, default docs/atas]

import { mkdir, writeFile, rm } from 'node:fs/promises';
import path from 'node:path';

const SITE = 'https://docs.atas.net/';
const OUT = path.resolve(process.argv[2] ?? 'docs/atas');
const PARALLEL = 8;

const decodeEntities = (s) => s
  .replace(/&#(\d+);/g, (_, c) => String.fromCharCode(Number(c)))
  .replace(/&#x([0-9a-fA-F]+);/g, (_, c) => String.fromCharCode(parseInt(c, 16)))
  .replace(/&nbsp;/g, ' ').replace(/&lt;/g, '<').replace(/&gt;/g, '>')
  .replace(/&quot;/g, '"').replace(/&#39;/g, "'").replace(/&amp;/g, '&');
const stripTags = (s) => decodeEntities(s.replace(/<[^>]+>/g, ''));
const squash = (s) => s.replace(/\r/g, '').replace(/\t/g, ' ').replace(/[  ]+\n/g, '\n')
  .replace(/\n{3,}/g, '\n\n').replace(/[ ]{2,}/g, ' ').trim();

const fetchText = async (url, tries = 3) => {
  for (let i = 1; ; i += 1) {
    try {
      const r = await fetch(url);
      if (!r.ok) throw new Error(`HTTP ${r.status} per ${url}`);
      return await r.text();
    } catch (e) {
      if (i >= tries) throw e;
      await new Promise((ok) => setTimeout(ok, 1000 * i));
    }
  }
};

// un link del sito diventa un percorso relativo dentro docs/atas, se la pagina e' fra quelle scaricate
const localLink = (href, fromFile, base = SITE) => {
  let url;
  try { url = new URL(href, base); } catch { return href; }
  if (url.host !== 'docs.atas.net') return href;
  let target = null;
  if (url.pathname.startsWith('/api/') && url.pathname.endsWith('.html')) {
    target = path.posix.join('api', path.posix.basename(url.pathname).replace(/\.html$/, '.md'));
  } else if (url.pathname.startsWith('/md/en/') || url.pathname.startsWith('/en/')) {
    target = path.posix.join('guide', url.pathname.replace(/^\/(md\/)?en\//, '').replace(/\.html$/, '.md'));
  }
  if (!target) return href;
  const rel = path.posix.relative(path.posix.dirname(fromFile), target);
  return rel + (url.hash || '');
};

const tableToMarkdown = (html) => {
  const rows = [...html.matchAll(/<tr[^>]*>([\s\S]*?)<\/tr>/gi)]
    .map((m) => [...m[1].matchAll(/<t[dh][^>]*>([\s\S]*?)<\/t[dh]>/gi)].map((c) => squash(stripTags(c[1])).replace(/\n+/g, ' ').replace(/\|/g, '\\|')));
  if (!rows.length) return '';
  const w = Math.max(...rows.map((r) => r.length));
  const norm = rows.map((r) => [...r, ...Array(w - r.length).fill('')]);
  return [norm[0], Array(w).fill('---'), ...norm.slice(1)].map((r) => `| ${r.join(' | ')} |`).join('\n');
};

const htmlToMarkdown = (html, file, base) => {
  let t = html.replace(/<script[\s\S]*?<\/script>/gi, '').replace(/<style[\s\S]*?<\/style>/gi, '')
    .replace(/<img[^>]*alt="([^"]*)"[^>]*>/gi, '$1').replace(/<img[^>]*>/gi, '');
  t = t.replace(/<pre[^>]*>([\s\S]*?)<\/pre>/gi, (_, code) => `\n\n\`\`\`\n${decodeEntities(code.replace(/<[^>]+>/g, '')).trimEnd()}\n\`\`\`\n\n`);
  t = t.replace(/<table[^>]*>([\s\S]*?)<\/table>/gi, (_, tb) => `\n\n${tableToMarkdown(tb)}\n\n`);
  t = t.replace(/<a[^>]*href="([^"]+)"[^>]*>([\s\S]*?)<\/a>/gi, (_, href, inner) => {
    const label = squash(stripTags(inner)) || href;
    return href.startsWith('#') ? label : `[${label}](${localLink(href, file, base)})`;
  });
  t = t.replace(/<code[^>]*>([\s\S]*?)<\/code>/gi, (_, c) => `\`${squash(decodeEntities(c.replace(/<[^>]+>/g, '')))}\``);
  for (let l = 6; l >= 1; l -= 1) {
    t = t.replace(new RegExp(`<h${l}[^>]*>([\\s\\S]*?)<\\/h${l}>`, 'gi'), (_, inner) => {
      const h = squash(stripTags(inner));
      return h ? `\n\n${'#'.repeat(l)} ${h}\n\n` : '';
    });
  }
  t = t.replace(/<li[^>]*>([\s\S]*?)<\/li>/gi, (_, inner) => { const i = squash(stripTags(inner)); return i ? `- ${i}\n` : ''; });
  t = t.replace(/<dt[^>]*>([\s\S]*?)<\/dt>/gi, (_, inner) => `\n**${squash(stripTags(inner))}**\n`);
  t = t.replace(/<br\s*\/?>/gi, '\n').replace(/<\/(p|div|dd|dl|ul|ol|section)>/gi, '\n\n').replace(/<[^>]+>/g, '');
  return squash(decodeEntities(t));
};

const pool = async (items, work) => {
  const results = [];
  let next = 0;
  await Promise.all(Array.from({ length: PARALLEL }, async () => {
    while (next < items.length) {
      const i = next; next += 1;
      results[i] = await work(items[i], i);
    }
  }));
  return results;
};

const write = async (rel, text) => {
  const full = path.join(OUT, rel);
  await mkdir(path.dirname(full), { recursive: true });
  await writeFile(full, `${text.trim()}\n`, 'utf8');
};

const main = async () => {
  const today = new Date().toISOString().slice(0, 10);
  await rm(path.join(OUT, 'guide'), { recursive: true, force: true });
  await rm(path.join(OUT, 'api'), { recursive: true, force: true });

  // le guide: llms.txt elenca ogni articolo con il suo indirizzo markdown
  const llms = await fetchText(new URL('llms.txt', SITE));
  const guides = [];
  let section = '';
  for (const line of llms.split('\n')) {
    const h = line.match(/^##\s+(.+)/);
    if (h) section = h[1].trim();
    const m = line.match(/^-\s+\[([^\]]+)\]\((https:\/\/docs\.atas\.net\/md\/[^)]+\.md)\)/);
    if (m) guides.push({ title: m[1], url: m[2], section });
  }
  await pool(guides, async (g) => {
    g.file = path.posix.join('guide', new URL(g.url).pathname.replace(/^\/md\/(en\/)?/, ''));
    let md = await fetchText(g.url);
    md = md.replace(/\]\((https:\/\/docs\.atas\.net\/[^)\s]+)\)/g, (_, href) => `](${localLink(href, g.file)})`);
    await write(g.file, `<!-- Fonte: ${g.url}, scaricata il ${today} -->\n\n${md}`);
  });

  // il riferimento: una pagina per tipo, dalla sitemap
  const sitemap = await fetchText(new URL('sitemap.xml', SITE));
  const apiUrls = [...sitemap.matchAll(/<loc>([^<]+\/api\/[^<]+\.html)<\/loc>/g)].map((m) => m[1]);
  const failed = [];
  const api = (await pool(apiUrls, async (url) => {
    const name = path.posix.basename(new URL(url).pathname).replace(/\.html$/, '');
    const file = path.posix.join('api', `${name}.md`);
    try {
      const html = await fetchText(url);
      const art = html.match(/<article[^>]*>([\s\S]*?)<\/article>/i);
      const title = squash(stripTags((html.match(/<title>([\s\S]*?)<\/title>/i) || [, name])[1])).replace(/\s*\|.*$/, '');
      await write(file, `<!-- Fonte: ${url}, scaricata il ${today} -->\n\n${htmlToMarkdown(art ? art[1] : html, file, url)}`);
      return { name, title, file };
    } catch (e) {
      failed.push(`${url}: ${e.message}`);
      return null;
    }
  })).filter(Boolean);

  // gli indici
  const bySection = new Map();
  for (const g of guides) bySection.set(g.section, [...(bySection.get(g.section) ?? []), g]);
  const lines = [
    '# La Documentazione Per Sviluppatori Di ATAS', '',
    `Fonte: ${SITE} (DocFX), scaricata il ${today} con \`node scripts/scrape-atas-docs.mjs\`. Testo di ATAS, non modificato;`,
    'i link fra le pagine sono stati resi relativi. Quando l\'API non e\' chiara si ispezionano gli assembly installati',
    '(`.claude/rules/indicatore-e-deploy.md`): la documentazione dichiara di seguire il ramo di sviluppo.', '',
    '- `guide/`: gli articoli', `- \`api/\`: il riferimento, ${api.length} pagine ([indice](api/indice.md))`,
    '- `ai-connect/`: il server MCP di ATAS X (istruzioni, strumenti, ATAS Script), scritto da `FabioOrderFlow/tools/atas_mcp.py`',
    '- `archivio-2026-06-doxygen/`: la copia del vecchio sito, del 14 giugno 2026', '',
  ];
  for (const [s, gs] of bySection) {
    lines.push(`## ${s}`, '', ...gs.map((g) => `- [${g.title}](${g.file})`), '');
  }
  await write('indice.md', lines.join('\n'));
  const ns = new Map();
  for (const a of api.sort((x, y) => x.name.localeCompare(y.name))) {
    const n = a.name.split('.').slice(0, -1).join('.') || a.name;
    ns.set(n, [...(ns.get(n) ?? []), a]);
  }
  const idx = ['# Il Riferimento Dell\'API Di ATAS', '', `${api.length} pagine, dalla sitemap di ${SITE}, ${today}.`, ''];
  for (const [n, as] of ns) idx.push(`## ${n}`, '', ...as.map((a) => `- [${a.title}](${path.posix.basename(a.file)})`), '');
  await write('api/indice.md', idx.join('\n'));

  console.log(`guide ${guides.length}, api ${api.length}, fallite ${failed.length} -> ${OUT}`);
  if (failed.length) console.log(failed.join('\n'));
};

main().catch((e) => { console.error(e); process.exit(1); });
