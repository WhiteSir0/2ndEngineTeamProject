using System.Collections.Generic;

namespace SSW.Play
{
    public enum AugmentKind
    {
        Shockwave,
        Overclock
    }

    public sealed class AugmentInfo
    {
        public AugmentInfo(AugmentKind kind, string id, string name, string iconName, float cooldown, float duration, string summary)
        {
            Kind = kind;
            Id = id;
            Name = name;
            IconName = iconName;
            Cooldown = cooldown;
            Duration = duration;
            Summary = summary;
        }

        public AugmentKind Kind { get; }
        public string Id { get; }
        public string Name { get; }
        public string IconName { get; }
        public float Cooldown { get; }
        public float Duration { get; }
        public string Summary { get; }
        public string ExeName => Name + ".exe";
    }

    public static class AugmentCatalog
    {
        public static readonly AugmentInfo Shockwave = new AugmentInfo(AugmentKind.Shockwave, "shockwave", "충격파", "shockwave", 10f, 0f, "주변 적을 밀어내는 충격파를 일으킵니다.\n재사용 대기 시간 10초");
        public static readonly AugmentInfo Overclock = new AugmentInfo(AugmentKind.Overclock, "overclock", "오버클릭", "overclock", 15f, 3f, "3초 동안 기본 공격이 빨라집니다.\n재사용 대기 시간 15초");

        public static readonly IReadOnlyList<AugmentInfo> Basic = new[] { Shockwave, Overclock };

        public static AugmentInfo FindById(string id)
        {
            foreach (AugmentInfo info in Basic)
            {
                if (info.Id == id)
                {
                    return info;
                }
            }

            return null;
        }
    }
}
