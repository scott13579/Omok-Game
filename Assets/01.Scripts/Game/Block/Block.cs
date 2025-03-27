using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class Block : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Sprite whiteStoneSprite;
    [SerializeField] private Sprite blackStoneSprite;
    [SerializeField] private Sprite selectorSprite;
    [SerializeField] private Sprite xMarkerSprite;
    [SerializeField] private Image lastPositionImage;
    
    private Image _image;
    public enum MarkerType { None, Black, White, Selector, xMarker }
    private MarkerType _currentMarker = MarkerType.None;
    BlockController _blockController;
    public delegate void OnBlockClicked(Block block);
    public event OnBlockClicked _onBlockClicked;

    public bool isForbidden = false;
    public GameObject childImageObject;
    
    
    // 각 블록의 좌표
    public int row;
    public int col;
    
    private void Awake()
    {
        _image = GetComponent<Image>();

        if (_image == null)
        {
            Debug.LogError("Block에 이미지 컴포넌트가 없음", this.gameObject);
        }

        if (lastPositionImage != null)
        {
            SetIndicatorTransparency(0f);
        }
        else
        {
            Transform indicatorTransform = transform.Find("LastPositionIndicator");
            if (indicatorTransform != null)
            {
                lastPositionImage = indicatorTransform.GetComponent<Image>();
                if (lastPositionImage != null)
                {
                    SetIndicatorTransparency(0f);
                }
                else
                {
                    Debug.LogWarning("자식 오브젝트 'LastPositionIndicator'에서 Image 컴포넌트를 찾을 수 없음", this.gameObject);
                }
            }
            else
            {
                Debug.LogWarning("Last Position Indicator Image가 인스펙터에 할당되지 않았고, 자식 오브젝트 'LastPositionIndicator'도 찾을 수 없다.", this.gameObject);
            }
        }
        
        SetTransparency(0);
    }

    /// <summary>
    /// 오목 알 종류 설정
    /// </summary>
    /// <param name="markerType">마커 타입(흑, 백, 없음)</param>
    public void SetMarker(MarkerType markerType)
    {
        _currentMarker = markerType;
        switch (markerType)
        {
            case MarkerType.Black:
                _image.sprite = blackStoneSprite; // Image 컴포넌트의 sprite 프로퍼티 사용
                SetTransparency(1.0f);
                break;
            case MarkerType.White:
                _image.sprite = whiteStoneSprite;
                SetTransparency(1.0f);
                break;
            case MarkerType.Selector:
                _image.sprite = selectorSprite;
                SetTransparency(1.0f);
                break;
            case MarkerType.None:
                _image.sprite = null;
                SetTransparency(0);
                break;
            case MarkerType.xMarker:
                _image.sprite = xMarkerSprite;
                SetTransparency(1.0f);
                break;
        }
    }
    
    /// <summary>
    /// xMarker 스프라이트 설정 메소드
    /// </summary>
    public void SetXmarker(int row, int col)
    {
        Debug.Log("SetXmarker 호출");
        
        if (xMarkerSprite != null)
        {
            MarkerType markerType = MarkerType.xMarker;
            _blockController.PlaceMarker(markerType, row, col);
        }
        else
        {
            Debug.LogWarning("xMarkerSprite is not assigned.");
        }
    }

    /// <summary>
    /// 현재 마커 타입 반환
    /// </summary>
    public MarkerType GetMarkerType()
    {
        return _currentMarker;
    }

    /// <summary>
    /// IPointerClickHandler 인터페이스를 사용
    /// </summary>
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isForbidden)
        {
            Debug.Log($"[금수] 클릭 무시됨: {row},{col}");
            return;
        }
        
        Debug.Log($"Block clicked: {_currentMarker}");
        if (_currentMarker == MarkerType.None)
        {
            _onBlockClicked?.Invoke(this);
        }
    }

    /// <summary>
    /// 블록 투명도 설정
    /// </summary>
    private void SetTransparency(float alpha)
    {
        if (_image == null) return;
        Color color = _image.color;
        color.a = alpha;
        _image.color = color;
    }
    
    /// <summary>
    /// 마지막 위치 표시기 투명도 설정
    /// </summary>
    private void SetIndicatorTransparency(float alpha)
    {
        if (lastPositionImage == null) return;
        Color color = lastPositionImage.color;
        color.a = alpha;
        lastPositionImage.color = color;
    }
    
    /// <summary>
    /// 마지막 위치 표시기 보이기
    /// </summary>
    public void ShowLastPositionIndicator()
    {
        if (lastPositionImage != null)
        {
            SetIndicatorTransparency(1f);
        }
    }

    /// <summary>
    /// 마지막 위치 표시기 숨기기
    /// </summary>
    public void HideLastPositionIndicator()
    {
        if (lastPositionImage != null)
        {
            SetIndicatorTransparency(0f);
        }
    }
    
    // BlockController 참조 설정 (필요한 경우)
    public void SetController(BlockController controller)
    {
        _blockController = controller;
    }
}