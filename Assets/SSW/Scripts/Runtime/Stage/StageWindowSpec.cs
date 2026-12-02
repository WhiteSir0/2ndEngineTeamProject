using UnityEngine;

namespace SSW.Stage
{
    internal enum StageWindowKind
    {
        Shelf,
        Tiers,
        Lift,
        Spring,
        Scanner,
        Recycle
    }

    internal readonly struct StageWindowSpec
    {
        public StageWindowSpec(StageWindowKind kind, int x, int y)
        {
            Kind = kind;
            Position = new Vector2Int(x, y);
        }

        public StageWindowKind Kind { get; }
        public Vector2Int Position { get; }

        public Vector2Int ClientSize
        {
            get
            {
                switch (Kind)
                {
                    case StageWindowKind.Tiers:
                        return new Vector2Int(170, 86);
                    case StageWindowKind.Lift:
                        return new Vector2Int(110, 110);
                    case StageWindowKind.Spring:
                        return new Vector2Int(130, 46);
                    case StageWindowKind.Scanner:
                        return new Vector2Int(170, 56);
                    case StageWindowKind.Recycle:
                        return new Vector2Int(96, 46);
                    default:
                        return new Vector2Int(150, 46);
                }
            }
        }

        public bool IsPlatform => Kind != StageWindowKind.Recycle;
    }
}
