using System;
using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    public sealed class Playfield : IDisposable
    {
        private readonly List<WindowPlatform> platforms = new List<WindowPlatform>(8);
        private readonly List<PlatformBody> bodies = new List<PlatformBody>(16);
        private readonly List<IPlayActor> actors = new List<IPlayActor>(16);
        private readonly List<IPlayActor> pending = new List<IPlayActor>(8);
        private readonly List<IHittable> targets = new List<IHittable>(16);
        private readonly RectTransform root;
        private float hitStop;
        private float attackLock;

        public Playfield(PixelUi ui, PlaySprites sprites)
        {
            Ui = ui;
            Sprites = sprites;
            root = PixelNode.Create("Playfield", ui.Layer(PixelLayer.Actors));
            PixelNode.Stretch(root, 0, 0, 0, 0);
            ActorRoot = PixelNode.Create("Actors", root);
            PixelNode.Stretch(ActorRoot, 0, 0, 0, 0);
            RectTransform effectRoot = PixelNode.Create("Effects", root);
            PixelNode.Stretch(effectRoot, 0, 0, 0, 0);
            Effects = new EffectPlayer(effectRoot);
            Vector2Int size = ui.Screen.VirtualSize;
            World = new PlatformWorld(new Rect(0f, 0f, size.x, size.y));
            ui.Screen.MetricsChanged += OnMetricsChanged;
        }

        public PixelUi Ui { get; }
        public PlaySprites Sprites { get; }
        public PlatformWorld World { get; }
        public RectTransform ActorRoot { get; }
        public EffectPlayer Effects { get; }
        public VirusPlayer Player { get; set; }
        public IReadOnlyList<IHittable> Targets => targets;
        public IReadOnlyList<WindowPlatform> Platforms => platforms;
        public bool Paused { get; set; }
        public float FloorDamagePerSecond { get; set; }

        public void Resize(Vector2Int virtualSize)
        {
            World.Area = new Rect(0f, 0f, virtualSize.x, virtualSize.y);
            foreach (PlatformBody body in bodies)
            {
                World.Fit(body);
            }
        }

        public void AddPlatform(WindowPlatform platform)
        {
            platforms.Add(platform);
            World.AddSource(platform);
        }

        public void RemovePlatform(WindowPlatform platform)
        {
            platforms.Remove(platform);
            World.RemoveSource(platform);
        }

        public void AddSurfaceSource(ISurfaceSource source)
        {
            World.AddSource(source);
        }

        public void RemoveSurfaceSource(ISurfaceSource source)
        {
            World.RemoveSource(source);
        }

        public void Track(PlatformBody body)
        {
            bodies.Add(body);
        }

        public void Untrack(PlatformBody body)
        {
            bodies.Remove(body);
        }

        public void Spawn(IPlayActor actor)
        {
            pending.Add(actor);
            if (actor is IHittable target)
            {
                targets.Add(target);
            }
        }

        public void Play(UiSound sound)
        {
            Ui.Sound.Play(sound);
        }

        public void HitStop(float seconds)
        {
            hitStop = Mathf.Max(hitStop, seconds);
        }

        public bool TryReserveAttack(float seconds)
        {
            if (attackLock > 0f)
            {
                return false;
            }

            attackLock = seconds;
            return true;
        }

        public int CountActive<T>() where T : class
        {
            int count = 0;
            foreach (IPlayActor actor in actors)
            {
                if (actor is T && !actor.IsFinished)
                {
                    count++;
                }
            }

            foreach (IPlayActor actor in pending)
            {
                if (actor is T)
                {
                    count++;
                }
            }

            return count;
        }

        public int CountEnemiesAlive()
        {
            int count = 0;
            foreach (IPlayActor actor in actors)
            {
                if (actor is IEnemy enemy && !enemy.IsDefeated)
                {
                    count++;
                }
            }

            foreach (IPlayActor actor in pending)
            {
                if (actor is IEnemy enemy && !enemy.IsDefeated)
                {
                    count++;
                }
            }

            return count;
        }

        public void Tick(float deltaTime)
        {
            if (Paused)
            {
                return;
            }

            if (hitStop > 0f)
            {
                hitStop -= deltaTime;
                Effects.Tick(deltaTime);
                return;
            }

            attackLock -= deltaTime;
            CarryBodies();
            World.RefreshSurfaces();
            actors.AddRange(pending);
            pending.Clear();
            Player?.Tick(deltaTime);
            for (int i = 0; i < actors.Count; i++)
            {
                actors[i].Tick(deltaTime);
            }

            RemoveFinished();
            Effects.Tick(deltaTime);
        }

        public void ClearActors()
        {
            actors.AddRange(pending);
            pending.Clear();
            foreach (IPlayActor actor in actors)
            {
                actor.Dispose();
            }

            actors.Clear();
            targets.Clear();
            Effects.Clear();
            attackLock = 0f;
        }

        public void Dispose()
        {
            Ui.Screen.MetricsChanged -= OnMetricsChanged;
            ClearActors();
            Player?.Dispose();
            Object.Destroy(root.gameObject);
        }

        private void OnMetricsChanged(PixelScreenMetrics metrics)
        {
            Resize(metrics.VirtualSize);
        }

        private void CarryBodies()
        {
            foreach (WindowPlatform platform in platforms)
            {
                platform.Sync();
                if (platform.Delta == Vector2Int.zero)
                {
                    continue;
                }

                Carry(platform, platform.Delta);
            }
        }

        public void Carry(object carrier, Vector2 delta)
        {
            foreach (PlatformBody body in bodies)
            {
                if (body.Grounded && body.Carrier == carrier)
                {
                    body.Position += delta;
                }
            }
        }

        private void RemoveFinished()
        {
            for (int i = actors.Count - 1; i >= 0; i--)
            {
                IPlayActor actor = actors[i];
                if (!actor.IsFinished)
                {
                    continue;
                }

                actor.Dispose();
                actors.RemoveAt(i);
                if (actor is IHittable target)
                {
                    targets.Remove(target);
                }
            }
        }
    }
}
