using UnityEngine;

public class PanelController : MonoBehaviour
{
    public void ShowPanel()
    {
        gameObject.SetActive(true);
    }

    public void HidePanel()
    {
        gameObject.SetActive(false);
    }

    public virtual void OnClickBackButton()
    {
        HidePanel(); // 패널을 닫을 때 HidePanel() 호출
    }
}