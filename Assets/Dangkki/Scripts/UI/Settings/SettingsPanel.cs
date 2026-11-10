using UnityEngine;
using DG.Tweening;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SettingsPanel : MonoBehaviour
{
    [Header("Targets")]
    public GameObject root;
    public CanvasGroup overlay;
    public CanvasGroup window;
    public CanvasGroup[] rows;

    [Header("Motion")]
    public float openDuration = 0.4f;
    public float closeDuration = 0.25f;
    public float windowOffset = 60f;
    public float rowOffset = 40f;
    public float rowStagger = 0.05f;

    public bool openOnStart;
    public bool toggleWithEscape = true;

    public bool IsOpen { get; private set; }

    Sequence sequence;
    RectTransform windowRect;
    Vector2 windowBasePos;
    Vector2[] rowBasePos;

    void Awake()
    {
        windowRect = (RectTransform)window.transform;
        windowBasePos = windowRect.anchoredPosition;
        rowBasePos = new Vector2[rows.Length];
        for (int i = 0; i < rows.Length; i++)
            rowBasePos[i] = ((RectTransform)rows[i].transform).anchoredPosition;
    }

    void Start()
    {
        root.SetActive(false);
        if (openOnStart) Open();
    }

    void Update()
    {
        if (toggleWithEscape && EscapePressed()) Toggle();
    }

    public void Toggle()
    {
        if (IsOpen) Close();
        else Open();
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;
        sequence?.Kill();
        root.SetActive(true);

        overlay.alpha = 0f;
        window.alpha = 0f;
        windowRect.anchoredPosition = windowBasePos + Vector2.down * windowOffset;
        windowRect.localScale = Vector3.one * 0.96f;
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i].alpha = 0f;
            ((RectTransform)rows[i].transform).anchoredPosition = rowBasePos[i] + Vector2.left * rowOffset;
        }

        sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.Join(overlay.DOFade(1f, openDuration * 0.6f));
        sequence.Join(window.DOFade(1f, openDuration * 0.6f));
        sequence.Join(windowRect.DOAnchorPos(windowBasePos, openDuration).SetEase(Ease.OutCubic));
        sequence.Join(windowRect.DOScale(1f, openDuration).SetEase(Ease.OutBack));

        for (int i = 0; i < rows.Length; i++)
        {
            float at = openDuration * 0.4f + rowStagger * i;
            sequence.Insert(at, rows[i].DOFade(1f, 0.25f));
            sequence.Insert(at, ((RectTransform)rows[i].transform).DOAnchorPos(rowBasePos[i], 0.35f).SetEase(Ease.OutCubic));
        }

        window.interactable = true;
        window.blocksRaycasts = true;
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        sequence?.Kill();
        window.interactable = false;

        sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        foreach (var row in rows)
            sequence.Join(row.DOFade(0f, closeDuration * 0.5f));
        sequence.Join(window.DOFade(0f, closeDuration).SetEase(Ease.InQuad));
        sequence.Join(windowRect.DOAnchorPos(windowBasePos + Vector2.down * windowOffset, closeDuration).SetEase(Ease.InCubic));
        sequence.Join(overlay.DOFade(0f, closeDuration));
        sequence.OnComplete(() => root.SetActive(false));
    }

    static bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
