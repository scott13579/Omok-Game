using UnityEngine;
using TMPro;
using System;

public class ConfirmPanelController : PanelController
{
    [SerializeField] private TextMeshProUGUI confirmMessageText; // 상황에 맞게 변경될 텍스트
    private Action onConfirmAction; // 확인 버튼 클릭 시 실행될 동작

    /// <summary>
    /// ConfirmPanel을 설정하고 보여주는 메서드
    /// </summary>
    /// <param name="message">패널에 표시할 메시지</param>
    /// <param name="confirmAction">확인 버튼을 눌렀을 때 실행할 동작</param>
    public void SetupPanel(string message, Action confirmAction)
    {
        confirmMessageText.text = message; // 메시지 변경
        onConfirmAction = confirmAction;  // 확인 버튼 동작 설정
        ShowPanel(); // 패널 열기
    }

    /// <summary>
    /// 확인 버튼 눌렀을 때
    /// </summary>
    public void OnClickConfirmButton()
    {
        Debug.Log("확인 버튼 누름");
        onConfirmAction?.Invoke(); // 설정된 동작 실행
        HidePanel();
    }
    
    /// <summary>
    /// 취소 버튼 눌렀을 때
    /// </summary>
    public void OnClickCancelButton()
    {
        Debug.Log("취소 버튼 누름");
        HidePanel();
    }
}
/*
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;

public class ConfirmPanelController : PanelController
{
    [SerializeField] private TMP_Text messageText;

    public delegate void OnConfirmButtonClick();
    private OnConfirmButtonClick onConfirmButtonClick;

    public void Show(string message, OnConfirmButtonClick onConfirmButtonClick)
    {
        messageText.text = message;
        this.onConfirmButtonClick = onConfirmButtonClick;
        base.Show();
    }
    
    /// <summary>
    /// Confirm 버튼 클릭시 호출되는 함수
    /// </summary>
    public void OnClickConfirmButton()
    {
        Hide(() => onConfirmButtonClick?.Invoke());
    }

    /// <summary>
    /// X 버튼 클릭시 호출되는 함수
    /// </summary>
    public void OnClickCloseButton()
    {
        Hide();
    }
}
TestMain
*/
