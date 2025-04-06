using UnityEngine;

public class LobbyAssets : MonoBehaviour
{
    public static LobbyAssets Instance { get; private set; }

    [SerializeField] private Sprite speedySprite;
    [SerializeField] private Sprite invisibilitySprite;

    private void Awake()
    {
        Instance = this;
    }

    public Sprite GetSprite(ClassType playerCharacter)
    {
        switch (playerCharacter)
        {
            default:
            case ClassType.Speedy: return speedySprite;
            case ClassType.Invisibility: return invisibilitySprite;
        }
    }
}