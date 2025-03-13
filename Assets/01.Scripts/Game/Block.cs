using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private Sprite whiteStoneSprite;
    [SerializeField] private Sprite blackStoneSprite;
    [SerializeField] private Sprite selectorSprite;
    [SerializeField] private Sprite xMarkerSprite;
    
    private SpriteRenderer markerSpriteRenderer;
    
    public enum MarkerType { None, Black, White }
    
    public delegate void OnBlockClicked();
    private OnBlockClicked _onBlockClicked;

    private int _blockIndex;
    private SpriteRenderer _spriteRenderer;

    /// <summary>
    /// Block 초기화
    /// </summary>
    /// <param name="blockIndex">Block 인덱스</param>
    /// <param name="onBlockClicked">Block 클릭 이벤트</param>
    public void InitMarker(int blockIndex, OnBlockClicked onBlockClicked)
    {
        
    }

    /// <summary>
    /// 마커 타입 전달
    /// </summary>
    /// <param name="markerType">마커 타입</param>
    public void SetMarker(MarkerType markerType)
    {
        
    }

    private void OnMouseUpAsButton()
    {
        
    }
}
