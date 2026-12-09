using SSW.Core.Save;

namespace SSW.UserSelect
{
    internal readonly struct CampaignStep
    {
        public CampaignStep(string computerId, MapNode node)
        {
            ComputerId = computerId;
            Node = node;
        }

        public string ComputerId { get; }
        public MapNode Node { get; }
    }

    internal static class CampaignRoute
    {
        public static bool TryNext(SaveData data, out CampaignStep step)
        {
            ComputerProgress progress = new ComputerProgress(data);
            for (int i = 0; i < progress.Count; i++)
            {
                if (progress.IsUnlocked(i) && !progress.IsCaptured(i))
                {
                    NodeMap map = new NodeMap(progress.Computer(i), data);
                    step = new CampaignStep(map.Computer.Id, map.Nodes[map.DefaultIndex]);
                    return true;
                }
            }

            step = default;
            return false;
        }
    }
}
