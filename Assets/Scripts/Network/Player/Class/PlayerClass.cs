using UnityEngine;

public abstract class PlayerClass
{
    public string ClassName { get; protected set; }
    public Material Skin { get; protected set; }
    protected IAbility ability;

    protected PlayerClass(string className, Material skin, IAbility ability)
    {
        ClassName = className;
        Skin = skin;
        this.ability = ability;
    }

    public void ActivateAbility()
    {
        if (ability.CanUse())
            ability.UseAbility();
    }

    public IAbility GetAbility() => ability;
}