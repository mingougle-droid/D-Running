using UnityEngine;

public class GasBladeSpawner : MonoBehaviour
{
    [Header("生成するガス刃")]

    // Assets内にあるガス刃Prefabを設定する
    [SerializeField]
    private GameObject gasBladePrefab;


    [Header("円の中心")]

    // Hierarchyにある「サークルの中心」を設定する
    [SerializeField]
    private Transform circleCenter;


    [Header("生成位置")]

    // 円の中心から、どれだけ離れた位置に生成するか
    // 外側の岩壁付近になるように調整する
    [SerializeField]
    private float spawnRadius = 5f;


    [Header("生成間隔")]

    // 何秒ごとにガス刃を出すか
    [SerializeField]
    private float spawnInterval = 3f;


    // 次の生成までの残り時間
    private float spawnTimer;


    private void Start()
    {
        // 最初のガス刃は、ゲーム開始から
        // spawnInterval秒後に生成する
        spawnTimer = spawnInterval;
    }


    private void Update()
    {
        // 毎フレーム、経過時間の分だけタイマーを減らす
        spawnTimer -= Time.deltaTime;


        // タイマーが0以下になったら生成する
        if (spawnTimer <= 0f)
        {
            SpawnGasBlade();

            // 次の生成に備えてタイマーを戻す
            spawnTimer = spawnInterval;
        }
    }


    private void SpawnGasBlade()
    {
        // Prefabまたは円の中心が未設定なら処理を中止
        if (gasBladePrefab == null || circleCenter == null)
        {
            Debug.LogError(
                "GasBladeSpawnerのPrefabまたはCircle Centerが未設定です。"
            );

            return;
        }


        // 0度から360度までのランダムな角度を決める
        float angle = Random.Range(0f, 360f);


        // SinとCosで使うため、
        // 度からラジアンへ変換する
        float radians = angle * Mathf.Deg2Rad;


        /*
         * 円の中心を基準にして、
         * ランダムな角度と生成半径から
         * ガス刃の生成位置を計算する。
         */
        Vector3 spawnPosition = circleCenter.position;

        spawnPosition.x +=
            Mathf.Cos(radians) * spawnRadius;

        spawnPosition.y +=
            Mathf.Sin(radians) * spawnRadius;


        /*
         * 計算した位置へガス刃Prefabを生成する。
         *
         * Quaternion.identityは、
         * 回転していない状態で生成するという意味。
         *
         * 生成後、GasBlade.csが
         * 自動で円の中心方向へ向きを補正する。
         */
        Instantiate(
            gasBladePrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}