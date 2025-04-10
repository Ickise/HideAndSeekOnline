using UnityEngine;

public class SpeedBoostClass : PlayerClass
{
    public SpeedBoostClass(Material skin, PlayerNetwork player)
        : base("Speedy", skin, new SpeedBoostAbility(player))
    {
    }
}