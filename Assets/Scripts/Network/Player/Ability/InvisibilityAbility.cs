public class InvisibilityAbility : CooldownAbility
{
    private PlayerNetwork player;
    private float duration = 4f;

    public InvisibilityAbility(PlayerNetwork player) : base(25f)
    {
        this.player = player;
    }

    protected override void Activate()
    {
        player.SetVisibility(true);

        Timer.Register(duration, () =>
        {
            player.SetVisibility(false);
        });
    }
}