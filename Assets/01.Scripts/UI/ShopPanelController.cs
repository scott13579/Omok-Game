using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// 상점 패널을 관리하는 컨트롤러.
/// </summary>
public class ShopPanelController : PanelController
{
    [SerializeField] private GameObject coinPurchaseMessagePrefab;
    [SerializeField] private Transform canvasTransform;
    
    /// <summary>
    /// '뒤로가기' 버튼을 눌렀을 때 패널을 닫음.
    /// </summary>
    public override void OnClickBackButton()
    {
        base.OnClickBackButton(); // 부모 클래스의 HidePanel() 호출하여 패널 비활성화
    }

    public void OnClickShopItemButton(int index)
    {
        switch (index)
        {
            case 0:
                Debug.Log("광고 보고 코인 100개 추가");
                // ✅ CoinPanelController에서 코인 증가 처리 (UI까지 자동 업데이트)
                FindObjectOfType<CoinPanelController>()?.AddCoin(1);
                ShowCoinPurchaseMessage(); 
                break;
            case 1:
                Debug.Log("코인 100개 구매");
                // ✅ CoinPanelController에서 코인 증가 처리 (UI까지 자동 업데이트)
                FindObjectOfType<CoinPanelController>()?.AddCoin(1);
                ShowCoinPurchaseMessage(); 
                break;
        }
    }
    
    private void ShowCoinPurchaseMessage()
    {
        GameObject msgObj = Instantiate(coinPurchaseMessagePrefab, canvasTransform);
        TMP_Text msgText = msgObj.GetComponent<TMP_Text>();
        RectTransform rect = msgObj.GetComponent<RectTransform>();
        
        rect.anchoredPosition = new Vector2(0, -100);
        msgText.alpha = 0f;
        
        Sequence seq = DOTween.Sequence();
        seq.Append(msgText.DOFade(1f, 0.3f)) // 페이드 인
            .Join(rect.DOAnchorPosY(rect.anchoredPosition.y + 50f, 0.5f)) // 위로 떠오름
            .AppendInterval(1.0f) // 유지
            .Append(msgText.DOFade(0f, 0.5f)) // 페이드 아웃
            .OnComplete(() => Destroy(msgObj));
    }
}