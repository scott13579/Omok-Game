using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MainPanelController : MonoBehaviour
{
    [SerializeField] private TMP_Text CoinText;
    [SerializeField] private Transform canvasTransform;

    [SerializeField] private GameObject replayPanelPrefab;
    [SerializeField] private GameObject rankingPanelPrefab;
    [SerializeField] private GameObject shopPanelPrefab;
    [SerializeField] private GameObject settingsPanelPrefab;

    public void OnClickPlayButton()
    {
        GameManager.Instance.ChangeToGameScene(GameManager.GameType.SinglePlayer);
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