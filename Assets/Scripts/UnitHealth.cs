using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int currentHealth = 100;

    [Header("UI")]
    [SerializeField] private Image healthBarImage;
    [SerializeField] private TMP_Text healthText;

    [Header("Health Bar Sprites")]
    [SerializeField] private Sprite health70Sprite;
    [SerializeField] private Sprite health50Sprite;
    [SerializeField] private Sprite health30Sprite;

    private void Start()
    {
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();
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