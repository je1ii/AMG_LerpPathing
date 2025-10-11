using System.Threading;
using UnityEngine;
using System.Threading.Tasks;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; // holds enemy prefab
    public Transform spawnPoint; // spawn location of the enemy
    public int enemyPerWave = 3; // number of enemy each wave
    public int maxEnemies = 6; // number of enemy allowed to spawn 
    
    private CancellationTokenSource _cts; // control async/await after testing

    async void Start()
    {
        _cts = new CancellationTokenSource();
        
        await Task.Delay(2000, _cts.Token); // small delay at the start
        while(true) // will not stop spawn enemies atm
        {
            // will count the enemies in the scene 
            var enemyCount = CountEnemies(); 
            
            if (enemyCount < maxEnemies) // check if it can spawn a wave again and limit number of enemies
            {
                await SpawnWave(_cts.Token);
            }
        }
    }

    private async Task SpawnWave(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            for (var i = 0; i < enemyPerWave; i++) // will spawn right no. of enemy per wave before moving on
            {
                SpawnEnemy();
                await Task.Delay(1500, token);
            }
            // distance between enemy waves
            await Task.Delay(5000, token); 
        }
    }

    private static int CountEnemies()
    {
        return GameObject.FindGameObjectsWithTag("Enemy").Length;
    }

    private void SpawnEnemy()
    {
        var enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
    }
    
    private void OnDestroy()
    {
        _cts?.Cancel(); // stop async loop when object destroyed or play mode stops
    }
}
