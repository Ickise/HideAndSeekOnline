using UnityEngine;

public class Invisibility : IAbility
{
    private PlayerNetwork player;
    
    public Invisibility(PlayerNetwork player)
    {
        this.player = player;
    }

    public void UseAbility()
    {
        Debug.Log("Player is now invisible");
    }
}
