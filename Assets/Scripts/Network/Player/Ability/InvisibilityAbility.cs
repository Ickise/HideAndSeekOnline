using UnityEngine;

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
        Debug.Log("Invisibility activated");
        player.SetInvisible(true);

        Timer.Register(duration, () =>
        {
            Debug.Log("Invisibility ended");
            player.SetInvisible(false);
        });
    }
}