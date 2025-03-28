using System;
using System.Linq;
using UnityEngine;

/// <summary>
/// 리플레이 패널을 관리하는 컨트롤러.
/// </summary>
public class ReplayPanelController : PanelController
{
    
    [SerializeField] private Transform contentTransform; // Scroll View의 Content
    [SerializeField] private GameObject replayItemPrefab; // 아이템 프리팹
    [SerializeField] private ReplayManager replayManager; // ReplayManager 참조
    
    /// <summary>
    /// '뒤로가기' 버튼을 눌렀을 때 패널을 닫음.
    /// </summary>
    public override void OnClickBackButton()
    {
        base.OnClickBackButton(); // 부모 클래스의 HidePanel() 호출하여 패널 비활성화
    }

    private void Start()
    {
        Debug.Log("리플레이 컨트롤러 호출");
        ClearContent();
        
       // 게임 수만큼 ReplayItem 생성
       var gameRecords = UserInformations.Instance.currentUserData.gameRecords;
       
       Debug.Log($"총 게임 수: {gameRecords.Count}, 키: {string.Join(", ", gameRecords.Keys.OrderBy(k => k))}");

       foreach (var gameCount in gameRecords.Keys.OrderByDescending(x=>x))
       {
           GameManager.GameResult result = UserInformations.Instance.GetGameResult(gameCount);
           Debug.Log($"Game {gameCount} 결과: {result}");
           string resultString = result switch
           {
               GameManager.GameResult.Win => "승리",
               GameManager.GameResult.Lose => "패배",
               GameManager.GameResult.Draw => "무승부",
               _ => "기권"
           };
           AddReplay(gameCount, "vs CPU", resultString);
       }
    }

    /// <summary>
    /// 리플레이 데이터를 동적으로 추가하는 함수.
    /// </summary>
    public void AddReplay(int gameCount, string opponent, string result)
    {
        GameObject newItem = Instantiate(replayItemPrefab, contentTransform);
        ReplayItem replayItem = newItem.GetComponent<ReplayItem>();
        replayItem.SetReplayData(gameCount, opponent, result);
    }

    private void ClearContent()
    {
        foreach (Transform child in contentTransform)
        {
            Destroy(child.gameObject);
        }
    }
}