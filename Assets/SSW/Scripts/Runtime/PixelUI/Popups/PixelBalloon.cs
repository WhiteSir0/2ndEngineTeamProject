using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelBalloon : MonoBehaviour, IPointerClickHandler
    {
        private const int Padding = 8;
        private const int IconSize = 16;
        private const int IconGap = 6;
        private const int TitleGap = 3;
        private const int TailX = 12;
        private const int TailWidth = 14;
        private const int TailHeight = 10;
        private const int CloseSize = 9;
        private const int CloseInset = 5;
        private const int BobHeight = 3;
        private const float BobDuration = 0.45f;

        private PixelScreen screen;
        private PixelKit kit;
        private RectTransform root;
        private Vector2Int size;
        private Vector2Int topLeft;
        private PixelTweenHandle bob;
        private bool closed;

        public event Action Clicked;
        public event Action Closed;

        public RectInt Bounds => new RectInt(topLeft, size);

        internal static PixelBalloon Create(PixelScreen screen, PixelKit kit, Vector2Int tip, string title, string text, Sprite icon)
        {
            PixelLabelStyle titleStyle = kit.Text(PixelFontStyle.Bold);
            PixelLabelStyle bodyStyle = kit.Text();
            bool hasTitle = !string.IsNullOrEmpty(title);
            int titleWidth = hasTitle ? PixelText.MeasureWidth(titleStyle.Font, titleStyle.PixelSize, title) : 0;
            int titleLine = PixelText.Metrics(titleStyle.Font, titleStyle.PixelSize).LineHeight;
            int titleBlock = hasTitle ? titleLine + TitleGap : 0;
            int bodyWidth = PixelText.MeasureWidth(bodyStyle.Font, bodyStyle.PixelSize, text);
            int bodyHeight = PixelText.CountLines(text) * PixelText.Metrics(bodyStyle.Font, bodyStyle.PixelSize).LineHeight;
            int iconSpace = icon != null ? IconSize + IconGap : 0;
            int frameWidth = Mathf.Max(TailX + TailWidth + Padding, Padding * 2 + iconSpace + Mathf.Max(titleWidth, bodyWidth) + CloseSize + IconGap);
            int frameHeight = Padding * 2 + titleBlock + bodyHeight;

            RectTransform rect = PixelNode.Create("Balloon", screen.GetLayer(PixelLayer.Popups));
            PixelNode.CreateImage("Frame", rect, new RectInt(0, 0, frameWidth, frameHeight), kit.Sprites.BalloonFrame, Color.white, true);
            Image tail = PixelNode.CreateImage("Tail", rect, new RectInt(TailX, frameHeight - 1, TailWidth, TailHeight), kit.Sprites.BalloonTail, Color.white, true);
            tail.type = Image.Type.Simple;

            int contentX = Padding;
            if (icon != null)
            {
                PixelNode.CreateImage("Icon", rect, new RectInt(Padding, Padding, IconSize, IconSize), icon, Color.white);
                contentX += iconSpace;
            }

            if (hasTitle)
            {
                PixelLabel.Create(rect, new RectInt(contentX, Padding, titleWidth, titleLine), titleStyle, title, false);
            }

            PixelLabel.Create(rect, new RectInt(contentX, Padding + titleBlock, bodyWidth, bodyHeight), bodyStyle, text, false);

            PixelBalloon balloon = rect.gameObject.AddComponent<PixelBalloon>();
            PixelSpriteButton close = PixelSpriteButton.Create("Close", rect, kit.Sprites.BalloonClose, kit.Sprites.BalloonClose);
            PixelNode.Place((RectTransform)close.transform, frameWidth - CloseInset - CloseSize, CloseInset, CloseSize, CloseSize);
            close.Clicked += balloon.Close;

            balloon.screen = screen;
            balloon.kit = kit;
            balloon.root = rect;
            balloon.size = new Vector2Int(frameWidth, frameHeight - 1 + TailHeight);
            balloon.PointAt(tip);
            balloon.StartBob();
            return balloon;
        }

        public void PointAt(Vector2Int tip)
        {
            RectInt desired = new RectInt(tip.x - TailX, tip.y - (size.y - 1), size.x, size.y);
            topLeft = PixelRectMath.ClampInside(desired, screen.Bounds).position;
            PixelNode.Move(root, topLeft);
        }

        public void Close()
        {
            if (closed)
            {
                return;
            }

            closed = true;
            bob.Cancel();
            Closed?.Invoke();
            Destroy(root.gameObject);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (closed)
            {
                return;
            }

            Clicked?.Invoke();
            Close();
        }

        private void StartBob()
        {
            PixelTweenSettings settings = new PixelTweenSettings(BobDuration, PixelEase.InOutSine).WithLoop(PixelTweenLoop.PingPong);
            bob = kit.Tweens.Pixels(0, BobHeight, settings, lift => PixelNode.Move(root, topLeft - new Vector2Int(0, lift)), null, root);
        }
    }
}
