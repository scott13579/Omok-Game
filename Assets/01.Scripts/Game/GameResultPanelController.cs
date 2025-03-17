using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameResultPanelController : MonoBehaviour
{
    [SerializeField] private GameObject gameWinText;
    [SerializeField] private GameObject gameLoseText;
    
    [SerializeField] private TMP_Text promotionScoreText;
    [SerializeField] private TMP_Text demotionScoreText;
    [SerializeField] private TMP_Text Text;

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

    private void InitializePanel()
    {
        gameWinText.SetActive(false);
        gameLoseText.SetActive(false);
        
        promotionScoreText.text = (_tierManager.GetPromotionPoints(_tierManager.currentTier) * 10).ToString();
        demotionScoreText.text = "-30";
        
        leftGaugeImage.fillAmount = 0;
        rightGaugeImage.fillAmount = 0;
    }

    private void ShowWinScreen()
    {
        _tierManager.UpdateTier(true);
        gameWinText.SetActive(true);
        
        promotionScoreText.text = (_tierManager.GetPromotionPoints(_tierManager.currentTier) * 10).ToString();
        
        leftGaugeImage.fillAmount = 0;
        rightGaugeImage.fillAmount = (float)_tierManager.currentScore / _tierManager.GetPromotionPoints(_tierManager.currentTier);
    }

    public void ClickWinButton()
    {
        ShowWinScreen();
    }
}
