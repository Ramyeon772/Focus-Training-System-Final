using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FocusTrainingRecordView : MonoBehaviour
{
    private Canvas canvas;
    private RectTransform root;
    private TextMeshProUGUI listText;

    private void Start()
    {
        BuildUi();
        Refresh();
    }

    private void BuildUi()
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

        GameObject rootObject = new GameObject("RecordViewRoot", typeof(RectTransform), typeof(Image));
        rootObject.transform.SetParent(canvas.transform, false);
        root = rootObject.GetComponent<RectTransform>();
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;
        rootObject.GetComponent<Image>().color = new Color(0.96f, 0.97f, 0.92f, 0.96f);

        CreateText("Title", root, "기록 확인", 52, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.91f), new Vector2(900f, 90f));
        CreateText("Guide", root, "최근 플레이 기록을 날짜순으로 확인합니다.", 28, FontStyles.Normal, TextAlignmentOptions.Center, new Vector2(0.5f, 0.84f), new Vector2(900f, 60f));

        listText = CreateText("RecordList", root, string.Empty, 25, FontStyles.Normal, TextAlignmentOptions.TopLeft, new Vector2(0.5f, 0.52f), new Vector2(880f, 860f));

        Button back = CreateButton("Back", root, "선택 화면", new Vector2(0.28f, 0.07f), new Vector2(270f, 78f), new Color(0.23f, 0.24f, 0.26f));
        back.onClick.AddListener(() => SceneManager.LoadScene("SelectScene"));

        Button clear = CreateButton("Clear", root, "기록 삭제", new Vector2(0.72f, 0.07f), new Vector2(270f, 78f), new Color(0.83f, 0.24f, 0.24f));
        clear.onClick.AddListener(() =>
        {
            FocusTrainingResults.Clear();
            Refresh();
        });
    }

    private void Refresh()
    {
        List<FocusTrainingResultRecord> records = FocusTrainingResults.Load()
            .OrderByDescending(record => record.playedAt)
            .Take(12)
            .ToList();

        if (records.Count == 0)
        {
            listText.text = "아직 저장된 기록이 없습니다.\n미니게임을 플레이하면 이곳에 결과가 표시됩니다.";
            return;
        }

        List<string> lines = new List<string>();
        foreach (FocusTrainingResultRecord record in records)
        {
            string reaction = record.averageReactionTime > 0f ? $" / 반응 {record.averageReactionTime:0.00}초" : string.Empty;
            string level = record.successLevel > 0 ? $" / 단계 {record.successLevel}" : string.Empty;
            lines.Add($"{record.playedAt}   {record.gameName}\n점수 {record.score} / 정확도 {Mathf.RoundToInt(record.accuracy * 100f)}%{reaction}{level}");
        }

        listText.text = string.Join("\n\n", lines);
    }

    private TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, FontStyles style, TextAlignmentOptions alignment, Vector2 anchor, Vector2 sizeDelta)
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

    private Button CreateButton(string name, Transform parent, string text, Vector2 anchor, Vector2 sizeDelta, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = sizeDelta;

        obj.GetComponent<Image>().color = color;
        Button button = obj.GetComponent<Button>();
        TextMeshProUGUI label = CreateText("Label", obj.transform, text, 30, FontStyles.Bold, TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), sizeDelta - new Vector2(20f, 16f));
        label.color = Color.white;
        return button;
    }
}
