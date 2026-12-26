// Turns legal/*.md into the web pages and into the text the game shows, so both always say the same.
// node build.mjs            build (missing details are shown in [brackets])
// node build.mjs --release  build, and stop if a detail is missing (runs before every publish)
import fs from 'node:fs'; import path from 'node:path'; import { fileURLToPath } from 'node:url';
const here = path.dirname(fileURLToPath(import.meta.url)), game = path.join(here, '..', 'Assets', 'Resources', 'Legal');
const site = JSON.parse(fs.readFileSync(path.join(here, 'site.json'), 'utf8')), release = process.argv.includes('--release');
const missing = ['developer', 'person', 'email'].filter(k => !site[k]);
if (release && missing.length) { console.error('Not published: fill in ' + missing.join(' and ') + ' in Website/site.json'); process.exit(1); }
const fill = s => s.replaceAll('{{GAME}}', site.game).replaceAll('{{DEVELOPER}}', site.developer || '[developer name]').replaceAll('{{PERSON}}', site.person || '[your name]').replaceAll('{{EMAIL}}', site.email || '[contact email]')
  .replaceAll('{{URL}}', site.url).replaceAll('{{UPDATED}}', site.updated);
const esc = s => s.replaceAll('&', '&amp;').replaceAll('<', '&lt;').replaceAll('>', '&gt;');
const blocks = md => fill(md).trim().split(/\n\s*\n/);

function html(md) {
  const inline = s => esc(s).replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>').replace(/https:\/\/[\w./-]*\w/g, u => `<a href="${u}">${u.slice(8)}</a>`)
    .replace(/(?<![\w/.])policies\.google\.com\/privacy/g, '<a href="https://policies.google.com/privacy" rel="noopener">policies.google.com/privacy</a>')
    .replace(/[\w.+-]+@[\w-]+\.[\w.]*\w/g, m => `<a href="mailto:${m}">${m}</a>`);
  return blocks(md).map(b => b.startsWith('## ') ? `<h2>${inline(b.slice(3))}</h2>` : b.startsWith('# ') ? `<h1>${inline(b.slice(2))}</h1>`
    : b.startsWith('- ') ? '<ul>' + b.split('\n').map(l => `<li>${inline(l.slice(2))}</li>`).join('') + '</ul>' : `<p>${inline(b).replaceAll('\n', '<br>')}</p>`).join('\n');
}
// TextMeshPro tags. The title is left out: the screen has its own.
function tmp(md) {
  const inline = s => s.replace(/\*\*(.+?)\*\*/g, '$1');   // the whole text is bold in the game, for small screens
  const out = blocks(md).filter(b => !b.startsWith('# ')).map(b => b.startsWith('## ') ? `<size=135%>${inline(b.slice(3))}</size>\n`
    : (b.startsWith('- ') ? b.split('\n').map(l => `•<indent=1em>${inline(l.slice(2))}</indent>`).join('\n') : inline(b)) + '\n<size=45%> \n</size>');
  return '<b>' + out.join('').trimEnd().replace(/\n<size=45%> \n<\/size>$/, '') + '</b>\n';
}
const page = (title, body) => `<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1">
<title>${title} | ${site.game}</title>
<meta name="description" content="${title} of the game ${site.game}.">
<link rel="icon" href="/img/icon-192.png"><link rel="stylesheet" href="/style.css">
</head>
<body class="doc">
<header class="bar"><a href="/"><img src="/img/logo.webp" alt="${site.game}, home" width="1000" height="199"></a><nav><a href="/privacy">Privacy</a><a href="/terms">Terms</a></nav></header>
<main class="sheet">
${body}
</main>
<footer class="foot"><p>${esc(site.game)}</p><nav><a href="/">Home</a><a href="/privacy">Privacy</a><a href="/terms">Terms</a></nav></footer>
</body>
</html>
`;
fs.mkdirSync(game, { recursive: true });
for (const [id, title] of [['privacy', 'Privacy Policy'], ['terms', 'Terms of Use']]) {
  const md = fs.readFileSync(path.join(here, 'legal', id + '.md'), 'utf8');
  fs.writeFileSync(path.join(here, 'public', id + '.html'), page(title, html(md)));
  fs.writeFileSync(path.join(game, id + '.txt'), tmp(md));
}
console.log('Built privacy and terms.' + (missing.length ? ' Still missing: ' + missing.join(', ') : ''));
