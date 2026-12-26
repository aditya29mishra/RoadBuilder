using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RoadBuilderGame.UI
{
    /// <summary>
    /// A horizontal, swipeable strip of catalogue cards (vehicles, worlds or roads). Views only: it shows entries, marks
    /// the equipped and focused ones, and reports taps. Playable items come first, items not playable yet last.
    /// </summary>
    public class CardRail : MonoBehaviour
    {
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private RectTransform content;
        [SerializeField] private CollectionCard cardPrefab;

        private readonly List<CollectionCard> _cards = new List<CollectionCard>();

        public void Populate(CatalogKind kind, Action<CatalogEntry> onTap)
        {
            for (int i = content.childCount - 1; i >= 0; i--) 
            {
                // Destroy waits until the end of the frame: take the old cards out of the row now, or Reveal measures them too.
                var old = content.GetChild(i).gameObject;
                old.transform.SetParent(null, false); Destroy(old);
            }
            _cards.Clear();

            var catalog = AssetCatalog.Load();
            if (catalog == null) return;
            var m = GameServices.Model;
            var items = catalog.Query(kind); items.RemoveAll(m.IsHidden);
            var ordered = new List<CatalogEntry>();
            foreach (var e in items) if (e.playable && !m.IsSoon(e)) ordered.Add(e);
            // What the player owns comes first, then the next thing to save up for.
            var place = new Dictionary<CatalogEntry, int>();
            for (int i = 0; i < ordered.Count; i++) place[ordered[i]] = i;
            ordered.Sort((a, b) =>
            {
                int pa = m.IsLocked(a) ? m.PriceOf(a.id) + 1 : 0, pb = m.IsLocked(b) ? m.PriceOf(b.id) + 1 : 0;
                return pa != pb ? pa.CompareTo(pb) : place[a].CompareTo(place[b]);
            });
            foreach (var e in items) if (!e.playable || m.IsSoon(e)) ordered.Add(e);

            foreach (var e in ordered)
            {
                var card = Instantiate(cardPrefab, content);
                card.Bind(e, false, c => onTap?.Invoke(c.Entry));
                _cards.Add(card);
            }
        }

        /// <summary>Mark the equipped card and the focused one (the one being looked at, which may not be owned yet).</summary>
        public void Refresh(string equippedId, CatalogEntry focus)
        {
            foreach (var c in _cards)
            {
                c.Equipped = c.Entry.id == equippedId;
                c.Refresh();
                c.SetSelected(c.Equipped || c.Entry == focus);
            }
        }

        /// <summary>Shake the card with this id (a locked item was tapped).</summary>
        public void ShakeLocked(string id)
        {
            foreach (var c in _cards) if (c.Entry.id == id) { c.ShakeLocked(); return; }
        }

        /// <summary>Scroll so the card with this id is in view (centred when there is room).</summary>
        public void Reveal(string id)
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            var viewport = (RectTransform)scroll.viewport;
            float overflow = content.rect.width - viewport.rect.width;
            if (overflow <= 0f) { scroll.horizontalNormalizedPosition = 0f; return; }
            foreach (var c in _cards)
            {
                if (c.Entry.id != id) continue;
                var rt = (RectTransform)c.transform;
                scroll.horizontalNormalizedPosition = Mathf.Clamp01((rt.anchoredPosition.x + rt.rect.width * 0.5f - viewport.rect.width * 0.5f) / overflow);
                return;
            }
        }
    }
}
