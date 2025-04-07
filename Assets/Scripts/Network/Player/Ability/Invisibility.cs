using System.Collections;
using UnityEngine;

public class Invisibility : IAbility
{
    private PlayerNetwork player;
    private float duration = 5f; 

    public Invisibility(PlayerNetwork player)
    {
        this.player = player;
    }

    public void UseAbility()
    {
        player.StartCoroutine(InvisibilityRoutine());
    }

    private IEnumerator InvisibilityRoutine()
    {
        Debug.Log("Player is now invisible");
        player.SetInvisible(true);

        yield return new WaitForSeconds(duration);

        // Remove invisibility effect
        Debug.Log("Player is now visible");
        player.SetInvisible(false);
    }
}