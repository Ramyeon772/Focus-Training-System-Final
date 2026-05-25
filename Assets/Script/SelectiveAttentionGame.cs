using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectiveAttentionGame : FocusMiniGameBase
{
    private struct Stimulus
    {
        public string shape;
        public Color color;
        public string colorName;
    }

    private readonly string[] shapes = { "원", "삼각형", "사각형", "별" };
    private readonly List<(string name, Color color)> colors = new List<(string, Color)>();
    private readonly List<Button> buttons = new List<Button>();
    private Stimulus target;
    private float remainingTime = 60f;
    private int score;
    private int attempts;
    private int correct;

    protected override string GameTitle => "표적 찾기";
    protected override string GameId => "SelectiveAttention";
    protected override string GameDescription => "여러 도형 중 목표로 제시된 색상과 도형이 모두 같은 버튼을 찾는 게임입니다.\n제한 시간 안에 최대한 빠르고 정확하게 선택하세요.";

    protected override void StartGame()
    {
        colors.Add(("빨간색", Red));
        colors.Add(("파란색", Blue));
        colors.Add(("초록색", Green));
        colors.Add(("노란색", Yellow));

        helperText.text = "목표와 같은 색상, 같은 도형만 선택하세요.";
        BuildGrid();
        isPlaying = true;
        NextRound();
    }

    private void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        statusText.text = $"남은 시간 {Mathf.CeilToInt(remainingTime)}초   점수 {score}   정확도 {Percent(GetAccuracy())}";

        if (remainingTime <= 0f)
        {
            Finish();
        }
    }

    private void BuildGrid()
    {
        for (int i = 0; i < 9; i++)
        {
            int row = i / 3;
            int col = i % 3;
            Vector2 anchor = new Vector2(0.26f + col * 0.24f, 0.60f - row * 0.15f);
            Button button = CreateButton("Stimulus" + i, root, "", anchor, new Vector2(190f, 110f), Color.white);
            int index = i;
            button.onClick.AddListener(() => OnStimulusClicked(index));
            buttons.Add(button);
        }
    }

    private void NextRound()
    {
        target = RandomStimulus();
        helperText.text = $"목표: {target.colorName} {target.shape}";

        int guaranteedIndex = Random.Range(0, buttons.Count);
        for (int i = 0; i < buttons.Count; i++)
        {
            Stimulus stimulus = i == guaranteedIndex ? target : RandomStimulus();
            SetButtonStimulus(buttons[i], stimulus);
        }
    }

    private Stimulus RandomStimulus()
    {
        (string name, Color color) selectedColor = Pick(colors);
        return new Stimulus
        {
            shape = Pick(shapes),
            color = selectedColor.color,
            colorName = selectedColor.name
        };
    }

    private void SetButtonStimulus(Button button, Stimulus stimulus)
    {
        button.name = stimulus.colorName + stimulus.shape;
        button.GetComponent<Image>().color = stimulus.color;
        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
        label.text = stimulus.shape;
        label.color = Color.white;
    }

    private void OnStimulusClicked(int index)
    {
        if (!isPlaying)
        {
            return;
        }

        attempts++;
        string expectedName = target.colorName + target.shape;
        bool isCorrect = buttons[index].name == expectedName;
        if (isCorrect)
        {
            correct++;
            score += 100;
        }
        else
        {
            score = Mathf.Max(0, score - 30);
        }

        NextRound();
    }

    private float GetAccuracy()
    {
        return attempts == 0 ? 0f : (float)correct / attempts;
    }

    private void Finish()
    {
        ShowResult(
            $"점수: {score}\n정확도: {Percent(GetAccuracy())}\n정답: {correct}/{attempts}",
            new FocusTrainingResultRecord
            {
                gameId = GameId,
                gameName = GameTitle,
                score = score,
                accuracy = GetAccuracy(),
                averageReactionTime = 0f,
                successLevel = correct
            });
    }
}
