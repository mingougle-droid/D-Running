using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ShootingModeTimer : MonoBehaviour
{
    [Header("残り時間の表示")]

    // Canvas内にある残り時間表示用のTextMeshPro
    [SerializeField]
    private TMP_Text timeText;


    [Header("シューティングモードの制限時間")]

    // シューティングモードを何秒間続けるか
    [SerializeField]
    private float timeLimit = 30f;


    [Header("時間終了後の移動先")]

    // 時間終了後に戻るランシーンの名前
    // .unityは付けない
    [SerializeField]
    private string runSceneName = "RunScene";


    // 現在の残り時間
    private float remainingTime;


    // シーン遷移が二重に実行されないようにする
    private bool isFinished;


    private void Start()
    {
        // 開始時に残り時間を設定する
        remainingTime = timeLimit;

        // 開始直後にも時間を表示する
        UpdateTimeText();
    }


    private void Update()
    {
        // すでに終了処理をした場合は何もしない
        if (isFinished)
        {
            return;
        }

        // 経過時間の分だけ残り時間を減らす
        remainingTime -= Time.deltaTime;

        // 0未満にならないようにする
        if (remainingTime < 0f)
        {
            remainingTime = 0f;
        }

        // 残り時間の表示を更新する
        UpdateTimeText();

        // 残り時間が0になったらランシーンへ戻る
        if (remainingTime <= 0f)
        {
            isFinished = true;

            SceneManager.LoadScene(runSceneName);
        }
    }


    private void UpdateTimeText()
    {
        // Textが設定されている場合だけ表示を変更する
        if (timeText != null)
        {
            // 小数を切り上げ、整数の秒数として表示する
            timeText.text =
                "Time:" + Mathf.CeilToInt(remainingTime);
        }
    }
}