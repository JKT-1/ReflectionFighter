using UnityEngine;

public class MenuButton : MonoBehaviour
{
    [SerializeField] GameObject MenuPanel;
    [SerializeField] GameObject StatusPanel;

    public void ShowMenu()
    {
        SoundManager.Instance.PlaySE(21);
        MenuPanel.SetActive(true);
    }
    public void HideMenu()
    {
        SoundManager.Instance.PlaySE(22);
        MenuPanel.SetActive(false);
    }
    public void ShowStatusMenu()
    {
        SoundManager.Instance.PlaySE(21);
        StatusPanel.SetActive(true);
    }
    public void HideStatusMenu()
    {
        SoundManager.Instance.PlaySE(22);
        StatusPanel.SetActive(false);
    }
}
