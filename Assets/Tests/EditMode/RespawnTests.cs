using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    public class RespawnTests
    {
        private RoadBuilder _road;
        [SetUp] public void Up() { _road = new GameObject("Road").AddComponent<RoadBuilder>(); _road.Init(new PhysicsMaterial2D()); }
        [TearDown] public void Down() { Object.DestroyImmediate(_road.gameObject); }

        private void Draw(float x0, float x1, float y)
        {
            _road.BeginNewSegment(new Vector2(x0, y), false);
            for (float x = x0 + 1f; x <= x1; x += 1f) _road.AddPointToCurrent(new Vector2(x, y));
            _road.EndSegment();
        }

        private void AssertOnRoadWithRunUp(Vector2 p)
        {
            for (float d = 0f; d <= 4f; d += 0.5f) Assert.IsTrue(_road.TryGetRoadYAtX(p.x + d, out _), "road " + d + " m ahead of the respawn at " + p.x);
            _road.TryGetRoadYAtX(p.x, out float y); Assert.AreEqual(y, p.y, 0.05f, "on the road, not in the air");
        }

        [Test] public void TheGroundCatchesTheCar_ButASmallDipIsForgiven()
        {
            const float dt = 1f / 60f, ground = RoadGround.SurfaceY;
            Assert.IsFalse(GroundFall.Touches(RoadGround.SurfaceY, false), "a hop on the lowest road");
            Assert.IsFalse(GroundFall.Touches(ground - 0.29f, true), "one wheel in a gap, the other on the road");
            Assert.IsTrue(GroundFall.Touches(ground - 0.19f, false), "flying into the ground");
            var fall = new GroundFall();
            Assert.IsFalse(fall.Tick(0.3f, true, ground + 0.71f, false), "a frozen frame with a tyre in the ground");
            Assert.IsFalse(fall.Tick(dt, false, ground + 0.77f, false), "back on the road");
            for (int i = 0; i < 60; i++) Assert.IsFalse(fall.Tick(dt, true, ground + 0.44f, true), "road under the car: the stuck rule lifts it, no heart is lost");
            int frames = 0; while (!fall.Tick(dt, true, ground + 0.61f, false)) Assert.Less(++frames, 20, "stays down: fallen");
            Assert.IsTrue(fall.Tick(dt, true, ground - 0.09f, true), "never sinks to its middle");
        }

        [Test] public void FallingIntoAGap_ComesBackOnTheNextRoad() { Draw(0f, 20f, 0f); Draw(32f, 50f, 1f); var p = _road.CreateSafetyPlatformAndFindRespawn(26f, 0f); AssertOnRoadWithRunUp(p); Assert.GreaterOrEqual(p.x, 32f); }
        [Test] public void GapWithAShortPieceAhead_GetsARunway() { Draw(0f, 20f, 0f); Draw(32f, 34f, 1f); AssertOnRoadWithRunUp(_road.CreateSafetyPlatformAndFindRespawn(26f, 0f)); }
        [Test] public void EndOfTheRoad_GetsARunway() { Draw(0f, 20f, 2f); AssertOnRoadWithRunUp(_road.CreateSafetyPlatformAndFindRespawn(23f, 0f)); }
        [Test] public void CrashOnGoodRoad_ComesBackRightThere() { Draw(0f, 40f, 0f); var p = _road.CreateSafetyPlatformAndFindRespawn(20f, 0f); AssertOnRoadWithRunUp(p); Assert.AreEqual(18f, p.x, 0.6f); }
        [Test] public void OldRoadAlreadyGone_StillFindsRoad() { Draw(60f, 80f, 0f); AssertOnRoadWithRunUp(_road.CreateSafetyPlatformAndFindRespawn(40f, 0f)); }
    }
}
