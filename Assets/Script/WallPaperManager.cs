using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(100)]
public sealed class WallPaperManager : MonoBehaviour
{
    [SerializeField] private Material crtMaterial;

    private UIDocument document;
    private Image wallpaper;
    private Texture2D wallpaperTexture;
    private RenderTexture displayTexture;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
    }

    private void OnEnable()
    {
        wallpaper = document.rootVisualElement.Q<Image>("wallpaper");
        RefreshWallpaper();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (hasFocus && isActiveAndEnabled)
            RefreshWallpaper();
    }

    private void OnDisable()
    {
        wallpaper.image = null;
        ReleaseTexture();
    }

    private void RefreshWallpaper()
    {
        byte[] imageData = DesktopWallpaper.ReadImage();
        ReleaseTexture();

        wallpaperTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
        {
            name = "DesktopWallpaper",
            hideFlags = HideFlags.DontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        ImageConversion.LoadImage(wallpaperTexture, imageData, true);
        displayTexture = new RenderTexture(wallpaperTexture.width, wallpaperTexture.height, 0)
        {
            name = "DesktopWallpaperCRT",
            hideFlags = HideFlags.DontSave,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        RenderTexture previous = RenderTexture.active;
        Graphics.Blit(wallpaperTexture, displayTexture, crtMaterial);
        RenderTexture.active = previous;
        wallpaper.image = displayTexture;
    }

    private void ReleaseTexture()
    {
        if (displayTexture != null)
        {
            displayTexture.Release();
            Destroy(displayTexture);
        }

        if (wallpaperTexture != null)
            Destroy(wallpaperTexture);

        displayTexture = null;
        wallpaperTexture = null;
    }
}
