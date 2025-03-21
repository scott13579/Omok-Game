using UnityEngine;

/// <summary>
/// 상점 패널을 관리하는 컨트롤러.
/// </summary>
public class ShopPanelController : PanelController
{
    /// <summary>
    /// '뒤로가기' 버튼을 눌렀을 때 패널을 닫음.
    /// </summary>
    public override void OnClickBackButton()
    {
        base.OnClickBackButton(); // 부모 클래스의 HidePanel() 호출하여 패널 비활성화
    }

    public void OnClickShopItemButton(int index)
    {
        switch (index)
        {
            case 0:
                Debug.Log("광고 보고 코인 100개 추가");
                break;
            case 1:
                Debug.Log("코인 100개 구매");
                break;
        }
    }
}