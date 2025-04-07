using UnityEngine;

public abstract class PlayerClass
{
    public string ClassName { get; protected set; }
    public Material Skin { get; protected set; }
    private IAbility ability;

    protected PlayerClass(string className, Material skin, IAbility ability)
    {
        ClassName = className;
        Skin = skin;
        this.ability = ability;
    }

    public void ActivateAbility()
    {
        Debug.Log("UseAbility called");
        ability.UseAbility();
    }
}