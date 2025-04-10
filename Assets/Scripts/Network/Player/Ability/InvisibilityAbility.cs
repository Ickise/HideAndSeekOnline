public class InvisibilityAbility : CooldownAbility
{
    private PlayerNetwork player;
    private float duration = 5f;

    public InvisibilityAbility(PlayerNetwork player) : base(10f)
    {
        this.player = player;
    }

    protected override void Activate()
    {
        player.SetInvisible(true);

        Timer.Register(duration, () =>
        {
            player.SetInvisible(false);
        });
    }
}