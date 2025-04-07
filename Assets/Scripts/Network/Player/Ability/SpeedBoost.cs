using System.Collections;
using UnityEngine;

public class SpeedBoost : IAbility
{
    private PlayerNetwork player;
    private float speedMultiplier = 2f;
    private float duration = 3f;

    public SpeedBoost(PlayerNetwork player)
    {
        this.player = player;
    }

    public void UseAbility()
    {
        Debug.Log("speed ability");
        player.StartCoroutine(SpeedBoostRoutine());
    }

    private IEnumerator SpeedBoostRoutine()
    {
        player.SetSpeedMultiplier(speedMultiplier);
        yield return new WaitForSeconds(duration);
        player.SetSpeedMultiplier(1f);
    }
}