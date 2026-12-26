# Website, admin page and live settings

Status 2026-12-26: the **website is live** at https://road-builder-racer.web.app (home, /privacy, /terms). The Firestore database is live in Mumbai (`asia-south1`, free plan, no backups) with `firestore.rules` deployed and checked from outside. Google sign-in is on (public support email: scarryfornight@gmail.com) and the owner's two accounts are admins, so `/admin` works. Checked on a real phone (Galaxy S21 FE): a published price arrived and was restored. **Version 2 is live and equals the built-in settings.** Because something is published, new built-in gifts, ad limits or daily challenge coins in a game update only count after they are published too (unchanged car and world prices are not stored, so those do follow the update).

## Parts
- `Website/public/`: home page, `/privacy`, `/terms`, `/admin`, `app-ads.txt` (AdMob). Fonts and pictures are the game's own, reduced for the web. No tracking.
- `Website/legal/*.md` is the **only** place to edit the Privacy Policy and Terms. `node Website/build.mjs` writes the web pages and `Assets/Resources/Legal/*.txt` (shown by `LegalScreen`, opened from Settings). Developer name, contact email and date are in `Website/site.json`. Publishing stops while name or email is empty.
- `Website/public/admin/`: Google sign-in, 30 daily gifts, ad limits with a master switch, daily challenge coins, cars and worlds (price, in the game / coming soon / hidden, opening date), notes, bring back an earlier version. Checks and names: `settings.js`.
- `Website/firestore.rules`: everyone may read `config/live`; only a user with a document `admins/<user id>` may publish; nobody can add an admin except in the Firebase console. The version must go up by one, so two open pages cannot overwrite each other.
- Game: `LiveConfig` downloads `config/live` at start or when the game comes back to the front, at most every 3 hours (test APKs: at every start, define `TEST_BUILD`), checks every value again, applies it to the running copy of `ProgressionTuningSO` and keeps the last good text through `SaveService` (`live-config.json`). A wrong value is skipped and the built-in one stays. No player information is sent.
- `Website/public/admin/defaults.json` comes from the menu Road Builder > Website > Update Admin Page Defaults. A test fails when it is out of date.

## Cars and worlds
- `LiveCatalog` holds the published prices and dates. Without a published value the gate tables (`VehicleGates`, `WorldGates`) count. Only values that differ from the built-in ones are published, so a game update can still change the rest.
- "Coming soon" shows a faded card that cannot be bought; "hidden" shows nothing. With a date both end by themselves at 00:00 UTC that day (05:30 in India), read from the phone's clock.
- What a player owns stays theirs: hiding or a new price never takes it away, and something taken while it was free stays after the price comes back. The first car and first world are always free and visible.
- The daily challenge skips what is not on sale.
- **Adding a new car or world:** new art always needs a game update. Add it to the catalogue and its gate table, tick `hidden` there, run Update Admin Page Defaults, release the game update and publish the website. When enough players have the update, switch it on in the admin page.
- Vehicles without a finished rig (`playable` false) always show "coming soon" and are not in the admin page.

## Limits
Car and world prices 0 to 100000. Coins 0 to 1000, gems 0 to 5, ad offers 0 to 10. They are in `LiveCatalog.cs`, `LiveConfig.cs` and `settings.js`; change both.
Progress and claimed gifts stay on each phone; the page cannot see or change a player. A new picture (paint, sticker) needs a game update; the page picks from the items in the game.
The master switch hides every ad offer. The ad package still starts and loads.

## Cost
Free Spark plan, no payment card: hosting and database have daily free limits (50,000 settings downloads a day). If they are used up, the game goes on with its last settings.

## Publish (needs the owner's go-ahead)
1. Fill in `Website/site.json`, run `node Website/build.mjs`.
2. Firebase console: create the Firestore database (the location is permanent), switch on Google sign-in.
3. In `Website/`: `firebase deploy --only hosting,firestore:rules`.
4. Sign in once at `/admin`; the page shows the user id. Add a document with that id to `admins` in the console.
5. Check with a real phone that a published change arrives.

## Later ads
More rewarded offers fit the same system: a new `AdPlacement`, a limit in `ProgressionTuningSO`, `LiveConfig` and `settings.js`. Banners or full-screen ads are a design and Families policy decision, never during a run.
