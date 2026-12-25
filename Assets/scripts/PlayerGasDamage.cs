using UnityEngine;

public class PlayerGasDamage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    int DamageFromGas;
    PlayerHP playerhp;
    
    private void Start()
    {
        playerhp = GetComponent<PlayerHP>();
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Gas"))
        { 
            playerhp.TakeDamage(DamageFromGas);
        }
    }
}

