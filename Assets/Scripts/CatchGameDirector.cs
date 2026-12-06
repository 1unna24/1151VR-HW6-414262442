using UnityEngine;
using UnityEngine.UI;

public sealed class CatchGameDirector : MonoBehaviour
{
    [SerializeField] private Text scoreText;
    [SerializeField] private Text timerText;
    [SerializeField] private Text messageText;
    [SerializeField] private float gameLength = 60f;

    private float timeLeft;
    private int score;
    private int consecutiveDonuts;
    private bool comboActive;
    private bool playing;

    private void Start()
    {
        EnsureHudLabels();
        timeLeft = gameLength;
        playing = true;
        UpdateLabels();
    }

    private void Update()
    {
        if (!playing) return;
        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        if (timeLeft <= 0f)
        {
            playing = false;
            var spawner = FindAnyObjectByType<CandySpawner>();
            if (spawner != null) spawner.enabled = false;
            if (messageText != null) messageText.text = "時間到！  最終分數 " + score;
        }
        UpdateLabels();
    }

    public void RegisterCatch(string itemTag)
    {
        if (!playing) return;
        if (itemTag == "Donut")
        {
            if (comboActive)
            {
                score += 2;
            }
            else
            {
                score += 1;
                consecutiveDonuts++;
                if (consecutiveDonuts >= 3) comboActive = true;
            }
        }
        else if (itemTag == "Bomb")
        {
            score -= 1;
            ResetCombo();
        }
        UpdateLabels();
    }

    public void RegisterMiss(string itemTag)
    {
        if (!playing) return;
        if (itemTag == "Donut")
        {
            ResetCombo();
            UpdateLabels();
        }
    }

    private void ResetCombo()
    {
        consecutiveDonuts = 0;
        comboActive = false;
    }

    public bool IsPlaying => playing;

    private void UpdateLabels()
    {
        if (scoreText != null) scoreText.text = "Score  " + score + (comboActive ? "  COMBO!" : "");
        if (timerText != null) timerText.text = "Time  " + Mathf.CeilToInt(timeLeft);
    }

    private void EnsureHudLabels()
    {
        var hud = GameObject.Find("HUD");
        if (hud == null)
        {
            hud = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = hud.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var hudScaler = hud.GetComponent<CanvasScaler>();
            hudScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            hudScaler.referenceResolution = new Vector2(1920, 1080);
        }
        hud.SetActive(true);
        hud.transform.localScale = Vector3.one;
        var hudCanvas = hud.GetComponent<Canvas>();
        if (hudCanvas != null)
        {
            hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            hudCanvas.overrideSorting = true;
            hudCanvas.sortingOrder = 100;
            hudCanvas.enabled = true;
        }
        var scaler = hud.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }

        if (scoreText == null) scoreText = FindOrCreateLabel(hud.transform, "ScoreLabel", "Score  0", false);
        if (timerText == null) timerText = FindOrCreateLabel(hud.transform, "TimerLabel", "Time  60", true);
        ConfigureLabel(scoreText, "ScoreLabel", false);
        ConfigureLabel(timerText, "TimerLabel", true);
    }

    private static Text FindOrCreateLabel(Transform parent, string objectName, string initialText, bool rightAligned)
    {
        var existing = parent.Find(objectName);
        if (existing != null)
        {
            var existingText = existing.GetComponent<Text>();
            if (existingText != null) return existingText;
        }

        var label = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        label.transform.SetParent(parent, false);
        var rect = label.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rightAligned ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        rect.pivot = rightAligned ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        rect.anchoredPosition = rightAligned ? new Vector2(-24f, -24f) : new Vector2(24f, -24f);
        rect.sizeDelta = new Vector2(360f, 80f);

        var text = label.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 54;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = rightAligned ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.text = initialText;
        var outline = label.AddComponent<Outline>();
        outline.effectColor = new Color(0.13f, 0.05f, 0.18f, 0.95f);
        outline.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    private static void ConfigureLabel(Text text, string objectName, bool rightAligned)
    {
        if (text == null) return;
        text.gameObject.SetActive(true);
        text.enabled = true;
        text.color = Color.white;
        text.fontSize = 54;
        text.fontStyle = FontStyle.Bold;
        text.alignment = rightAligned ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        var rect = text.rectTransform;
        rect.anchorMin = rect.anchorMax = rightAligned ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        rect.pivot = rightAligned ? new Vector2(1f, 1f) : new Vector2(0f, 1f);
        rect.anchoredPosition = rightAligned ? new Vector2(-32f, -28f) : new Vector2(32f, -28f);
        rect.sizeDelta = new Vector2(420f, 90f);
        var outline = text.GetComponent<Outline>();
        if (outline == null) outline = text.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(0.08f, 0.04f, 0.12f, 1f);
        outline.effectDistance = new Vector2(3f, -3f);
    }
}



