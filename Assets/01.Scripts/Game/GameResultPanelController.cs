using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameResultPanelController : MonoBehaviour
{
    [SerializeField] private GameObject gameWinText;
    [SerializeField] private GameObject gameLoseText;
    [SerializeField] private GameObject gameDrawText;
    
    [SerializeField] private TMP_Text currentTierText;
    [SerializeField] private TMP_Text promotionScoreText;
    [SerializeField] private TMP_Text demotionScoreText;
    [SerializeField] private TMP_Text gameLeftForPromotionText;

    [SerializeField] private Image rightGaugeImage;
    [SerializeField] private Image leftGaugeImage;

    [SerializeField] private Button confirmButton;

    /// <summary>
    /// 패널 초기화
    /// </summary>
    public void InitializePanel(int score, int tier)
    {
        gameWinText.SetActive(false);
        gameLoseText.SetActive(false);
        gameDrawText.SetActive(false);
        
        demotionScoreText.text = "-30";
        
        leftGaugeImage.fillAmount = 0;
        rightGaugeImage.fillAmount = 0;
    }

    /// <summary>
    /// 텍스트 정보 업데이트
    /// </summary>
    private void UpdateText(int score, int tier, int promotionPoints)
    {
        currentTierText.text = $"현재 급수 : {tier.ToString()}";
        
        if (tier > 1)
        {
            promotionScoreText.text = (promotionPoints * 10).ToString();
            
            gameLeftForPromotionText.text =
                $"{promotionPoints - score} 게임 승라히면 승급합니다";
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
    private void UpdateFillImage(int score, int tier, int promotionPoints)
    {
        if (score >= 0)
        {
            leftGaugeImage.fillAmount = 0;
            rightGaugeImage.fillAmount = (float)score / promotionPoints;
        }
        else
        {
            leftGaugeImage.fillAmount = Mathf.Abs((float)score) / 3;
            rightGaugeImage.fillAmount = 0;
        }
    }

    /// <summary>
    /// 게임 결과 화면
    /// </summary>
    /// <param name="gameResultType">게임 결과 종류</param>
    /// <param name="score">게임 종료 후 점수</param>
    /// <param name="tier">게임 종료 후 급수</param>
    /// <param name="promotionPoints">필요 승급 포인트</param>
    public void ShowGameResult(TierManager.GameResultType gameResultType, int score, int tier, int promotionPoints)
    {
        InitializePanel(score, tier);

        switch (gameResultType)
        {
            case TierManager.GameResultType.Win:
                gameWinText.SetActive(true);
                break;
            case TierManager.GameResultType.Lose:
                gameLoseText.SetActive(true);
                break;
            case TierManager.GameResultType.Draw:
                gameDrawText.SetActive(true);
                break;
        }
        
        UpdateText(score, tier, promotionPoints);

        UpdateFillImage(score, tier, promotionPoints);
    }

    // 메인 씬으로 변경
    public void OnClickConfirmButton()
    {
        // SceneManager.LoadScene()
    }
}
