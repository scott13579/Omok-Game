using System;
using UnityEngine;

/// <summary>
/// 리플레이 패널을 관리하는 컨트롤러.
/// </summary>
public class ReplayPanelController : PanelController
{
    
    [SerializeField] private Transform contentTransform; // Scroll View의 Content
    [SerializeField] private GameObject replayItemPrefab; // 아이템 프리팹
    [SerializeField] private ReplayManager replayManager; // 아이템 프리팹
    
    /// <summary>
    /// '뒤로가기' 버튼을 눌렀을 때 패널을 닫음.
    /// </summary>
    public override void OnClickBackButton()
    {
        base.OnClickBackButton(); // 부모 클래스의 HidePanel() 호출하여 패널 비활성화
    }

    private void Start()
    {
       // 게임 수만큼 ReplayItem 생성
       int gameCount = UserInformations.Instance.GetGameCount();
       for (int i = 1; i < gameCount; i++)
       {
           
       }
    }

    /// <summary>
    /// 리플레이 데이터를 동적으로 추가하는 함수.
    /// </summary>
    public void AddReplay(string result)
    {
        GameObject newItem = Instantiate(replayItemPrefab, contentTransform);
        ReplayItem replayItem = newItem.GetComponent<ReplayItem>();
        replayItem.SetReplayData("vs CPU", result);
    }
}