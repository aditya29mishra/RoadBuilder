using NUnit.Framework;
using UnityEngine;

namespace RoadBuilderGame.Tests
{
    /// <summary>The shared animated driver: optional, visual only, hands on the wheel, sensible reactions that settle again.</summary>
    public class DriverRigTests
    {
        private static Sprite Box(int w, int h) => Sprite.Create(new Texture2D(w, h), new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);

        private static DriverArt Art()
        {
            var a = ScriptableObject.CreateInstance<DriverArt>();
            a.head.sprite = Box(120, 120); a.torso.sprite = Box(90, 150);
            a.upperArm.sprite = Box(40, 80); a.upperArm.from = new Vector2(0.5f, 1f); a.upperArm.to = new Vector2(0.5f, 0f);
            a.forearm.sprite = Box(90, 40); a.forearm.from = new Vector2(0f, 0.5f); a.forearm.to = new Vector2(1f, 0.5f);
            a.thigh.sprite = Box(100, 50); a.thigh.from = new Vector2(0f, 0.5f); a.thigh.to = new Vector2(1f, 0.5f);
            a.shin.sprite = Box(50, 110); a.shin.from = new Vector2(0.5f, 1f); a.shin.to = new Vector2(0.5f, 0f);
            return a;
        }

        private static VehicleRig Rig(DriverArt art) => new VehicleRig
        {
            id = "t", body = Box(765, 344), width = 2.55f,
            driver = new DriverSeat { art = art, hip = new Vector2(360, 230), grip = new Vector2(465, 170), foot = new Vector2(470, 300), torsoLength = 110f, showLeg = true }
        };

        [Test]
        public void NoArt_NoDriver_AndDriverNeverTouchesPhysics()
        {
            var plain = RoadCar.Create(Vector2.zero, Rig(null)); var with = RoadCar.Create(Vector2.zero, Rig(Art()));
            try
            {
                Assert.IsNull(plain.GetComponentInChildren<DriverRig>());
                Assert.IsNotNull(with.GetComponentInChildren<DriverRig>());
                Assert.AreEqual(plain.GetComponentsInChildren<Collider2D>().Length, with.GetComponentsInChildren<Collider2D>().Length);
                Assert.AreEqual(plain.GetComponentsInChildren<Rigidbody2D>().Length, with.GetComponentsInChildren<Rigidbody2D>().Length);
                Assert.AreEqual(plain.Body.mass, with.Body.mass);
                Assert.AreEqual(plain.Body.centerOfMass, with.Body.centerOfMass);
            }
            finally { Object.DestroyImmediate(plain.gameObject); Object.DestroyImmediate(with.gameObject); }
        }

        [Test]
        public void Hand_IsOnTheGrip()
        {
            var car = RoadCar.Create(Vector2.zero, Rig(Art()));
            try { var d = car.GetComponentInChildren<DriverRig>(); Assert.Less(Vector2.Distance(d.HandLocal, d.GripLocal), 0.002f);
                foreach (float ax in new[] { 25f, -25f }) foreach (float ay in new[] { 60f, 0f, -25f })
                {
                    var m = new DriverMotion(); for (int i = 0; i < 12; i++) { m.Step(1f / 60f, ax, ay, 0f); d.Preview(m); Assert.Less(Vector2.Distance(d.HandLocal, d.GripLocal), 0.004f, ax + "/" + ay + " step " + i); }
                } }
            finally { Object.DestroyImmediate(car.gameObject); }
        }

        [Test]
        public void EveryVehicleWithASeat_HasTheWholeDriver_AndHisHandsReachTheWheel()
        {
            var cat = UnityEditor.AssetDatabase.LoadAssetAtPath<AssetCatalog>("Assets/Resources/Catalog/AssetCatalog.asset"); int n = 0;
            foreach (var kv in Editor.SmoothVehicleLinker.ReadLayout())
            {
                if (!kv.Value.hasSeat) continue;
                var rig = cat.Find(kv.Key).MakeRig(ArtStyle.Smooth);
                Assert.IsTrue(rig.driver != null && rig.driver.art != null, kv.Key + ": run Link Smooth Vehicles");
                var a = rig.driver.art;
                Assert.IsTrue(a.IsComplete && a.HasLeg && a.headScared != null && a.headHappy != null, "DriverArt has every piece");
                Assert.AreEqual(a.head.sprite.rect.size, a.headScared.rect.size); Assert.AreEqual(a.head.sprite.rect.size, a.headHappy.rect.size);
                Assert.IsNull(cat.Find(kv.Key).MakeRig(ArtStyle.Pixel).driver, kv.Key + ": the old pixel art has its driver painted in");
                var car = RoadCar.Create(Vector2.zero, rig);
                try
                {
                    var d = car.GetComponentInChildren<DriverRig>();
                    foreach (float ax in new[] { 25f, 0f, -25f }) foreach (float ay in new[] { 60f, 0f, -25f })
                    {
                        var m = new DriverMotion(); for (int i = 0; i < 40; i++) { m.Step(1f / 60f, ax, ay, 0f); d.Preview(m); Assert.Less(Vector2.Distance(d.HandLocal, d.GripLocal), 0.01f, kv.Key + " " + ax + "/" + ay); }
                    }
                    n++;
                }
                finally { Object.DestroyImmediate(car.gameObject); }
            }
            Assert.GreaterOrEqual(n, 1);
        }

        [Test]
        public void Reach_KeepsBoneLengths_AndNeverOverstretches()
        {
            foreach (var target in new[] { new Vector2(1f, 0.3f), new Vector2(9f, 0f), Vector2.zero })
            {
                Vector2 mid = DriverRig.Solve(Vector2.zero, target, 1f, 0.8f, -1f, out Vector2 end);
                Assert.AreEqual(1f, mid.magnitude, 1e-2f); Assert.AreEqual(0.8f, (end - mid).magnitude, 1e-2f);
            }
        }

        [Test]
        public void Motion_LeansBackOnBoost_FloatsInAir_SquashesOnLanding_ThenSettles()
        {
            const float dt = 1f / 60f;
            var m = new DriverMotion(); for (int i = 0; i < 20; i++) m.Step(dt, 10f, 0f, 0f); Assert.Greater(m.Lean, 5f);
            m = new DriverMotion(); for (int i = 0; i < 20; i++) m.Step(dt, -10f, 0f, 0f); Assert.Less(m.Lean, -5f);
            m = new DriverMotion(); for (int i = 0; i < 20; i++) m.Step(dt, 0f, -9.8f, 0f); Assert.Greater(m.Bob, 0.04f);
            for (int i = 0; i < 10; i++) m.Step(dt, 0f, 50f, 0f); Assert.Less(m.Bob, -0.03f);
            for (int i = 0; i < 240; i++) m.Step(dt, 0f, 0f, 0f);
            Assert.AreEqual(0f, m.Lean, 0.1f); Assert.AreEqual(0f, m.Head, 0.2f); Assert.AreEqual(0f, m.Bob, 0.002f);
        }

        [Test]
        public void Motion_StaysInRange_OnExtremeInputAndSlowFrames()
        {
            var m = new DriverMotion();
            for (int i = 0; i < 600; i++)
            {
                m.Step(0.2f, i % 7 < 3 ? 25f : -25f, i % 5 < 2 ? 60f : -25f, i * 31 % 360 - 180);
                Assert.LessOrEqual(Mathf.Abs(m.Lean), DriverMotion.MaxLean * 1.31f); Assert.LessOrEqual(Mathf.Abs(m.Head), DriverMotion.MaxHead * 1.31f); Assert.LessOrEqual(Mathf.Abs(m.Bob), DriverMotion.MaxBob * 1.21f);
            }
        }
    }
}
