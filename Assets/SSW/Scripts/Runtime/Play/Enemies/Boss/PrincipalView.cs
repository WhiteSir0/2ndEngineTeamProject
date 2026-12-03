using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class PrincipalView
    {
        public const int Width = 184;
        public const int Height = 96;
        private const int ShieldOverhang = 4;
        private const int PortraitLeft = 6;
        private const int PortraitTop = 22;
        private const int PortraitWidth = 44;
        private const int PortraitHeight = 52;
        private const int PortraitBevel = 2;
        private const int SpeechLeft = 53;
        private const int SpeechPadX = 4;
        private const int SpeechPadY = 2;
        private const float MouthSeconds = 0.12f;
        private const int FaceIdle = 0;
        private const int FaceTalk = 1;
        private const int FaceAngry = 2;
        private const int FaceAngryTalk = 3;
        private const int FaceExposed = 4;
        private const int FaceExposedTalk = 5;
        private const int FaceHurt = 6;
        private static readonly Color HurtColor = new Color(1f, 0.6f, 0.6f, 1f);
        private static readonly Color DangerText = new Color32(0xC0, 0x10, 0x10, 0xFF);
        private static readonly Color ExposedText = new Color32(0x00, 0x78, 0x00, 0xFF);

        private readonly RectTransform root;
        private readonly Image frame;
        private readonly Image portrait;
        private readonly Image titleLock;
        private readonly Image titleClose;
        private readonly Image shield;
        private readonly IReadOnlyList<Sprite> faces;
        private readonly IReadOnlyList<Sprite> shields;
        private readonly PixelLabel speech;
        private readonly PixelProgressBar bar;
        private readonly Color calmText;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private BossMood mood = BossMood.Calm;
        private int faceIndex = -1;
        private bool mouthOpen;
        private bool shieldOn = true;
        private bool shieldPhase;
        private bool hurt;

        public PrincipalView(Playfield field, string title)
        {
            PixelTheme theme = field.Ui.Theme;
            faces = field.Sprites.PrincipalFace;
            shields = field.Sprites.PrincipalShield;
            root = PixelNode.Create("PrincipalBoss", field.ActorRoot);
            PixelNode.Place(root, 0, 0, Width, Height);
            frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            PixelNode.CreateImage("Title", root, new RectInt(3, 3, Width - 6, 14), field.Sprites.TitlebarError, Color.white);
            PixelNode.CreateImage("Icon", root, new RectInt(4, 2, 16, 16), theme.Icon(PixelIcons.Boss, PixelIconSize.Small), Color.white);
            PixelLabel.Create(root, new RectInt(22, 3, Width - 42, 14), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), title, false);
            titleLock = PixelNode.CreateImage("TitleLock", root, new RectInt(Width - 19, 2, 16, 16), theme.Icon(PixelIcons.Lock, PixelIconSize.Small), Color.white);
            titleClose = PixelNode.CreateImage("TitleClose", root, new RectInt(Width - 19, 3, 16, 14), theme.Ui.TitleClose, Color.white);
            titleClose.gameObject.SetActive(false);
            Image portraitFrame = PixelNode.CreateImage("PortraitFrame", root, new RectInt(PortraitLeft, PortraitTop, PortraitWidth, PortraitHeight), theme.Ui.PanelSunkenFace, Color.white);
            portraitFrame.type = Image.Type.Sliced;
            portrait = PixelNode.CreateImage("Portrait", root, new RectInt(PortraitLeft + PortraitBevel, PortraitTop + PortraitBevel, PortraitWidth - PortraitBevel * 2, PortraitHeight - PortraitBevel * 2), faces[FaceIdle], Color.white);
            portrait.type = Image.Type.Simple;
            int speechWidth = Width - SpeechLeft - PortraitLeft;
            Image speechWell = PixelNode.CreateImage("SpeechWell", root, new RectInt(SpeechLeft, PortraitTop, speechWidth, PortraitHeight), theme.Ui.PanelSunken, Color.white);
            speechWell.type = Image.Type.Sliced;
            calmText = theme.Palette.Text;
            speech = PixelLabel.Create(root, new RectInt(SpeechLeft + SpeechPadX, PortraitTop + SpeechPadY, speechWidth - SpeechPadX * 2, PortraitHeight - SpeechPadY * 2), PixelLabelStyle.Of(theme, PixelFontStyle.Small, calmText, PixelTextAlign.Left, PixelTextVertical.Middle), string.Empty, false);
            bar = field.Ui.Build(root).ProgressBar(new RectInt(6, Height - 19, Width - 12, 14));
            bar.SetValue(1f);
            shield = PixelNode.CreateImage("Shield", root, new RectInt(-ShieldOverhang, -ShieldOverhang, Width + ShieldOverhang * 2, Height + ShieldOverhang * 2), shields[0], Color.white);
            shield.type = Image.Type.Simple;
            UpdatePortrait();
        }

        public Vector2Int TopLeft => placed;

        public void Place(Vector2 topLeft)
        {
            Vector2Int position = new Vector2Int(Mathf.RoundToInt(topLeft.x), Mathf.RoundToInt(topLeft.y));
            if (position == placed)
            {
                return;
            }

            placed = position;
            PixelNode.Move(root, position);
        }

        public void SetHealth(float ratio)
        {
            bar.SetValue(ratio);
        }

        public void Say(string text, BossMood nextMood)
        {
            mood = nextMood;
            speech.SetText(text);
            speech.SetColor(nextMood == BossMood.Danger ? DangerText : nextMood == BossMood.Exposed ? ExposedText : calmText);
            UpdatePortrait();
        }

        public void Talk(bool talking, float time)
        {
            bool open = talking && Mathf.FloorToInt(time / MouthSeconds) % 2 == 0;
            if (open == mouthOpen)
            {
                return;
            }

            mouthOpen = open;
            UpdatePortrait();
        }

        public void SetShield(bool on, float time)
        {
            bool phase = Mathf.FloorToInt(time * 5f) % 2 == 0;
            if (on == shieldOn && phase == shieldPhase)
            {
                return;
            }

            shieldOn = on;
            shieldPhase = phase;
            shield.gameObject.SetActive(on);
            titleLock.gameObject.SetActive(on);
            titleClose.gameObject.SetActive(!on);
            shield.sprite = shields[phase ? 0 : 1];
        }

        public void SetHurt(bool value)
        {
            if (value == hurt)
            {
                return;
            }

            hurt = value;
            frame.color = value ? HurtColor : Color.white;
            UpdatePortrait();
        }

        public void SetCollapse(float ratio)
        {
            root.localScale = new Vector3(1f, Mathf.Clamp01(1f - ratio), 1f);
        }

        public void Destroy()
        {
            Object.Destroy(root.gameObject);
        }

        private void UpdatePortrait()
        {
            int next = PortraitIndex();
            if (next == faceIndex)
            {
                return;
            }

            faceIndex = next;
            portrait.sprite = faces[next];
        }

        private int PortraitIndex()
        {
            if (hurt)
            {
                return FaceHurt;
            }

            if (mood == BossMood.Exposed)
            {
                return mouthOpen ? FaceExposedTalk : FaceExposed;
            }

            if (mood == BossMood.Danger)
            {
                return mouthOpen ? FaceAngryTalk : FaceAngry;
            }

            return mouthOpen ? FaceTalk : FaceIdle;
        }
    }
}
