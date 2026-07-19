using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Unit : MonoBehaviour, IDamageable
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth = 100;

    [Header("UI")]
    [SerializeField] private Image healthBarImage;
    [SerializeField] private TMP_Text healthText;

    [Header("Sprites")]
    [SerializeField] private Sprite health70Sprite;
    [SerializeField] private Sprite health50Sprite;
    [SerializeField] private Sprite health30Sprite;

    public bool IsDestroyed => currentHealth <= 0;

    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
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

        if (IsDestroyed)
        {
            Die();
        }
    }

    private void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = currentHealth.ToString();
        }

        if (healthBarImage == null)
        {
            return;
        }

        float healthPercent = (float)currentHealth / maxHealth;

        if (healthPercent > 0.7f)
        {
            healthBarImage.sprite = health70Sprite;
        }
        else if (healthPercent > 0.5f)
        {
            healthBarImage.sprite = health50Sprite;
        }
        else
        {
            healthBarImage.sprite = health30Sprite;
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }
}
