using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(100)]
public sealed class BossHealthBar : MonoBehaviour
{
    private const string HiddenClass = "boss-hidden";
    private const float IntroDuration = 1.8f;

    [SerializeField] private string bossName = "ADMINISTRATOR";
    [SerializeField, Min(1)] private int maximumHealth = 1000;

    private UIDocument document;
    private InputAction showAction;
    private VisualElement encounter;
    private VisualElement hud;
    private VisualElement intro;
    private VisualElement alert;
    private VisualElement dim;
    private VisualElement healthFill;
    private VisualElement damageFill;
    private Label nameLabel;
    private Label introName;
    private Label healthValue;
    private int currentHealth;
    private int shownHealth;
    private float elapsed;
    private float displayedRatio;
    private float damageRatio;
    private float damageDelay;
    private bool visible;

    private void Awake()
    {
        document = GetComponent<UIDocument>();
        showAction = new InputAction("ShowBoss", InputActionType.Button, "<Keyboard>/1");
        showAction.AddBinding("<Keyboard>/numpad1");
    }

    private void OnEnable()
    {
        VisualElement root = document.rootVisualElement;
        root.Q("bossMount").pickingMode = PickingMode.Ignore;
        encounter = root.Q("bossEncounter");
        hud = root.Q("bossHud");
        intro = root.Q("bossIntro");
        alert = root.Q("bossAlert");
        dim = root.Q("bossDim");
        healthFill = root.Q("bossHealthFill");
        damageFill = root.Q("bossDamageFill");
        nameLabel = root.Q<Label>("bossName");
        introName = root.Q<Label>("bossIntroName");
        healthValue = root.Q<Label>("bossHealthValue");
        AddMarks(root.Q("bossGaugeMarks"), "boss-gauge-mark", 20);
        AddMarks(root.Q("bossWarningMarks"), "boss-warning-mark", 18);
        Hide();
        showAction.Enable();
    }

    private void OnDisable()
    {
        showAction.Disable();
        Hide();
    }

    private void OnDestroy()
    {
        showAction.Dispose();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f)
            return;

        if (showAction.WasPressedThisFrame())
            Show();

        if (!visible)
            return;

        float deltaTime = Time.unscaledDeltaTime;

        if (elapsed < IntroDuration)
        {
            elapsed += deltaTime;
            AnimateIntro();
        }
        else
        {
            float target = (float)currentHealth / maximumHealth;

            if (displayedRatio == target && damageRatio == target)
                return;

            displayedRatio = Mathf.MoveTowards(displayedRatio, target, deltaTime * 2f);
            damageDelay -= deltaTime;

            if (damageDelay <= 0f || damageRatio < displayedRatio)
                damageRatio = Mathf.MoveTowards(damageRatio, displayedRatio, deltaTime * 0.5f);
        }

        DrawHealth();
    }

    public void Show()
    {
        visible = true;
        elapsed = 0f;
        displayedRatio = 0f;
        damageRatio = 0f;
        damageDelay = 0f;
        currentHealth = maximumHealth;
        shownHealth = -1;
        nameLabel.text = bossName;
        introName.text = bossName;
        encounter.RemoveFromClassList(HiddenClass);
        intro.RemoveFromClassList(HiddenClass);
        dim.RemoveFromClassList(HiddenClass);
        AnimateIntro();
        DrawHealth();
    }

    public void Hide()
    {
        visible = false;
        encounter.AddToClassList(HiddenClass);
    }

    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maximumHealth);
        damageDelay = 0.3f;
    }

    private void AnimateIntro()
    {
        float open = Mathf.Clamp01(elapsed / 0.18f);
        float close = Mathf.Clamp01((elapsed - 0.75f) / 0.3f);
        alert.style.opacity = open * (1f - close);
        alert.style.scale = new Scale(Vector3.one * Mathf.Lerp(0.94f, 1f, EaseOut(open)));
        dim.style.opacity = 1f - Mathf.Clamp01((elapsed - 0.65f) / 0.55f);

        float enter = Mathf.Clamp01((elapsed - 0.55f) / 0.55f);
        hud.style.opacity = enter;
        hud.style.translate = new Translate(0f, Mathf.Lerp(-150f, 0f, EaseOut(enter)));
        float fill = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((elapsed - 0.95f) / 0.85f));
        displayedRatio = fill * currentHealth / maximumHealth;
        damageRatio = displayedRatio;

        if (elapsed >= 1.2f)
        {
            intro.AddToClassList(HiddenClass);
            dim.AddToClassList(HiddenClass);
        }
    }

    private void DrawHealth()
    {
        healthFill.style.width = Length.Percent(displayedRatio * 100f);
        damageFill.style.width = Length.Percent(damageRatio * 100f);
        int value = Mathf.RoundToInt(displayedRatio * maximumHealth);

        if (shownHealth == value)
            return;

        shownHealth = value;
        healthValue.text = value + " / " + maximumHealth;
    }

    private static void AddMarks(VisualElement parent, string className, int count)
    {
        parent.Clear();

        for (int i = 0; i < count; i++)
        {
            VisualElement mark = new VisualElement { pickingMode = PickingMode.Ignore };
            mark.AddToClassList(className);
            parent.Add(mark);
        }
    }

    private static float EaseOut(float value)
    {
        return 1f - Mathf.Pow(1f - value, 3f);
    }
}
