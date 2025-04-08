using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class HealthBar : MonoBehaviour
{
    private Image _slider;

    [Header("Player")]
    [SerializeField] private PlayerNetwork player;

    [Header("Slider parts")]
    public Image HeartImage;

    void Start()
    {
        _slider = GetComponent<Image>();
        HeartImage.material.SetFloat("_GrayscaleAmount", 0);
    }

    void Update()
    {
        _slider.fillAmount = player.Health / 100;
        if(_slider.fillAmount == 0)
        HeartImage.material.SetFloat("_GrayscaleAmount", 1);
    }
}
