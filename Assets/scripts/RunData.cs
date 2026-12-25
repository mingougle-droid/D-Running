public static class RunData
{
    /*
     * シーンを越えて保持する現在HP。
     *
     * static変数なので、
     * シーンを移動しても値が残る。
     *
     * 初期値は最大HPと同じ30にしている。
     */
    public static int CurrentHP = 30;

    // シーンを移動しても保持するランスコア
    public static int Score = 0;


    // 最終的に計算されたスコア
    public static int FinalScore = 0;

    // リザルトを表示する必要があるか
    public static bool HasResult = false;

    public static void ResetResult()
    {
        FinalScore = 0;
        HasResult = false;
    }
    // 新しいゲーム開始時にスコアを0へ戻す
    public static void ResetScore()
    {
        Score = 0;
    }

    // シーンを越えて保持する倍率
    public static float Multiplier = 1f;

    // 新しいゲーム開始時に倍率を1へ戻す
    public static void ResetMultiplier()
    {
        Multiplier = 1f;
    }

    /*
     * 新しいゲームを始めるときに、
     * HPを最大値へ戻すための処理。
     */
    public static void ResetHP(int maxHP)
    {
        CurrentHP = maxHP;
    }


}