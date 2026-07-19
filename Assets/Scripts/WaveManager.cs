using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private GameObject flagZombiePrefab;

    [Header("Spawn")]
    [SerializeField] private Transform[] wavePoints;
    [SerializeField] private int zombiesPerWave = 5;
    [SerializeField] private float spawnRadius = 2f;
    [SerializeField] private float spawnDelay = 0.7f;
    [SerializeField] private float timeBetweenWaves = 20f;
    [SerializeField] private bool startAutomatically = true;

    private int currentWave;
    private Coroutine waveLoop;

    private void Start()
    {
        if (startAutomatically)
        {
            waveLoop = StartCoroutine(WaveLoop());
        }
    }

    [ContextMenu("Start Wave Now")]
    public void StartWave()
    {
        if (wavePoints == null || wavePoints.Length == 0 || zombiePrefab == null)
        {
            Debug.LogWarning("WaveManager missing wave points or zombie prefab.");
            return;
        }

        currentWave++;

        Transform wavePoint = wavePoints[Random.Range(0, wavePoints.Length)];

        if (flagZombiePrefab != null)
        {
            Instantiate(flagZombiePrefab, wavePoint.position, Quaternion.identity);
        }

        StartCoroutine(SpawnZombies(wavePoint.position));
    }

    public void StopWaves()
    {
        if (waveLoop == null)
        {
            return;
        }

        StopCoroutine(waveLoop);
        waveLoop = null;
    }

    private IEnumerator WaveLoop()
    {
        yield return new WaitForSeconds(3f);

        while (true)
        {
            StartWave();
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private IEnumerator SpawnZombies(Vector3 center)
    {
        int amount = zombiesPerWave + Mathf.Max(0, currentWave - 1);

        for (int i = 0; i < amount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 spawnPosition = center + new Vector3(offset.x, 0f, offset.y);

            Instantiate(zombiePrefab, spawnPosition, Quaternion.identity);

            yield return new WaitForSeconds(spawnDelay);
        }
    }
}
