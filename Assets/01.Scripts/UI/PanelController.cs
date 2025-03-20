using UnityEngine;
using DG.Tweening;

public class PanelController : MonoBehaviour
{
    private CanvasGroup canvasGroup; // 페이드 효과를 위한 CanvasGroup

    private void Awake()
    {
        // CanvasGroup 추가
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        ShowPanel();
    }

    /// <summary>
    /// 패널을 활성화하여 보여줌 (페이드 인 효과)
    /// </summary>
    public void ShowPanel()
    {
        gameObject.SetActive(true);

        // 페이드 인 애니메이션
        canvasGroup.alpha = 0;
        canvasGroup.DOFade(1, 0.3f);
    }

    /// <summary>
    /// 패널을 완전히 제거 (페이드 아웃 후 Destroy)
    /// </summary>
    public void HidePanel()
    {
        // 페이드 아웃 애니메이션 후 삭제
        canvasGroup.DOFade(0, 0.3f).OnComplete(() => Destroy(gameObject));
    }

    /// <summary>
    /// '뒤로가기' 버튼 클릭 시 패널을 삭제함.
    /// </summary>
    public virtual void OnClickBackButton()
    {
        HidePanel();
    }
}