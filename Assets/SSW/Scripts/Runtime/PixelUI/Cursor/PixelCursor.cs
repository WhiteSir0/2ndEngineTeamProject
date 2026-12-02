using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelCursor : MonoBehaviour
    {
        private const float FrameDuration = 0.1f;
        private const float PivotTolerance = 0.01f;

        private readonly CursorShapeStack shapes = new CursorShapeStack();
        private readonly Sprite[] singleFrame = new Sprite[1];

        private PixelScreen screen;
        private PixelCursorSprites sprites;
        private RectTransform pointer;
        private Image image;
        private IReadOnlyList<Sprite> frames;
        private PixelCursorShape shownShape;
        private bool hasShape;
        private int frameIndex;
        private float frameTimer;
        private Vector2Int position = new Vector2Int(int.MinValue, int.MinValue);
        private Vector2Int hotspot;

        public Vector2Int Position => position;
        public PixelCursorShape Shape => shapes.Current;

        internal static PixelCursor Create(PixelScreen screen, PixelTheme theme)
        {
            RectTransform rect = PixelNode.CreateInactive("PixelCursor", screen.GetLayer(PixelLayer.Cursor));
            Image image = PixelNode.AddImage(rect, theme.Cursors.Arrow, Color.white);
            PixelCursor cursor = rect.gameObject.AddComponent<PixelCursor>();
            cursor.screen = screen;
            cursor.sprites = theme.Cursors;
            cursor.pointer = rect;
            cursor.image = image;
            cursor.Refresh();
            rect.gameObject.SetActive(true);
            return cursor;
        }

        public PixelCursorRequest Push(PixelCursorShape shape)
        {
            int token = shapes.Push(shape);
            Refresh();
            return new PixelCursorRequest(this, token);
        }

        public void EnterHover(object owner, PixelCursorShape shape)
        {
            shapes.EnterHover(owner, shape);
            Refresh();
        }

        public void ExitHover(object owner)
        {
            if (shapes.ExitHover(owner))
            {
                Refresh();
            }
        }

        internal void Release(int token)
        {
            if (shapes.Release(token))
            {
                Refresh();
            }
        }

        private void OnEnable()
        {
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.visible = true;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && isActiveAndEnabled)
            {
                Cursor.visible = false;
            }
        }

        private void LateUpdate()
        {
            Pointer device = Pointer.current;
            if (device != null)
            {
                Track(device.position.ReadValue());
            }

            Animate(Time.unscaledDeltaTime);
        }

        private void Track(Vector2 screenPosition)
        {
            Vector2Int size = screen.VirtualSize;
            Vector2Int target = screen.ScreenToVirtual(screenPosition);
            target.x = Mathf.Clamp(target.x, 0, size.x - 1);
            target.y = Mathf.Clamp(target.y, 0, size.y - 1);
            if (target == position)
            {
                return;
            }

            position = target;
            PlaceImage();
        }

        private void Refresh()
        {
            PixelCursorShape next = shapes.Current;
            if (hasShape && next == shownShape)
            {
                return;
            }

            hasShape = true;
            shownShape = next;
            frames = FramesFor(next);
            frameIndex = 0;
            frameTimer = 0f;
            Sprite first = frames[0];
            image.sprite = first;
            image.enabled = first != null;
            if (first == null)
            {
                return;
            }

            Vector2Int nativeSize = PixelNode.NativeSize(first);
            pointer.sizeDelta = nativeSize;
            hotspot = new Vector2Int(
                Mathf.Clamp(Mathf.FloorToInt(first.pivot.x + PivotTolerance), 0, nativeSize.x - 1),
                Mathf.Clamp(Mathf.FloorToInt(nativeSize.y - first.pivot.y + PivotTolerance), 0, nativeSize.y - 1));
            PlaceImage();
        }

        private void PlaceImage()
        {
            pointer.anchoredPosition = new Vector2(position.x - hotspot.x, -(position.y - hotspot.y));
        }

        private void Animate(float deltaTime)
        {
            if (frames.Count < 2)
            {
                return;
            }

            frameTimer += deltaTime;
            if (frameTimer < FrameDuration)
            {
                return;
            }

            frameTimer %= FrameDuration;
            frameIndex = (frameIndex + 1) % frames.Count;
            image.sprite = frames[frameIndex];
        }

        private IReadOnlyList<Sprite> FramesFor(PixelCursorShape shape)
        {
            switch (shape)
            {
                case PixelCursorShape.Busy when sprites.Busy.Count > 0:
                    return sprites.Busy;
                case PixelCursorShape.Working when sprites.Working.Count > 0:
                    return sprites.Working;
                case PixelCursorShape.Hand:
                    return Single(sprites.Hand);
                case PixelCursorShape.Text:
                    return Single(sprites.Text);
                case PixelCursorShape.Move:
                    return Single(sprites.Move);
                default:
                    return Single(sprites.Arrow);
            }
        }

        private IReadOnlyList<Sprite> Single(Sprite sprite)
        {
            singleFrame[0] = sprite;
            return singleFrame;
        }
    }
}
