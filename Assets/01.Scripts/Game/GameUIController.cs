using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroupA;
    [SerializeField] private CanvasGroup canvasGroupB;
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private TMP_Text tierText;
    [SerializeField] private TMP_Text aiDifficultyText;
    //[SerializeField] private CanvasGroup gameOverButton;
    
    private TierManager _tierManager;

    public enum GameUIMode
    {
        Init,
        TurnA,
        TurnB,
        
        GameOver
    }
    
    private const float DisableAlpha = 0.5f;
    private const float EnableAlpha = 1f;

    public void InitializeUserUI()
    {
        var user = UserInformations.Instance;
        int tier = user.GetTier();
    
        nicknameText.text = user.GetUserName();
        tierText.text = $"{tier}급";

        // 티어에 따라 AI 난이도 텍스트 설정
        if (tier >= 1 && tier <= 7)
        {
            aiDifficultyText.text = "고급";
        }
        else if (tier >= 8 && tier <= 13)
        {
            aiDifficultyText.text = "중급";
        }
        else if (tier >= 14 && tier <= 18)
        {
            aiDifficultyText.text = "초급";
        }
    }
    
    public void SetGameUIMode(GameUIMode mode)
    {
        switch (mode)
        {
            case GameUIMode.Init:
                canvasGroupA.gameObject.SetActive(true);
                canvasGroupB.gameObject.SetActive(true);
                //gameOverButton.gameObject.SetActive(false);
                
                canvasGroupA.alpha = DisableAlpha;
                canvasGroupB.alpha = DisableAlpha;
                break;
            case GameUIMode.TurnA:
                canvasGroupA.gameObject.SetActive(true);
                canvasGroupB.gameObject.SetActive(true);
                //gameOverButton.gameObject.SetActive(false);
                
                canvasGroupA.alpha = EnableAlpha;
                canvasGroupB.alpha = DisableAlpha;
                break;
            case GameUIMode.TurnB:
                canvasGroupA.gameObject.SetActive(true);
                canvasGroupB.gameObject.SetActive(true);
                //gameOverButton.gameObject.SetActive(false);
                
                canvasGroupA.alpha = DisableAlpha;
                canvasGroupB.alpha = EnableAlpha;
                break;
            //오목에서는 승 무 패 모두 생각해야함.
            //추가로 백돌 승과 같은 문구도 SetActive 추가필요? 혹은 다른 방식 생각 가능.
            case GameUIMode.GameOver:
                /*canvasGroupA.gameObject.SetActive(false);
                canvasGroupB.gameObject.SetActive(false);*/
                //gameOverButton.gameObject.SetActive(true);
                
                
                canvasGroupA.alpha = DisableAlpha;
                canvasGroupB.alpha = DisableAlpha;
                break;
           
        }
    }

    //아래는 게임매니저가 있어야 동작함. 하지만 게임매니저를 넣으면 다른것들까지 넣어줘야 오류가 발생하지 않음.
    /*public void OnClickGameOverButton()
    {
        GameManager.Instance.OpenConfirmPanel("게임을 종료하시겠습니까?", () =>
        {
            GameManager.Instance.ChangeToMainScene();
        });
    }

    public void OnClickSettingsButton() 
    {
        GameManager.Instance.OpenSettingsPanel();
    }*/
    
    public void OnClickBackButton()
    {
        _tierManager = FindObjectOfType<TierManager>();
        var timer = FindObjectOfType<GoyaTimer>();
    
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager.Instance가 null입니다!");
            return;
        }

        timer?.PauseTimer(); // 타이머 일시 정지

        GameManager.Instance.OpenConfirmPanel(
            "게임을 기권하시겠습니까?",
            onConfirmButtonClick: () =>
            {
                _tierManager.ShowGameOverScreen(GameManager.GameResult.Lose, () =>
                {
                    GameManager.Instance.ChangeToMainScene();
                });
            },
            onCancelButtonClick: () =>
            {
                timer?.StartTimer(); // 취소 시 타이머 재시작
            });
    }
}
