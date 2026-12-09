using UnityEngine;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class CrtOverlay : MonoBehaviour
    {
        public const int SortingOrder = 30000;

        private const int ScanlinePixelScaleDivisor = 3;
        private const float FlickerInterval = 0.05f;
        private const float FlickerAmount = 0.04f;

        private PixelScreen screen;
        private Canvas canvas;
        private CanvasGroup group;
        private float timer;

        public bool IsVisible => canvas.enabled;

        internal static CrtOverlay Create(PixelScreen screen, PixelTheme theme)
        {
            GameObject host = new GameObject("CrtOverlay", typeof(RectTransform));
            host.SetActive(false);
            host.layer = screen.Canvas.gameObject.layer;
            host.transform.SetParent(screen.transform, false);

            Canvas overlay = host.AddComponent<Canvas>();
            overlay.renderMode = RenderMode.ScreenSpaceOverlay;
            overlay.sortingOrder = SortingOrder;
            overlay.pixelPerfect = false;
            overlay.referencePixelsPerUnit = PixelScreen.PixelsPerUnit;
            CanvasGroup canvasGroup = host.AddComponent<CanvasGroup>();
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;

            RectTransform scanlines = PixelNode.Create("Scanlines", host.transform);
            PixelNode.Stretch(scanlines, 0, 0, 0, 0);
            PixelNode.AddTiledImage(scanlines, theme.Brand.CrtScanline, Color.white);
            Image vignette = PixelNode.CreateStretchedImage("Vignette", host.transform, theme.Brand.CrtVignette, Color.white);
            vignette.type = Image.Type.Simple;

            CrtOverlay crt = host.AddComponent<CrtOverlay>();
            crt.screen = screen;
            crt.canvas = overlay;
            crt.group = canvasGroup;
            screen.MetricsChanged += crt.ApplyMetrics;
            crt.ApplyMetrics(screen.Metrics);
            host.SetActive(true);
            return crt;
        }

        public void SetVisible(bool visible)
        {
            canvas.enabled = visible;
            enabled = visible;
        }

        private void Update()
        {
            timer -= Time.unscaledDeltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer += FlickerInterval;
            group.alpha = 1f - Random.value * FlickerAmount;
        }

        private void OnDestroy()
        {
            if (screen != null)
            {
                screen.MetricsChanged -= ApplyMetrics;
            }
        }

        private void ApplyMetrics(PixelScreenMetrics metrics)
        {
            canvas.scaleFactor = Mathf.Max(1, metrics.Scale / ScanlinePixelScaleDivisor);
        }
    }
}
