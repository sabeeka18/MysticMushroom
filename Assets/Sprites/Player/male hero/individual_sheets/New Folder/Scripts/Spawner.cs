using UnityEngine;

public class Spawner : MonoBehaviour
{
    private float timeBtwSpawns;

    public float spawnRate = 1.5f;

    public GameObject[] obstaclesTemplate;

    public Transform[] spawnPoints;

    // Spawn probabilities
    public float enemyChance = 65f;
    public float gemChance = 25f;
    public float powerChance = 10f;

    // Progressive difficulty
    public float minSpawnRate = 0.6f;
    public float difficultyIncrease = 0.015f;

    private float currentSpawnRate;

    private void Start()
    {
        currentSpawnRate = spawnRate;
        timeBtwSpawns = currentSpawnRate;
    }

    private void Update()
    {
        // Gradually increase difficulty
        currentSpawnRate = Mathf.Max(
            minSpawnRate,
            currentSpawnRate -
            difficultyIncrease * Time.deltaTime);

        if (timeBtwSpawns <= 0)
        {
            float randomChance = Random.Range(
                0f, enemyChance + gemChance + powerChance);

            int randomObstacle;

            // Choose which object to spawn
            if (randomChance < enemyChance)
            {
                randomObstacle = 0;
            }
            else if (randomChance < enemyChance + gemChance)
            {
                randomObstacle = 1;
            }
            else
            {
                randomObstacle = 2;
            }

            int randomHeight = Random.Range(
                0, spawnPoints.Length);

            Vector2 position = new Vector2(
                transform.position.x,
                spawnPoints[randomHeight].position.y);

            Instantiate(obstaclesTemplate[randomObstacle],
                position, Quaternion.identity);

            timeBtwSpawns = currentSpawnRate;
        }
        else
        {
            timeBtwSpawns -= Time.deltaTime;
        }
    }
}