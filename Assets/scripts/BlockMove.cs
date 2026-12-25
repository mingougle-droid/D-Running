using UnityEngine;

public class BlockMove : MonoBehaviour
{
    [SerializeField]
    private float speed = 5f;

    [SerializeField]
    private float destroyX = -20f;

    void Update()
    {
        // ¶‚ÖˆÚ“®
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // ‰æ–ÊŠO‚És‚Á‚½‚çíœ
        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}
