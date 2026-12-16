using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject asteroidPrefab;
    public GameObject bossPrefab;

    public float currentSpawnInterval = 2f;
    public float minSpawnInterval = 0.6f;
    public float difficultyStep = 0.1f;
    public float asteroidChance = 0.2f;
    public float bossInterval = 45f;

    private float bossTimer = 0f;
    private GameObject currentBoss;

    void Awake()
    {
        float m = GameSettings.GetTimeMultiplier();
        currentSpawnInterval *= m;
        minSpawnInterval *= m;
    }

    void Start()
    {
        StartCoroutine(SpawnRoutine());
        StartCoroutine(IncreaseDifficultyRoutine());
    }

    void Update()
    {
        if (bossPrefab == null || currentBoss != null) return;

        bossTimer += Time.deltaTime;
        if (bossTimer >= bossInterval)
        {
            bossTimer = 0f;
            SpawnBoss();
        }
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // durante il boss non nascono altri nemici
            if (currentBoss == null)
            {
                SpawnEnemy();
            }
            yield return new WaitForSeconds(currentSpawnInterval);
        }
    }

    IEnumerator IncreaseDifficultyRoutine()
    {
        while (currentSpawnInterval > minSpawnInterval)
        {
            yield return new WaitForSeconds(15f);
            currentSpawnInterval = Mathf.Max(minSpawnInterval, currentSpawnInterval - difficultyStep);
        }
    }

    void SpawnEnemy()
    {
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1));

        float x = Random.Range(min.x + 0.5f, max.x - 0.5f);
        Vector2 pos = new Vector2(x, max.y + 1f);

        GameObject prefab = (Random.value < asteroidChance) ? asteroidPrefab : enemyPrefab;
        Instantiate(prefab, pos, Quaternion.identity);
    }

    void SpawnBoss()
    {
        float top = Camera.main.ViewportToWorldPoint(new Vector2(0, 1)).y;
        currentBoss = Instantiate(bossPrefab, new Vector3(0f, top + 3f, 0f), Quaternion.identity);
    }
}