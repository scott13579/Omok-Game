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
    
    [SerializeField] private Image profileImage;
    
    [SerializeField] private Button profileImageButton;
    [SerializeField] private Button signupButton;
    [SerializeField] private Button basicProfileSelectionButton;
    [SerializeField] private Button firstProfileSelectionButton;
    [SerializeField] private Button secprofileSelectionButton;
    
    [SerializeField] private GameObject checkSignPanel;
    [SerializeField] private GameObject signinPanel;
    [SerializeField] private GameObject profileSelectionPanel;

    private string[] _profileIds = { "profile-Image-Basic", "Profile-Image1", "Profile-Image2" };
    private string _selectedProfileId  = "profile-Image-Basic";

    private void Start()
    {
        profileSelectionPanel.SetActive(false);
    }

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
        // 이메일 형식 검증
        else if (!IsValidEmail(id))
        {
            ShowCheckPanel("올바르지 않은 이메일 형식입니다.", () => { idInputField.text = ""; });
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
            isPlayBGM = true,
            isPlaySFX = true,
            profileImageId = _selectedProfileId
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
    
    /// <summary>
    /// 한글 완성 여부 체크
    /// </summary>
    /// <param name="text">닉네임</param>
    /// <returns>완성된 한글인지 아닌지</returns>
    private bool IsValidHangul(string text)
    {
        // 완성된 한글(가-힣)과 영어, 숫자만 허용
        string pattern = @"^[가-힣a-zA-Z0-9]+$";
        return Regex.IsMatch(text, pattern);
    }

    /// <summary>
    /// 아이디가 이메일 형식인지 체크
    /// </summary>
    /// <param name="email">Id</param>
    /// <returns>이메일 형식인지 아닌지</returns>
    private bool IsValidEmail(string email)
    {
        // 이메일 형식 체크
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }

    // 뒤로 가기 버튼
    public void OnClickBackButton()
    {
        Instantiate(signinPanel, transform.parent);
        
        Destroy(this.gameObject);
    }

    public void OnClickProfileButton()
    {
        profileSelectionPanel.SetActive(true);
    }
    
    public void SelectedProfile(int index)
    {
        _selectedProfileId = _profileIds[index];
        UpdateProfileImage();
        profileSelectionPanel.SetActive(false);
    }

    private void UpdateProfileImage()
    {
        Sprite sprite = Resources.Load<Sprite>($"Profiles/{_selectedProfileId}");
        if (sprite != null)
        {
            profileImage.sprite = sprite;
        }
    }
}
