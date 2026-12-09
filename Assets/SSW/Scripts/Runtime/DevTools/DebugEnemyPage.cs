using SSW.Play;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.DevTools
{
    internal sealed class DebugEnemyPage
    {
        private const int KillWidth = 112;
        private const int FreezeX = 118;
        private const int FreezeWidth = 96;
        private const int CountX = 216;
        private const int GroupTop = 30;
        private const int KindRows = 7;
        private const int KindColumns = 3;
        private const int KindPitch = 14;
        private const int SpawnGap = 6;
        private const int SpawnOneWidth = 80;
        private const int SpawnFiveWidth = 108;
        private const int FiveCount = 5;

        private static readonly WaveSpawnKind[] Kinds =
        {
            WaveSpawnKind.FileWorm,
            WaveSpawnKind.ErrorPopup,
            WaveSpawnKind.SecurityGuard,
            WaveSpawnKind.UnityCube,
            WaveSpawnKind.Rider,
            WaveSpawnKind.MorphSlime,
            WaveSpawnKind.Studio,
            WaveSpawnKind.Singer,
            WaveSpawnKind.Bear,
            WaveSpawnKind.ClubSite,
            WaveSpawnKind.TaskKiller,
            WaveSpawnKind.RealtimeScan,
            WaveSpawnKind.Firewall,
            WaveSpawnKind.SpamSwarm,
            WaveSpawnKind.ScreenSaver,
            WaveSpawnKind.ZipArchive,
            WaveSpawnKind.ForkBomb,
            WaveSpawnKind.Vaccine,
            WaveSpawnKind.Quarantine
        };

        private readonly DebugTools tools;
        private readonly DebugScene scene;
        private readonly PixelLabel count;
        private readonly PixelCheckbox freeze;
        private int selected;
        private int shownCount = -1;

        public DebugEnemyPage(DebugTools tools, PixelBuilder page, Vector2Int size)
        {
            this.tools = tools;
            scene = tools.Scene;
            PixelButton kill = page.Button(new RectInt(0, 0, KillWidth, DebugControls.ButtonHeight), DebugTexts.KillAll, KillAll);
            freeze = page.Checkbox(new RectInt(FreezeX, 3, FreezeWidth, DebugControls.CheckboxHeight), DebugTexts.FreezeEnemies, DebugSession.Cheats.FreezeEnemies, value =>
            {
                DebugSession.Cheats.FreezeEnemies = value;
                tools.CheatsChanged();
            });
            count = page.Label(new RectInt(CountX, 0, size.x - CountX, DebugControls.ButtonHeight), string.Empty, PixelFontStyle.Regular, PixelTextAlign.Right, PixelTextVertical.Middle);

            int kindsHeight = KindRows * KindPitch;
            int contentWidth = DebugControls.ContentWidth(size.x);
            int column = contentWidth / KindColumns;
            PixelGroupBox group = page.GroupBox(new RectInt(0, GroupTop, size.x, DebugControls.GroupChrome + kindsHeight + SpawnGap + DebugControls.ButtonHeight), DebugTexts.SpawnGroup);
            PixelBuilder rows = page.In(group.Content);
            PixelRadioGroup kinds = rows.RadioGroup(index => selected = index);
            for (int i = 0; i < Kinds.Length; i++)
            {
                rows.Radio(kinds, new RectInt(i / KindRows * column, i % KindRows * KindPitch, column - DebugControls.Gap, KindPitch), DebugTexts.EnemyNames[i]);
            }

            kinds.Select(selected, false);
            int buttonTop = kindsHeight + SpawnGap;
            PixelButton one = rows.Button(new RectInt(0, buttonTop, SpawnOneWidth, DebugControls.ButtonHeight), DebugTexts.SpawnOne, () => Spawn(1));
            PixelButton five = rows.Button(new RectInt(SpawnOneWidth + DebugControls.Gap, buttonTop, SpawnFiveWidth, DebugControls.ButtonHeight), DebugTexts.SpawnFive, () => Spawn(FiveCount));
            if (!scene.HasField)
            {
                DebugControls.Disable(kill, one, five);
                return;
            }

            Refresh();
        }

        public void Refresh()
        {
            DebugControls.Sync(freeze, DebugSession.Cheats.FreezeEnemies);
            if (!scene.HasField)
            {
                return;
            }

            int alive = scene.Field.CountEnemiesAlive();
            if (alive == shownCount)
            {
                return;
            }

            shownCount = alive;
            count.SetText(string.Format(DebugTexts.EnemyCountFormat, alive));
        }

        private void KillAll()
        {
            if (scene.Field.DefeatAllEnemies() == 0)
            {
                tools.Deny();
            }
        }

        private void Spawn(int amount)
        {
            EnemySpawner spawner = new EnemySpawner(scene.Field);
            for (int i = 0; i < amount; i++)
            {
                spawner.Spawn(Kinds[selected], i, amount);
            }
        }
    }
}
