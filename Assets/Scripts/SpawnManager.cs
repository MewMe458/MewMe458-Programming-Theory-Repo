using UnityEngine;
using System.Collections;

public class SpawnManager : MonoBehaviour
{
    // An array to hold our different enemy prefabs
    public GameObject[] enemyPrefabs; 
    
    // How far away from the center they spawn
    public float spawnRadius = 15f;
    // Time in seconds between spawns
    public float spawnRate = 2f;

    void Start()
    {
        // Start the repeating spawn loop
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnRate);
            
            // NEW: Only spawn an enemy if the game is NOT over
            // We check the GameManager instance directly
            if (GameManager.Instance != null && !GameManager.Instance.isGameOver)
            {
                SpawnEnemy();
            }
        }
    }

    void SpawnEnemy()
    {
        // 1. Pick a random enemy from our array
        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject selectedEnemy = enemyPrefabs[randomIndex];

        // 2. Calculate a random position in a circle around the player
        // We use basic trigonometry (Sin and Cos) to get points on a circle
        float randomAngle = Random.Range(0f, Mathf.PI * 2);
        float spawnX = Mathf.Sin(randomAngle) * spawnRadius;
        float spawnZ = Mathf.Cos(randomAngle) * spawnRadius;
        
        Vector3 spawnPos = new Vector3(spawnX, 0, spawnZ);

        // 3. Spawn the enemy into the world
        Instantiate(selectedEnemy, spawnPos, Quaternion.identity);
    }
}