using System.Threading;
using UnityEngine;
using System.Threading.Tasks;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;
    public int enemyPerWave = 3;
    public int maxEnemies = 6;
    
    private CancellationTokenSource _cts;

    async void Start()
    {
        _cts = new CancellationTokenSource();
        
        await Task.Delay(2000, _cts.Token); // small delay at the start
        while(true) // will not stop spawn enemies atm
        {
            var enemyCount = CountEnemies(); // will count the enemies in the scene 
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
                await Task.Delay(1000, token);
            }
            await Task.Delay(5000, token); // distance between enemy waves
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
