using UnityEngine;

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

    private void Awake()
    {
        // 패널 미리 생성 (비활성화 상태로)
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

    public void OnClickPlayButton()
    {
        // TODO: Game Scene으로 이동
    }

    public void OnClickReplayButton()
    {
        replayPanel.ShowPanel();
    }

    public void OnClickRankingButton()
    {
        rankingPanel.ShowPanel();
    }

    public void OnClickShopButton()
    {
        shopPanel.ShowPanel();
    }    

    public void OnClickSettingsButton()
    {
        settingsPanel.ShowPanel();
    }

    public void OpenConfirmPanel()
    {
        confirmPanel.ShowPanel();
    }
}