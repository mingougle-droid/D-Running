using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    [Header("HP設定")]
    [SerializeField] private int maxHP = 5;
    private int currentHP;

    [Header("UI")]
    [SerializeField] private Slider hpSlider;

    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;

    private void Start()
    {

        /*
         * 前のシーンで保存されたHPを読み込む。
         *
         * シーンが変わっても、
         * RunData.CurrentHPには以前のHPが残っている。
         */
        currentHP = RunData.CurrentHP;


        /*
         * 読み込んだHPが、0未満や最大HPより大きくならないようにする。
         */
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);


        // このシーンにあるHPバーへ現在HPを表示する
        UpdateHPUI();
    }
    public void TakeDamage(int damage)
    {
        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);
        RunData.CurrentHP = currentHP;//この値が次のシーンでも使われる

        UpdateHPUI();

        Debug.Log("現在HP: " + currentHP);

        if (currentHP <= 0)
        {
            Debug.Log("ゲームオーバー");

            // 基礎スコアと倍率から最終スコアを計算する
            RunData.FinalScore =
                Mathf.RoundToInt(
                    RunData.Score * RunData.Multiplier
                );

            // タイトル画面でリザルトを表示する
            RunData.HasResult = true;

            SceneManager.LoadScene("TitleScene");
        }
    }

    public void Heal(int amount)
    {
        // 指定された回復量だけHPを増やす
        currentHP += amount;


        // HPを0から最大HPまでの範囲に収める
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);


        /*
         * 回復後のHPをRunDataへ保存する。
         *
         * 回復した状態も次のシーンへ引き継がれる。
         */
        RunData.CurrentHP = currentHP;


        // HPバーを更新する
        UpdateHPUI();
    }

    private void UpdateHPUI()
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = currentHP;
        }
    }


}

