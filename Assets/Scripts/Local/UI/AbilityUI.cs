using UnityEngine.UI;
using UnityEngine;

public class AbilityUI : MonoBehaviour, IUpdate
{
    [SerializeField, Header("References")] private Image fillImage;

    private IAbility currentAbility;

    private void OnEnable()
    {
        Subscribe();
    }

    private void Subscribe()
    {
        UpdateManager.RegisterUpdate(this);
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Unsubscribe()
    {
        UpdateManager.UnregisterUpdate(this);
    }

    public void UpdateTick()
    {
        FillImage();
    }

    public void Initialize(IAbility ability)
    {
        currentAbility = ability;

        fillImage.fillAmount = 1f;

        ability.OnCooldownStarted += () => fillImage.fillAmount = 0f;
        ability.OnCooldownEnded += () => fillImage.fillAmount = 1f;
    }

    public void SetIcon(Sprite newSprite)
    {
        fillImage.sprite = newSprite;
    }

    private void FillImage()
    {
        if (currentAbility == null || currentAbility.GetCooldownDuration() <= 0) return;

        float remaining = currentAbility.GetCooldownRemaining();
        float duration = currentAbility.GetCooldownDuration();

        fillImage.fillAmount = 1f - (remaining / duration);
    }
}