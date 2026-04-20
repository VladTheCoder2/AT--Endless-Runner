using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Obstacle Prefabs (same order as offsets)")]
    public GameObject[] obstaclePrefabs;

    [Header("Spawn Height Offsets (match prefab order)")]
    public float[] yOffsets;

    [Header("Spawn Settings")]
    public float spawnRate = 2f;

    [Header("Spawn Blocking")]
    public float blockOtherSpawnsFor = 0.8f;

    void Start()
    {
        InvokeRepeating("SpawnObstacle", 1f, spawnRate);
    }

    void SpawnObstacle()
    {
        if (Time.time < SpawnLimiter.nextAllowedSpawnTime)
            return;

        if (obstaclePrefabs.Length == 0) return;

        if (yOffsets.Length != obstaclePrefabs.Length)
        {
            Debug.LogError("Obstacle Prefabs and Y Offsets must be the SAME size!");
            return;
        }

        int index = Random.Range(0, obstaclePrefabs.Length);

        Vector3 spawnPos = transform.position;
        spawnPos.y += yOffsets[index];

        Instantiate(obstaclePrefabs[index], spawnPos, Quaternion.identity);

        SpawnLimiter.nextAllowedSpawnTime = Time.time + blockOtherSpawnsFor;
    }
}