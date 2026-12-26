// The shape of the game settings. The limits are the same as in the game (LiveConfig.cs), which checks everything again.
export const MAX = { coins: 1000, gems: 5, ads: 10 };
const AD_NAMES = { doubleCoinsPerDay: 'Double the coins of a run', revivePerRun: 'Continue after a crash', doubleGiftPerDay: 'Double a gift', extraDailyPerDay: 'One more daily challenge reward' };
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
  return r;
}
export function problems(s, items) {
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
  return p;
}
export function differences(a, b, items) {
  const d = [], name = g => [items.find(i => i.id === g.item)?.label, g.coins && `${g.coins} coins`, g.gems && `${g.gems} gem${g.gems > 1 ? 's' : ''}`].filter(Boolean).join(' + ') || 'empty';
  if (a.ads.enabled !== b.ads.enabled) d.push(b.ads.enabled ? 'Ads on' : 'All ads off');
  for (const k in AD_NAMES) if (a.ads[k] !== b.ads[k]) d.push(`${AD_NAMES[k]}: ${a.ads[k]} to ${b.ads[k]}`);
  if (a.dailyChallenge.coinsMin !== b.dailyChallenge.coinsMin || a.dailyChallenge.coinsMax !== b.dailyChallenge.coinsMax) d.push(`Daily challenge: ${a.dailyChallenge.coinsMin}-${a.dailyChallenge.coinsMax} to ${b.dailyChallenge.coinsMin}-${b.dailyChallenge.coinsMax} coins`);
  b.calendar.forEach((g, i) => { const o = a.calendar[i]; if (o.coins !== g.coins || o.gems !== g.gems || o.item !== g.item) d.push(`Day ${g.day}: ${name(o)} to ${name(g)}`); });
  return d;
}
