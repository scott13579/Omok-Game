using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SignupPanelController : MonoBehaviour
{
    [SerializeField] private TMP_InputField idInputField;
    [SerializeField] private TMP_InputField passwordInputField;
    [SerializeField] private TMP_InputField confirmPasswordInputField;
    [SerializeField] private TMP_InputField nickNameInputField;
    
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
        string nickName = nickNameInputField.text;

        // 빈 칸 확인
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword) || string.IsNullOrEmpty(nickName))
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
        // 닉네임 8자리 검사
        else if (nickName.Length > 8)
        {
            ShowCheckPanel("닉네임은 8자 이하로 설정해주세요.", () => { nickNameInputField.text = ""; });
            return;
        }
        // 한글 오타 검사
        else if (!IsValidHangul(nickName))
        {
            ShowCheckPanel("닉네임에 완성되지 않은 \n한글이 포함되어 있습니다.", () => { nickNameInputField.text = ""; });
            return;
        }

        // 계정 생성
        UserData newUserData = new UserData()
        {
            userPassword = password,
            userNickname = nickName,
            coin = 500,
            score = 0,
            tier = 18,
            gameCount = 0,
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
    
    // 한글 완성 여부 체크
    private bool IsValidHangul(string text)
    {
        // 완성된 한글(가-힣)과 영어, 숫자만 허용
        string pattern = @"^[가-힣a-zA-Z0-9]+$";
        return Regex.IsMatch(text, pattern);
    }

    // 뒤로 가기 버튼
    public void OnClickBackButton()
    {
        Instantiate(signinPanel, transform.parent);
        
        Destroy(this.gameObject);
    }
}
