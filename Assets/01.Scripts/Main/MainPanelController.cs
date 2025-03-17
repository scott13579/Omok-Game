using UnityEngine;

/// <summary>
/// 메인 패널을 관리하는 컨트롤러.
/// 여러 개의 패널을 생성 및 관리하며, 버튼을 통해 패널을 활성화할 수 있도록 한다.
/// </summary>
public class MainPanelController : MonoBehaviour
{ 
    [SerializeField] private Transform canvasTransform;
    [SerializeField] private GameObject replayPanelPrefab;
    [SerializeField] private GameObject rankingPanelPrefab;
    [SerializeField] private GameObject shopPanelPrefab;
    [SerializeField] private GameObject settingsPanelPrefab;
    [SerializeField] private GameObject confirmPanelPrefab;
    
    private PanelController replayPanel;
    private PanelController rankingPanel;
    private PanelController shopPanel;
    private PanelController settingsPanel;
    private PanelController confirmPanel;

    /// <summary>
    /// Awake에서 모든 패널을 미리 생성하여 숨긴 상태로 준비한다.
    /// </summary>
    private void Awake()
    {
        replayPanel = Instantiate(replayPanelPrefab, canvasTransform).GetComponent<PanelController>();
        replayPanel.HidePanel();

        rankingPanel = Instantiate(rankingPanelPrefab, canvasTransform).GetComponent<PanelController>();
        rankingPanel.HidePanel();

        shopPanel = Instantiate(shopPanelPrefab, canvasTransform).GetComponent<PanelController>();
        shopPanel.HidePanel();

        settingsPanel = Instantiate(settingsPanelPrefab, canvasTransform).GetComponent<PanelController>();
        settingsPanel.HidePanel();
        
        confirmPanel = Instantiate(confirmPanelPrefab, canvasTransform).GetComponent<PanelController>();
        confirmPanel.HidePanel();
    }

    /// <summary>
    /// 게임 플레이 버튼을 눌렀을 때 실행 (현재는 기능 없음).
    /// </summary>
    public void OnClickPlayButton()
    {
        // TODO: Game Scene으로 이동
    }

    /// <summary>
    /// 리플레이 버튼을 눌렀을 때 리플레이 패널을 열기.
    /// </summary>
    public void OnClickReplayButton()
    {
        replayPanel.ShowPanel();
    }

    /// <summary>
    /// 랭킹 버튼을 눌렀을 때 랭킹 패널을 열기.
    /// </summary>
    public void OnClickRankingButton()
    {
        rankingPanel.ShowPanel();
    }

    /// <summary>
    /// 상점 버튼을 눌렀을 때 상점 패널을 열기.
    /// </summary>
    public void OnClickShopButton()
    {
        shopPanel.ShowPanel();
    }    

    /// <summary>
    /// 설정 버튼을 눌렀을 때 설정 패널을 열기.
    /// </summary>
    public void OnClickSettingsButton()
    {
        settingsPanel.ShowPanel();
    }

    /// <summary>
    /// 확인 패널을 열기.
    /// </summary>
    public void OpenConfirmPanel()
    {
        confirmPanel.ShowPanel();
    }
}
