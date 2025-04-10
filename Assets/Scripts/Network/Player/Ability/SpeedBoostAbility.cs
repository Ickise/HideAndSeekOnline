public class SpeedBoostAbility : CooldownAbility
{
    private PlayerNetwork player;
    
    private float speedMultiplier = 2f;
    private float baseMultiplier = 1f;
    private float duration = 4f;

    public SpeedBoostAbility(PlayerNetwork player) : base(15f) 
    {
        this.player = player;
    }

    protected override void Activate()
    {
        player.SetSpeedMultiplier(speedMultiplier); 
        Timer.Register(duration, () => player.SetSpeedMultiplier(baseMultiplier));
    }
}