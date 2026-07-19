using UnityEngine;

public class BaseSunProducer : MonoBehaviour
{
    [SerializeField] private GameObject sunPrefab;
    [SerializeField] private float produceInterval = 12f;
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 4.2f, 0f);
    [SerializeField] private Vector2 horizontalSpread = new Vector2(0.6f, 0.6f);

    private float nextProduceTime;

    private void Start()
    {
        nextProduceTime = Time.time + produceInterval;
    }

    private void Update()
    {
        if (Time.time < nextProduceTime)
        {
            return;
        }

        ProduceSun();
        nextProduceTime = Time.time + produceInterval;
    }

    private void ProduceSun()
    {
        if (sunPrefab == null)
        {
            return;
        }

        Vector3 spread = new Vector3(
            Random.Range(-horizontalSpread.x, horizontalSpread.x),
            0f,
            Random.Range(-horizontalSpread.y, horizontalSpread.y)
        );

        Instantiate(sunPrefab, transform.position + spawnOffset + spread, Quaternion.identity);
    }
}
