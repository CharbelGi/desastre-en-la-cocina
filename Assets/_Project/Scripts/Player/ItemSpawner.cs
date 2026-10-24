using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    [Header("Listas de Prefabs")]
    public List<GameObject> fruitPrefabs; // Arrastra aquí los prefabs de frutas
    public List<GameObject> toolPrefabs;  // Arrastra aquí los prefabs de herramientas

    [Header("Configuración de Tiempos y Dificultad")]
    public float spawnInterval = 1.2f;    // Tiempo inicial entre cada objeto
    public float minSpawnInterval = 0.4f; // Límite de velocidad máxima
    public float spawnRangeX = 6.5f;      // Rango horizontal dentro de la zona azul

    private float timer = 0f;
    private float difficultyTimer = 0f;

    void Update()
    {
        // Si el juego terminó, no sigue contando ni generando objetos
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
        {
            return;
        }

        timer += Time.deltaTime;
        difficultyTimer += Time.deltaTime;

        // Aumenta la dificultad cada 8 segundos reduciendo el tiempo entre spawns
        if (difficultyTimer >= 8f && spawnInterval > minSpawnInterval)
        {
            spawnInterval -= 0.1f;
            difficultyTimer = 0f;
            Debug.Log("¡La cocina se acelera! Nuevo intervalo: " + spawnInterval);
        }

        // Generar un objeto cuando se cumpla el tiempo
        if (timer >= spawnInterval)
        {
            SpawnItem();
            timer = 0f;
        }
    }

    void SpawnItem()
    {
        // Posición aleatoria en el eje X superior
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        Vector3 spawnPos = new Vector3(randomX, transform.position.y, 0f);

        // 75% de probabilidad de fruta, 25% de herramienta
        bool isTool = Random.value < 0.25f;
        GameObject prefabToSpawn = null;

        if (isTool && toolPrefabs.Count > 0)
        {
            prefabToSpawn = toolPrefabs[Random.Range(0, toolPrefabs.Count)];
        }
        else if (fruitPrefabs.Count > 0)
        {
            prefabToSpawn = fruitPrefabs[Random.Range(0, fruitPrefabs.Count)];
        }

        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        }
    }
}