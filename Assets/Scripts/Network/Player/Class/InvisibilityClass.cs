using UnityEngine;

public class InvisibilityClass : PlayerClass
{
    public InvisibilityClass(Material skin, PlayerNetwork player) : base("Invisibility", skin, new InvisibilityAbility(player))
    {
    }
}
