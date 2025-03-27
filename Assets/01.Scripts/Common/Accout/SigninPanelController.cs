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
            UserInformations.Instance.InitalizeUser(id, storedData);

            Debug.Log($"현재 유저 : {UserInformations.Instance.GetUserId()}, \n 현재 코인 : {storedData.coin}");

            // 유저 정보 UI 갱신
            MainPanelController mainPanel = FindObjectOfType<MainPanelController>();
            if (mainPanel != null)
            {
                mainPanel.UpdateUserInfoUI();
            }
            
            // 코인 정보 갱신
            CoinPanelController coinPanel = FindObjectOfType<CoinPanelController>();
            if (coinPanel != null)
            {
                coinPanel.InitCoinCount(UserInformations.Instance.GetCoin()); // 코인 UI 초기화
            }

            ShowCheckPanel("로그인에 성공했습니다.", () =>
            {
                Destroy(this.gameObject); // SigninPanel 제거
                AudioManager.Instance.InitAudio();
            });
        }
    }
    
    private void ShowCheckPanel(string message, Action onConfirm = null)
    {
        var checkSignupPanelObj = Instantiate(checkSignPanel, transform);
        var checkSignPanelController = checkSignupPanelObj.GetComponent<CheckSignPanelController>();
        checkSignPanelController.SetUp(message, onConfirm);
    }
}
