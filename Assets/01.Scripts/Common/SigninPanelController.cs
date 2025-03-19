using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SigninPanelController : MonoBehaviour
{
    [SerializeField] private TMP_InputField idInputField;
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private Button signinButton;
    [SerializeField] private Button signupButton;
    
    [SerializeField] private GameObject signupPanel;
    [SerializeField] private GameObject checkSignPanel;
    
    private string _currentUserId;
    private UserData _currnetUserData;

    public void OnClickGoToSignupPanel()
    {
        var signupPanelObj = Instantiate(signupPanel, transform.parent); 
        Destroy(this.gameObject);
    }

    public void OnClickSigninButton()
    {
        string id = idInputField.text;
        string password = passwordInputField.text;

        UserData storedData = JsonUtility.FromJson<UserData>(PlayerPrefs.GetString(id));
        
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(password))
        {
            ShowCheckPanel("ID와 패스워드를 입력해주세요.");
            return;
        }
        else if (!PlayerPrefs.HasKey(id))
        {
            ShowCheckPanel("등록되지 않은 ID입니다.", () =>
            {
                idInputField.text = "";
                passwordInputField.text = "";
            });
        }
        else if (password == storedData.userPassword)
        {
            _currentUserId = id;
            _currnetUserData = storedData;
            ShowCheckPanel("로그인에 성공했습니다.");
            Debug.Log($"코인 : {_currnetUserData.coin}");
            Debug.Log($"점수 : {_currnetUserData.score}");
            Debug.Log($"급수 : {_currnetUserData.tier}");
        }
    }
    
    private void ShowCheckPanel(string message, Action onConfirm = null)
    {
        var checkSignupPanelObj = Instantiate(checkSignPanel, transform);
        var checkSignPanelController = checkSignupPanelObj.GetComponent<CheckSignPanelController>();
        checkSignPanelController.SetUp(message, onConfirm);
    }
}
