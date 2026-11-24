using System.Collections.Generic;

namespace SSW.UserSelect
{
    public sealed class TeacherComputer
    {
        private static readonly string[] StageSuffixes = { "1", "2", "3", "boss" };

        public TeacherComputer(string id, string name)
        {
            Id = id;
            Name = name;
            string[] stageIds = new string[StageSuffixes.Length];
            for (int i = 0; i < stageIds.Length; i++)
            {
                stageIds[i] = id + "-" + StageSuffixes[i];
            }

            StageIds = stageIds;
        }

        public string Id { get; }
        public string Name { get; }
        public IReadOnlyList<string> StageIds { get; }
        public string FirstStageId => StageIds[0];
        public string BossStageId => StageIds[StageIds.Count - 1];
    }

    public static class TeacherComputers
    {
        public const int StagesPerComputer = 4;

        public static readonly IReadOnlyList<TeacherComputer> All = new[]
        {
            new TeacherComputer("myeonghui", "명희쌤"),
            new TeacherComputer("dayul", "다율쌤"),
            new TeacherComputer("seonhan", "선한쌤"),
            new TeacherComputer("principal", "교장쌤")
        };

        public static int Count => All.Count;
    }
}
