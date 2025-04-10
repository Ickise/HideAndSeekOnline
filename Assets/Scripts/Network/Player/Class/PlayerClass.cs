using UnityEngine;

public abstract class PlayerClass
{
    public string ClassName { get; protected set; }
    public Material Skin { get; protected set; }
    
    protected IAbility currentAbility;

    protected PlayerClass(string className, Material skin, IAbility ability)
    {
        ClassName = className;
        Skin = skin;
        currentAbility = ability;
    }

    public void ActivateAbility()
    {
        if (currentAbility.CanUse())
            currentAbility.UseAbility();
    }

    public IAbility GetAbility() => currentAbility;
}