using UnityEngine;
using UnityEngine.UI;

public class StatusPanel : MonoBehaviour
{
    [SerializeField] Text lvText;
    [SerializeField] Text hpText;
    [SerializeField] Text atkText;
    [SerializeField] Text defText;
    [SerializeField] Text bonusPointText;
    [SerializeField] Button hpButton;
    [SerializeField] Button atkButton;
    [SerializeField] Button defButton;
    [SerializeField] Slider expSlider;
    [SerializeField] StageSelectManager stageSelectManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetExpSlider();
    }

    // Update is called once per frame
    void Update()
    {
        //‚à‚µƒLƒƒƒ‰’Ç‰Á‚·‚é‚Ü‚Å‚¢‚­‚È‚ç•ÏX
        StatusUpdate();
    }

    public void StatusUpdate()
    {
        lvText.text = stageSelectManager.playerData.Lv.ToString().PadLeft(5);
        hpText.text = stageSelectManager.playerData.MaxHP.ToString().PadLeft(5);
        atkText.text = stageSelectManager.playerData.Attack.ToString().PadLeft(5);
        defText.text = stageSelectManager.playerData.Defense.ToString().PadLeft(5);
        bonusPointText.text = stageSelectManager.playerData.BonusPoint.ToString();
        if(stageSelectManager.playerData.BonusPoint > 0)
        {
            hpButton.gameObject.SetActive(true);
            atkButton.gameObject.SetActive(true);
            defButton.gameObject.SetActive(true);
        }
        else
        {
            hpButton.gameObject.SetActive(false);
            atkButton.gameObject.SetActive(false);
            defButton.gameObject.SetActive(false);
        }
    }

    public void StatusUp(string status)
    {
        PlayerSettings.Instance.StatAllocation(status,StageSelectManager.Instance.playerData);
    }

    public void SetExpSlider()
    {
        expSlider.maxValue = stageSelectManager.playerData.NeedExp;
        expSlider.value = stageSelectManager.playerData.Exp;
    }
}
