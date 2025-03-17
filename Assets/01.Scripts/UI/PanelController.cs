using UnityEngine;

/// <summary>
/// 모든 패널의 기본 컨트롤러 클래스.
/// 패널의 공통적인 기능(열기, 닫기)을 정의한다.
/// </summary>
public class PanelController : MonoBehaviour
{
    /// <summary>
    /// 패널을 활성화하여 보여줌.
    /// </summary>
    public void ShowPanel()
    {
        gameObject.SetActive(true);
    }

    /// <summary>
    /// 패널을 비활성화하여 숨김.
    /// </summary>
    public void HidePanel()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// '뒤로가기' 버튼 클릭 시 호출되는 메서드.
    /// 기본적으로 패널을 닫는 역할을 수행한다.
    /// </summary>
    public virtual void OnClickBackButton()
    {
        HidePanel();
    }
}