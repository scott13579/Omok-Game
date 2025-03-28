using UnityEngine;
using TMPro;
using System;

public class ConfirmPanelController : PanelController
{
    [SerializeField] private TextMeshProUGUI confirmMessageText; // 메시지 표시
    private Action onConfirmAction; // 확인 버튼 클릭 시 실행할 동작
    private Action onCancelAction;  // 취소 버튼 클릭 시 실행할 동작

    /// <summary>
    /// ConfirmPanel을 설정하는 메서드 (GameManager에서 호출)
    /// </summary>
    /// <param name="message">패널에 표시할 메시지</param>
    /// <param name="confirmAction">확인 버튼을 눌렀을 때 실행할 동작</param>
    /// <param name="cancelAction">취소 버튼을 눌렀을 때 실행할 동작</param>
    public void Show(string message, Action confirmAction, Action cancelAction = null) // ✅ 수정됨
    {
        confirmMessageText.text = message;
        onConfirmAction = confirmAction;
        onCancelAction = cancelAction;
        ShowPanel();
    }

    /// <summary>
    /// 확인 버튼 클릭 시 호출되는 함수
    /// </summary>
    public void OnClickConfirmButton()
    {
        Debug.Log("확인 버튼 누름");
        onConfirmAction?.Invoke(); // 설정된 동작 실행
        HidePanel(); // 패널 닫기
    }

    /// <summary>
    /// 취소 버튼 클릭 시 호출되는 함수
    /// </summary>
    public void OnClickCancelButton()
    {
        Debug.Log("취소 버튼 누름");
        onCancelAction?.Invoke(); // 취소 시 동작 실행
        HidePanel();
    }
}