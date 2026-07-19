using UnityEngine;

public class SunSkySpawner : MonoBehaviour
{
    [SerializeField] private GameObject sunPrefab;
    [SerializeField] private float spawnInterval = 8f;
    [SerializeField] private Vector2 xRange = new Vector2(495f, 505f);
    [SerializeField] private Vector2 zRange = new Vector2(495f, 505f);
    [SerializeField] private float spawnHeight = 8f;

    private float nextSpawnTime;

    private void Update()
    {
        if (Time.time < nextSpawnTime)
        {
            return;
        }

        SpawnSun();
        nextSpawnTime = Time.time + spawnInterval;
    }

    private void SpawnSun()
    {
        if (sunPrefab == null)
        {
            return;
        }

        Vector3 position = new Vector3(
            Random.Range(xRange.x, xRange.y),
            spawnHeight,
            Random.Range(zRange.x, zRange.y)
        );

        Instantiate(sunPrefab, position, Quaternion.identity);
    }
}
