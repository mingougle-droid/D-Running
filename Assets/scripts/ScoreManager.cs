using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;

    private void Start()
    {
        // 前のランモードで保存したスコアを読み込む
        score = RunData.Score;

        UpdateScoreUI();
    }

    public void Addscore(int value)
    {
        // スコアを増やす
        score += value;

        // シーンを移動しても残るように保存する
        RunData.Score = score;

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "×" + score.ToString();
        }
    }
}