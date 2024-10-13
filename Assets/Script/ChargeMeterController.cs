using UnityEngine;
using UnityEngine.UI;

public class ChargeMeterController : MonoBehaviour
{

    Slider slider;
    Image fillImage;
    Color previoursColor;
    [SerializeField] PlayerController playerController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        slider.value = playerController.currentCharge;

        ChangeSliderColor();
    }

    public void Init(PlayerController player)
    {
        slider = gameObject.GetComponent<Slider>();

        playerController = player;

        slider.maxValue = playerController.Data.MaxCharge;

        if (fillImage == null)
        {
            fillImage = slider.fillRect.GetComponent<Image>();
        }
        previoursColor = fillImage.color;
    }

    public void ChangeSliderColor()
    {
        if(fillImage != null)
        {
            if (slider.value == slider.maxValue)
            {
                fillImage.color = new Color(1f, 0.647f, 0f);
            }
            else
            {
                fillImage.color = previoursColor;
            }
        }
    }
}
