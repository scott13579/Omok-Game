using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CheckSignPanelController : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private Button confirmButton;

    private Action _onConfirm;
    
    public void SetUp(string text, Action onConfirmCallBack)
    {
        this.text.text = text;
        _onConfirm = onConfirmCallBack;
        confirmButton.onClick.AddListener(OnClickConfirmButton);
    }
    
    public void OnClickConfirmButton()
    {
        _onConfirm?.Invoke();
        Destroy(this.gameObject);
    }
}
