using UnityEngine;
using UnityEngine.UI;

public class AbilityUI : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private IAbility ability;
    
    public void Initialize(IAbility ability)
    {
        this.ability = ability;

        fillImage.fillAmount = 1f;

        ability.OnCooldownStarted += () => fillImage.fillAmount = 0f;
        ability.OnCooldownEnded += () => fillImage.fillAmount = 1f;
    }

    private void Update()
    {
        if (ability == null || ability.GetCooldownDuration() <= 0) return;

        float remaining = ability.GetCooldownRemaining();
        float duration = ability.GetCooldownDuration();

        fillImage.fillAmount = 1f - (remaining / duration);
    }
}