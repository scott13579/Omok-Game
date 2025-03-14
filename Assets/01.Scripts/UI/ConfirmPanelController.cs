using UnityEngine;
using TMPro;

public class ConfirmPanelController : PanelController
{
    
    public void OnClickConfirmButton()
    {
        Debug.Log("확인 버튼 누름");
        HidePanel();
        // TODO: 확인 버튼 눌렀을 때의 동작 구현 (ex. 게임 종료, 기권, 기보 보기 종료 등)
    }
    
    public void OnClickCancelButton()
    {
        Debug.Log("취소 버튼 누름");
        HidePanel();
    }
}