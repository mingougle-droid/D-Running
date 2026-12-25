using UnityEngine;

public class BableDestroy : MonoBehaviour
{

    public ScoreManager scoreManager;
    [SerializeField]
    private int YellowBableScore;

    private void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }
    private void OnTriggerEnter2D(Collider2D col)
    {

        if (col.gameObject.CompareTag("Slash"))
        {
            
            scoreManager.Addscore(YellowBableScore);
            Destroy(gameObject);
          
        }
    }
 
}
