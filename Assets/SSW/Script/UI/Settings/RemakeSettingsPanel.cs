using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class RemakeSettingsPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup root;
    [SerializeField] private RectTransform window;
    [SerializeField] private CanvasGroup windowGroup;
    [SerializeField] private CanvasGroup[] rows;
    [SerializeField] private BannerLineAnimator banner;
    [SerializeField] private RemakeSettingsControls controls;
    [SerializeField] private bool openOnStart = true;
    private Sequence transition;
    private Vector2[] rowPositions;
    private float previousTimeScale;
    public event System.Action Opened;
    public event System.Action Closed;
    public bool IsOpen { get; private set; }

    private void Awake()
    {
        controls.CloseRequested += Close;
        rowPositions = new Vector2[rows.Length];
        for (int i = 0; i < rows.Length; i++)
            rowPositions[i] = ((RectTransform)rows[i].transform).anchoredPosition;
    }

    private void Start()
    {
        root.alpha = 0f;
        root.interactable = false;
        root.blocksRaycasts = false;
        if (openOnStart)
            Open();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (IsOpen)
                Close();
            else
                Open();
        }
    }

    public void Open()
    {
        if (IsOpen)
            return;
        transition?.Kill();
        controls.Load();
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        IsOpen = true;
        banner.enabled = true;
        root.interactable = true;
        root.blocksRaycasts = true;
        root.alpha = 0f;
        windowGroup.alpha = 0f;
        window.anchoredPosition = new Vector2(0f, -60f);
        window.localScale = Vector3.one * 0.96f;
        transition = DOTween.Sequence().SetUpdate(true);
        transition.Join(root.DOFade(1f, 0.24f));
        transition.Join(windowGroup.DOFade(1f, 0.24f));
        transition.Join(window.DOAnchorPos(Vector2.zero, 0.4f).SetEase(Ease.OutCubic));
        transition.Join(window.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        for (int i = 0; i < rows.Length; i++)
        {
            RectTransform rect = (RectTransform)rows[i].transform;
            rows[i].alpha = 0f;
            rect.anchoredPosition = rowPositions[i] + Vector2.left * 40f;
            float delay = 0.16f + i * 0.05f;
            transition.Insert(delay, rows[i].DOFade(1f, 0.25f));
            transition.Insert(delay, rect.DOAnchorPos(rowPositions[i], 0.35f).SetEase(Ease.OutCubic));
        }
        Opened?.Invoke();
    }

    public void Close()
    {
        if (!IsOpen)
            return;
        transition?.Kill();
        controls.Discard();
        banner.enabled = false;
        IsOpen = false;
        root.interactable = false;
        root.blocksRaycasts = false;
        Time.timeScale = previousTimeScale;
        transition = DOTween.Sequence().SetUpdate(true);
        foreach (CanvasGroup row in rows)
            transition.Join(row.DOFade(0f, 0.125f));
        transition.Join(root.DOFade(0f, 0.25f));
        transition.Join(windowGroup.DOFade(0f, 0.25f).SetEase(Ease.InQuad));
        transition.Join(window.DOAnchorPos(new Vector2(0f, -60f), 0.25f).SetEase(Ease.InCubic));
        transition.OnComplete(() => Closed?.Invoke());
    }

    private void OnDestroy()
    {
        controls.CloseRequested -= Close;
    }

    private void OnDisable()
    {
        transition?.Kill();
        banner.enabled = false;
        if (IsOpen)
        {
            controls.Discard();
            Time.timeScale = previousTimeScale;
            IsOpen = false;
        }
    }
}
