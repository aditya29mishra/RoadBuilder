// The shape of the game settings. The limits are the same as in the game (LiveConfig.cs), which checks everything again.
export const MAX = { coins: 1000, gems: 5, ads: 10, price: 100000 };
export const STATES = { on: 'In the game', soon: 'Coming soon', hidden: 'Hidden' };
const AD_NAMES = { doubleCoinsPerDay: 'Double the coins of a run', revivePerRun: 'Continue after a crash', doubleGiftPerDay: 'Double a gift', extraDailyPerDay: 'One more daily challenge reward' };
const okDate = d => d === '' || (/^\d{4}-\d\d-\d\d$/.test(d) && new Date(d + 'T00:00:00Z').toJSON()?.slice(0, 10) === d);
const same = (a, b) => a.coins === b.coins && a.state === b.state && a.from === b.from;
const okEntry = c => ok(c.coins, MAX.price) && c.state in STATES && okDate(c.from);
const ok = (n, max) => Number.isInteger(n) && n >= 0 && n <= max;

/** A full, valid copy: anything missing or wrong in an old version falls back to the built-in value. */
export function clean(s, base, items) {
  const r = structuredClone(base);
  if (typeof s?.ads?.enabled === 'boolean') r.ads.enabled = s.ads.enabled;
  for (const k in AD_NAMES) if (ok(s?.ads?.[k], MAX.ads)) r.ads[k] = s.ads[k];
  const c = s?.dailyChallenge; if (c && ok(c.coinsMin, MAX.coins) && ok(c.coinsMax, MAX.coins) && c.coinsMin <= c.coinsMax) r.dailyChallenge = { coinsMin: c.coinsMin, coinsMax: c.coinsMax };
  if (Array.isArray(s?.calendar)) for (const g of s.calendar) {
    if (!r.calendar[g?.day - 1] || !ok(g.coins, MAX.coins) || !ok(g.gems, MAX.gems) || (g.item && !items.some(i => i.id === g.item))) continue;
    r.calendar[g.day - 1] = { day: g.day, coins: g.coins, gems: g.gems, item: g.item || '' };
  }
  if (Array.isArray(s?.catalog)) for (const c of s.catalog) {
    const i = r.catalog.findIndex(x => x.id === c?.id), e = { id: c?.id, coins: c?.coins, state: c?.state, from: c?.from ?? '' };
    if (i >= 0 && okEntry(e)) r.catalog[i] = e;
  }
  return r;
}
/** What is stored: of the cars and worlds only those that differ from the built-in values, so a later game update can still change the rest. */
export const pack = (s, base) => ({ ...s, catalog: s.catalog.filter((c, i) => !same(c, base.catalog[i])) });
export function problems(s, items, names) {
  const p = [];
  for (const g of s.calendar) {
    if (!ok(g.coins, MAX.coins)) p.push(`Day ${g.day}: coins must be 0 to ${MAX.coins}`);
    else if (!ok(g.gems, MAX.gems)) p.push(`Day ${g.day}: gems must be 0 to ${MAX.gems}`);
    else if (!g.item && !g.coins && !g.gems) p.push(`Day ${g.day} has no gift`);
    else if (g.item && !items.some(i => i.id === g.item)) p.push(`Day ${g.day}: unknown item`);
  }
  for (const k in AD_NAMES) if (!ok(s.ads[k], MAX.ads)) p.push(`${AD_NAMES[k]}: use 0 to ${MAX.ads}`);
  const c = s.dailyChallenge;
  if (!ok(c.coinsMin, MAX.coins) || !ok(c.coinsMax, MAX.coins)) p.push(`Daily challenge: use 0 to ${MAX.coins}`); else if (c.coinsMin > c.coinsMax) p.push('Daily challenge: lowest is above highest');
  s.catalog.forEach((c, i) => {
    if (!ok(c.coins, MAX.price)) p.push(`${names[i].label}: use 0 to ${MAX.price} coins`);
    else if (!okDate(c.from)) p.push(`${names[i].label}: the date is not complete`);
  });
  return p;
}
export function differences(a, b, items, names) {
  const d = [], name = g => [items.find(i => i.id === g.item)?.label, g.coins && `${g.coins} coins`, g.gems && `${g.gems} gem${g.gems > 1 ? 's' : ''}`].filter(Boolean).join(' + ') || 'empty';
  if (a.ads.enabled !== b.ads.enabled) d.push(b.ads.enabled ? 'Ads on' : 'All ads off');
  for (const k in AD_NAMES) if (a.ads[k] !== b.ads[k]) d.push(`${AD_NAMES[k]}: ${a.ads[k]} to ${b.ads[k]}`);
  if (a.dailyChallenge.coinsMin !== b.dailyChallenge.coinsMin || a.dailyChallenge.coinsMax !== b.dailyChallenge.coinsMax) d.push(`Daily challenge: ${a.dailyChallenge.coinsMin}-${a.dailyChallenge.coinsMax} to ${b.dailyChallenge.coinsMin}-${b.dailyChallenge.coinsMax} coins`);
  b.calendar.forEach((g, i) => { const o = a.calendar[i]; if (o.coins !== g.coins || o.gems !== g.gems || o.item !== g.item) d.push(`Day ${g.day}: ${name(o)} to ${name(g)}`); });
  const status = c => STATES[c.state].toLowerCase() + (c.state !== 'on' && c.from ? ` until ${c.from}` : '');
  b.catalog.forEach((c, i) => {
    const o = a.catalog[i], n = names[i].label;
    if (o.coins !== c.coins) d.push(`${n}: ${o.coins} to ${c.coins} coins`);
    if (status(o) !== status(c)) d.push(`${n}: ${status(o)} to ${status(c)}`);
  });
  return d;
}
