using DG.Tweening;
using TMPro;
using UnityEngine;

public class TextDamageRateController : MonoBehaviour
{
    float destroyTime = 1;
    GameObject target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ñcÇÁÇÒÇ≈è¡Ç¶ÇÈ
        transform.DOScale(new Vector2(1, 1), destroyTime / 2)
            .SetRelative().
            OnComplete(() => Destroy(gameObject));
    }

    //èâä˙âª
    public void Init(GameObject target, float damageRate)
    {
        this.target = target;
        TextMeshProUGUI text = GetComponent<TextMeshProUGUI>();

        text.text = "" + (int)damageRate+"%UP";

        if (!target) return;

        Vector3 pos = RectTransformUtility.WorldToScreenPoint(Camera.main, target.transform.position);
        transform.position = pos;
    }
}
