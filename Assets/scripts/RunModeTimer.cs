using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RunModeTimer : MonoBehaviour
{
    [Header("残り時間の表示")]
    [SerializeField] private TMP_Text timeText;

    [Header("ランモードの制限時間")]

    // ランモードを何秒間続けるか
    [SerializeField]
    private float timeLimit = 30f;


    [Header("時間終了後の移動先")]

    // シューティングシーンの名前
    // .unityは付けない
    [SerializeField]
    private string shootingSceneName = "ShootingScene";


    // 現在の残り時間
    private float remainingTime;


    // シーン遷移が二重に実行されることを防ぐ
    private bool isFinished;


    private void Start()
    {
        // ゲーム開始時、残り時間を制限時間と同じ値にする
        remainingTime = timeLimit;
    }


    private void Update()
    {
        // すでに時間終了処理を行った後なら、
        // これ以上タイマーを動かさない
        if (isFinished)
        {
            return;
        }


        // 毎フレーム、経過時間の分だけ残り時間を減らす
        remainingTime -= Time.deltaTime;
        // 残り時間を切り上げて表示する
        if (timeText != null)
        {
            timeText.text = "Time:" + Mathf.CeilToInt(remainingTime);
        }


        // 残り時間が0以下になったら、
        // シューティングシーンへ移動する
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isFinished = true;

            SceneManager.LoadScene(shootingSceneName);
        }
    }
}