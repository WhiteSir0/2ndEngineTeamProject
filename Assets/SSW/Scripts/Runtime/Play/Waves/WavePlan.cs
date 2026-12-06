using System.Collections.Generic;

namespace SSW.Play
{
    public enum WaveSpawnKind
    {
        FileWorm,
        ErrorPopup,
        SecurityGuard,
        UnityCube,
        Rider,
        MorphSlime,
        Studio,
        Singer,
        Bear,
        ClubSite,
        TaskKiller,
        RealtimeScan,
        Firewall,
        SpamSwarm,
        ScreenSaver,
        ZipArchive,
        ForkBomb,
        Vaccine,
        Quarantine,
        Shortcut
    }

    public readonly struct WaveGroup
    {
        public WaveGroup(WaveSpawnKind kind, int count, float interval, string announcement)
        {
            Kind = kind;
            Count = count;
            Interval = interval;
            Announcement = announcement;
        }

        public WaveSpawnKind Kind { get; }
        public int Count { get; }
        public float Interval { get; }
        public string Announcement { get; }
    }

    public sealed class WavePlan
    {
        public WavePlan(string title, IReadOnlyList<WaveGroup> groups)
        {
            Title = title;
            Groups = groups;
        }

        public string Title { get; }
        public IReadOnlyList<WaveGroup> Groups { get; }
    }
}
