using UnityEngine;

public class NetworkManagerUI : MonoBehaviour
{
    public static NetworkManagerUI instance { get; private set; }

    [SerializeField] private AbilityUI abilityUI;

    public AbilityUI AbilityUI => abilityUI;

    private void Awake()
    {
       Initialize();
    }

    private void Initialize()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        } 
    }
}