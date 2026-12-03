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

        public static readonly AugmentInfo Shockwave = new AugmentInfo(AugmentKind.Shockwave, "shockwave", "충격파", "shockwave", 10f, 0f, 3, string.Empty, "주변 적을 날리고 적 탄을 싹 반사!\n쿨타임 10초");
        public static readonly AugmentInfo Overclock = new AugmentInfo(AugmentKind.Overclock, "overclock", "오버클릭", "overclock", 15f, 3f, 3, string.Empty, "3초간 연사 폭주 + 관통 강화!\n쿨타임 15초");
        public static readonly AugmentInfo Freeze = new AugmentInfo(AugmentKind.Freeze, "freeze", "일시정지", "freeze", 14f, 2.2f, 4, string.Empty, "넓은 범위 적과 탄을 2.2초 정지 (보스 제외)\n쿨타임 14초");
        public static readonly AugmentInfo Doom = new AugmentInfo(AugmentKind.Doom, "doom", "둠", "doom", 5f, 0f, 4, string.Empty, "조준 방향으로 유도탄 5연사!\n쿨타임 5초");
        public static readonly AugmentInfo Incubator = new AugmentInfo(AugmentKind.Incubator, "incubator", "부화기", "incubator", 11f, 0f, 5, MyeonghuiId, "적에게 돌격하는 병아리 2마리 투하\n쿨타임 11초");
        public static readonly AugmentInfo Clone = new AugmentInfo(AugmentKind.Clone, "clone", "복제", "clone", 12f, 5f, 5, MyeonghuiId, "5초간 모든 사격이 2갈래 복제 발사!\n쿨타임 12초");
        public static readonly AugmentInfo Cheer = new AugmentInfo(AugmentKind.Cheer, "cheer", "응원가", "cheer", 13f, 5f, 5, DayulId, "5초간 이속 +35%, 대시 쿨 절반!\n쿨타임 13초");
        public static readonly AugmentInfo Laser = new AugmentInfo(AugmentKind.Laser, "laser", "레이저", "laser", 10f, 0f, 5, SeonhanId, "마우스 방향으로 관통 레이저 발사!\n쿨타임 10초");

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
