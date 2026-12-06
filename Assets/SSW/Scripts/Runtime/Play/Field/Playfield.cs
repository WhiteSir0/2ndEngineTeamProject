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
        private const float ReflectedShotSpeed = 300f;
        private const int MinReflectedDamage = 6;
        private const float CalmShake = 2.8f;
        private const float ShakeKickRange = 4f;
        private static readonly Color DeathRingColor = new Color32(0xFF, 0x7A, 0x5C, 0xFF);
        private static readonly Color DeathSparkColor = new Color32(0xFF, 0xB0, 0x4A, 0xFF);

        private readonly List<WindowPlatform> platforms = new List<WindowPlatform>(8);
        private readonly List<PlatformBody> bodies = new List<PlatformBody>(16);
        private readonly List<IPlayActor> actors = new List<IPlayActor>(32);
        private readonly List<IPlayActor> pending = new List<IPlayActor>(16);
        private readonly List<IHittable> targets = new List<IHittable>(24);
        private readonly Dictionary<IPlayActor, float> stuns = new Dictionary<IPlayActor, float>(8);
        private readonly List<IPlayActor> stunBuffer = new List<IPlayActor>(8);
        private readonly RectTransform root;
        private float hitStop;
        private float slowMoTime;
        private float slowMoScale = 1f;
        private float attackLock;
        private float enemyHaste = 1f;
        private float enemyHasteTime;
        private IPlayActor dismissKeeper;
        private float shakeTime;
        private float shakeSeconds;
        private float shakeAmplitude;
        private Vector2 kickOffset;
        private bool dismissRequested;

        public Playfield(PixelUi ui, PlaySprites sprites)
        {
            Ui = ui;
            Sprites = sprites;
            root = PixelNode.Create("Playfield", ui.Layer(PixelLayer.Actors));
            PixelNode.Stretch(root, 0, 0, 0, 0);
            ActorRoot = PixelNode.Create("Actors", root);
            PixelNode.Stretch(ActorRoot, 0, 0, 0, 0);
            Fx = new FxLayer(root, ui.Post);
            RectTransform effectRoot = PixelNode.Create("Effects", root);
            PixelNode.Stretch(effectRoot, 0, 0, 0, 0);
            Effects = new EffectPlayer(effectRoot);
            Lasers = new LaserField(this, root);
            Danmaku = new DanmakuField(this, root);
            Numbers = new FloatingNumbers(ui, effectRoot);
            Sparks = new SparkBursts(Fx);
            Rings = new FxRings(Fx);
            Vector2Int size = ui.Screen.VirtualSize;
            World = new PlatformWorld(new Rect(0f, 0f, size.x, size.y));
            Infection = new WindowInfection(this);
            Kinetics = new WindowKinetics(this);
            Selector = new DesktopSelector(this);
            ui.Screen.MetricsChanged += OnMetricsChanged;
        }

        public event Action<IEnemy> EnemyDefeated;
        public event Action<int> ExpCollected;

        public PixelUi Ui { get; }
        public PlaySprites Sprites { get; }
        public PlatformWorld World { get; }
        public RectTransform ActorRoot { get; }
        public EffectPlayer Effects { get; }
        public FxLayer Fx { get; }
        public DanmakuField Danmaku { get; }
        public LaserField Lasers { get; }
        public VirusPlayer Player { get; set; }
        public IReadOnlyList<IHittable> Targets => targets;
        public IReadOnlyList<WindowPlatform> Platforms => platforms;
        public FloatingNumbers Numbers { get; }
        public SparkBursts Sparks { get; }
        public FxRings Rings { get; }
        public WindowInfection Infection { get; }
        public WindowKinetics Kinetics { get; }
        public DesktopSelector Selector { get; }
        public ComboTracker Combo { get; } = new ComboTracker();
        public EnemyThreat Threat { get; set; } = EnemyThreat.Normal;
        public bool Paused { get; set; }
        public float FloorDamagePerSecond { get; set; }
        public PlayCheats Cheats { get; set; } = new PlayCheats();
        public IReadOnlyList<IPlayActor> Actors => actors;

        public Vector2 PointerToField(Vector2 screenPoint)
        {
            Vector2Int pixel = PixelNode.LocalTopLeft(ActorRoot, screenPoint, Ui.Screen.EventCamera);
            return new Vector2(pixel.x, pixel.y);
        }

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

        public void GrantExp(int amount)
        {
            if (amount > 0)
            {
                ExpCollected?.Invoke(amount);
            }
        }

        public void SpawnExpBits(Vector2 origin, int totalBounty)
        {
            if (totalBounty <= 0)
            {
                return;
            }

            int count = Mathf.Clamp(totalBounty, 2, 6);
            int remaining = totalBounty;
            for (int i = 0; i < count; i++)
            {
                int share = i == count - 1 ? remaining : Mathf.Max(1, remaining / (count - i));
                if (share <= 0)
                {
                    break;
                }

                remaining -= share;
                float angle = (360f * i / count + UnityEngine.Random.Range(-25f, 25f)) * Mathf.Deg2Rad;
                float speed = UnityEngine.Random.Range(65f, 130f);
                Vector2 burst = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
                Spawn(new ExpBit(this, origin, burst, share, i % 2 == 1));
            }
        }

        public void ReflectShot(Vector2 point, Vector2 incomingVelocity, float damageScale, float overload, Color tint, bool split)
        {
            IHittable target = NearestTarget(point);
            Vector2 direction = target != null ? (target.Hurtbox.center - point).normalized : incomingVelocity.sqrMagnitude > 0.01f ? -incomingVelocity.normalized : Vector2.right;
            int damage = Mathf.Max(MinReflectedDamage, Player != null ? Player.Stats.Scaled(damageScale) : 10);
            PlayerShotSpec spec = new PlayerShotSpec
            {
                Damage = damage,
                Homing = 110f,
                Scale = 1.35f,
                Overload = overload,
                IsCounter = true,
                Tint = tint
            };
            if (split)
            {
                Spawn(new PlayerShot(this, point, Quaternion.Euler(0f, 0f, -10f) * direction * ReflectedShotSpeed, spec));
                Spawn(new PlayerShot(this, point, Quaternion.Euler(0f, 0f, 10f) * direction * ReflectedShotSpeed, spec));
            }
            else
            {
                Spawn(new PlayerShot(this, point, direction * ReflectedShotSpeed, spec));
            }

            Effects.Play(Sprites.FxHit, point, 24f);
        }

        public void AddBossOverload(float amount)
        {
            for (int i = 0; i < actors.Count; i++)
            {
                if (actors[i] is IBoss boss && !boss.IsDefeated)
                {
                    boss.AddOverload(amount);
                }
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

        public void SetVisible(bool visible)
        {
            root.gameObject.SetActive(visible);
        }

        public void SlowMo(float scale, float seconds)
        {
            slowMoScale = Mathf.Clamp(scale, 0.1f, 1f);
            slowMoTime = Mathf.Max(slowMoTime, seconds);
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

            TickShake(deltaTime);
            if (hitStop > 0f)
            {
                hitStop -= deltaTime;
                Effects.Tick(deltaTime);
                Sparks.Tick(deltaTime);
                Rings.Tick(deltaTime);
                Numbers.Tick(deltaTime);
                return;
            }

            if (slowMoTime > 0f)
            {
                slowMoTime -= deltaTime;
                deltaTime *= slowMoScale;
                if (slowMoTime <= 0f)
                {
                    slowMoScale = 1f;
                }
            }

            attackLock -= deltaTime;
            Combo.Tick(deltaTime);
            CarryBodies(deltaTime);
            World.RefreshSurfaces();
            actors.AddRange(pending);
            pending.Clear();
            Player?.Tick(deltaTime);
            Infection.Tick(deltaTime);
            Kinetics.Tick();
            TickStuns(deltaTime);
            float enemyDelta = deltaTime * EnemyTimeScale(deltaTime) * Threat.Tempo;
            for (int i = 0; i < actors.Count; i++)
            {
                IPlayActor actor = actors[i];
                bool frozen = Cheats.FreezeEnemies && actor is IEnemy;
                if (actor is IHoldable holdable && (frozen || stuns.ContainsKey(actor)))
                {
                    holdable.Hold();
                    continue;
                }

                if (frozen)
                {
                    continue;
                }

                actor.Tick(actor is IEnemy ? enemyDelta : deltaTime);
            }

            if (Player != null)
            {
                Danmaku.Tick(deltaTime);
                Lasers.Tick(deltaTime);
            }

            RemoveFinished();
            if (dismissRequested)
            {
                DismissEnemies();
            }

            Effects.Tick(deltaTime);
            Sparks.Tick(deltaTime);
            Rings.Tick(deltaTime);
            Numbers.Tick(deltaTime);
        }

        public void Shake(float amplitude, float seconds)
        {
            if (amplitude * seconds < shakeAmplitude * shakeTime)
            {
                return;
            }

            shakeAmplitude = amplitude;
            shakeSeconds = seconds;
            shakeTime = seconds;
            Ui.Post.Kick((amplitude - CalmShake) / ShakeKickRange);
        }

        public void Kick(Vector2 impulse)
        {
            kickOffset = Vector2.ClampMagnitude(kickOffset + impulse, 6f);
        }

        public void ClearActors()
        {
            actors.AddRange(pending);
            pending.Clear();
            foreach (IPlayActor actor in actors)
            {
                if (actor is ExpBit bit)
                {
                    bit.CollectNow();
                }

                actor.Dispose();
            }

            actors.Clear();
            targets.Clear();
            stuns.Clear();
            Danmaku.Clear();
            Lasers.Clear();
            Infection.Clear();
            Selector.Cancel();
            Effects.Clear();
            Sparks.Clear();
            Rings.Clear();
            Numbers.Clear();
            attackLock = 0f;
            enemyHaste = 1f;
            enemyHasteTime = 0f;
            slowMoTime = 0f;
            slowMoScale = 1f;
            dismissRequested = false;
            dismissKeeper = null;
        }

        public void Dispose()
        {
            Ui.Screen.MetricsChanged -= OnMetricsChanged;
            ClearActors();
            Selector.Dispose();
            Player?.Dispose();
            Object.Destroy(root.gameObject);
        }

        public void HasteEnemies(float scale, float seconds)
        {
            enemyHaste = Mathf.Max(enemyHaste, scale);
            enemyHasteTime = Mathf.Max(enemyHasteTime, seconds);
        }

        public void StunActor(IPlayActor actor, float seconds)
        {
            if (actor == null || !(actor is IHoldable) || actor is IStunImmune)
            {
                return;
            }

            stuns[actor] = Mathf.Max(seconds, stuns.TryGetValue(actor, out float left) ? left : 0f);
        }

        public int StunEnemies(Vector2 center, float radius, float seconds)
        {
            int count = 0;
            foreach (IPlayActor actor in actors)
            {
                if (!(actor is IEnemy enemy) || enemy.IsDefeated || !(actor is IHoldable) || actor is IStunImmune)
                {
                    continue;
                }

                if ((enemy.Hurtbox.center - center).magnitude > radius)
                {
                    continue;
                }

                stuns[actor] = Mathf.Max(seconds, stuns.TryGetValue(actor, out float left) ? left : 0f);
                count++;
            }

            return count;
        }

        public int DefeatAllEnemies()
        {
            int defeated = 0;
            for (int i = targets.Count - 1; i >= 0; i--)
            {
                IHittable target = targets[i];
                if (target is IEnemy enemy && !enemy.IsDefeated && target.CanBeHit)
                {
                    target.TakeHit(new Hit(PlayCheats.OneHitDamage, target.Hurtbox.center, Vector2.zero));
                    defeated++;
                }
            }

            return defeated;
        }

        public void RequestDismissEnemies(IPlayActor keeper)
        {
            dismissKeeper = keeper;
            dismissRequested = true;
        }

        public bool HasEnemyShots()
        {
            return Danmaku.Count > 0 || Lasers.Count > 0 || CountActive<IParryable>() > 0;
        }

        public void CancelEnemyShots()
        {
            Danmaku.CancelAll();
            Lasers.CancelAll();
            foreach (IPlayActor actor in actors)
            {
                if (actor is IParryable shot && shot.CanParry)
                {
                    shot.Consume();
                }
            }
        }

        public static bool IsOnWindow(PlatformBody body)
        {
            return body.Grounded && (body.Carrier is WindowPlatform || body.Carrier is IWindowPart);
        }

        private IHittable NearestTarget(Vector2 point)
        {
            IHittable nearest = null;
            float best = float.MaxValue;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!(target is IEnemy) || !target.CanBeHit || (target is IBoss boss && boss.IsGuarded))
                {
                    continue;
                }

                float distance = (target.Hurtbox.center - point).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    nearest = target;
                }
            }

            return nearest;
        }

        private void DismissEnemies()
        {
            dismissRequested = false;
            actors.AddRange(pending);
            pending.Clear();
            for (int i = actors.Count - 1; i >= 0; i--)
            {
                IPlayActor actor = actors[i];
                if (actor == dismissKeeper || !(actor is IEnemy || actor is IWaveHazard || actor is IParryable))
                {
                    continue;
                }

                if (actor is IEnemy enemy)
                {
                    Effects.Play(Sprites.FxPoof, enemy.Hurtbox.center, 16f);
                    targets.Remove(enemy);
                }

                actor.Dispose();
                actors.RemoveAt(i);
                stuns.Remove(actor);
            }

            dismissKeeper = null;
            Danmaku.CancelAll();
            Lasers.CancelAll();
        }

        private void TickShake(float deltaTime)
        {
            Vector2 offset = Vector2.zero;
            if (shakeTime > 0f)
            {
                shakeTime -= deltaTime;
                if (shakeTime > 0f)
                {
                    float strength = shakeAmplitude * shakeTime / shakeSeconds;
                    offset += new Vector2(UnityEngine.Random.Range(-strength, strength), UnityEngine.Random.Range(-strength, strength));
                }
            }

            if (kickOffset.sqrMagnitude > 0.01f)
            {
                offset += new Vector2(kickOffset.x, -kickOffset.y);
                kickOffset = Vector2.MoveTowards(kickOffset, Vector2.zero, 28f * deltaTime);
            }
            else
            {
                kickOffset = Vector2.zero;
            }

            root.anchoredPosition = offset.sqrMagnitude > 0.01f
                ? new Vector2(Mathf.Round(offset.x), Mathf.Round(offset.y))
                : Vector2.zero;
        }

        private void TickStuns(float deltaTime)
        {
            if (stuns.Count == 0)
            {
                return;
            }

            stunBuffer.Clear();
            stunBuffer.AddRange(stuns.Keys);
            foreach (IPlayActor actor in stunBuffer)
            {
                float left = stuns[actor] - deltaTime;
                if (left <= 0f || actor.IsFinished)
                {
                    stuns.Remove(actor);
                }
                else
                {
                    stuns[actor] = left;
                }
            }
        }

        private float EnemyTimeScale(float deltaTime)
        {
            if (enemyHasteTime <= 0f)
            {
                return 1f;
            }

            enemyHasteTime -= deltaTime;
            float scale = enemyHaste;
            if (enemyHasteTime <= 0f)
            {
                enemyHaste = 1f;
            }

            return scale;
        }

        private void OnMetricsChanged(PixelScreenMetrics metrics)
        {
            Resize(metrics.VirtualSize);
        }

        private void CarryBodies(float deltaTime)
        {
            foreach (WindowPlatform platform in platforms)
            {
                platform.Sync(deltaTime, World.Area);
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
                if (!body.FreeFlight && body.Grounded && body.Carrier == carrier)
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
                stuns.Remove(actor);
                if (actor is IHittable target)
                {
                    targets.Remove(target);
                }

                if (actor is IEnemy enemy && enemy.IsDefeated)
                {
                    Vector2 center = enemy.Hurtbox.center;
                    Rings.Burst(center, DeathRingColor, 8f, 72f, 0.42f);
                    Rings.Burst(center, Color.white, 4f, 34f, 0.2f);
                    Sparks.Burst(center, Vector2.up, 18, 230f, Color.white, DeathSparkColor, 180f, 0.42f, 3);
                    if (Player != null && Player.Stats.DashBombTier > 0)
                    {
                        Player.ReduceDashCooldown(0.45f);
                    }

                    EnemyDefeated?.Invoke(enemy);
                }
            }
        }
    }
}
