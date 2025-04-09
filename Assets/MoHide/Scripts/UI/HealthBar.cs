using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour, IUpdate
{
    [SerializeField] private Image fillImage;

    private PlayerHealth playerHealth;

    private void OnEnable()
    {
        UpdateManager.RegisterUpdate(this);
    }
    
    private void OnDisable()
    {
        UpdateManager.UnregisterUpdate(this);
    }

    public void Initialize(PlayerHealth health)
    {
        playerHealth = health;
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        fillImage.fillAmount = playerHealth.GetHealth() / playerHealth.GetMaxHealth();
    }

    public void UpdateTick()
    {
        if (playerHealth != null)
        {
            UpdateHealthBar();
        }
    }
}