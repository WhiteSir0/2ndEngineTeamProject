using System.Collections.Generic;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;

namespace SSW.Play
{
    internal sealed class PrincipalView
    {
        public const int Width = 144;
        public const int Height = 208;
        private const int ShieldOverhang = 4;
        private const int TitleInset = 3;
        private const int TitleHeight = 14;
        private const int ScreenLeft = 6;
        private const int ScreenTop = 21;
        private const int ScreenBevel = 2;
        private const int ScreenSize = 128;
        private const int PanelWidth = ScreenSize + ScreenBevel * 2;
        private const int CaptionTop = ScreenTop + PanelWidth + 3;
        private const int CaptionHeight = 30;
        private const int CaptionPadX = 4;
        private const int CaptionPadY = 2;
        private const int BarTop = CaptionTop + CaptionHeight + 3;
        private const int BarHeight = 14;
        private const float IdleFrameSeconds = 0.22f;
        private const float ActFrameSeconds = 0.14f;
        public static readonly Vector2 EyeOffset = new Vector2(ScreenLeft + ScreenBevel + 70.5f, ScreenTop + ScreenBevel + 48f);
        public static readonly Vector2 MouthOffset = new Vector2(ScreenLeft + ScreenBevel + 70f, ScreenTop + ScreenBevel + 66f);
        private static readonly Color HurtColor = new Color(1f, 0.6f, 0.6f, 1f);
        private static readonly Color PortraitHurt = new Color(1f, 0.72f, 0.72f, 1f);
        private static readonly Color DangerText = new Color32(0xC0, 0x10, 0x10, 0xFF);
        private static readonly Color ExposedText = new Color32(0x00, 0x78, 0x00, 0xFF);
        private static readonly Color ScreenColor = new Color32(0x10, 0x14, 0x1C, 0xFF);
        private static readonly Color KnifeScreenColor = new Color32(0xB0, 0x00, 0x00, 0xFF);

        private readonly Playfield field;
        private readonly RectTransform root;
        private readonly RectTransform screen;
        private readonly Image screenBack;
        private readonly Image frame;
        private readonly Image titleBar;
        private readonly PixelLabel titleLabel;
        private readonly Image titleLock;
        private readonly Image titleClose;
        private readonly Image portrait;
        private readonly Image shield;
        private readonly IReadOnlyList<Sprite> shields;
        private readonly IReadOnlyList<Sprite> idle;
        private readonly IReadOnlyList<Sprite> glare;
        private readonly IReadOnlyList<Sprite> knife;
        private readonly IReadOnlyList<Sprite> death;
        private readonly PixelLabel speech;
        private readonly PixelProgressBar bar;
        private readonly Color calmText;
        private Vector2Int placed = new Vector2Int(int.MinValue, int.MinValue);
        private PrincipalPose pose = PrincipalPose.Idle;
        private float poseStart;
        private Sprite shown;
        private bool shieldOn = true;
        private bool shieldPhase;
        private bool hurt;
        private BroadcastShutdown shutdown;

        public PrincipalView(Playfield field, string title)
        {
            this.field = field;
            PixelTheme theme = field.Ui.Theme;
            PlaySprites sprites = field.Sprites;
            shields = sprites.PrincipalShield;
            idle = sprites.PrincipalIdle;
            glare = sprites.PrincipalGlare;
            knife = sprites.PrincipalKnife;
            death = sprites.PrincipalDeath;
            root = PixelNode.Create("PrincipalBoss", field.ActorRoot);
            PixelNode.Place(root, 0, 0, Width, Height);
            frame = PixelNode.CreateImage("Frame", root, new RectInt(0, 0, Width, Height), theme.Ui.WindowFrame, Color.white);
            frame.type = Image.Type.Sliced;
            titleBar = PixelNode.CreateImage("Title", root, new RectInt(TitleInset, TitleInset, Width - TitleInset * 2, TitleHeight), sprites.TitlebarError, Color.white);
            PixelNode.CreateImage("Icon", root, new RectInt(4, 2, 16, 16), theme.Icon(PixelIcons.Boss, PixelIconSize.Small), Color.white);
            titleLabel = PixelLabel.Create(root, new RectInt(22, TitleInset, Width - 42, TitleHeight), PixelLabelStyle.Of(theme, PixelFontStyle.Bold, Color.white, PixelTextAlign.Left, PixelTextVertical.Middle), title, false);
            titleLock = PixelNode.CreateImage("TitleLock", root, new RectInt(Width - 19, 2, 16, 16), theme.Icon(PixelIcons.Lock, PixelIconSize.Small), Color.white);
            titleClose = PixelNode.CreateImage("TitleClose", root, new RectInt(Width - 19, TitleInset, 16, TitleHeight), theme.Ui.TitleClose, Color.white);
            titleClose.gameObject.SetActive(false);
            Image screenFrame = PixelNode.CreateImage("ScreenFrame", root, new RectInt(ScreenLeft, ScreenTop, PanelWidth, PanelWidth), theme.Ui.PanelSunkenFace, Color.white);
            screenFrame.type = Image.Type.Sliced;
            screen = PixelNode.Create("Screen", root);
            PixelNode.Place(screen, ScreenLeft + ScreenBevel, ScreenTop + ScreenBevel, ScreenSize, ScreenSize);
            screenBack = PixelNode.AddImage(screen, null, ScreenColor);
            portrait = PixelNode.CreateImage("Portrait", screen, new RectInt(0, 0, ScreenSize, ScreenSize), idle[0], Color.white);
            portrait.type = Image.Type.Simple;
            Image captionWell = PixelNode.CreateImage("Caption", root, new RectInt(ScreenLeft, CaptionTop, PanelWidth, CaptionHeight), theme.Ui.PanelSunken, Color.white);
            captionWell.type = Image.Type.Sliced;
            calmText = theme.Palette.Text;
            speech = PixelLabel.Create(root, new RectInt(ScreenLeft + CaptionPadX, CaptionTop + CaptionPadY, PanelWidth - CaptionPadX * 2, CaptionHeight - CaptionPadY * 2), PixelLabelStyle.Of(theme, PixelFontStyle.Small, calmText, PixelTextAlign.Center, PixelTextVertical.Middle), string.Empty, false);
            bar = field.Ui.Build(root).ProgressBar(new RectInt(ScreenLeft, BarTop, PanelWidth, BarHeight));
            bar.SetValue(1f);
            shield = PixelNode.CreateImage("Shield", root, new RectInt(-ShieldOverhang, -ShieldOverhang, Width + ShieldOverhang * 2, Height + ShieldOverhang * 2), shields[0], Color.white);
            shield.type = Image.Type.Tiled;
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

        public void Say(string text, BossMood mood)
        {
            speech.SetText(text);
            speech.SetColor(mood == BossMood.Danger ? DangerText : mood == BossMood.Exposed ? ExposedText : calmText);
        }

        public void Pose(PrincipalPose next, float time)
        {
            if (next != pose)
            {
                pose = next;
                poseStart = time;
                screenBack.color = next == PrincipalPose.Knife ? KnifeScreenColor : ScreenColor;
            }

            Sprite sprite = FrameFor(time - poseStart);
            if (sprite == shown)
            {
                return;
            }

            shown = sprite;
            portrait.sprite = sprite;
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
            portrait.color = value ? PortraitHurt : Color.white;
        }

        public void SetCollapse(float ratio)
        {
            root.localScale = new Vector3(1f, Mathf.Clamp01(1f - ratio), 1f);
        }

        public void Shutdown(float elapsed, float deltaTime)
        {
            if (shutdown == null)
            {
                titleBar.sprite = field.Ui.Theme.Ui.TitlebarInactive;
                titleLabel.SetText(Mal.tvhung);
                shutdown = new BroadcastShutdown(field, root, screen, portrait, death[death.Count - 1]);
            }

            shutdown.Tick(elapsed, deltaTime, new RectInt(placed.x, placed.y, Width, Height), new RectInt(placed.x + Width - 19, placed.y + TitleInset, 16, TitleHeight));
        }

        public void Destroy()
        {
            shutdown?.Destroy();
            Object.Destroy(root.gameObject);
        }

        private Sprite FrameFor(float elapsed)
        {
            switch (pose)
            {
                case PrincipalPose.Glare:
                    return Hold(glare, elapsed);
                case PrincipalPose.Knife:
                    return Hold(knife, elapsed);
                case PrincipalPose.Death:
                    return Hold(death, elapsed);
                default:
                    return idle[Mathf.FloorToInt(elapsed / IdleFrameSeconds) % idle.Count];
            }
        }

        private static Sprite Hold(IReadOnlyList<Sprite> frames, float elapsed)
        {
            return frames[Mathf.Min(frames.Count - 1, Mathf.FloorToInt(elapsed / ActFrameSeconds))];
        }
    }
}
