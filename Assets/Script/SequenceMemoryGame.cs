using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SequenceMemoryGame : FocusMiniGameBase
{
    private readonly List<Button> colorButtons = new List<Button>();
    private readonly List<int> sequence = new List<int>();
    private readonly Color[] buttonColors = new Color[4];
    private int inputIndex;
    private int round = 1;
    private int lives = 3;
    private int correctInputs;
    private int totalInputs;
    private bool acceptingInput;

    protected override string GameTitle => "순서 기억";
    protected override string GameId => "SequenceMemory";
    protected override string GameDescription => "불이 들어오는 색상 순서를 기억한 뒤 같은 순서로 버튼을 누르는 게임입니다.\n라운드가 올라갈수록 기억해야 할 순서가 길어집니다.";

    protected override void StartGame()
    {
        buttonColors[0] = Red;
        buttonColors[1] = Blue;
        buttonColors[2] = Green;
        buttonColors[3] = Yellow;

        helperText.text = "불이 들어온 순서를 기억한 뒤 같은 순서로 누르세요.";
        BuildButtons();
        isPlaying = true;
        StartCoroutine(StartRound());
    }

    private void BuildButtons()
    {
        for (int i = 0; i < 4; i++)
        {
            int row = i / 2;
            int col = i % 2;
            Vector2 anchor = new Vector2(0.38f + col * 0.24f, 0.56f - row * 0.16f);
            Button button = CreateButton("Memory" + i, root, (i + 1).ToString(), anchor, new Vector2(210f, 130f), buttonColors[i]);
            int index = i;
            button.onClick.AddListener(() => OnColorClicked(index));
            colorButtons.Add(button);
        }
    }

    private IEnumerator StartRound()
    {
        acceptingInput = false;
        inputIndex = 0;
        sequence.Add(Random.Range(0, colorButtons.Count));
        statusText.text = $"Round {round}   생명 {lives}";
        helperText.text = "순서를 보여주는 중입니다.";

        yield return new WaitForSeconds(0.5f);
        foreach (int index in sequence)
        {
            yield return FlashButton(index);
            yield return new WaitForSeconds(0.18f);
        }

        helperText.text = "이제 순서대로 누르세요.";
        acceptingInput = true;
    }

    private IEnumerator FlashButton(int index)
    {
        Image image = colorButtons[index].GetComponent<Image>();
        Color original = image.color;
        image.color = Color.white;
        yield return new WaitForSeconds(0.35f);
        image.color = original;
    }

    private void OnColorClicked(int index)
    {
        if (!isPlaying || !acceptingInput)
        {
            return;
        }

        totalInputs++;
        if (sequence[inputIndex] == index)
        {
            correctInputs++;
            inputIndex++;
            if (inputIndex >= sequence.Count)
            {
                acceptingInput = false;
                round++;
                StartCoroutine(StartRound());
            }
        }
        else
        {
            lives--;
            statusText.text = $"Round {round}   생명 {lives}";
            if (lives <= 0)
            {
                Finish();
            }
            else
            {
                StartCoroutine(RepeatRound());
            }
        }
    }

    private IEnumerator RepeatRound()
    {
        acceptingInput = false;
        inputIndex = 0;
        helperText.text = "틀렸습니다. 같은 순서를 다시 보여줍니다.";
        yield return new WaitForSeconds(0.7f);
        foreach (int index in sequence)
        {
            yield return FlashButton(index);
            yield return new WaitForSeconds(0.18f);
        }

        helperText.text = "다시 순서대로 누르세요.";
        acceptingInput = true;
    }

    private float GetAccuracy()
    {
        return totalInputs == 0 ? 0f : (float)correctInputs / totalInputs;
    }

    private void Finish()
    {
        int successLevel = Mathf.Max(0, round - 1);
        int score = successLevel * 150 + correctInputs * 10;
        ShowResult(
            $"점수: {score}\n성공 단계: {successLevel}\n정확도: {Percent(GetAccuracy())}",
            new FocusTrainingResultRecord
            {
                gameId = GameId,
                gameName = GameTitle,
                score = score,
                accuracy = GetAccuracy(),
                averageReactionTime = 0f,
                successLevel = successLevel
            });
    }
}

