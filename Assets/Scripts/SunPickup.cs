using UnityEngine;

public class SunPickup : MonoBehaviour
{
    [SerializeField] private int sunAmount = 25;
    [SerializeField] private float lifetime = 8f;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnMouseDown()
    {
        if (ResourceManager.Instance == null)
        {
            return;
        }

        ResourceManager.Instance.AddSun(sunAmount);
        Destroy(gameObject);
    }
}
