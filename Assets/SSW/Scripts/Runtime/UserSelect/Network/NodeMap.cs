using System.Collections.Generic;
using SSW.Core.Save;

namespace SSW.UserSelect
{
    internal enum MapNodeKind
    {
        Battle,
        Capture,
        Shop,
        Boss
    }

    internal enum MapNodeState
    {
        Locked,
        Open,
        Done
    }

    internal readonly struct MapNode
    {
        public MapNode(MapNodeKind kind, string id, MapNodeState state, int danger)
        {
            Kind = kind;
            Id = id;
            State = state;
            Danger = danger;
        }

        public MapNodeKind Kind { get; }
        public string Id { get; }
        public MapNodeState State { get; }
        public int Danger { get; }
    }

    internal sealed class NodeMap
    {
        public const int ShopSlot = 2;
        private const string ShopSuffix = "-shop";
        private static readonly MapNodeKind[] StageKinds = { MapNodeKind.Battle, MapNodeKind.Battle, MapNodeKind.Capture, MapNodeKind.Boss };

        private readonly List<MapNode> nodes = new List<MapNode>(5);

        public NodeMap(TeacherComputer computer, SaveData data)
        {
            Computer = computer;
            bool previousCleared = true;
            for (int i = 0; i < computer.StageIds.Count; i++)
            {
                if (i == ShopSlot)
                {
                    MapNode shop = ShopNode(computer, data, previousCleared);
                    nodes.Add(shop);
                    previousCleared = shop.State == MapNodeState.Done;
                }

                string id = computer.StageIds[i];
                bool cleared = data.clearedStageIds.Contains(id);
                MapNodeState state = cleared ? MapNodeState.Done : (previousCleared ? MapNodeState.Open : MapNodeState.Locked);
                nodes.Add(new MapNode(StageKinds[i], id, state, i + 1));
                previousCleared = cleared;
            }
        }

        public TeacherComputer Computer { get; }
        public IReadOnlyList<MapNode> Nodes => nodes;

        public int DefaultIndex
        {
            get
            {
                for (int i = 0; i < nodes.Count; i++)
                {
                    if (nodes[i].State == MapNodeState.Open)
                    {
                        return i;
                    }
                }

                return nodes.Count - 1;
            }
        }

        public static string ShopId(TeacherComputer computer)
        {
            return computer.Id + ShopSuffix;
        }

        public static bool TryFindShop(string id, out int computerIndex)
        {
            for (int i = 0; i < TeacherComputers.Count; i++)
            {
                if (ShopId(TeacherComputers.All[i]) == id)
                {
                    computerIndex = i;
                    return true;
                }
            }

            computerIndex = -1;
            return false;
        }

        private static MapNode ShopNode(TeacherComputer computer, SaveData data, bool reachable)
        {
            string id = ShopId(computer);
            MapNodeState state = data.visitedShopIds.Contains(id) ? MapNodeState.Done : (reachable ? MapNodeState.Open : MapNodeState.Locked);
            return new MapNode(MapNodeKind.Shop, id, state, 0);
        }
    }
}
