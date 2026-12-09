using System.Collections.Generic;
using SSW.PixelUI;

namespace SSW.Stage
{
    internal static class StageLayouts
    {
        public const int ReferenceWidth = 640;
        public const int ReferenceHeight = 360;

        public static readonly IReadOnlyList<StageWindowSpec> Low = new[] { Shelf(160, 120), Shelf(380, 220) };
        public static readonly IReadOnlyList<StageWindowSpec> Steps = new[] { Shelf(330, 248), Tiers(462, 170) };
        public static readonly IReadOnlyList<StageWindowSpec> Tower = new[] { Shelf(330, 248), Tiers(462, 170), Shelf(292, 112) };
        public static readonly IReadOnlyList<StageWindowSpec> Springs = new[] { Spring(330, 262), Shelf(440, 150) };
        public static readonly IReadOnlyList<StageWindowSpec> SpringTower = new[] { Spring(330, 262), Tiers(452, 132), Shelf(250, 96) };
        public static readonly IReadOnlyList<StageWindowSpec> LiftShaft = new[] { Lift(338, 196), Shelf(470, 150) };
        public static readonly IReadOnlyList<StageWindowSpec> LiftTower = new[] { Lift(338, 196), Tiers(462, 128), Shelf(180, 132) };
        public static readonly IReadOnlyList<StageWindowSpec> ScanRoom = new[] { Scanner(346, 232), Shelf(230, 150) };
        public static readonly IReadOnlyList<StageWindowSpec> ScanTower = new[] { Scanner(346, 232), Tiers(462, 132), Shelf(250, 110) };
        public static readonly IReadOnlyList<StageWindowSpec> Trash = new[] { Shelf(330, 248), Recycle(530, 282) };
        public static readonly IReadOnlyList<StageWindowSpec> TrashSteps = new[] { Shelf(330, 248), Tiers(462, 150), Recycle(350, 150) };
        public static readonly IReadOnlyList<StageWindowSpec> Arena = new[] { Shelf(330, 248), Tiers(462, 170), Spring(190, 200) };
        public static readonly IReadOnlyList<StageWindowSpec> PrincipalHall = new[] { Shelf(90, 96), Tiers(462, 130), Spring(180, 186), Shelf(330, 248) };

        private static readonly string[][] ShelfTitles = { Mal.shelfmh, Mal.shelfdy, Mal.shelfsh, Mal.shelfboss };

        public static string Title(StageWindowSpec spec, int computer, int order)
        {
            switch (spec.Kind)
            {
                case StageWindowKind.Lift:
                    return Mal.lifts[computer];
                case StageWindowKind.Spring:
                    return Mal.springs[computer];
                case StageWindowKind.Scanner:
                    return Mal.scanners[computer];
                case StageWindowKind.Recycle:
                    return Mal.recycletitle;
                default:
                    string[] titles = ShelfTitles[computer];
                    return titles[order % titles.Length];
            }
        }

        public static string Icon(StageWindowKind kind)
        {
            switch (kind)
            {
                case StageWindowKind.Lift:
                    return PixelIcons.Continue;
                case StageWindowKind.Spring:
                    return PixelIcons.Joystick;
                case StageWindowKind.Scanner:
                    return PixelIcons.Settings;
                case StageWindowKind.Recycle:
                    return PixelIcons.RecycleEmpty;
                case StageWindowKind.Tiers:
                    return PixelIcons.Folder;
                default:
                    return PixelIcons.Notepad;
            }
        }

        private static StageWindowSpec Shelf(int x, int y)
        {
            return new StageWindowSpec(StageWindowKind.Shelf, x, y);
        }

        private static StageWindowSpec Tiers(int x, int y)
        {
            return new StageWindowSpec(StageWindowKind.Tiers, x, y);
        }

        private static StageWindowSpec Lift(int x, int y)
        {
            return new StageWindowSpec(StageWindowKind.Lift, x, y);
        }

        private static StageWindowSpec Spring(int x, int y)
        {
            return new StageWindowSpec(StageWindowKind.Spring, x, y);
        }

        private static StageWindowSpec Scanner(int x, int y)
        {
            return new StageWindowSpec(StageWindowKind.Scanner, x, y);
        }

        private static StageWindowSpec Recycle(int x, int y)
        {
            return new StageWindowSpec(StageWindowKind.Recycle, x, y);
        }
    }
}
