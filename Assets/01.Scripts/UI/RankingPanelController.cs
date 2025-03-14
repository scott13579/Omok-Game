using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankingPanelController : PanelController
{
    public override void OnClickBackButton()
    {
        // 부모 클래스의 HidePanel() 호출하여 패널 비활성화
        base.OnClickBackButton();
    }
}
