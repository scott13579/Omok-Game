using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameResultPanelController : MonoBehaviour
{
    [SerializeField] private GameObject gameWinText;
    [SerializeField] private GameObject gameLoseText;
    [SerializeField] private TMP_Text currentTierText;
    
    [SerializeField] private TMP_Text promotionScoreText;
    [SerializeField] private TMP_Text demotionScoreText;
    [SerializeField] private TMP_Text gameLeftForPromotionText;

    [SerializeField] private Image rightGaugeImage;
    [SerializeField] private Image leftGaugeImage;

    [SerializeField] private Button confirmButton;
    
    private TierManager _tierManager;


    private void Awake()
    {
        _tierManager = GetComponent<TierManager>();
    }

    private void Start()
    {
        InitializePanel();
    }

    /// <summary>
    /// 패널 초기화
    /// </summary>
    private void InitializePanel()
    {
        gameWinText.SetActive(false);
        gameLoseText.SetActive(false);
        
        UpdateText();
        demotionScoreText.text = "-30";
        
        leftGaugeImage.fillAmount = 0;
        rightGaugeImage.fillAmount = 0;
    }

    /// <summary>
    /// 텍스트 정보 업데이트
    /// </summary>
    private void UpdateText()
    {
        currentTierText.text = $"현재 급수 : {_tierManager.currentTier.ToString()}";
        
        if (_tierManager.currentTier > 1)
        {
            promotionScoreText.text = (_tierManager.GetPromotionPoints(_tierManager.currentTier) * 10).ToString();
            
            gameLeftForPromotionText.text =
                $"{(_tierManager.GetPromotionPoints(_tierManager.currentTier) - _tierManager.currentScore)} 게임 승라히면 승급합니다";
        }
        else
        {
            promotionScoreText.text = "최고 등급";
            
            gameLeftForPromotionText.text = "더 이상 승급 할 수 없습니다.";
        }
    }
    
    /// <summary>
    /// 게이지 바 정보 업데이트 
    /// </summary>
    private void UpdateFillImage()
    {
        if (_tierManager.currentScore >= 0)
        {
            leftGaugeImage.fillAmount = 0;
            rightGaugeImage.fillAmount = (float)_tierManager.currentScore / _tierManager.GetPromotionPoints(_tierManager.currentTier);
        }
        else if (_tierManager.currentScore < 0)
        {
            leftGaugeImage.fillAmount = Mathf.Abs((float)_tierManager.currentScore) / 3;
            rightGaugeImage.fillAmount = 0;
        }
    }
    
    /// <summary>
    /// 게임 결과 화면
    /// </summary>
    /// <param name="isWin">게임 승패</param>
    private void ShowGameResult(bool isWin)
    {
        InitializePanel();

        if (isWin)
        {
            _tierManager.UpdateTier(true);
            gameWinText.SetActive(true);
        }
        else
        {
            _tierManager.UpdateTier(false);
            gameLoseText.SetActive(true);
        }
        
        UpdateText();

        UpdateFillImage();
    }
    
    public void ClickWinButton()
    {
        ShowGameResult(true);
    }
    
    public void ClickLoseButton()
    {
        ShowGameResult(false);
    }
}
