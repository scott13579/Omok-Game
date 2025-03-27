using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// 상점 패널을 관리하는 컨트롤러.
/// </summary>
public class ShopPanelController : PanelController
{
    [SerializeField] private GameObject coinPurchaseMessagePrefab;         // 기본 메시지 프리팹 (100개용)
    [SerializeField] private GameObject coinPurchase10000MessagePrefab;    // 10000개 전용 프리팹
    [SerializeField] private Transform canvasTransform;

    /// <summary>
    /// '뒤로가기' 버튼을 눌렀을 때 패널을 닫음.
    /// </summary>
    public override void OnClickBackButton()
    {
        base.OnClickBackButton();
    }

    /// <summary>
    /// 상점 아이템 버튼 클릭 처리
    /// </summary>
    public void OnClickShopItemButton(int index)
    {
        switch (index)
        {
            case 0:
                Debug.Log("광고 보고 코인 100개 추가");
                FindObjectOfType<CoinPanelController>()?.AddCoin(1);
                ShowCoinPurchaseMessage(coinPurchaseMessagePrefab);
                break;
            case 1:
                Debug.Log("코인 100개 구매");
                FindObjectOfType<CoinPanelController>()?.AddCoin(1);
                ShowCoinPurchaseMessage(coinPurchaseMessagePrefab);
                break;
            case 2:
                Debug.Log("코인 10000개 구매");
                FindObjectOfType<CoinPanelController>()?.AddCoinExact(10000);
                ShowCoinPurchaseMessage(coinPurchase10000MessagePrefab); // 🎯 전용 메시지
                break;
        }
    }

    /// <summary>
    /// 메시지 프리팹을 띄우는 애니메이션 함수
    /// </summary>
    private void ShowCoinPurchaseMessage(GameObject messagePrefab)
    {
        GameObject msgObj = Instantiate(messagePrefab, canvasTransform);
        TMP_Text msgText = msgObj.GetComponent<TMP_Text>();
        RectTransform rect = msgObj.GetComponent<RectTransform>();

        rect.anchoredPosition = new Vector2(0, -100);
        msgText.alpha = 0f;

        Sequence seq = DOTween.Sequence();
        seq.Append(msgText.DOFade(1f, 0.3f))                            // 페이드 인
            .Join(rect.DOAnchorPosY(rect.anchoredPosition.y + 50f, 0.5f)) // 위로 이동
            .AppendInterval(1.0f)                                       // 유지
            .Append(msgText.DOFade(0f, 0.5f))                           // 페이드 아웃
            .OnComplete(() => Destroy(msgObj));                        // 제거
    }
}
