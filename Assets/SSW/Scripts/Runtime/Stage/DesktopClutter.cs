using System.Collections.Generic;
using SSW.Play;
using UnityEngine;

namespace SSW.Stage
{
    internal static class DesktopClutter
    {
        private const int ScreenMargin = 16;
        private const int ReferenceArea = 640 * 360;
        private const int PerReferenceScreen = 3;
        private const int MaxProps = 7;
        private const int Spacing = 18;
        private const int AttemptsPerProp = 30;
        private const float PlayerClearance = 80f;
        private static readonly DesktopPropKind[] Deck =
        {
            DesktopPropKind.RecycleBin,
            DesktopPropKind.RecycleBin,
            DesktopPropKind.Folder,
            DesktopPropKind.Folder,
            DesktopPropKind.BackupDisk
        };

        public static void Scatter(Playfield field, Vector2Int screen, List<RectInt> blocked)
        {
            int count = Mathf.Clamp(screen.x * screen.y * PerReferenceScreen / ReferenceArea, PerReferenceScreen, MaxProps);
            Vector2 player = field.Player.Body.Center;
            int placed = 0;
            for (int attempt = 0; placed < count && attempt < count * AttemptsPerProp; attempt++)
            {
                int x = Random.Range(ScreenMargin, screen.x - ScreenMargin - DesktopProp.Width);
                int y = Random.Range(ScreenMargin, screen.y - ScreenMargin - DesktopProp.Height);
                RectInt box = new RectInt(x, y, DesktopProp.Width, DesktopProp.Height);
                if (Overlaps(box, blocked) || Vector2.Distance(box.center, player) < PlayerClearance)
                {
                    continue;
                }

                blocked.Add(new RectInt(x - Spacing, y - Spacing, box.width + Spacing * 2, box.height + Spacing * 2));
                field.Spawn(new DesktopProp(field, Deck[Random.Range(0, Deck.Length)], box.position));
                placed++;
            }
        }

        private static bool Overlaps(RectInt box, List<RectInt> blocked)
        {
            foreach (RectInt other in blocked)
            {
                if (box.Overlaps(other))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
