using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SignupPanelController : MonoBehaviour
{
    [SerializeField] private TMP_InputField idInputField;
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private TMP_InputField confirmPasswordInputField;
    
    [SerializeField] private Button profileImageButton;
    [SerializeField] private Button signupButton;
    
    [SerializeField] private GameObject checkSignPanel;
    [SerializeField] private GameObject signinPanel;

    /// <summary>
    /// 회원가입 버튼을 눌렀을 때 동작
    /// </summary>
    public void OnClickSignupButton()
    {
        string id = idInputField.text;
        string password = passwordInputField.text;
        string confirmPassword = confirmPasswordInputField.text;

        // 빈 칸 확인
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
        {
            ShowCheckPanel("빈 칸을 모두 입력해주세요.");
            return;
        }
        // 비밀번호 확인
        else if (password != confirmPassword)
        {
            ShowCheckPanel("패스워드가 동일하지 않습니다.", () =>
            {
                passwordInputField.text = "";
                confirmPasswordInputField.text = "";
            });
            return;
        }
        // 이미 있는 아이디인지 확인
        else if (PlayerPrefs.HasKey(id))
        {
            ShowCheckPanel("이미 존재하는 ID입니다.", () => { idInputField.text = ""; });
            return;
        }

        // 계정 생성
        UserData newUserData = new UserData()
        {
            userPassword = password,
            coin = 500,
            score = 0,
            tier = 18,
            isPlayBGM = true,
            isPlaySFX = true
        };
        
        PlayerPrefs.SetString(id, JsonUtility.ToJson(newUserData));
        PlayerPrefs.Save();
        
        ShowCheckPanel("회원가입이 완료되었습니다.", () =>
        {
            Instantiate(signinPanel, transform.parent);
            Destroy(this.gameObject);
        });
    }

    /// <summary>
    /// 확인 창 생성
    /// </summary>
    /// <param name="message">확인 창 메세지</param>
    /// <param name="onConfirm"></param>
    private void ShowCheckPanel(string message, Action onConfirm = null)
    {
        var checkSignupPanelObj = Instantiate(checkSignPanel, transform);
        var checkSignPanelController = checkSignupPanelObj.GetComponent<CheckSignPanelController>();
        checkSignPanelController.SetUp(message, onConfirm);
    }

    // 뒤로 가기 버튼
    public void OnClickBackButton()
    {
        Instantiate(signinPanel, transform.parent);
        
        Destroy(this.gameObject);
    }
}
