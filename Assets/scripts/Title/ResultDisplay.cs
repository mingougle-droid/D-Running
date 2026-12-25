using UnityEngine;
using TMPro;

public class ResultDisplay : MonoBehaviour
{
    [Header("リザルト表示")]

    // タイトル画面に置いたResultTextを設定する
    [SerializeField]
    private TMP_Text resultText;


    private void Start()
    {
        // ゲームオーバー後でなければ表示しない
        if (!RunData.HasResult)
        {
            resultText.gameObject.SetActive(false);
            return;
        }

        // リザルト文字を表示する
        resultText.gameObject.SetActive(true);

        /*
         * 例：
         * 120 × 1.4 = 168
         *
         * F1によって倍率を小数第1位まで表示する。
         */
        resultText.text =
            RunData.Score
            + " × "
            + RunData.Multiplier.ToString("F1")
            + " = "
            + RunData.FinalScore;
    }
}