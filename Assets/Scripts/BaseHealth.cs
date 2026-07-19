using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class BaseHealth : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 1000;
    [SerializeField] private int currentHealth;

    [Header("UI")]
    [SerializeField] private Image healthBarImage;
    [SerializeField] private TMP_Text healthText;

    [Header("Health Bar Sprites")]
    [SerializeField] private Sprite health70Sprite;
    [SerializeField] private Sprite health50Sprite;
    [SerializeField] private Sprite health30Sprite;

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth;
    public bool IsDestroyed => currentHealth <= 0;

    private void Awake()
    {
        ConfigureNavMeshObstacle();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    private void ConfigureNavMeshObstacle()
    {
        NavMeshObstacle obstacle = GetComponent<NavMeshObstacle>();

        if (obstacle == null)
        {
            return;
        }

        obstacle.carving = true;
        obstacle.carveOnlyStationary = true;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDestroyed)
        {
            return;
        }

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();

        Debug.Log($"Base recebeu {damage} de dano. Vida: {currentHealth}/{maxHealth}");

        if (IsDestroyed)
        {
            DestroyBase();
        }
    }

    public void Repair(int amount)
    {
        if (amount <= 0 || IsDestroyed)
        {
            return;
        }

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthUI();
    }

    [ContextMenu("Test Damage")]
    private void TestDamage()
    {
        TakeDamage(100);
    }

    private void DestroyBase()
    {
        Debug.Log("A base principal foi destruida!");
    }

    private void UpdateHealthUI()
    {
        UpdateHealthText();
        UpdateHealthBarSprite();
    }

    private void UpdateHealthText()
    {
        if (healthText == null)
        {
            return;
        }

        healthText.text = currentHealth.ToString();
    }

    private void UpdateHealthBarSprite()
    {
        if (healthBarImage == null)
        {
            return;
        }

        float healthPercent = (float)currentHealth / maxHealth;

        if (healthPercent > 0.5f)
        {
            healthBarImage.sprite = health70Sprite;
        }
        else if (healthPercent > 0.3f)
        {
            healthBarImage.sprite = health50Sprite;
        }
        else
        {
            healthBarImage.sprite = health30Sprite;
        }
    }
}
