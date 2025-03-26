using UnityEngine;
using UnityEngine.UI;

public class ReplayBlock : MonoBehaviour
{
    [SerializeField] private Image stoneImage;
    [SerializeField] private Sprite whiteStoneSprite;
    [SerializeField] private Sprite blackStoneSprite;
    public enum MarkerType { None, Black, White }
    private MarkerType _currentMarker = MarkerType.None;

    // 각 블록의 좌표
    public int row;
    public int col;
    
    private void Start()
    {
        stoneImage = GetComponent<Image>();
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
                stoneImage.sprite = blackStoneSprite; // Image 컴포넌트의 sprite 프로퍼티 사용
                SetTransparency(1.0f);
                break;
            case MarkerType.White:
                stoneImage.sprite = whiteStoneSprite;
                SetTransparency(1.0f);
                break;
            case MarkerType.None:
                SetTransparency(0);
                break;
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
    /// 블록 투명도 설정
    /// </summary>
    private void SetTransparency(float alpha)
    {
        Color color = stoneImage.color;
        color.a = alpha;
        stoneImage.color = color;
    }
}