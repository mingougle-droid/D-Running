using UnityEngine;

public class MoonLightLifetime : MonoBehaviour
{
    [Header("Á–Å‚Ü‚Å‚ÌŠÔ")]
    [SerializeField] private float lifeTime = 4f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}