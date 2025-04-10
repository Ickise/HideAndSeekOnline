public class InvisibilityAbility : CooldownAbility
{
    private readonly PlayerNetwork player;
    private readonly float invisibilityDuration = 4f;

    public InvisibilityAbility(PlayerNetwork player) : base(25f)
    {
        this.player = player;
    }

    protected override void Activate()
    {
        EnableInvisibility();

        Timer.Register(invisibilityDuration, DisableInvisibility);
    }

    private void EnableInvisibility()
    {
        player.SetVisibility(true);
    }

    private void DisableInvisibility()
    {
        player.SetVisibility(false);
    }
}