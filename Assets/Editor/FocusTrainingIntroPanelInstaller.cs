using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class FocusTrainingIntroPanelInstaller
{
    private static readonly SceneIntroData[] Scenes =
    {
        new SceneIntroData(
            "Assets/Scenes/InGameScene1.unity",
            "SelectiveAttention",
            "표적 찾기",
            "목표로 제시된 색상과 도형이 모두 같은 버튼을 찾는 게임입니다.\n제한 시간 안에 빠르고 정확하게 선택하세요."),
        new SceneIntroData(
            "Assets/Scenes/InGameScene2.unity",
            "SustainedAttention",
            "집중 유지",
            "1초마다 자극이 바뀝니다.\n빨간색 원이 나타날 때만 누르고, 다른 자극일 때는 기다리세요."),
        new SceneIntroData(
            "Assets/Scenes/InGameScene3.unity",
            "SequenceMemory",
            "순서 기억",
            "불이 들어오는 색상 순서를 기억한 뒤 같은 순서로 누르는 게임입니다.\n라운드가 올라갈수록 순서가 길어집니다.")
    };

    [MenuItem("Focus Training/Install Intro Panels")]
    public static void InstallIntroPanels()
    {
        foreach (SceneIntroData sceneData in Scenes)
        {
            InstallIntroPanel(sceneData);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Focus Training intro panels installed.");
    }

    private static void InstallIntroPanel(SceneIntroData sceneData)
    {
        EditorSceneManager.OpenScene(sceneData.scenePath);

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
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

        RemoveExisting(sceneData.panelName);

        GameObject panelObject = new GameObject(sceneData.panelName, typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(canvas.transform, false);
        RectTransform panel = panelObject.GetComponent<RectTransform>();
        panel.anchorMin = new Vector2(0.08f, 0.18f);
        panel.anchorMax = new Vector2(0.92f, 0.78f);
        panel.offsetMin = Vector2.zero;
        panel.offsetMax = Vector2.zero;
        panelObject.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.97f);

        CreateText("IntroTitle", panelObject.transform, sceneData.title, 48, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.82f), new Vector2(760f, 90f));
        CreateText("IntroBody", panelObject.transform, sceneData.body, 31, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 0.56f), new Vector2(760f, 260f));
        CreateText(sceneData.countdownName, panelObject.transform, string.Empty, 72, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.29f), new Vector2(240f, 110f));
        CreateButton(sceneData.startButtonName, panelObject.transform, "게임 시작", new Vector2(0.5f, 0.14f), new Vector2(300f, 82f), new Color(0.20f, 0.66f, 0.36f));

        panel.SetAsLastSibling();
        EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);
        EditorSceneManager.SaveScene(canvas.gameObject.scene);
    }

    private static void RemoveExisting(string objectName)
    {
        GameObject existing = GameObject.Find(objectName);
        if (existing != null)
        {
            Object.DestroyImmediate(existing);
        }
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, FontStyles style, TextAlignmentOptions alignment, Vector2 anchor, Vector2 sizeDelta)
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

    private static Button CreateButton(string name, Transform parent, string text, Vector2 anchor, Vector2 sizeDelta, Color color)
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

    private readonly struct SceneIntroData
    {
        public readonly string scenePath;
        public readonly string gameId;
        public readonly string title;
        public readonly string body;

        public string panelName => gameId + "IntroPanel";
        public string startButtonName => gameId + "StartButton";
        public string countdownName => gameId + "CountdownText";

        public SceneIntroData(string scenePath, string gameId, string title, string body)
        {
            this.scenePath = scenePath;
            this.gameId = gameId;
            this.title = title;
            this.body = body;
        }
    }
}
