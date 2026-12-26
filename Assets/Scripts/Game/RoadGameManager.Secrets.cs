using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace RoadBuilderGame
{
    /// <summary>Wires the Easter eggs and hidden items (<see cref="SecretHunt"/>) into the game: payout, save, banner, sound, and tapping the car on the home screen.</summary>
    public partial class RoadGameManager
    {
        private SecretHunt _secrets;
        public SecretHunt Secrets => _secrets;

        private void SetupSecrets()
        {
            int worlds = 0; var cat = AssetCatalog.Load(); if (cat != null) foreach (var e in cat.entries) if (e.kind == CatalogKind.World && e.playable) worlds++;
            _secrets = new SecretHunt(SecretTuning.Load(), _road, () => _profile, worlds)
            {
                Reward = OnSecretReward, Say = s => ShowStageBanner(s),
                Pop = p => { if (ParticleManager.Instance) ParticleManager.Instance.SpawnBurst(p, new Color(1f, 0.85f, 0.3f), 24); _cameraRig?.Shake(0.15f, 0.2f); }
            };
        }

        private void OnSecretReward(string label, int coins, int gems, bool first)
        {
            if (first) { ShowStageBanner(label); _audio?.StageCue(StageCues.SecretFound); }
            else if (SoundManager.Instance) SoundManager.Instance.PlaySfx("claim");
            if (_state == ScreenState.Playing) _run.AwardEvent(first ? "SECRET!" : label, coins, gems, 0f);        // paid with the run
            else { totalCoins += coins; _profile.coins = totalCoins; _profile.gems += gems; SyncModel(); }
            if (first) SavePlayerData();
        }

        /// <summary>Tapping the car on the home screen makes it hop; quick taps in a row are a secret. A tap on a button never counts.</summary>
        private void TickHomeTickle()
        {
            if (_secrets == null || _car == null || _car.Body == null || _cam == null) return;
            var ptr = Pointer.current; bool tap = ptr != null && ptr.press.wasPressedThisFrame; Vector2 world = Vector2.zero;
            if (tap)
            {
                Vector2 sp = ptr.position.ReadValue(); world = _cam.ScreenToWorldPoint(new Vector3(sp.x, sp.y, -_cam.transform.position.z));
                if (OverButton(sp)) tap = false;
            }
            float hop = _secrets.TickHome(Time.deltaTime, tap, world, _car.Body.position, _selWorldId);
            if (hop <= 0f) return;
            if (_tuning.carHops) _car.ApplyHop(hop);
            _audio?.StageCue(StageCues.BossDodged);
        }

        private static readonly System.Collections.Generic.List<RaycastResult> TapHits = new System.Collections.Generic.List<RaycastResult>();
        private static bool OverButton(Vector2 screen)
        {
            if (EventSystem.current == null) return false;
            TapHits.Clear(); EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = screen }, TapHits);
            for (int i = 0; i < TapHits.Count; i++) if (TapHits[i].gameObject.GetComponentInParent<UnityEngine.UI.Selectable>() != null) return true;
            return false;
        }
    }
}
