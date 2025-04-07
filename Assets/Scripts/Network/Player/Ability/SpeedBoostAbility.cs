public class SpeedBoostAbility : CooldownAbility
{
    private PlayerNetwork player;

    public SpeedBoostAbility(PlayerNetwork player) : base(5f) 
    {
        this.player = player;
    }

    protected override void Activate()
    {
        player.SetSpeedMultiplier(2f); // Exemple
        Timer.Register(3f, () => player.SetSpeedMultiplier(1f)); // Reset après 3s
    }
}