using System;

public interface IAbility
{
    bool CanUse();
    
    void UseAbility();

    event Action OnCooldownEnded;
    event Action OnCooldownStarted;

    float GetCooldownDuration();
    float GetCooldownRemaining();
}