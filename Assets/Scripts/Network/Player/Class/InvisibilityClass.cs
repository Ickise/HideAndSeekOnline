using UnityEngine;

public class InvisibilityClass : PlayerClass
{
    public InvisibilityClass(Material skin, PlayerNetwork player) : base("InvisibilityMan", skin, new InvisibilityAbility(player))
    {
    }
}
