public interface IAbility
{
    bool CanUse();                     
    void UseAbility();             
    float GetCooldownRemaining();    
    float GetCooldownDuration();  
    event System.Action OnCooldownStarted;
    event System.Action OnCooldownEnded;
}