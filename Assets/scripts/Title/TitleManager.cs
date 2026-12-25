using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{

    public void StartGame()
    {
        
        // 新しいゲームを始めるのでHPを最大値へ戻す
        RunData.ResetHP(30);
        RunData.ResetScore();
        SceneManager.LoadScene("RunScene");
        RunData.ResetMultiplier();
        RunData.ResetResult();
    }

}