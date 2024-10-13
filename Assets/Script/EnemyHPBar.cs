using UnityEngine;
using UnityEngine.UI;

public class EnemyHPBar : MonoBehaviour
{
    [SerializeField] GameObject hpBar;
    [SerializeField] GameObject enemy;
    public Vector3 offset;
    private Camera mainCamera;
    private RectTransform hpBarRectTransform;
    private Slider hpValue;

    // Update is called once per frame
    void Update()
    {
        SetPos();
    }

    public void Init()
    {
        mainCamera = Camera.main;
        hpBar = gameObject.transform.GetChild(0).gameObject;
        enemy = gameObject.transform.parent.gameObject;
        hpBarRectTransform = hpBar.transform.GetComponent<RectTransform>();
        hpValue = hpBar.GetComponent<Slider>();
    }

    void SetPos()
    {
        offset = new Vector3(0f, 0.5f, 0f);
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(enemy.transform.position + offset);
        hpBarRectTransform.position = screenPosition;
    }
    public void UpDateMaxHPValue(int value)
    {
        hpValue.maxValue = value;
    }
    public void UpdateHPBarValue(int value)
    {
        hpValue.value = value;
    }

    public void OnDestroy()
    {
        Destroy(gameObject);
    }
}
