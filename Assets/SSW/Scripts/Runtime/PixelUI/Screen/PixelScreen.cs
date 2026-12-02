using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace SSW.PixelUI
{
    public sealed class PixelScreen : MonoBehaviour
    {
        public const int ReferenceWidth = 640;
        public const int ReferenceHeight = 360;
        public const int PixelsPerUnit = 16;

        private const string UiLayerName = "UI";
        private const float CameraDistance = 10f;

        [SerializeField] private PixelScreenMode mode = PixelScreenMode.UpscaleCamera;
        [SerializeField] private Color clearColor = Color.black;

        private Camera uiCamera;
        private Canvas canvas;
        private CanvasScaler scaler;
        private RectTransform root;
        private RectTransform[] layers;
        private EventSystem eventSystem;
        private InputActionAsset inputActions;
        private InputActionReference[] inputReferences;
        private PixelScreenMetrics metrics;
        private int observedWidth;
        private int observedHeight;

        public event Action<PixelScreenMetrics> MetricsChanged;

        public PixelScreenMode Mode => mode;
        public PixelScreenMetrics Metrics => metrics;
        public Vector2Int VirtualSize => metrics.VirtualSize;
        public RectInt Bounds => metrics.Bounds;
        public int PixelScale => metrics.Scale;
        public Camera UiCamera => uiCamera;
        public Camera EventCamera => mode == PixelScreenMode.UpscaleCamera ? uiCamera : null;
        public Canvas Canvas => canvas;
        public RectTransform Root => root;
        public EventSystem EventSystem => eventSystem;

        public static PixelScreen Create(PixelScreenMode mode, Transform parent = null)
        {
            GameObject host = new GameObject("PixelScreen");
            host.SetActive(false);
            if (parent != null)
            {
                host.transform.SetParent(parent, false);
            }

            PixelScreen screen = host.AddComponent<PixelScreen>();
            screen.mode = mode;
            host.SetActive(true);
            return screen;
        }

        public RectTransform GetLayer(PixelLayer layer)
        {
            return layers[(int)layer];
        }

        public Vector2Int ScreenToVirtual(Vector2 screenPosition)
        {
            return metrics.ScreenToVirtual(screenPosition);
        }

        private void Awake()
        {
            int uiLayer = LayerMask.NameToLayer(UiLayerName);
            BuildCamera();
            BuildCanvas(uiLayer);
            BuildLayers();
            BuildEventSystem();
            ApplyMetrics();
        }

        private void Update()
        {
            if (Screen.width != observedWidth || Screen.height != observedHeight)
            {
                ApplyMetrics();
            }
        }

        private void OnDestroy()
        {
            foreach (InputActionReference reference in inputReferences)
            {
                Destroy(reference);
            }

            Destroy(inputActions);
        }

        private void BuildCamera()
        {
            GameObject cameraObject = new GameObject("PixelCamera");
            cameraObject.transform.SetParent(transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 0f, -CameraDistance);
            uiCamera = cameraObject.AddComponent<Camera>();
            uiCamera.orthographic = true;
            uiCamera.clearFlags = CameraClearFlags.SolidColor;
            uiCamera.backgroundColor = clearColor;
            uiCamera.nearClipPlane = 0.1f;
            uiCamera.farClipPlane = CameraDistance * 4f;
            uiCamera.allowMSAA = false;
            uiCamera.allowHDR = false;
            cameraObject.AddComponent<AudioListener>();

            if (mode != PixelScreenMode.UpscaleCamera)
            {
                return;
            }

            PixelPerfectCamera pixelPerfect = cameraObject.AddComponent<PixelPerfectCamera>();
            pixelPerfect.assetsPPU = PixelsPerUnit;
            pixelPerfect.refResolutionX = ReferenceWidth;
            pixelPerfect.refResolutionY = ReferenceHeight;
            pixelPerfect.cropFrame = PixelPerfectCamera.CropFrame.None;
            pixelPerfect.gridSnapping = PixelPerfectCamera.GridSnapping.UpscaleRenderTexture;
        }

        private void BuildCanvas(int uiLayer)
        {
            GameObject canvasObject = new GameObject("PixelCanvas", typeof(RectTransform));
            canvasObject.layer = uiLayer;
            canvasObject.transform.SetParent(transform, false);
            canvas = canvasObject.AddComponent<Canvas>();

            if (mode == PixelScreenMode.UpscaleCamera)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = uiCamera;
                canvas.planeDistance = CameraDistance * 0.5f;
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }

            canvas.pixelPerfect = false;
            canvas.referencePixelsPerUnit = PixelsPerUnit;
            scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            scaler.referencePixelsPerUnit = PixelsPerUnit;
            scaler.scaleFactor = 1f;
            canvasObject.AddComponent<GraphicRaycaster>();

            root = PixelNode.Create("Root", canvas.transform);
            if (mode == PixelScreenMode.UpscaleCamera)
            {
                PixelNode.Stretch(root, 0, 0, 0, 0);
            }
        }

        private void BuildLayers()
        {
            PixelLayer[] order = (PixelLayer[])Enum.GetValues(typeof(PixelLayer));
            layers = new RectTransform[order.Length];
            foreach (PixelLayer layer in order)
            {
                RectTransform rect = PixelNode.Create(layer.ToString(), root);
                PixelNode.Stretch(rect, 0, 0, 0, 0);
                layers[(int)layer] = rect;
            }

            Canvas cursorCanvas = GetLayer(PixelLayer.Cursor).gameObject.AddComponent<Canvas>();
            cursorCanvas.overrideSorting = false;
            cursorCanvas.referencePixelsPerUnit = PixelsPerUnit;
        }

        private void BuildEventSystem()
        {
            GameObject eventObject = new GameObject("PixelEventSystem");
            eventObject.SetActive(false);
            eventObject.transform.SetParent(transform, false);
            eventSystem = eventObject.AddComponent<EventSystem>();
            eventSystem.sendNavigationEvents = false;
            InputSystemUIInputModule module = eventObject.AddComponent<InputSystemUIInputModule>();
            inputActions = PixelUiInputActions.Create();
            inputReferences = PixelUiInputActions.Assign(module, inputActions);
            eventObject.SetActive(true);
        }

        private void ApplyMetrics()
        {
            observedWidth = Screen.width;
            observedHeight = Screen.height;
            PixelScreenMetrics next = PixelScreenMetrics.Compute(observedWidth, observedHeight, ReferenceWidth, ReferenceHeight);
            scaler.scaleFactor = next.Scale;
            canvas.scaleFactor = next.Scale;

            if (mode == PixelScreenMode.OverlayFallback)
            {
                PixelNode.PlaceBottomLeft(root, 0, 0, next.VirtualSize.x, next.VirtualSize.y);
                root.anchoredPosition = new Vector2((float)next.Offset.x / next.Scale, (float)next.Offset.y / next.Scale);
            }

            if (next.Equals(metrics))
            {
                return;
            }

            metrics = next;
            MetricsChanged?.Invoke(next);
        }
    }
}
