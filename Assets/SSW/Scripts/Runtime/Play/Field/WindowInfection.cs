using System.Collections.Generic;
using SSW.Core.Audio;
using UnityEngine;

namespace SSW.Play
{
    public sealed class WindowInfection
    {
        public const int FullCharges = 8;
        private const float InfectSeconds = 0.55f;
        private const int BaseMaxInfected = 2;
        private const float BeamDrainSeconds = 0.3f;
        private const float LockoutSeconds = 10f;
        private const float ReinfectSeconds = 1.5f;
        private const string InfectedText = "감염!";
        private static readonly Color InfectedNumber = new Color32(0xE0, 0x24, 0x6C, 0xFF);

        private readonly Playfield field;
        private readonly List<InfectionMark> marks = new List<InfectionMark>(4);
        private int order;
        private float clock;
        private float reinfectWait;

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

        private int MaxInfected => BaseMaxInfected + (field.Player != null ? field.Player.Stats.SystemOverloadTier : 0);

        public void Tick(float deltaTime)
        {
            if (!Enabled)
            {
                return;
            }

            clock += deltaTime;
            reinfectWait = Mathf.Max(0f, reinfectWait - deltaTime);
            WindowPlatform under = OverlappingWindow(field.Player.Body);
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

            if (under != null && reinfectWait <= 0f)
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

        public DanmakuBlock AbsorbDanmaku(Vector2 point, Vector2 velocity, bool reflect, bool showFx)
        {
            IReadOnlyList<WindowPlatform> platforms = field.Platforms;
            Vector2Int pixel = Vector2Int.FloorToInt(point);
            for (int i = 0; i < platforms.Count; i++)
            {
                WindowPlatform platform = platforms[i];
                if (platform.IsActiveShield && platform.Window.Bounds.Contains(pixel))
                {
                    field.Kinetics.AbsorbDanmaku(platform, point, showFx);
                    return DanmakuBlock.Absorbed;
                }
            }

            foreach (InfectionMark mark in marks)
            {
                if (!mark.IsInfected || !mark.Platform.IsSolid || !mark.Platform.Window.Bounds.Contains(pixel))
                {
                    continue;
                }

                if (!reflect)
                {
                    return DanmakuBlock.Absorbed;
                }

                bool split = field.Player.Stats.SystemOverloadTier > 0;
                field.ReflectShot(point, velocity, 1.15f, 6f, InfectedNumber, split);
                field.Combo.Add(1);
                Spend(mark, 1);
                return DanmakuBlock.Reflected;
            }

            return DanmakuBlock.None;
        }

        public bool TryAbsorb(Vector2 point, Vector2 velocity)
        {
            IReadOnlyList<WindowPlatform> platforms = field.Platforms;
            Vector2Int pixel = Vector2Int.FloorToInt(point);
            for (int i = 0; i < platforms.Count; i++)
            {
                WindowPlatform platform = platforms[i];
                if (!platform.IsActiveShield || !platform.Window.Bounds.Contains(pixel))
                {
                    continue;
                }

                field.Kinetics.Absorb(platform, point);
                return true;
            }

            foreach (InfectionMark mark in marks)
            {
                if (!mark.IsInfected || !mark.Platform.IsSolid || !mark.Platform.Window.Bounds.Contains(pixel))
                {
                    continue;
                }

                bool split = field.Player != null && field.Player.Stats.SystemOverloadTier > 0;
                field.ReflectShot(point, velocity, 1.15f, 10f, InfectedNumber, split);
                field.Combo.Add(1);
                Spend(mark, 1);
                return true;
            }

            return false;
        }

        public bool TryShelter(PlatformBody body, int cost)
        {
            InfectionMark mark = Find(OverlappingWindow(body));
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
            return TryBlockBeam(from, direction, length, deltaTime, out float clipped, out _, out _) ? clipped : length;
        }

        public bool TryBlockBeam(Vector2 from, Vector2 direction, float length, float deltaTime, out float clipped, out Vector2 hitPoint, out bool mirrored)
        {
            clipped = length;
            hitPoint = from + direction * length;
            mirrored = false;
            InfectionMark blockerMark = null;
            WindowPlatform shieldBlocker = null;

            IReadOnlyList<WindowPlatform> platforms = field.Platforms;
            for (int i = 0; i < platforms.Count; i++)
            {
                WindowPlatform platform = platforms[i];
                if (!platform.IsActiveShield)
                {
                    continue;
                }

                Rect rect = platform.WorldRect;
                if (rect.Contains(from) || !TryEnter(from, direction, rect, out float distance) || distance >= clipped)
                {
                    continue;
                }

                clipped = distance;
                shieldBlocker = platform;
                blockerMark = null;
                mirrored = true;
            }

            foreach (InfectionMark mark in marks)
            {
                if (!mark.IsInfected || !mark.Platform.IsSolid)
                {
                    continue;
                }

                Rect rect = mark.Platform.WorldRect;
                if (rect.Contains(from) || !TryEnter(from, direction, rect, out float distance) || distance >= clipped)
                {
                    continue;
                }

                clipped = distance;
                blockerMark = mark;
                shieldBlocker = null;
                mirrored = true;
            }

            if (shieldBlocker == null && blockerMark == null)
            {
                return false;
            }

            hitPoint = from + direction * clipped;
            if (shieldBlocker != null)
            {
                field.Kinetics.HoldBeam(shieldBlocker, deltaTime);
            }

            if (blockerMark != null)
            {
                blockerMark.BeamTime += deltaTime;
                if (blockerMark.BeamTime >= BeamDrainSeconds)
                {
                    blockerMark.BeamTime -= BeamDrainSeconds;
                    Spend(blockerMark, 1);
                }
            }

            return true;
        }

        public void Clear()
        {
            foreach (InfectionMark mark in marks)
            {
                mark.Destroy();
            }

            marks.Clear();
            reinfectWait = 0f;
        }

        private WindowPlatform OverlappingWindow(PlatformBody body)
        {
            if (body.Grounded)
            {
                WindowPlatform carried = body.Carrier as WindowPlatform ?? (body.Carrier as IWindowPart)?.Platform;
                if (carried != null && carried.Window != null && carried.Window.IsMovable && !carried.Window.IsClosing && !carried.IsHung)
                {
                    return carried;
                }
            }

            Vector2 center = body.Center;
            IReadOnlyList<WindowPlatform> platforms = field.Platforms;
            for (int i = platforms.Count - 1; i >= 0; i--)
            {
                WindowPlatform platform = platforms[i];
                if (platform.IsSolid && platform.Window.IsMovable && !platform.IsHung && platform.WorldRect.Contains(center))
                {
                    return platform;
                }
            }

            return null;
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

            float speedScale = field.Player != null ? field.Player.Stats.InfectionSpeedScale : 1f;
            mark.Progress += deltaTime * speedScale / InfectSeconds;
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
            reinfectWait = ReinfectSeconds;
            field.Play(UiSound.Install);
            field.Numbers.Show(Badge(mark), InfectedText, InfectedNumber);
            while (InfectedCount > MaxInfected)
            {
                InfectionMark oldest = Oldest(mark);
                if (oldest == null)
                {
                    break;
                }

                Cure(oldest);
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
            mark.Platform.Hang(LockoutSeconds);
        }

        private static Vector2 Badge(InfectionMark mark)
        {
            RectInt bounds = mark.Platform.Window.Bounds;
            return new Vector2(bounds.center.x, bounds.yMin);
        }
    }
}
