using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Listas de Prefabs")]
    public List<GameObject> fruitPrefabs;       // Frutas y verduras (+10 pts)
    public List<GameObject> toolPrefabs;        // Herramientas (-10 pts)
    public List<GameObject> bombPrefabs;        // Bombas (-1 vida)
    public List<GameObject> coinPrefabs;        // Moneda dorada (+15 pts)
    public List<GameObject> specialCoinPrefabs; // Moneda especial (+20 pts)

    [Header("Configuración de Tiempos y Dificultad")]
    public float spawnInterval = 1.2f;
    public float minSpawnInterval = 0.4f;
    public float spawnRangeX = 6.5f;

    private float timer = 0f;
    private float difficultyTimer = 0f;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            return;
        }

        timer += Time.deltaTime;
        difficultyTimer += Time.deltaTime;

        if (difficultyTimer >= 8f && spawnInterval > minSpawnInterval)
        {
            spawnInterval -= 0.1f;
            difficultyTimer = 0f;
            Debug.Log("¡La cocina se acelera! Nuevo intervalo: " + spawnInterval);
        }

        if (timer >= spawnInterval)
        {
            SpawnItem();
            timer = 0f;
        }
    }

    void SpawnItem()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0f);

        float probabilidad = Random.value;
        GameObject prefabToSpawn = null;

        // 55% Frutas/Verduras | 15% Herramientas | 10% Bombas | 15% Moneda Dorada | 5% Moneda Especial
        if (probabilidad < 0.55f && fruitPrefabs.Count > 0)
        {
            prefabToSpawn = fruitPrefabs[Random.Range(0, fruitPrefabs.Count)];
        }
        else if (probabilidad < 0.70f && toolPrefabs.Count > 0)
        {
            prefabToSpawn = toolPrefabs[Random.Range(0, toolPrefabs.Count)];
        }
        else if (probabilidad < 0.80f && bombPrefabs.Count > 0)
        {
            prefabToSpawn = bombPrefabs[Random.Range(0, bombPrefabs.Count)];
        }
        else if (probabilidad < 0.95f && coinPrefabs.Count > 0)
        {
            prefabToSpawn = coinPrefabs[Random.Range(0, coinPrefabs.Count)];
        }
        else if (specialCoinPrefabs.Count > 0)
        {
            prefabToSpawn = specialCoinPrefabs[Random.Range(0, specialCoinPrefabs.Count)];
        }

        // Respaldo: si alguna lista aún está vacía, genera una fruta para no perder el turno
        if (prefabToSpawn == null && fruitPrefabs.Count > 0)
        {
            prefabToSpawn = fruitPrefabs[Random.Range(0, fruitPrefabs.Count)];
        }

        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        }
    }
}