using UnityEngine;

public class SpeedBoostClass : PlayerClass
{
    public SpeedBoostClass(Material skin, PlayerNetwork player)
        : base("SpeedMan", skin, new SpeedBoostAbility(player))
    {
    }
}