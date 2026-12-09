using System.Collections.Generic;

namespace SSW.Play
{
    public sealed class AugmentCooldowns
    {
        private readonly Dictionary<AugmentKind, float> remaining = new Dictionary<AugmentKind, float>();

        public float Remaining(AugmentKind kind)
        {
            return remaining.TryGetValue(kind, out float value) && value > 0f ? value : 0f;
        }

        public bool IsReady(AugmentKind kind)
        {
            return Remaining(kind) <= 0f;
        }

        public void Start(AugmentInfo info)
        {
            remaining[info.Kind] = info.Cooldown;
        }

        public void Reset()
        {
            remaining.Clear();
        }

        public void Tick(float deltaTime)
        {
            foreach (AugmentKind kind in AugmentKindValues.All)
            {
                if (remaining.TryGetValue(kind, out float value) && value > 0f)
                {
                    remaining[kind] = value - deltaTime;
                }
            }
        }
    }

    internal static class AugmentKindValues
    {
        public static readonly AugmentKind[] All = (AugmentKind[])System.Enum.GetValues(typeof(AugmentKind));
    }
}
