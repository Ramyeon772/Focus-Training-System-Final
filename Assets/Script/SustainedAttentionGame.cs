using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SustainedAttentionGame : FocusMiniGameBase
{
    private struct Stimulus
    {
        public string shape;
        public Color color;
        public string colorName;
        public bool isTarget;
    }

    private readonly string[] shapes = { "원", "삼각형", "사각형", "별" };
    private readonly List<(string name, Color color)> colors = new List<(string, Color)>();
    private Button stimulusButton;
    private float remainingTime = 60f;
    private float shownAt;
    private bool currentTarget;
    private bool clickedCurrent;
    private int targetCount;
    private int hits;
    private int misses;
    private int falseAlarms;
    private float reactionTotal;

    protected override string GameTitle => "집중 유지";
    protected override string GameId => "SustainedAttention";
    protected override string GameDescription => "1초마다 자극이 바뀝니다.\n빨간색 원이 나타날 때만 누르고, 다른 자극이 나올 때는 기다리세요.";

    protected override void StartGame()
    {
        colors.Add(("빨간색", Red));
        colors.Add(("파란색", Blue));
        colors.Add(("초록색", Green));
        colors.Add(("노란색", Yellow));

        helperText.text = "빨간색 원이 나타날 때만 누르세요. 다른 자극은 기다리세요.";
        stimulusButton = CreateButton("Stimulus", root, "준비", new Vector2(0.5f, 0.49f), new Vector2(430f, 240f), Blue);
        stimulusButton.onClick.AddListener(OnStimulusClicked);
        isPlaying = true;
        StartCoroutine(StimulusLoop());
    }

    private void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        statusText.text = $"남은 시간 {Mathf.CeilToInt(remainingTime)}초   명중 {hits}   오반응 {falseAlarms}";

        if (remainingTime <= 0f)
        {
            Finish();
        }
    }

    private IEnumerator StimulusLoop()
    {
        while (isPlaying)
        {
            ShowNextStimulus();
            yield return new WaitForSeconds(1f);

            if (currentTarget && !clickedCurrent)
            {
                misses++;
            }
        }
    }

    private void ShowNextStimulus()
    {
        Stimulus stimulus = RandomStimulus();
        currentTarget = stimulus.isTarget;
        clickedCurrent = false;
        shownAt = Time.time;

        if (currentTarget)
        {
            targetCount++;
        }

        stimulusButton.GetComponent<Image>().color = stimulus.color;
        TextMeshProUGUI label = stimulusButton.GetComponentInChildren<TextMeshProUGUI>();
        label.text = stimulus.shape;
        label.color = Color.white;
    }

    private Stimulus RandomStimulus()
    {
        bool forceTarget = Random.value < 0.28f;
        if (forceTarget)
        {
            return new Stimulus { shape = "원", color = Red, colorName = "빨간색", isTarget = true };
        }

        (string name, Color color) selectedColor = Pick(colors);
        string selectedShape = Pick(shapes);
        if (selectedColor.name == "빨간색" && selectedShape == "원")
        {
            selectedShape = "삼각형";
        }

        return new Stimulus
        {
            shape = selectedShape,
            color = selectedColor.color,
            colorName = selectedColor.name,
            isTarget = false
        };
    }

    private void OnStimulusClicked()
    {
        if (!isPlaying || clickedCurrent)
        {
            return;
        }

        clickedCurrent = true;
        if (currentTarget)
        {
            hits++;
            reactionTotal += Time.time - shownAt;
        }
        else
        {
            falseAlarms++;
        }
    }

    private float GetAccuracy()
    {
        int judged = targetCount + falseAlarms;
        return judged == 0 ? 0f : (float)hits / judged;
    }

    private float GetAverageReactionTime()
    {
        return hits == 0 ? 0f : reactionTotal / hits;
    }

    private void Finish()
    {
        int score = Mathf.Max(0, hits * 120 - falseAlarms * 50 - misses * 30);
        ShowResult(
            $"점수: {score}\n정확도: {Percent(GetAccuracy())}\n평균 반응 시간: {GetAverageReactionTime():0.00}초\n놓친 표적: {misses}",
            new FocusTrainingResultRecord
            {
                gameId = GameId,
                gameName = GameTitle,
                score = score,
                accuracy = GetAccuracy(),
                averageReactionTime = GetAverageReactionTime(),
                successLevel = hits
            });
    }
}
