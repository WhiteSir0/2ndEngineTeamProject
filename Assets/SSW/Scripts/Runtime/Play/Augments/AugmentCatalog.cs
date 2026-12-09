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

        public static readonly AugmentInfo Shockwave = new AugmentInfo(AugmentKind.Shockwave, "shockwave", Mal.shockwave, "shockwave", 10f, 0f, 4, string.Empty, Mal.shockwavedesc);
        public static readonly AugmentInfo Overclock = new AugmentInfo(AugmentKind.Overclock, "overclock", Mal.overclick, "overclock", 15f, 3f, 4, string.Empty, Mal.overclickdesc);
        public static readonly AugmentInfo Freeze = new AugmentInfo(AugmentKind.Freeze, "freeze", Mal.pausebtn, "freeze", 14f, 2.2f, 6, string.Empty, Mal.pausedesc);
        public static readonly AugmentInfo Doom = new AugmentInfo(AugmentKind.Doom, "doom", Mal.doom, "doom", 5f, 0f, 6, string.Empty, Mal.doomdesc);
        public static readonly AugmentInfo Incubator = new AugmentInfo(AugmentKind.Incubator, "incubator", Mal.incubator, "incubator", 11f, 0f, 8, MyeonghuiId, Mal.incubatordesc);
        public static readonly AugmentInfo Clone = new AugmentInfo(AugmentKind.Clone, "clone", Mal.clonejutsu, "clone", 12f, 5f, 8, MyeonghuiId, Mal.clonejutsudesc);
        public static readonly AugmentInfo Cheer = new AugmentInfo(AugmentKind.Cheer, "cheer", Mal.cheersong, "cheer", 13f, 5f, 8, DayulId, Mal.cheersongdesc);
        public static readonly AugmentInfo Laser = new AugmentInfo(AugmentKind.Laser, "laser", Mal.pewlaser, "laser", 10f, 0f, 8, SeonhanId, Mal.pewlaserdesc);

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
