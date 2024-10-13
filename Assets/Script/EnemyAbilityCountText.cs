using UnityEngine;
using UnityEngine.UI;

public class EnemyAbilityCountText : MonoBehaviour
{
    [SerializeField] GameObject abilityCountTextObj;
    [SerializeField] GameObject enemy;

    public Vector3 offset;
    private Camera mainCamera;
    private RectTransform abilityCountTextRect;
    private Text abilityCountText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Init();
    }

    // Update is called once per frame
    void Update()
    {
        SetPos();
    }

    void Init()
    {
        mainCamera = Camera.main;
        abilityCountTextObj = gameObject.transform.GetChild(0).gameObject;
        enemy = gameObject.transform.parent.gameObject;
        abilityCountTextRect = abilityCountTextObj.transform.GetComponent<RectTransform>();
    }

    void SetPos()
    {
        offset = new Vector3(0.5f, -0.5f, 0f);
        Vector3 screenPosition = mainCamera.WorldToScreenPoint(enemy.transform.position + offset);
        abilityCountTextRect.position = screenPosition;
    }

    public void OnDestroy()
    {
        Destroy(gameObject);
    }

    public void UpdateAbilityText(string s)
    {
        abilityCountText.text = s; 
    }
}
