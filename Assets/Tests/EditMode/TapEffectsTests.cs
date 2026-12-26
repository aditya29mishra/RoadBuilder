using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    /// <summary>Every world has its own things that pop out of a tap; soap bubbles belong to the water.</summary>
    public class TapEffectsTests
    {
        [Test] public void EveryWorld_HasItsOwnThreePictures()
        {
            var set = TapEffects.Load();
            var ids = AssetCatalog.Load().entries.Where(e => e.id != null && e.id.StartsWith("world-")).Select(e => e.id).Distinct().ToList();
            Assert.GreaterOrEqual(ids.Count, 24);
            foreach (var id in ids)
            {
                Assert.IsTrue(set.TryWorld(id, out _), "no tap effect for " + id);
                for (int i = 0; i < TapEffects.Pictures; i++)
                {
                    var s = Resources.Load<Sprite>(TapEffects.Picture(id, i)); Assert.IsNotNull(s, TapEffects.Picture(id, i));
                    Assert.AreEqual(1f, Mathf.Max(s.bounds.size.x, s.bounds.size.y), 0.05f, "one metre big, so the sizes in the table are true: " + s.name);
                }
            }
        }

        [Test] public void Bubbles_OnlyUnderWater() { CollectionAssert.AreEqual(new[] { "world-underwater" }, TapEffects.Load().worlds.Where(w => w.bubbles).Select(w => w.worldId).ToArray()); }

        [Test] public void EveryMotion_IsDescribed()
        {
            var set = TapEffects.Load();
            foreach (TapMotionKind k in System.Enum.GetValues(typeof(TapMotionKind))) { var m = set.Motion(k); Assert.AreEqual(k, m.kind); Assert.Greater(m.life.x, 0.3f); Assert.LessOrEqual(m.life.y, 2.5f); Assert.Greater(m.size.x, 0.2f); }
        }
    }
}
