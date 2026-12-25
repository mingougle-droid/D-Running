using UnityEngine;

public class CloudPath : MonoBehaviour
{
    public float baseY;       // 雲の基準高さ
    public float amplitude;   // 山の高さ
    public float frequency;   // 曲線のゆるさ
    public float speed;       // 左に流れる速さ
    public float destroyX;

    private float startX;     // 初期のx座標

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startX = transform.position.x; // 生成時のx座標を記録
    }

    // Update is called once per frame
    void Update()
    {
        // x座標を左に移動
        transform.position += Vector3.left * speed * Time.deltaTime;

        // y座標を山型曲線にする
        float y = baseY + amplitude * Mathf.Sin(frequency * (startX - transform.position.x));
        transform.position = new Vector3(transform.position.x, y, transform.position.z);

        if (transform.position.x < destroyX) // destroyX は画面左端の少し外の値
        {
            Destroy(gameObject);
        }
    }
}
