using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private Sprite whiteStoneSprite;
    [SerializeField] private Sprite blackStoneSprite;
    // [SerializeField] private Sprite selectorSprite;
    // [SerializeField] private Sprite xMarkerSprite;
    
    // private SpriteRenderer markerSpriteRenderer;
    
   private SpriteRenderer _spriteRenderer;
    public enum MarkerType { None, Black, White }
    private MarkerType _currentMarker = MarkerType.None;
    
    public delegate void OnBlockClicked(Block block);
    public event OnBlockClicked _onBlockClicked;

    // 각 블록의 좌표를 저장하는 필드 추가
    public int row;
    public int col;
    
    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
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
                _spriteRenderer.sprite = blackStoneSprite;
                SetTransparency(1.0f);
                break;
            case MarkerType.White:
                _spriteRenderer.sprite = whiteStoneSprite;
                SetTransparency(1.0f);
                break;
            case MarkerType.None:
                _spriteRenderer.sprite = null;
                SetTransparency(0);
                break;
        }
    }

    /// <summary>
    /// 현재 마커 타입 반환
    /// </summary>
    /// <returns>현재 마커 타입</returns>
    public MarkerType GetMarkerType()
    {
        return _currentMarker;
    }

    /// <summary>
    /// 블록 클릭시 호출
    /// </summary>
    private void OnMouseUpAsButton()
    {
        Debug.Log($"Block clicked: {_currentMarker}");
        if (_currentMarker == MarkerType.None)
        {
            _onBlockClicked?.Invoke(this);
        }
    }

    /// <summary>
    /// 블록 투명도 설정
    /// </summary>
    /// <param name="alpha">Alpha Channel of Color</param>
    private void SetTransparency(float alpha)
    {
        Color color = _spriteRenderer.color;
        color.a = alpha;
        _spriteRenderer.color = color;
    }
}

