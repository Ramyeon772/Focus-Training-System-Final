using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public abstract class FocusMiniGameBase : MonoBehaviour
{
    protected readonly Color Blue = new Color(0.20f, 0.48f, 0.90f);
    protected readonly Color Green = new Color(0.20f, 0.66f, 0.36f);
    protected readonly Color Red = new Color(0.90f, 0.25f, 0.22f);
    protected readonly Color Yellow = new Color(0.95f, 0.72f, 0.20f);

    protected Canvas canvas;
    protected RectTransform root;
    protected TextMeshProUGUI titleText;
    protected TextMeshProUGUI statusText;
    protected TextMeshProUGUI helperText;
    protected bool isPlaying;
    [SerializeField] private float introDelay = 0.3f;

    protected abstract string GameTitle { get; }
    protected abstract string GameId { get; }
    protected abstract string GameDescription { get; }

    protected virtual void Start()
    {
        BuildBaseUi();
        StartCoroutine(ShowIntroAfterSceneFade());
    }

    private IEnumerator ShowIntroAfterSceneFade()
    {
        if (introDelay > 0f)
        {
            yield return new WaitForSeconds(introDelay);
        }

        BuildIntroPanel();
    }

    protected abstract void StartGame();

    private void BuildIntroPanel()
    {
        GameObject panelObject = GameObject.Find(GameId + "IntroPanel") ?? GameObject.Find("GameIntroPanel");
        GameObject startObject = GameObject.Find(GameId + "StartButton") ?? GameObject.Find("GameStartButton");
        GameObject countdownObject = GameObject.Find(GameId + "CountdownText") ?? GameObject.Find("CountdownText");

        RectTransform introPanel;
        Button startButton;
        TextMeshProUGUI countdownText;

        if (panelObject != null && startObject != null)
        {
            introPanel = panelObject.GetComponent<RectTransform>();
            startButton = startObject.GetComponent<Button>();
            countdownText = countdownObject != null ? countdownObject.GetComponent<TextMeshProUGUI>() : null;
        }
        else
        {
            introPanel = CreateDefaultIntroPanel(out startButton, out countdownText);
        }

        introPanel.gameObject.SetActive(true);
        if (countdownText != null)
        {
            countdownText.text = string.Empty;
        }

        startButton.onClick.RemoveListener(BeginCountdown);
        startButton.onClick.AddListener(BeginCountdown);
    }

    private RectTransform CreateDefaultIntroPanel(out Button startButton, out TextMeshProUGUI countdownText)
    {
        GameObject panelObject = new GameObject(GameId + "IntroPanel", typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(root, false);
        RectTransform panel = panelObject.GetComponent<RectTransform>();
        panel.anchorMin = new Vector2(0.08f, 0.18f);
        panel.anchorMax = new Vector2(0.92f, 0.78f);
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;
        panelObject.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.97f);

        CreateText("IntroTitle", panelObject.transform, GameTitle, 48, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.82f), new Vector2(760f, 80f));
        CreateText("IntroBody", panelObject.transform, GameDescription, 31, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 0.56f), new Vector2(760f, 260f));
        countdownText = CreateText("CountdownText", panelObject.transform, string.Empty, 72, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.29f), new Vector2(240f, 110f));
        startButton = CreateButton("GameStartButton", panelObject.transform, "게임 시작", new Vector2(0.5f, 0.14f), new Vector2(300f, 82f), Green);

        return panel;
    }

    private void BeginCountdown()
    {
        StartCoroutine(StartCountdown());
    }

    private IEnumerator StartCountdown()
    {
        GameObject panelObject = GameObject.Find(GameId + "IntroPanel") ?? GameObject.Find("GameIntroPanel");
        GameObject startObject = GameObject.Find(GameId + "StartButton") ?? GameObject.Find("GameStartButton");
        GameObject countdownObject = GameObject.Find(GameId + "CountdownText") ?? GameObject.Find("CountdownText");
        Button startButton = startObject != null ? startObject.GetComponent<Button>() : null;
        TextMeshProUGUI countdownText = countdownObject != null ? countdownObject.GetComponent<TextMeshProUGUI>() : null;

        if (startButton != null)
        {
            startButton.interactable = false;
        }

        for (int count = 3; count > 0; count--)
        {
            if (countdownText != null)
            {
                countdownText.text = count.ToString();
            }

            yield return new WaitForSeconds(1f);
        }

        if (countdownText != null)
        {
            countdownText.text = "시작!";
        }

        yield return new WaitForSeconds(0.35f);

        if (panelObject != null)
        {
            panelObject.SetActive(false);
        }

        StartGame();
    }

    protected void BuildBaseUi()
    {
        canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        GameObject rootObject = new GameObject(GameId + "Root", typeof(RectTransform), typeof(Image));
        rootObject.transform.SetParent(canvas.transform, false);
        root = rootObject.GetComponent<RectTransform>();
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;
        root.SetAsFirstSibling();
        Image background = rootObject.GetComponent<Image>();
        background.color = new Color(0.96f, 0.97f, 0.92f, 0.96f);

        titleText = CreateText("Title", root, GameTitle, 52, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.91f), new Vector2(900f, 90f));
        statusText = CreateText("Status", root, string.Empty, 30, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.84f), new Vector2(950f, 70f));
        helperText = CreateText("Helper", root, string.Empty, 27, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 0.78f), new Vector2(950f, 95f));

        Button backButton = CreateButton("BackToSelect", root, "선택 화면", new Vector2(0.16f, 0.06f), new Vector2(260f, 80f), new Color(0.23f, 0.24f, 0.26f));
        backButton.onClick.AddListener(() => SceneManager.LoadScene("SelectScene"));
    }

    protected TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, FontStyles style, TextAlignmentOptions alignment, Vector2 anchor, Vector2 sizeDelta)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = sizeDelta;

        TextMeshProUGUI label = obj.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.fontStyle = style;
        label.alignment = alignment;
        label.color = new Color(0.12f, 0.13f, 0.15f);
        label.textWrappingMode = TextWrappingModes.Normal;
        return label;
    }

    protected Button CreateButton(string name, Transform parent, string text, Vector2 anchor, Vector2 sizeDelta, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = sizeDelta;

        Image image = obj.GetComponent<Image>();
        image.color = color;

        Button button = obj.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = Color.Lerp(color, Color.white, 0.18f);
        colors.pressedColor = Color.Lerp(color, Color.black, 0.18f);
        button.colors = colors;

        TextMeshProUGUI label = CreateText("Label", obj.transform, text, 30, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), sizeDelta - new Vector2(20f, 16f));
        label.color = Color.white;
        return button;
    }

    protected void ShowResult(string summary, FocusTrainingResultRecord record)
    {
        if (!isPlaying)
        {
            return;
        }

        isPlaying = false;
        FocusTrainingResults.Save(record);

        GameObject resultPanel = new GameObject("ResultPanel", typeof(RectTransform), typeof(Image));
        resultPanel.transform.SetParent(root, false);
        RectTransform rect = resultPanel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.08f, 0.18f);
        rect.anchorMax = new Vector2(0.92f, 0.70f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        resultPanel.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.96f);

        CreateText("ResultTitle", resultPanel.transform, "결과", 46, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.82f), new Vector2(760f, 80f));
        CreateText("ResultBody", resultPanel.transform, summary, 34, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 0.55f), new Vector2(760f, 260f));

        Button retry = CreateButton("Retry", resultPanel.transform, "다시 하기", new Vector2(0.33f, 0.18f), new Vector2(260f, 76f), Blue);
        retry.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().name));

        Button records = CreateButton("Records", resultPanel.transform, "기록 보기", new Vector2(0.67f, 0.18f), new Vector2(260f, 76f), Green);
        records.onClick.AddListener(() => SceneManager.LoadScene("RankingScene"));
    }

    protected string Percent(float value)
    {
        return Mathf.RoundToInt(value * 100f) + "%";
    }

    protected T Pick<T>(IList<T> items)
    {
        return items[UnityEngine.Random.Range(0, items.Count)];
    }
}
