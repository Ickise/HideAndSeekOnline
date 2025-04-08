using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour, IUpdate
{
    [SerializeField] private Image fillImage;

    private IAbility ability;

    private void OnEnable()
    {
        UpdateManager.RegisterUpdate(this);
    }

    private void OnDisable()
    {
        UpdateManager.UnregisterUpdate(this);
    }

    public void Initialize(IAbility ability)
    {
        this.ability = ability;

        fillImage.fillAmount = 1f;

        ability.OnCooldownStarted += () => fillImage.fillAmount = 0f;
        ability.OnCooldownEnded += () => fillImage.fillAmount = 1f;
    }

    public void SetIcon(Sprite newSprite)
    {
        fillImage.sprite = newSprite;
    }

    public void UpdateTick()
    {
        FillImage();
    }

    private void FillImage()
    {
        if (ability == null || ability.GetCooldownDuration() <= 0) return;

        float remaining = ability.GetCooldownRemaining();
        float duration = ability.GetCooldownDuration();

        fillImage.fillAmount = 1f - (remaining / duration);
    }
}