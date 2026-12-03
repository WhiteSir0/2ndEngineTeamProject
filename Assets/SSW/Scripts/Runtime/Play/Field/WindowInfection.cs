using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowInfection
    {
        public const int FullCharges = 6;
        private const float InfectSeconds = 0.8f;
        private const int MaxInfected = 2;
        private const float ShotSpeed = 250f;
        private const float ShotDamageRatio = 0.6f;
        private const int MinShotDamage = 4;
        private const float BeamDrainSeconds = 0.3f;
        private const string InfectedText = "감염!";
        private const string CuredText = "치료됨";
        private static readonly Color InfectedNumber = new Color32(0xE0, 0x24, 0x6C, 0xFF);
        private static readonly Color CuredNumber = new Color32(0xFF, 0xFF, 0xE1, 0xFF);

        private readonly Playfield field;
        private readonly List<InfectionMark> marks = new List<InfectionMark>(4);
        private int order;
        private float clock;

        public WindowInfection(Playfield field)
        {
            this.field = field;
        }

        public bool Enabled { get; set; }

        public int InfectedCount
        {
            get
            {
                int count = 0;
                foreach (InfectionMark mark in marks)
                {
                    if (mark.IsInfected)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        public void Tick(float deltaTime)
        {
            if (!Enabled)
            {
                return;
            }

            clock += deltaTime;
            WindowPlatform under = StandingWindow(field.Player.Body);
            for (int i = marks.Count - 1; i >= 0; i--)
            {
                InfectionMark mark = marks[i];
                if (mark.IsGone)
                {
                    mark.Destroy();
                    marks.RemoveAt(i);
                    continue;
                }

                if (mark.IsInfected || mark.Platform == under)
                {
                    continue;
                }

                mark.Progress -= deltaTime / InfectSeconds;
                if (mark.Progress <= 0f)
                {
                    mark.Destroy();
                    marks.RemoveAt(i);
                }
            }

            if (under != null)
            {
                Grow(under, deltaTime);
            }

            foreach (InfectionMark mark in marks)
            {
                mark.Refresh(clock);
            }
        }

        public bool IsInfected(WindowPlatform platform)
        {
            InfectionMark mark = Find(platform);
            return mark != null && mark.IsInfected;
        }

        public bool TryAbsorb(Vector2 point, Vector2 velocity)
        {
            foreach (InfectionMark mark in marks)
            {
                if (!mark.IsInfected || !mark.Platform.IsSolid || !mark.Platform.Window.Bounds.Contains(Vector2Int.FloorToInt(point)))
                {
                    continue;
                }

                Reflect(point, velocity);
                Spend(mark, 1);
                return true;
            }

            return false;
        }

        public bool TryShelter(PlatformBody body, int cost)
        {
            InfectionMark mark = Find(StandingWindow(body));
            if (mark == null || !mark.IsInfected)
            {
                return false;
            }

            mark.WasScrubbed = true;
            Spend(mark, cost);
            return true;
        }

        public void Scrub(float from, float to, int cost)
        {
            bool rightward = to > from;
            float low = Mathf.Min(from, to);
            float high = Mathf.Max(from, to);
            for (int i = 0; i < marks.Count; i++)
            {
                InfectionMark mark = marks[i];
                if (!mark.IsInfected || mark.WasScrubbed || !mark.Platform.IsSolid)
                {
                    continue;
                }

                RectInt bounds = mark.Platform.Window.Bounds;
                int trailingEdge = rightward ? bounds.xMax : bounds.xMin;
                if (trailingEdge >= low && trailingEdge <= high)
                {
                    mark.WasScrubbed = true;
                    Spend(mark, cost);
                }
            }
        }

        public void ResetScrub()
        {
            foreach (InfectionMark mark in marks)
            {
                mark.WasScrubbed = false;
            }
        }

        public float ClipBeam(Vector2 from, Vector2 direction, float length, float deltaTime)
        {
            InfectionMark blocker = null;
            float nearest = length;
            foreach (InfectionMark mark in marks)
            {
                if (!mark.IsInfected || !mark.Platform.IsSolid)
                {
                    continue;
                }

                RectInt bounds = mark.Platform.Window.Bounds;
                Rect rect = new Rect(bounds.x, bounds.y, bounds.width, bounds.height);
                if (rect.Contains(from) || !TryEnter(from, direction, rect, out float distance) || distance >= nearest)
                {
                    continue;
                }

                nearest = distance;
                blocker = mark;
            }

            if (blocker == null)
            {
                return length;
            }

            blocker.BeamTime += deltaTime;
            if (blocker.BeamTime >= BeamDrainSeconds)
            {
                blocker.BeamTime -= BeamDrainSeconds;
                Spend(blocker, 1);
            }

            return nearest;
        }

        public void Clear()
        {
            foreach (InfectionMark mark in marks)
            {
                mark.Destroy();
            }

            marks.Clear();
        }

        private static WindowPlatform StandingWindow(PlatformBody body)
        {
            if (!body.Grounded)
            {
                return null;
            }

            WindowPlatform platform = body.Carrier as WindowPlatform ?? (body.Carrier as IWindowPart)?.Platform;
            return platform != null && platform.Window != null && platform.Window.IsMovable && !platform.Window.IsClosing ? platform : null;
        }

        private static bool TryEnter(Vector2 from, Vector2 direction, Rect rect, out float distance)
        {
            float enter = 0f;
            float exit = float.MaxValue;
            distance = 0f;
            for (int axis = 0; axis < 2; axis++)
            {
                float origin = from[axis];
                float step = direction[axis];
                float min = axis == 0 ? rect.xMin : rect.yMin;
                float max = axis == 0 ? rect.xMax : rect.yMax;
                if (Mathf.Abs(step) < 0.0001f)
                {
                    if (origin < min || origin > max)
                    {
                        return false;
                    }

                    continue;
                }

                float near = (min - origin) / step;
                float far = (max - origin) / step;
                if (near > far)
                {
                    (near, far) = (far, near);
                }

                enter = Mathf.Max(enter, near);
                exit = Mathf.Min(exit, far);
                if (enter > exit)
                {
                    return false;
                }
            }

            distance = enter;
            return true;
        }

        private InfectionMark Find(WindowPlatform platform)
        {
            if (platform == null)
            {
                return null;
            }

            foreach (InfectionMark mark in marks)
            {
                if (mark.Platform == platform)
                {
                    return mark;
                }
            }

            return null;
        }

        private void Grow(WindowPlatform platform, float deltaTime)
        {
            InfectionMark mark = Find(platform);
            if (mark == null)
            {
                mark = new InfectionMark(field, platform);
                marks.Add(mark);
            }

            if (mark.IsInfected)
            {
                return;
            }

            mark.Progress += deltaTime / InfectSeconds;
            if (mark.Progress >= 1f)
            {
                Infect(mark);
            }
        }

        private void Infect(InfectionMark mark)
        {
            mark.Progress = 1f;
            mark.Charges = FullCharges;
            mark.Order = ++order;
            field.Play(UiSound.Install);
            field.Numbers.Show(Badge(mark), InfectedText, InfectedNumber);
            if (InfectedCount > MaxInfected)
            {
                Cure(Oldest(mark));
            }
        }

        private InfectionMark Oldest(InfectionMark except)
        {
            InfectionMark oldest = null;
            foreach (InfectionMark mark in marks)
            {
                if (mark != except && mark.IsInfected && (oldest == null || mark.Order < oldest.Order))
                {
                    oldest = mark;
                }
            }

            return oldest;
        }

        private void Spend(InfectionMark mark, int cost)
        {
            mark.Charges = Mathf.Max(0, mark.Charges - cost);
            if (mark.Charges == 0)
            {
                Cure(mark);
            }
        }

        private void Cure(InfectionMark mark)
        {
            mark.Charges = 0;
            mark.Progress = 0f;
            mark.BeamTime = 0f;
            field.Play(UiSound.Static);
            field.Numbers.Show(Badge(mark), CuredText, CuredNumber);
        }

        private static Vector2 Badge(InfectionMark mark)
        {
            RectInt bounds = mark.Platform.Window.Bounds;
            return new Vector2(bounds.center.x, bounds.yMin);
        }

        private void Reflect(Vector2 point, Vector2 velocity)
        {
            IHittable target = NearestTarget(point);
            Vector2 direction = target != null ? (target.Hurtbox.center - point).normalized : -velocity.normalized;
            int damage = Mathf.Max(MinShotDamage, field.Player.Stats.Scaled(ShotDamageRatio));
            field.Spawn(new PlayerShot(field, point, direction * ShotSpeed, damage));
            field.Effects.Play(field.Sprites.FxHit, point, 24f);
        }

        private IHittable NearestTarget(Vector2 point)
        {
            IHittable nearest = null;
            float best = float.MaxValue;
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                if (!(target is IEnemy) || !target.CanBeHit || target is IBoss boss && boss.IsGuarded)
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
    }
}
