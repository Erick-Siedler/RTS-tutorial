using TMPro;
using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    [Header("Resources")]
    [SerializeField] private int sunAmount = 100;

    [Header("UI")]
    [SerializeField] private TMP_Text sunText;

    public int SunAmount => sunAmount;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddSun(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        sunAmount += amount;
        UpdateUI();
    }

    public bool CanSpendSun(int amount)
    {
        return amount >= 0 && sunAmount >= amount;
    }

    public bool SpendSun(int amount)
    {
        if (!CanSpendSun(amount))
        {
            return false;
        }

        sunAmount -= amount;
        UpdateUI();
        return true;
    }

    private void UpdateUI()
    {
        if (sunText != null)
        {
            sunText.text = sunAmount.ToString();
        }
    }
}