using UnityEngine;

public class MoonLightScore : MonoBehaviour
{
    [Header("æ“¾‚É‘‚¦‚é”{—¦")]
    [SerializeField] private float multiplierAmount = 0.1f;

    private ShootingGameManager gameManager;

    private void Start()
    {
        gameManager = FindFirstObjectByType<ShootingGameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (gameManager != null)
        {
            gameManager.AddMultiplier(multiplierAmount);
        }
        else
        {
            Debug.LogError("ShootingGameManager‚ªŒ©‚Â‚©‚è‚Ü‚¹‚ñ");
        }

        Destroy(gameObject);
    }
}