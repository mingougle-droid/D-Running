using UnityEngine;
using System.Collections;

public class PlayerBable : MonoBehaviour
{
     [SerializeField]
    int DamageFromBable;
    PlayerHP playerhp;
    
    private void Start()
    {
        playerhp = GetComponent<PlayerHP>();
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
       
        if (col.gameObject.CompareTag("Bable"))
        {

            
            playerhp.TakeDamage(DamageFromBable);///ヒットストップ
            StartCoroutine(HitStop(0.1f));
            Destroy(col.gameObject);
        }
    }
    IEnumerator HitStop(float stopTime)
    {
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(stopTime);
        Time.timeScale = 1f;
    }
}
