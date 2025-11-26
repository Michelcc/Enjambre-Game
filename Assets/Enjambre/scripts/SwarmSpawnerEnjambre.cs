using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SwarmSpawnerEnjambre : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 0.5f;
    public int maxEnemies = 50;   // 🔥 Cuántos enemigos máximo
    public int enemiesSpawned = 0;

    private bool spawning = true;

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (spawning)
        {
            if (enemiesSpawned < maxEnemies)
            {
                SpawnEnemy();
                enemiesSpawned++;
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        Vector2 pos = new Vector2(
            Random.Range(-8f, 8f),
            Random.Range(-4f, 4f)
        );

        Instantiate(enemyPrefab, pos, Quaternion.identity);
    }

    void Update()
    {
        // 🔥 Verificar si ya no hay enemigos vivos
        if (enemiesSpawned >= maxEnemies && GameObject.FindGameObjectsWithTag("Enemy").Length == 0)
        {
            spawning = false;
            PhaseComplete();
        }
    }

    void PhaseComplete()
    {
        Debug.Log("FASE COMPLETADA");

        // 🔥 Aquí puedes avanzar de escena
        GameManagerEnjambre.Instance.Load("SiguienteEscena");
        // Cambia "SiguienteEscena" por el nombre real
    }
}
