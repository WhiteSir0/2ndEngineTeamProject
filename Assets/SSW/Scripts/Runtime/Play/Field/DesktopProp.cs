using System.Collections.Generic;
using SSW.Core.Audio;
using SSW.PixelUI;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SSW.Play
{
    public enum DesktopPropKind
    {
        RecycleBin,
        Folder,
        BackupDisk
    }

    public sealed class DesktopProp : IPlayActor, IHittable
    {
        public const int Width = 60;
        public const int Height = 50;
        private const int PictureSize = 32;
        private const int PictureTop = 2;
        private const int CaptionTop = 36;
        private const int CaptionPadding = 2;
        private const int Toughness = 3;
        private const float AppearSeconds = 0.36f;
        private const float BlinkRate = 18f;
        private const float SelectSeconds = 0.1f;
        private const float WobbleSeconds = 0.2f;
        private const float WobblePixels = 3f;
        private const float FuseSeconds = 0.18f;
        private const float BlastRadius = 76f;
        private const float BlastPower = 2.4f;
        private const float BlastPush = 210f;
        private const float BlastRingFrom = 12f;
        private const float BlastRingSeconds = 0.3f;
        private const float BlastFlashSeconds = 0.16f;
        private const int FolderBounty = 6;
        private const string RecycleCaption = "휴지통";
        private const string FolderCaption = "새 폴더";
        private const string DiskCaption = "백업.flp";
        private const string BlastText = "펑!";
        private static readonly Color BlastColor = new Color32(0xFF, 0x9A, 0x3C, 0xFF);
        private static readonly Color BlastRingColor = new Color32(0xFF, 0x9A, 0x2E, 0xFF);
        private static readonly Color BlastFlashColor = new Color32(0xFF, 0xF4, 0xE0, 0xFF);
        private static readonly Color FolderColor = new Color32(0xFF, 0xE0, 0x5A, 0xFF);
        private static readonly Color DiskColor = new Color32(0x7C, 0xFF, 0x6B, 0xFF);

        private readonly Playfield field;
        private readonly DesktopPropKind kind;
        private readonly RectTransform root;
        private readonly Image icon;
        private readonly Image selection;
        private readonly Image captionBack;
        private readonly PixelLabel caption;
        private readonly Color selectedText;
        private readonly Vector2Int home;
        private int hitsLeft = Toughness;
        private float age;
        private float selectTime;
        private float wobbleTime;
        private float fuse;
        private Vector2 wobbleDirection = Vector2.right;
        private Vector2Int shownOffset;
        private bool shownVisible = true;
        private bool shownSelected;

        public DesktopProp(Playfield field, DesktopPropKind kind, Vector2Int topLeft)
        {
            this.field = field;
            this.kind = kind;
            home = topLeft;
            PixelUi ui = field.Ui;
            selectedText = ui.Theme.Palette.SelectionText;
            root = PixelNode.Create("DesktopProp", field.ActorRoot);
            PixelNode.Place(root, topLeft.x, topLeft.y, Width, Height);
            root.SetAsFirstSibling();

            RectTransform picture = PixelNode.Create("Picture", root);
            PixelNode.Place(picture, PictureRect);
            icon = PixelNode.AddImage(picture, ui.Theme.Icon(IconName(kind, false), PixelIconSize.Large), Color.white);
            picture.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            RectTransform tint = PixelNode.Create("Selection", picture);
            PixelNode.Stretch(tint, 0, 0, 0, 0);
            selection = PixelNode.AddTiledImage(tint, ui.Theme.Ui.Dither50, ui.Theme.Palette.SelectionBackground);
            selection.enabled = false;

            PixelLabelStyle style = PixelLabelStyle.Of(ui.Theme, PixelFontStyle.Small, Color.white, PixelTextAlign.Center, PixelTextVertical.Top);
            string text = Caption(kind);
            int textWidth = PixelText.MeasureWidth(style.Font, style.PixelSize, text);
            int textHeight = PixelText.Metrics(style.Font, style.PixelSize).LineHeight;
            int boxWidth = textWidth + CaptionPadding * 2;
            RectInt captionBox = new RectInt((Width - boxWidth) / 2, CaptionTop, boxWidth, textHeight);
            captionBack = PixelNode.CreateImage("CaptionBack", root, captionBox, null, ui.Theme.Palette.SelectionBackground);
            captionBack.enabled = false;
            caption = PixelLabel.Create(root, captionBox, style, text, false);
            field.Sparks.Burst(Hurtbox.center, Vector2.up, 8, 120f, Color.white, Accent(kind), 180f, 0.3f, 2);
            Refresh();
        }

        public bool IsFinished { get; private set; }
        public bool CanBeHit => hitsLeft > 0;
        public Rect Hurtbox => new Rect(home.x + PictureRect.x, home.y + PictureRect.y, PictureSize, PictureSize);

        private static RectInt PictureRect => new RectInt((Width - PictureSize) / 2, PictureTop, PictureSize, PictureSize);

        public void TakeHit(Hit hit)
        {
            hitsLeft--;
            selectTime = SelectSeconds;
            wobbleTime = WobbleSeconds;
            Vector2 center = Hurtbox.center;
            Vector2 away = center - hit.Origin;
            wobbleDirection = away.sqrMagnitude > 0.01f ? away.normalized : Vector2.right;
            field.Sparks.Burst(center, wobbleDirection, 5, 150f, Color.white, Accent(kind), 65f, 0.18f, 2);
            if (hitsLeft == 1)
            {
                icon.sprite = field.Ui.Theme.Icon(IconName(kind, true), PixelIconSize.Large);
            }

            if (hitsLeft > 0)
            {
                return;
            }

            if (kind == DesktopPropKind.RecycleBin)
            {
                fuse = FuseSeconds;
                field.Play(UiSound.Warning);
                return;
            }

            Shatter();
        }

        public void Tick(float deltaTime)
        {
            age += deltaTime;
            selectTime -= deltaTime;
            wobbleTime -= deltaTime;
            if (hitsLeft == 0)
            {
                fuse -= deltaTime;
                if (fuse <= 0f)
                {
                    Explode();
                    return;
                }
            }

            Refresh();
        }

        public void Dispose()
        {
            Object.Destroy(root.gameObject);
        }

        private void Shatter()
        {
            Vector2 center = Hurtbox.center;
            field.Effects.Play(field.Sprites.FxPoof, center, 16f);
            field.Sparks.Burst(center, Vector2.up, 14, 190f, Color.white, Accent(kind), 180f, 0.28f, 2);
            field.Shake(1.8f, 0.1f);
            if (kind == DesktopPropKind.Folder)
            {
                field.SpawnExpBits(center, FolderBounty);
                field.Play(UiSound.Drop);
            }
            else
            {
                field.Spawn(new HealthPickup(field, center));
                field.Play(UiSound.DiskSeek);
            }

            IsFinished = true;
        }

        private void Explode()
        {
            Vector2 center = Hurtbox.center;
            field.Effects.Play(field.Sprites.FxShockwave, center, 22f);
            field.Rings.Burst(center, BlastRingColor, BlastRingFrom, BlastRadius * 2f, BlastRingSeconds);
            field.Rings.Burst(center, BlastFlashColor, BlastRingFrom, BlastRadius * 2f, BlastFlashSeconds);
            field.Sparks.Burst(center, Vector2.right, 24, 280f, Color.white, BlastColor, 180f, 0.34f, 3);
            field.Numbers.Show(center + new Vector2(0f, -22f), BlastText, BlastColor);
            field.Play(UiSound.Shockwave);
            field.Shake(4.5f, 0.24f);
            field.HitStop(0.06f);
            int damage = field.Player.Stats.Scaled(BlastPower);
            IReadOnlyList<IHittable> targets = field.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                IHittable target = targets[i];
                Vector2 offset = target.Hurtbox.center - center;
                if (!target.CanBeHit || offset.sqrMagnitude > BlastRadius * BlastRadius)
                {
                    continue;
                }

                Vector2 push = offset.sqrMagnitude > 0.01f ? offset.normalized : Vector2.right;
                target.TakeHit(new Hit(damage, center, push * BlastPush, 20f, true));
            }

            IsFinished = true;
        }

        private void Refresh()
        {
            bool visible = age >= AppearSeconds || Mathf.FloorToInt(age * BlinkRate) % 2 == 0;
            if (visible != shownVisible)
            {
                shownVisible = visible;
                root.gameObject.SetActive(visible);
            }

            Vector2Int offset = Vector2Int.zero;
            if (hitsLeft == 0)
            {
                offset = new Vector2Int(Random.Range(-1, 2), Random.Range(-1, 2));
            }
            else if (wobbleTime > 0f)
            {
                Vector2 push = wobbleDirection * (WobblePixels * wobbleTime / WobbleSeconds);
                offset = new Vector2Int(Mathf.RoundToInt(push.x), Mathf.RoundToInt(push.y));
            }

            if (offset != shownOffset)
            {
                shownOffset = offset;
                PixelNode.Move(root, home + offset);
            }

            bool selected = selectTime > 0f || (hitsLeft == 0 && Mathf.FloorToInt(age * BlinkRate) % 2 == 0);
            if (selected != shownSelected)
            {
                shownSelected = selected;
                selection.enabled = selected;
                captionBack.enabled = selected;
                caption.SetColor(selected ? selectedText : Color.white);
            }
        }

        private static string IconName(DesktopPropKind kind, bool cracked)
        {
            switch (kind)
            {
                case DesktopPropKind.RecycleBin:
                    return cracked ? PixelIcons.RecycleEmpty : PixelIcons.RecycleFull;
                case DesktopPropKind.Folder:
                    return cracked ? PixelIcons.FolderOpen : PixelIcons.Folder;
                default:
                    return PixelIcons.DriveFloppy;
            }
        }

        private static string Caption(DesktopPropKind kind)
        {
            switch (kind)
            {
                case DesktopPropKind.RecycleBin:
                    return RecycleCaption;
                case DesktopPropKind.Folder:
                    return FolderCaption;
                default:
                    return DiskCaption;
            }
        }

        private static Color Accent(DesktopPropKind kind)
        {
            switch (kind)
            {
                case DesktopPropKind.RecycleBin:
                    return BlastColor;
                case DesktopPropKind.Folder:
                    return FolderColor;
                default:
                    return DiskColor;
            }
        }
    }
}
