using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    /// <summary>The owner's mix (2026-12-26): music 0.8, announcer 0.6, coins and other important sounds 0.6, every other effect 0.4.</summary>
    public class SoundLevelsTests
    {
        [Test] public void Mix_IsTheOwnersChoice()
        {
            var b = Resources.Load<SoundBankSO>("Audio/SoundBank"); Assert.IsNotNull(b);
            Assert.AreEqual(0.8f, b.musicVolume, 0.001f); Assert.AreEqual(0.6f, b.voiceVolume, 0.001f);
            foreach (var k in new[] { "coin", "gem", "chest", "crash", "heart", "gameover" }) Assert.AreEqual(0.6f, b.Level(b.Find(k)), 0.001f, k);
            foreach (var k in new[] { "click", "land", "draw", "boing", "whoosh" }) Assert.AreEqual(0.4f, b.Level(b.Find(k)), 0.001f, k);
            Assert.IsTrue(b.entries.All(e => e.clips.Length > 0));
        }
    }
}
