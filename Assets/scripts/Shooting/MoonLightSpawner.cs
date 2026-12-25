using UnityEngine;

public class MoonLightSpawner : MonoBehaviour
{
    [Header("¶¬‚·‚éŒ‚ÌŒõ")]
    [SerializeField] private GameObject moonLightPrefab;

    [Header("‰~‚Ì’†S")]
    [SerializeField] private Transform circleCenter;

    [Header("¶¬‚·‚é‰~‚Ì”¼Œa")]
    [SerializeField] private float innerRadius = 1.6f;
    [SerializeField] private float outerRadius = 3.7f;

    [Header("¶¬ŠÔŠu")]
    [SerializeField] private float spawnInterval = 2f;

    [Header("ŠO‰~‚Éo‚éŠm—¦")]
    [Range(0f, 1f)]
    [SerializeField] private float outerCircleChance = 0.5f;

    private float spawnTimer;

    private void Start()
    {
        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnMoonLight();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnMoonLight()
    {
        if (moonLightPrefab == null || circleCenter == null)
        {
            return;
        }

        // 0“x‚©‚ç360“x‚Ü‚Å‚Ìƒ‰ƒ“ƒ_ƒ€‚ÈŠp“x
        float angle = Random.Range(0f, 360f);
        float radians = angle * Mathf.Deg2Rad;

        // “à‰~‚ÆŠO‰~‚ğƒ‰ƒ“ƒ_ƒ€‚É‘I‚Ô
        bool spawnOnOuterCircle =
            Random.value < outerCircleChance;

        float radius = spawnOnOuterCircle
            ? outerRadius
            : innerRadius;

        Vector3 spawnPosition = circleCenter.position;

        spawnPosition.x += Mathf.Cos(radians) * radius;
        spawnPosition.y += Mathf.Sin(radians) * radius;

        Instantiate(
            moonLightPrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}