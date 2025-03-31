using System;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ReplayItem : MonoBehaviour
{
    [SerializeField] private TMP_Text matchText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private GameObject replayPanel;
    
    private Canvas _canvas;
    private int _gameCount;
    private ReplayManager _replayManager;

    private void Start()
    {
        _canvas = FindObjectOfType<Canvas>();
    }

    /// <summary>
    /// 리플레이 정보를 설정하는 함수.
    /// </summary>
    public void SetReplayData(int gameCount, string opponent, string result)
    {
        this._gameCount = gameCount;
        matchText.text = opponent;  // 예: "vs CPU"
        resultText.text = result;   // 예: "승리", "무승부", "패배"
    }

    public void OnClickReplayButton()
    {
        CreateReplayGame();
        
        if (_replayManager != null)
        {
            _replayManager.StartReplay(_gameCount); // ReplayManager에 gameCount 전달
        }
    }

    private void CreateReplayGame()
    {
        var replayPanelObj = Instantiate(replayPanel, _canvas.transform);
        _replayManager = replayPanelObj.GetComponent<ReplayManager>();
    }
}