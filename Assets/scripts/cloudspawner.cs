using UnityEngine;

public class cloudspawner : MonoBehaviour
{
    public GameObject cloudPrefab;   // 雲のPrefabをセット publicなので後でセットするつもり
    public int cloudCount = 5;       // 生成する雲の数
    public float minHeight = 2f;     // 雲の最低高さ
    public float maxHeight = 5f;     // 雲の最高高さ
    public float amplitude = 1f;     // 山型曲線の高さ
    public float frequency = 1f;     // 山型曲線のゆるさ
    public float speed = 1f;         // 左に流れる速さ
    public float startX = 10f;       // 生成する右端のx座標（画面外）
    public float destroyX = 20f;    //消される範囲        
    

    public float minInterval = 1.5f; // 最短生成間隔
    public float maxInterval = 3f;   // 最長生成間隔

    float timer;
    float nextTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        nextTime = Random.Range(minInterval, maxInterval);
    }
    private void Update()
    {
        timer += Time.deltaTime;

        if (GameObject.FindGameObjectsWithTag("cloud").Length < cloudCount && timer >= nextTime)
        {
            // 生成する雲のy座標をランダムに決める
            float baseY = Random.Range(minHeight, maxHeight);

            // Prefabを右端(startX, baseY)に生成
            GameObject cloud = Instantiate(cloudPrefab, new Vector2(startX, baseY), Quaternion.identity);

            cloud.tag = "cloud";

            // 曲線移動スクリプトを追加
            CloudPath cp = cloud.AddComponent<CloudPath>();
            cp.baseY = baseY;
            cp.amplitude = amplitude;
            cp.frequency = frequency;
            cp.speed = speed;
            cp.destroyX = destroyX;

            // タイマーリセット
            timer = 0f;
            nextTime = Random.Range(minInterval, maxInterval);
        }
    }
}

