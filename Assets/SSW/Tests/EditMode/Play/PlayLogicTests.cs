using System.Collections.Generic;
using NUnit.Framework;
using SSW.Core.Save;
using SSW.Play;
using SSW.Tutorial;
using UnityEngine;

namespace SSW.Tests.Play
{
    public sealed class PlayLogicTests
    {
        private const float Step = 1f / 60f;

        [Test]
        public void Body_FallsOntoOneWaySurface()
        {
            PlatformWorld world = WorldWith(new Surface(0f, 100f, 50f, "window"));
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(20f, 20f));

            Simulate(world, body, 1f);

            Assert.That(body.Grounded, Is.True);
            Assert.That(body.Carrier, Is.EqualTo("window"));
            Assert.That(body.Bottom, Is.EqualTo(50f).Within(0.001f));
        }

        [Test]
        public void Body_PassesUpThroughSurfaceWhileJumping()
        {
            PlatformWorld world = WorldWith(new Surface(0f, 100f, 50f, "window"));
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(20f, 60f));
            body.Velocity = new Vector2(0f, -400f);

            world.Step(body, 0.05f);

            Assert.That(body.Bottom, Is.LessThan(50f));
            Assert.That(body.Grounded, Is.False);
        }

        [Test]
        public void Body_LandsOnFloorWhenNoSurfaceBelow()
        {
            PlatformWorld world = WorldWith();
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(20f, 100f));

            Simulate(world, body, 2f);

            Assert.That(body.OnFloor, Is.True);
            Assert.That(body.Carrier, Is.Null);
            Assert.That(body.Bottom, Is.EqualTo(world.FloorY).Within(0.001f));
        }

        [Test]
        public void Body_WalkingOffEdgeStartsFalling()
        {
            PlatformWorld world = WorldWith(new Surface(0f, 40f, 50f, "window"));
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(20f, 50f));
            Simulate(world, body, 0.1f);
            body.Velocity = new Vector2(120f, 0f);

            Simulate(world, body, 0.4f);

            Assert.That(body.Carrier, Is.Not.EqualTo("window"));
            Assert.That(body.Bottom, Is.GreaterThan(50f));
        }

        [Test]
        public void DropThrough_FallsPastTheWindowItStoodOn()
        {
            PlatformWorld world = WorldWith(new Surface(0f, 100f, 50f, "upper"), new Surface(0f, 100f, 120f, "lower"));
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(20f, 50f));
            Simulate(world, body, 0.1f);

            Assert.That(body.DropThrough(), Is.True);
            Simulate(world, body, 1f);

            Assert.That(body.Carrier, Is.EqualTo("lower"));
            Assert.That(body.Bottom, Is.EqualTo(120f).Within(0.001f));
        }

        [Test]
        public void DropThrough_StillLandsOnALowerLedgeOfTheSameWindow()
        {
            PlatformWorld world = WorldWith(new Surface(0f, 100f, 50f, "window"), new Surface(0f, 100f, 90f, "window"));
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(20f, 50f));
            Simulate(world, body, 0.1f);

            body.DropThrough();
            Simulate(world, body, 1f);

            Assert.That(body.Carrier, Is.EqualTo("window"));
            Assert.That(body.Bottom, Is.EqualTo(90f).Within(0.001f));
        }

        [Test]
        public void DropThrough_DoesNothingOnTheDesktopFloorOrInTheAir()
        {
            PlatformWorld world = WorldWith();
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(20f, 100f));

            Assert.That(body.DropThrough(), Is.False);
            Simulate(world, body, 2f);

            Assert.That(body.DropThrough(), Is.False);
            Assert.That(body.OnFloor, Is.True);
        }

        [Test]
        public void Body_StaysInsideHorizontalBounds()
        {
            PlatformWorld world = WorldWith();
            PlatformBody body = new PlatformBody(new Vector2(10f, 10f));
            body.PlaceFeet(new Vector2(630f, 360f));
            body.Velocity = new Vector2(500f, 0f);

            world.Step(body, 0.1f);

            Assert.That(body.Right, Is.EqualTo(640f).Within(0.001f));
            Assert.That(body.HitWall, Is.True);
        }

        [Test]
        public void Fit_MovesFloorBodiesWhenAreaShrinks()
        {
            PlatformWorld world = new PlatformWorld(new Rect(0f, 0f, 905f, 609f));
            PlatformBody body = new PlatformBody(new Vector2(16f, 11f));
            body.PlaceFeet(new Vector2(800f, 500f));
            Simulate(world, body, 2f);

            world.Area = new Rect(0f, 0f, 640f, 360f);
            world.Fit(body);

            Assert.That(body.OnFloor, Is.True);
            Assert.That(body.Bottom, Is.EqualTo(360f).Within(0.001f));
            Assert.That(body.Right, Is.LessThanOrEqualTo(640f));
        }

        [Test]
        public void Leap_PicksReachableSurfaceUnderTheGoal()
        {
            Surface[] surfaces =
            {
                new Surface(0f, 300f, 220f, "notes"),
                new Surface(400f, 600f, 100f, "high")
            };

            bool found = LeapPlanner.TryPickLanding(surfaces, new Vector2(150f, 360f), new Vector2(160f, 220f), 240f, 90f, out Vector2 landing);

            Assert.That(found, Is.True);
            Assert.That(landing, Is.EqualTo(new Vector2(160f, 220f)));
        }

        [Test]
        public void Leap_IgnoresSurfacesAboveGoalOrTooFarAway()
        {
            Surface[] surfaces =
            {
                new Surface(450f, 600f, 100f, "above"),
                new Surface(400f, 600f, 300f, "far")
            };

            bool found = LeapPlanner.TryPickLanding(surfaces, new Vector2(100f, 360f), new Vector2(500f, 300f), 240f, 90f, out _);

            Assert.That(found, Is.False);
        }

        [Test]
        public void Leap_VelocityLandsOnTargetSurface()
        {
            PlatformWorld world = WorldWith(new Surface(140f, 260f, 220f, "notes"));
            PlatformBody body = new PlatformBody(new Vector2(16f, 11f));
            body.PlaceFeet(new Vector2(100f, world.FloorY));
            Simulate(world, body, 0.1f);
            Vector2 target = new Vector2(170f, 220f);

            body.Detach();
            body.Velocity = LeapPlanner.LaunchVelocity(body.Feet, target, PlatformWorld.Gravity, 14f);
            for (float time = 0f; time < 2f && !body.Grounded; time += Step)
            {
                world.Step(body, Step);
            }

            Assert.That(body.Carrier, Is.EqualTo("notes"));
            Assert.That(body.Feet.x, Is.EqualTo(target.x).Within(8f));
        }

        [Test]
        public void Health_ClampsDamageAndHealing()
        {
            Health health = new Health(100);
            int died = 0;
            health.Died += () => died++;

            Assert.That(health.Damage(30), Is.EqualTo(30));
            Assert.That(health.Heal(50), Is.EqualTo(30));
            Assert.That(health.Damage(500), Is.EqualTo(100));
            Assert.That(health.IsDead, Is.True);
            Assert.That(health.Heal(10), Is.EqualTo(0));
            Assert.That(died, Is.EqualTo(1));
        }

        [Test]
        public void Health_SetAnnouncesRevivalForDisplays()
        {
            Health health = new Health(100);
            health.Damage(500);
            int changed = 0;
            health.Changed += () => changed++;

            health.Set(120, 120);

            Assert.That(changed, Is.EqualTo(1));
            Assert.That(health.Current, Is.EqualTo(120));
            Assert.That(health.IsDead, Is.False);
        }

        [Test]
        public void Cooldowns_CountDownToReady()
        {
            AugmentCooldowns cooldowns = new AugmentCooldowns();
            cooldowns.Start(AugmentCatalog.Shockwave);

            cooldowns.Tick(4f);

            Assert.That(cooldowns.IsReady(AugmentKind.Shockwave), Is.False);
            Assert.That(cooldowns.Remaining(AugmentKind.Shockwave), Is.EqualTo(6f).Within(0.001f));
            Assert.That(cooldowns.IsReady(AugmentKind.Overclock), Is.True);

            cooldowns.Tick(6.5f);

            Assert.That(cooldowns.IsReady(AugmentKind.Shockwave), Is.True);
        }

        [Test]
        public void Catalog_MatchesPlannedNumbers()
        {
            Assert.That(AugmentCatalog.Shockwave.Cooldown, Is.EqualTo(10f));
            Assert.That(AugmentCatalog.Overclock.Cooldown, Is.EqualTo(15f));
            Assert.That(AugmentCatalog.Overclock.Duration, Is.EqualTo(3f));
            Assert.That(AugmentCatalog.FindById("overclock"), Is.SameAs(AugmentCatalog.Overclock));
            Assert.That(AugmentCatalog.FindById("unknown"), Is.Null);
        }

        [Test]
        public void TutorialProgress_MarksClearAndKeepsAugmentsUnique()
        {
            SaveData data = new SaveData();
            data.augments.Add(new AugmentRecord("shockwave", false));

            TutorialProgress.Complete(data, 72, 100, new List<string> { "shockwave", "overclock" });

            Assert.That(data.tutorialCleared, Is.True);
            Assert.That(data.currentHealth, Is.EqualTo(72));
            Assert.That(data.maxHealth, Is.EqualTo(100));
            Assert.That(data.augments.Count, Is.EqualTo(2));
            Assert.That(data.augments[1].id, Is.EqualTo("overclock"));
        }

        [Test]
        public void FreeFlight_MovesInAllDirectionsAndClampsToDesktopBounds()
        {
            PlatformWorld world = WorldWith();
            PlatformBody body = new PlatformBody(new Vector2(12f, 16f))
            {
                FreeFlight = true,
                GravityScale = 0f
            };
            body.PlaceCenter(new Vector2(320f, 180f));
            body.Velocity = new Vector2(-100f, -200f);

            world.Step(body, 0.5f);

            Assert.That(body.Grounded, Is.False);
            Assert.That(body.Center.x, Is.EqualTo(270f).Within(0.01f));
            Assert.That(body.Center.y, Is.EqualTo(80f).Within(0.01f));

            body.Velocity = new Vector2(0f, -500f);
            world.Step(body, 1f);

            Assert.That(body.Top, Is.EqualTo(0f).Within(0.01f));
            Assert.That(body.HitWall, Is.True);
        }

        [Test]
        public void ComboTracker_BuildsFireBonusAndDecaysAfterIdle()
        {
            ComboTracker combo = new ComboTracker();

            combo.Add(10);
            Assert.That(combo.Count, Is.EqualTo(10));
            Assert.That(combo.FireRateBonus, Is.GreaterThan(0f));

            combo.Tick(5f);
            Assert.That(combo.Count, Is.Zero);
            Assert.That(combo.Best, Is.EqualTo(10));
        }

        private static PlatformWorld WorldWith(params Surface[] surfaces)
        {
            PlatformWorld world = new PlatformWorld(new Rect(0f, 0f, 640f, 360f));
            world.AddSource(new FixedSurfaces(surfaces));
            world.RefreshSurfaces();
            return world;
        }

        private static void Simulate(PlatformWorld world, PlatformBody body, float seconds)
        {
            for (float time = 0f; time < seconds; time += Step)
            {
                world.Step(body, Step);
            }
        }

        private sealed class FixedSurfaces : ISurfaceSource
        {
            private readonly Surface[] surfaces;

            public FixedSurfaces(Surface[] surfaces)
            {
                this.surfaces = surfaces;
            }

            public void CollectSurfaces(List<Surface> into)
            {
                into.AddRange(surfaces);
            }
        }
    }
}
