using System.Collections.Generic;

namespace SSW.Play
{
    public enum AugmentKind
    {
        Shockwave,
        Overclock,
        Freeze,
        Doom,
        Incubator,
        Clone,
        Cheer,
        Laser
    }

    public sealed class AugmentInfo
    {
        public AugmentInfo(AugmentKind kind, string id, string name, string iconName, float cooldown, float duration, int cost, string ownerId, string summary)
        {
            Kind = kind;
            Id = id;
            Name = name;
            IconName = iconName;
            Cooldown = cooldown;
            Duration = duration;
            Cost = cost;
            OwnerId = ownerId;
            Summary = summary;
        }

        public AugmentKind Kind { get; }
        public string Id { get; }
        public string Name { get; }
        public string IconName { get; }
        public float Cooldown { get; }
        public float Duration { get; }
        public int Cost { get; }
        public string OwnerId { get; }
        public string Summary { get; }
        public string ExeName => Name + ".exe";
        public bool IsTeacherProgram => OwnerId.Length > 0;
    }

    public static class AugmentCatalog
    {
        public const string MyeonghuiId = "myeonghui";
        public const string DayulId = "dayul";
        public const string SeonhanId = "seonhan";

        public static readonly AugmentInfo Shockwave = new AugmentInfo(AugmentKind.Shockwave, "shockwave", "충격파", "shockwave", 10f, 0f, 3, string.Empty, "주변 적을 밀어내는 충격파를 일으킵니다.\n재사용 대기 시간 10초");
        public static readonly AugmentInfo Overclock = new AugmentInfo(AugmentKind.Overclock, "overclock", "오버클릭", "overclock", 15f, 3f, 3, string.Empty, "3초 동안 기본 공격이 빨라집니다.\n재사용 대기 시간 15초");
        public static readonly AugmentInfo Freeze = new AugmentInfo(AugmentKind.Freeze, "freeze", "일시정지", "freeze", 17f, 1.5f, 4, string.Empty, "주변 적을 1.5초 멈춥니다. 보스는 제외.\n재사용 대기 시간 17초");
        public static readonly AugmentInfo Doom = new AugmentInfo(AugmentKind.Doom, "doom", "둠", "doom", 5f, 0f, 4, string.Empty, "가까운 적에게 총알 3발을 쏩니다.\n재사용 대기 시간 5초");
        public static readonly AugmentInfo Incubator = new AugmentInfo(AugmentKind.Incubator, "incubator", "부화기", "incubator", 12f, 0f, 5, MyeonghuiId, "알을 놓아 병아리가 적을 3번 공격합니다.\n재사용 대기 시간 12초");
        public static readonly AugmentInfo Clone = new AugmentInfo(AugmentKind.Clone, "clone", "복제", "clone", 12f, 5f, 5, MyeonghuiId, "5초 안의 첫 베기가 한 번 더 나갑니다.\n재사용 대기 시간 12초");
        public static readonly AugmentInfo Cheer = new AugmentInfo(AugmentKind.Cheer, "cheer", "응원가", "cheer", 15f, 5f, 5, DayulId, "5초 동안 이동 속도가 20% 빨라집니다.\n재사용 대기 시간 15초");
        public static readonly AugmentInfo Laser = new AugmentInfo(AugmentKind.Laser, "laser", "레이저", "laser", 12f, 0f, 5, SeonhanId, "바라보는 방향으로 레이저를 쏩니다.\n재사용 대기 시간 12초");

        public static readonly IReadOnlyList<AugmentInfo> Basic = new[] { Shockwave, Overclock };
        public static readonly IReadOnlyList<AugmentInfo> All = new[] { Shockwave, Overclock, Freeze, Doom, Incubator, Clone, Cheer, Laser };

        public static AugmentInfo FindById(string id)
        {
            foreach (AugmentInfo info in All)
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
