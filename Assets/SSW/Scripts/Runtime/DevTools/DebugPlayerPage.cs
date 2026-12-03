using SSW.Play;
using SSW.PixelUI;
using UnityEngine;

namespace SSW.DevTools
{
    internal sealed class DebugPlayerPage
    {
        private const int SecondColumn = 140;
        private const int MoveTop = 70;
        private const int JumpTop = 98;
        private const int StatusTop = 128;
        private const int ButtonTop = 150;
        private const int HealWidth = 100;
        private const int DieWidth = 72;
        private const int MoveMin = 2;
        private const int MoveMax = 12;
        private const int JumpMin = 2;
        private const int JumpMax = 8;
        private const float StepScale = 0.25f;

        private readonly DebugScene scene;
        private readonly PixelLabel status;
        private readonly PixelCheckbox invincible;
        private readonly PixelCheckbox oneHitKill;
        private readonly PixelCheckbox noCooldowns;
        private int shownCurrent = -1;
        private int shownMax = -1;

        public DebugPlayerPage(DebugTools tools, PixelBuilder page, Vector2Int size)
        {
            scene = tools.Scene;
            PlayCheats cheats = DebugSession.Cheats;
            int contentWidth = DebugControls.ContentWidth(size.x);
            PixelGroupBox group = page.GroupBox(new RectInt(0, 0, size.x, DebugControls.GroupChrome + DebugControls.RowPitch + DebugControls.CheckboxHeight), DebugTexts.CheatGroup);
            PixelBuilder rows = page.In(group.Content);
            invincible = rows.Checkbox(new RectInt(0, 0, SecondColumn - DebugControls.Gap, DebugControls.CheckboxHeight), DebugTexts.Invincible, cheats.Invincible, value =>
            {
                cheats.Invincible = value;
                tools.CheatsChanged();
            });
            oneHitKill = rows.Checkbox(new RectInt(SecondColumn, 0, contentWidth - SecondColumn, DebugControls.CheckboxHeight), DebugTexts.OneHitKill, cheats.OneHitKill, value =>
            {
                cheats.OneHitKill = value;
                tools.CheatsChanged();
            });
            noCooldowns = rows.Checkbox(new RectInt(0, DebugControls.RowPitch, SecondColumn - DebugControls.Gap, DebugControls.CheckboxHeight), DebugTexts.NoCooldowns, cheats.NoCooldowns, value =>
            {
                cheats.NoCooldowns = value;
                tools.CheatsChanged();
            });

            DebugControls.SliderRow(page, MoveTop, size.x, DebugTexts.MoveSpeed, MoveMin, MoveMax, Steps(cheats.MoveScale), Describe, step =>
            {
                cheats.MoveScale = step * StepScale;
                tools.CheatsChanged();
            });
            DebugControls.SliderRow(page, JumpTop, size.x, DebugTexts.JumpPower, JumpMin, JumpMax, Steps(cheats.JumpScale), Describe, step =>
            {
                cheats.JumpScale = step * StepScale;
                tools.CheatsChanged();
            });

            status = page.Label(new RectInt(0, StatusTop, size.x, DebugControls.CheckboxHeight), string.Empty, PixelFontStyle.Small, PixelTextAlign.Left, PixelTextVertical.Middle);
            PixelButton heal = page.Button(new RectInt(0, ButtonTop, HealWidth, DebugControls.ButtonHeight), DebugTexts.Heal, () => scene.Field.Player.Health.Restore());
            PixelButton die = page.Button(new RectInt(HealWidth + DebugControls.Gap, ButtonTop, DieWidth, DebugControls.ButtonHeight), DebugTexts.Die, Die);
            if (!scene.HasField)
            {
                DebugControls.Disable(heal, die);
                status.SetText(DebugTexts.NoBattle);
                return;
            }

            Refresh();
        }

        public void Refresh()
        {
            PlayCheats cheats = DebugSession.Cheats;
            DebugControls.Sync(invincible, cheats.Invincible);
            DebugControls.Sync(oneHitKill, cheats.OneHitKill);
            DebugControls.Sync(noCooldowns, cheats.NoCooldowns);
            if (!scene.HasField)
            {
                return;
            }

            Health health = scene.Field.Player.Health;
            if (health.Current == shownCurrent && health.Max == shownMax)
            {
                return;
            }

            shownCurrent = health.Current;
            shownMax = health.Max;
            status.SetText(string.Format(DebugTexts.HealthFormat, shownCurrent, shownMax));
        }

        private void Die()
        {
            Health health = scene.Field.Player.Health;
            health.Damage(health.Current);
        }

        private static int Steps(float scale)
        {
            return Mathf.RoundToInt(scale / StepScale);
        }

        private static string Describe(int step)
        {
            return DebugTexts.Scale(step * StepScale);
        }
    }
}
