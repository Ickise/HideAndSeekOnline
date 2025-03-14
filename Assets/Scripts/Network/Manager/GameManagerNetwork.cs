using UnityEngine;

public class GameManagerNetwork : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;
    private void OnEnable()
    {
        inputReader.EnablePlayerInputs();
    }

    private void OnDisable()
    {
        inputReader.DisablePlayerInputs();
    }
}
