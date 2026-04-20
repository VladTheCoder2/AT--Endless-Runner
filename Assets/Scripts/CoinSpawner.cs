using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    [Header("Coin")]
    public GameObject coinPrefab;

    [Header("Spawn Timing")]
    public float minSpawnTime = 2f;
    public float maxSpawnTime = 4f;

    [Header("Height Offset")]
    public float minYOffset = 0f;
    public float maxYOffset = 2f;

    [Header("Coin Line")]
    public int coinsPerRow = 3;
    public float coinSpacing = 0.7f;

    [Header("Spawn Blocking")]
    public float blockOtherSpawnsFor = 0.6f;

    private float timer;

    void Start()
    {
        SetRandomTimer();
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            if (Time.time >= SpawnLimiter.nextAllowedSpawnTime)
            {
                SpawnCoinRow();
                SpawnLimiter.nextAllowedSpawnTime = Time.time + blockOtherSpawnsFor;
            }

            SetRandomTimer();
        }
    }

    void SpawnCoinRow()
    {
        if (coinPrefab == null) return;

        float randomYOffset = Random.Range(minYOffset, maxYOffset);
        Vector3 startPos = transform.position + new Vector3(0f, randomYOffset, 0f);

        for (int i = 0; i < coinsPerRow; i++)
        {
            Vector3 spawnPos = startPos + new Vector3(i * coinSpacing, 0f, 0f);
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }
    }

    void SetRandomTimer()
    {
        timer = Random.Range(minSpawnTime, maxSpawnTime);
    }
}