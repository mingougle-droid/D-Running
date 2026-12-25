using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    Rigidbody2D rb;

    public float moveSpeed = 3f;  //速さ　　
    public float jumpPower = 7f;  //ジャンプ力


    int jumpCount;       // 今何回ジャンプしたか
    public int maxJump = 2;  // 最大ジャンプ回数（2なら二段ジャンプ）

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //  横移動をなくす
        float x = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(x * moveSpeed, rb.linearVelocity.y);
        
        // �W�����v
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
            jumpCount++;  // ジャンプするたびカウント
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("ground"))
        {
            jumpCount = 0;
        }
    }
}
