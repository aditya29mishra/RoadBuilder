# Ads and analytics

## State (2026-12-26)
- **Ads:** AdMob through the Google Mobile Ads Unity package 11.8.0 (OpenUPM registry in `Packages/manifest.json`). Rewarded only, test ads only.
- **AdMob ids:** the owner's real app id and rewarded unit id are in the project; `useTestAds` is still on.
- **Analytics:** Google Analytics for Firebase 14.3.0, Firebase project `road-builder-racer` (free Spark plan). Not yet seen working on a real phone.
- **Limits from the admin page:** `Docs/WEBSITE_AND_LIVE_SETTINGS.md`.
- **Package id:** `com.scarrfornight.roadbuilder`. Firebase is tied to it, and it is permanent after the first Play upload.

## How analytics works
- `GameAnalytics` (`RB.Game`) is all the game knows. `RB.Analytics` (`Assets/Scripts/Analytics`) sets its `Sink` on a phone; in the Editor nothing is sent.
- Events: `run_start` (vehicle, world, daily, revived), `run_end` (vehicle, world, metres, seconds, coins, outcome), `reward_watched` (placement; Google reserves `ad_reward` and drops it). Firebase adds sessions, first open and engagement itself. A revive is a second `run_start`/`run_end` pair.
- To see the extra values in reports, register them as custom dimensions and metrics in Google Analytics.
- Config: `Assets/Firebase/google-services.json`. A test fails if its package id differs from the project's.
- Packages: `Packages/Firebase/*.tgz`, from dl.google.com. In the app package one line of `package.json` was changed: it now depends on `com.unity.external-dependency-manager` 2.1.1, which the ads package already uses. Google's original names an older copy that would clash. Repeat this when updating Firebase.
- Unity shows "Missing Signature" for these packages; Close is fine. The Android resolver's "Android Auto-Resolution" window can wait behind it and stall a build: choose **Always Resolve**.

## How ads work
- `RB.Ads` (`Assets/Scripts/Ads`) is the only code that knows AdMob. It plugs itself in through `AdOffers.ServiceFactory` before the first scene; `RB.Game` sees only `IAdService`.
- One ad stays loaded. No ad (offline, not set up) means no button. After a failure it waits 10 s, doubling up to 5 min, and tries again when a screen next refreshes.
- The reward is paid when the ad has closed, and only if it was earned.
- In the Editor the fake service pays at once. Real test ads appear only on a phone.

## Child safety (Google Play Families)
- Every request: age treatment Child, content rating G, personalisation off, first-party id off. Set in `AdMobAdService` before the SDK starts.
- `ChildSafeManifest` removes the advertising id and Topics permissions in every Android build.
- `ChildSafeManifest` also turns off advertising id, device id (SSAID), ad storage, ad user data and ad personalisation in Analytics. No user id or user property is set.
- No banner, no forced ad, never during a run.

## Going live
1. AdMob account approved, and the app linked to its store listing once it is live.
2. App id: Assets > Google Mobile Ads > Settings (set). An empty id crashes the app at start.
3. Ad unit id: `Assets/Resources/Ads/AdConfig.asset` (set). Switch **Use Test Ads** off for the final build only.
4. Development builds always use test ads. The normal Test APK follows the switch: never tap real ads in it.

## Not covered
- No consent message (UMP). It is needed before the EEA or UK is added.
