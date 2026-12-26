import { initializeApp } from 'https://www.gstatic.com/firebasejs/13.5.1/firebase-app.js';
import { getAuth, GoogleAuthProvider, signInWithPopup, signOut, onAuthStateChanged, connectAuthEmulator } from 'https://www.gstatic.com/firebasejs/13.5.1/firebase-auth.js';
import { getFirestore, doc, getDoc, getDocs, collection, query, orderBy, limit, writeBatch, serverTimestamp, connectFirestoreEmulator } from 'https://www.gstatic.com/firebasejs/13.5.1/firebase-firestore.js';
import { clean, pack, problems, differences, MAX, STATES } from '/admin/settings.js';

const $ = id => document.getElementById(id);
const ADS = [
  ['doubleCoinsPerDay', 'Double the coins of a run', 'times a day'],
  ['revivePerRun', 'Continue after a crash', 'times a run'],
  ['doubleGiftPerDay', 'Double a gift', 'times a day'],
  ['extraDailyPerDay', 'One more daily challenge reward', 'times a day'],
];
let db, auth, base, items, names, live, version = 0, draft, day = 1, busy = false;

function el(tag, props = {}, ...kids) { const e = Object.assign(document.createElement(tag), props); e.append(...kids); return e; }
const when = t => t?.toDate ? t.toDate().toLocaleString([], { dateStyle: 'medium', timeStyle: 'short' }) : '';
const copy = o => structuredClone(o);

function gate(text, { signIn = false, other = false } = {}) {
  $('panel').hidden = true; $('gate').hidden = false; $('gateText').textContent = text; $('signIn').hidden = !signIn; $('otherAccount').hidden = !other;
}

async function start() {
  const reply = await fetch('/__/firebase/init.json');
  if (!reply.ok) throw new Error('The website is not connected to Firebase yet.');
  const app = initializeApp(await reply.json());
  auth = getAuth(app); db = getFirestore(app);
  if (location.hostname === 'localhost' || location.hostname === '127.0.0.1') { connectAuthEmulator(auth, 'http://127.0.0.1:9099', { disableWarnings: true }); connectFirestoreEmulator(db, '127.0.0.1', 8085); }
  const d = await (await fetch('/admin/defaults.json')).json();
  base = d.settings; items = d.items; names = d.entries;
  onAuthStateChanged(auth, user => enter(user).catch(e => gate('Could not load the settings. ' + plain(e), { signIn: !user, other: !!user })));
}

async function enter(user) {
  if (!user) return gate('Only for the people who run the game.', { signIn: true });
  gate('Checking your account…');
  if (!(await getDoc(doc(db, 'admins', user.uid))).exists())
    return gate(`${user.email} is not an admin. To allow it, add this user ID to "admins" in Firebase: ${user.uid}`, { other: true });
  $('who').textContent = user.email;
  await load();
  $('gate').hidden = true; $('panel').hidden = false;
}

async function load() {
  const s = await getDoc(doc(db, 'config', 'live'));
  version = s.exists() ? s.data().version : 0;
  live = s.exists() ? clean(JSON.parse(s.data().payload), base, items) : copy(base);
  $('live').textContent = s.exists() ? `Version ${version} is live, published ${when(s.data().savedAt)}` : 'Nothing published yet. Players have the built-in settings.';
  draft = copy(live);
  const old = await getDocs(query(collection(db, 'config_history'), orderBy('version', 'desc'), limit(12)));
  $('history').replaceChildren(...old.docs.map(h => {
    const v = h.data(), back = el('button', { className: 'quiet', textContent: 'Bring back' });
    back.setAttribute('aria-label', `Bring back version ${v.version}`);
    back.onclick = () => { draft = clean(JSON.parse(v.payload), base, items); draw(); scrollTo({ top: 0 }); };
    return el('li', {}, el('span', {}, el('b', { textContent: `Version ${v.version}` }), el('span', { textContent: [when(v.savedAt), v.note].filter(Boolean).join(' · ') })), v.version === version ? el('span', { textContent: 'Live now' }) : back);
  }));
  if (old.empty) $('history').append(el('li', { textContent: 'No versions yet.' }));
  draw();
}

function picture(g) {
  const it = items.find(i => i.id === g.item);
  if (it) { const d = el('span', { className: 'dot ' + it.kind }); d.style.background = it.color; return d; }
  return el('img', { src: g.gems && !g.coins ? '/img/gem.webp' : '/img/coin.webp', alt: '' });
}
function words(g) {
  const it = items.find(i => i.id === g.item), n = [];
  if (it) n.push(it.label); if (g.coins) n.push(`${g.coins} coins`); if (g.gems) n.push(`${g.gems} gem${g.gems > 1 ? 's' : ''}`);
  return n.join(' + ') || 'Empty';
}

function draw() { drawDays(); drawDay(); drawAds(); drawCatalog(); $('cMin').value = draft.dailyChallenge.coinsMin; $('cMax').value = draft.dailyChallenge.coinsMax; state(); }
function drawDays() {
  $('days').replaceChildren(...draft.calendar.map((g, i) => {
    const b = el('button', { type: 'button' }, el('small', { textContent: 'Day ' + g.day }), picture(g), el('span', { textContent: words(g) }));
    b.setAttribute('aria-pressed', g.day === day); b.classList.toggle('changed', JSON.stringify(g) !== JSON.stringify(live.calendar[i]));
    b.onclick = () => { day = g.day; drawDays(); drawDay(); };
    return el('li', {}, b);
  }));
}
function drawDay() {
  const g = draft.calendar[day - 1];
  $('dayTitle').textContent = 'Day ' + day; $('item').value = g.item; $('coins').value = g.coins; $('gems').value = g.gems;
  $('dayHint').textContent = g.item ? 'A player who already owns this item gets coins instead.' : 'Coins, gems, or both.';
}
function drawAds() {
  $('adsOn').checked = draft.ads.enabled; $('ads').classList.toggle('off', !draft.ads.enabled);
  $('ads').replaceChildren(...ADS.map(([key, name, unit]) => {
    const input = el('input', { type: 'number', min: 0, max: 10, value: draft.ads[key], disabled: !draft.ads.enabled, inputMode: 'numeric' });
    input.oninput = () => { draft.ads[key] = input.value === '' ? NaN : +input.value; state(); };
    return el('label', {}, el('span', {}, el('b', { textContent: name }), el('span', { textContent: unit })), input);
  }));
}
function drawCatalog() {
  for (const [list, kind] of [['cars', 'car'], ['worlds', 'world']]) $(list).replaceChildren(...draft.catalog.flatMap((c, i) => {
    const name = names[i]; if (name.kind !== kind) return [];
    if (name.starter) return [el('li', {}, el('b', { textContent: name.label }), el('span', { className: 'note', textContent: 'Free for everyone from the start' }))];
    const price = el('input', { type: 'number', min: 0, max: MAX.price, value: c.coins, inputMode: 'numeric' }), status = el('select', {}, ...Object.entries(STATES).map(([v, t]) => el('option', { value: v, textContent: t }))), from = el('input', { type: 'date', value: c.from });
    price.setAttribute('aria-label', `${name.label}: price in coins`); status.setAttribute('aria-label', `${name.label}: status`); from.setAttribute('aria-label', `${name.label}: opens on`);
    status.value = c.state;
    const row = el('li', {}, el('b', { textContent: name.label }), price, status, from);
    const mark = () => { from.hidden = c.state === 'on'; row.classList.toggle('changed', JSON.stringify(c) !== JSON.stringify(live.catalog[i])); state(); };
    price.oninput = () => { c.coins = price.value === '' ? NaN : +price.value; mark(); };
    status.onchange = () => { c.state = status.value; if (c.state === 'on') c.from = from.value = ''; mark(); };
    from.oninput = () => { c.from = from.validity.badInput ? '?' : from.value; mark(); };
    from.hidden = c.state === 'on'; row.classList.toggle('changed', JSON.stringify(c) !== JSON.stringify(live.catalog[i]));
    return [row];
  }));
}
function state() {
  const wrong = problems(draft, items, names), n = differences(live, draft, items, names).length;
  $('dirty').textContent = wrong[0] ?? (n ? `${n} unpublished change${n > 1 ? 's' : ''}` : '');
  $('publish').disabled = busy || !!wrong.length || (!n && version > 0); $('undo').disabled = !n && !wrong.length;
}
const num = (input, set) => { $(input).oninput = () => { set($(input).value === '' ? NaN : +$(input).value); state(); if (input === 'coins' || input === 'gems') drawDays(); }; };

function plain(e) {
  if (e?.code === 'permission-denied') return 'Firebase refused it. Someone may have published in the meantime: reload the page and try again.';
  if (e?.code === 'unavailable') return 'No connection to Firebase. Check your internet and try again.';
  return e?.message ?? String(e);
}

async function publish() {
  busy = true; $('confirmGo').disabled = true; $('publishError').textContent = '';
  try {
    const data = { payload: JSON.stringify(pack(draft, base)), version: version + 1, savedAt: serverTimestamp(), note: $('note').value.trim() };
    const b = writeBatch(db); b.set(doc(db, 'config', 'live'), data); b.set(doc(db, 'config_history', String(version + 1)), data);
    await b.commit(); $('note').value = ''; $('confirm').close(); await load();
  } catch (e) { $('publishError').textContent = plain(e); }
  finally { busy = false; $('confirmGo').disabled = false; state(); }
}

const signIn = () => { const p = new GoogleAuthProvider(); p.setCustomParameters({ prompt: 'select_account' }); signInWithPopup(auth, p).catch(e => { if (!/popup-closed|cancelled-popup/.test(e.code)) gate('Sign-in did not work. ' + plain(e), { signIn: true }); }); };
$('signIn').onclick = signIn; $('otherAccount').onclick = signIn; $('signOut').onclick = () => signOut(auth);
$('undo').onclick = () => { draft = copy(live); draw(); };
$('defaults').onclick = () => { draft = copy(base); draw(); scrollTo({ top: 0 }); };
$('publish').onclick = () => {
  const list = differences(live, draft, items, names);
  $('changes').replaceChildren(...(list.length ? list : ['The built-in settings, unchanged']).map(t => el('li', { textContent: t }))); $('publishError').textContent = ''; $('confirm').showModal();
};
$('cancel').onclick = () => $('confirm').close(); $('confirmGo').onclick = publish;
$('day').onsubmit = e => e.preventDefault();
$('adsOn').onchange = () => { draft.ads.enabled = $('adsOn').checked; drawAds(); state(); };
$('item').onchange = () => { draft.calendar[day - 1].item = $('item').value; drawDays(); drawDay(); state(); };
num('coins', v => draft.calendar[day - 1].coins = v); num('gems', v => draft.calendar[day - 1].gems = v);
num('cMin', v => draft.dailyChallenge.coinsMin = v); num('cMax', v => draft.dailyChallenge.coinsMax = v);
addEventListener('beforeunload', e => { if (draft && live && differences(live, draft, items, names).length) e.preventDefault(); });

start().then(() => {
  const kinds = { colour: 'Paints', sticker: 'Stickers', trim: 'Trims' };
  $('item').append(el('option', { value: '', textContent: 'Coins or gems only' }), ...Object.entries(kinds).map(([k, label]) => el('optgroup', { label }, ...items.filter(i => i.kind === k).map(i => el('option', { value: i.id, textContent: i.label })))));
}).catch(e => gate(plain(e)));
