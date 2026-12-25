using UnityEngine;

public class BlockSpawner : MonoBehaviour
{

    public GameObject blockPrefab;

    [SerializeField]
    private float spawnInterval = 2f;

    [SerializeField]
    private Vector2 spawnPosition = new Vector2(10f, 0f);

    void Start()
    {
        InvokeRepeating(nameof(SpawnBlock), 0f, spawnInterval);
    }

    void SpawnBlock()
    {
        Instantiate(blockPrefab, spawnPosition, Quaternion.identity);
    }
}
