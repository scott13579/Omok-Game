using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainPanelController : MonoBehaviour
{
    [SerializeField] private Transform canvasTransform;
    [SerializeField] private Image selectedImage;
    private string _selectedProfileId;
    
    [Header("Text")]
    [SerializeField] private TMP_Text tierText;
    [SerializeField] private TMP_Text nicknameText;
    
    [Header("Button")]
    [SerializeField] private Button gameStartButton;
    
    [Header("Prefabs")]
    [SerializeField] private GameObject replayPanelPrefab;
    [SerializeField] private GameObject rankingPanelPrefab;
    [SerializeField] private GameObject shopPanelPrefab;
    [SerializeField] private GameObject settingsPanelPrefab;
    [SerializeField] private GameObject signinPanelPrefab;
    [SerializeField] private GameObject notEnoughCoinTextPrefab;

    private void Start()
    {
        if (string.IsNullOrEmpty(UserInformations.Instance.GetUserId()))
        {
            Instantiate(signinPanelPrefab, canvasTransform);
        }
        else
        {
            Debug.Log("자동 로그인된 유저: " + UserInformations.Instance.GetUserId());
            UpdateUserInfoUI(); // 자동 로그인 시에도 정보 반영
        }
    }

    /// <summary>
    /// User Profile 갱신해주는 함수
    /// </summary>
    public void UpdateUserInfoUI()
    {
        var user = UserInformations.Instance;
        nicknameText.text = user.GetUserName();
        tierText.text = $"Tier {user.GetTier()}"; // 혹은 사용자 포맷
        _selectedProfileId = user.GetUserProfileImageId();
        
        Sprite sprite = Resources.Load<Sprite>($"Profiles/{_selectedProfileId}");
        if (sprite != null)
        {
            selectedImage.sprite = sprite;
        }
    }
    
    public void OnClickPlayButton()
    {
        gameStartButton.interactable = false; // 버튼 비활성화

        int currentCoin = UserInformations.Instance.GetCoin();

        if (currentCoin >= 100)
        {
            FindObjectOfType<CoinPanelController>().RemoveCoin(() =>
            {
                Debug.Log("코인 차감 애니메이션 완료, 게임 시작!");
                GameManager.Instance.ChangeToGameScene(GameManager.GameType.SinglePlayer);
            });
        }
        else
        {
            Debug.Log("코인이 부족합니다");
            ShowNotEnoughCoinMessage();
            gameStartButton.interactable = true; // 실패 시 버튼 다시 활성화
        }
    }
    
    private void ShowNotEnoughCoinMessage()
    {
        GameObject msgObj = Instantiate(notEnoughCoinTextPrefab, canvasTransform);
        TMP_Text msgText = msgObj.GetComponent<TMP_Text>();
        RectTransform rect = msgObj.GetComponent<RectTransform>();

        // 초기 위치 설정 (원하는 위치로 조정 가능)
        rect.anchoredPosition = new Vector2(0, 200); // 예: 화면 중앙 아래쪽
        msgText.alpha = 0f;

        // 애니메이션 시퀀스
        Sequence seq = DOTween.Sequence();
        seq.Append(msgText.DOFade(1f, 0.3f)) // 페이드 인
            .Join(rect.DOAnchorPosY(rect.anchoredPosition.y + 50f, 0.5f)) // 위로 떠오름
            .AppendInterval(1.0f)
            .Append(msgText.DOFade(0f, 0.5f)) // 페이드 아웃
            .OnComplete(() => Destroy(msgObj));
    }
    
    #region Main Menu 버튼 클릭 함수

    public void OnClickReplayButton()
    {
        Instantiate(replayPanelPrefab, canvasTransform);
    }
    public void OnClickShopButton()
    {
        Instantiate(shopPanelPrefab, canvasTransform);
    }

    public void OnClickRankingButton()
    {
        Instantiate(rankingPanelPrefab, canvasTransform);
    }

    public void OnClickSettingsButton()
    {
        Instantiate(settingsPanelPrefab, canvasTransform);
    }
    #endregion
}