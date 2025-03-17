using UnityEngine;

/// <summary>
/// 모든 패널의 기본 컨트롤러 클래스.
/// 패널의 공통적인 기능(열기, 닫기)을 정의한다.
/// </summary>
public class PanelController : MonoBehaviour
{
    /// <summary>
    /// 패널을 활성화하여 보여줌.
    /// </summary>
    public void ShowPanel()
    {
        gameObject.SetActive(true);
    }

    /// <summary>
    /// 패널을 비활성화하여 숨김.
    /// </summary>
    public void HidePanel()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// '뒤로가기' 버튼 클릭 시 호출되는 메서드.
    /// 기본적으로 패널을 닫는 역할을 수행한다.
    /// </summary>
    public virtual void OnClickBackButton()
    {
        HidePanel();
    }
}
/*
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(CanvasGroup))]
public class PanelController : MonoBehaviour
{
    [SerializeField] private RectTransform panelRectTransform;      // 팝업창
    
    private CanvasGroup _backgroundCanvasGroup;                     // 뒤에 시커먼 배경
    
    public delegate void PanelControllerHideDelegate();
    
    private void Awake()
    {
        _backgroundCanvasGroup = GetComponent<CanvasGroup>();
    }

    /// <summary>
    /// Panel 표시 함수
    /// </summary>
    public void Show()
    {
        _backgroundCanvasGroup.alpha = 0;
        panelRectTransform.localScale = Vector3.zero;
        
        _backgroundCanvasGroup.DOFade(1, 0.3f).SetEase(Ease.Linear);
        panelRectTransform.DOScale(1, 0.3f).SetEase(Ease.OutBack);
    }

    /// <summary>
    /// Panel 숨기기 함수
    /// </summary>
    public void Hide(PanelControllerHideDelegate hideDelegate = null)
    {
        _backgroundCanvasGroup.alpha = 1;
        panelRectTransform.localScale = Vector3.one;
        
        _backgroundCanvasGroup.DOFade(0, 0.3f).SetEase(Ease.Linear);
        panelRectTransform.DOScale(0, 0.3f)
            .SetEase(Ease.InBack).OnComplete(() =>
            {
                hideDelegate?.Invoke();
                Destroy(gameObject);
            });
    }
}
*/
