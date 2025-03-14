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

    private int _blockIndex;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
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
                break;
            case MarkerType.White:
                _spriteRenderer.sprite = whiteStoneSprite;
                break;
            case MarkerType.None:
                _spriteRenderer.sprite = null;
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
        if (_currentMarker == MarkerType.None)
        {
            _onBlockClicked?.Invoke(this);
        }
    }
}
