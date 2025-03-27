using System;
using UnityEngine;
using UnityEngine.UI;

public class BlockController : MonoBehaviour
{
    [SerializeField] private GoyaTimer goyaTimer;      
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private Image boardImage;  
    [SerializeField] private int boardSize = 15; // 오목판 크기
    
    private float stoneScale = 1f; // 오목 알 크기
    public Block[,] _blocks; // 블록 배열
    private bool _isBlackTurn = true; // 흑/백 차례 제어
    public Block _currentSelectedBlock; // 현재 선택된 블록

    private Block _lastPlacedBlock = null;
    
    public delegate void OnBlockClicked(int row, int col);
    public OnBlockClicked OnBlockClickedDelegate;

    private Block.MarkerType[,] _board;
    
    public void GenerateBoard()
    {
        // _board 초기화
        _board = new Block.MarkerType[boardSize, boardSize];
        _blocks = new Block[boardSize, boardSize];

        // boardImage의 RectTransform에서 보드의 사각 영역을 가져옵니다.
        RectTransform boardRectTransform = boardImage.rectTransform;
        boardRectTransform.sizeDelta = new Vector2(970f, 970f);
        
        Vector2 boardSizePixels = boardImage.rectTransform.sizeDelta;
        
        // 셀의 크기는 보드의 너비를 boardSize로 나눈 값
        float cellSize = boardSizePixels.x / boardSize;
        
        // 보드 좌측 하단 위치 (local space)
        Vector2 boardOrigin = -boardSizePixels / 2f;

        // 각 셀(블록) 생성
        for (int r = 0; r < boardSize; r++)
        {
            for (int c = 0; c < boardSize; c++)
            {
                // 해당 셀의 local position 계산 (보드의 좌측 하단을 기준)
                Vector3 localPos = new Vector3(
                    boardOrigin.x + cellSize * c + cellSize / 2f,
                    boardOrigin.y + cellSize * r + cellSize / 2f,
                    0);
                
                // local position을 world position으로 변환 (boardImage의 RectTransform을 기준으로)
                Vector3 worldPos = boardImage.rectTransform.TransformPoint(localPos);

                // blockPrefab을 boardImage의 자식으로 생성
                GameObject blockObject = Instantiate(blockPrefab, worldPos, Quaternion.identity, boardImage.transform);
                
                // UI 요소라면 RectTransform을 사용하여 크기를 조정
                RectTransform rt = blockObject.GetComponent<RectTransform>();
                if(rt != null)
                {
                    rt.sizeDelta = new Vector2(cellSize, cellSize);
                }
                else
                {
                    // 만약 RectTransform이 없으면 기존처럼 transform.scale을 사용할 수 있습니다.
                    blockObject.transform.localScale = Vector3.one * cellSize;
                }

                // 돌(알) 크기 조정을 위해 stoneScale 적용
                Block block = blockObject.GetComponent<Block>();
                block.transform.localScale *= stoneScale;
                
                // 각 블록에 좌표 할당
                block.row = r;
                block.col = c;
                
                block._onBlockClicked += HandleBlockClick;
                _blocks[r, c] = block;
            }
        }
    }

    /// <summary>
    /// 특정 위치에 오목 알 놓기
    /// </summary>
    public void PlaceMarker(Block.MarkerType markerType, int row, int col)
    {
        if (row >= 0 && row < boardSize && col >= 0 && col < boardSize)
        {
            Block targetBlock = _blocks[row, col];
            if (targetBlock != null)
            {
                if (_lastPlacedBlock != null)
                {
                    _lastPlacedBlock.HideLastPositionIndicator();
                }

                targetBlock.SetMarker(markerType);

                targetBlock.ShowLastPositionIndicator();
                _lastPlacedBlock = targetBlock;

                if (_board != null)
                {
                    _board[row, col] = markerType;
                }
            }
            else
            {
                Debug.LogError($"Block at row {row} col {col} is null");
            }
            // if (_blocks[row, col] != null)
            // {
            //     _blocks[row, col].SetMarker(markerType);
            //
            //     if (_board != null)
            //     {
            //         _board[row, col] = markerType;
            //     }
            // }
            // else
            // {
            //     Debug.LogError($"Block at [{row}, {col} is null]");
            // }

            // _blocks[row, col].SetMarker(markerType);
            // _board[row, col] = markerType;
        }
        else
        {
            Debug.LogWarning($"PlaceMarker: Invalid position [{row},{col}]");
        }
    }

    /// <summary>
    /// 블록 클릭 시 호출되는 메서드
    /// </summary>
    private void HandleBlockClick(Block block)
    {
        // 이미 착수한 블록이면 리턴
        if (block.GetMarkerType() != Block.MarkerType.None)
            return;

        // 이전에 선택한 블록 SelectorSprite 제거
        if (_currentSelectedBlock != null)
        {
            _currentSelectedBlock.SetMarker(Block.MarkerType.None);
        }
        
        // 현재 클릭한 블록 SelectorSprite 설정
        block.SetMarker(Block.MarkerType.Selector);
        // 현재 선택한 블록 업데이트
        _currentSelectedBlock = block;
    }

    public void OnClickPlaceStone()
    {
        // 선택된 블록이 없으면 리턴
        if(_currentSelectedBlock == null || _currentSelectedBlock.GetMarkerType() != Block.MarkerType.Selector)
            return;
        
        
        // 현재 차례의 MarkerType 설정
        var markerType = _isBlackTurn ? Block.MarkerType.Black : Block.MarkerType.White;
        
        int row = _currentSelectedBlock.row;
        int col = _currentSelectedBlock.col;
        
        // 보드 상태 갱신
        PlaceMarker(markerType, row, col);
        
        OnBlockClickedDelegate?.Invoke(row, col);
        
        // _currentSelectedBlock.SetMarker(markerType);

        // 선택 초기화 후 턴 변경
        _currentSelectedBlock = null;
        _isBlackTurn = !_isBlackTurn;
        
        // 타이머 초기화 및 시작
        goyaTimer.InitTimer();
        goyaTimer.StartTimer();
    }
    
    
    
    /// <summary>
    /// 금수 표시 제거
    /// </summary>
    public void ClearForbiddenMarkers()
    {
        for (int r = 0; r < boardSize; r++)
        {
            for (int c = 0; c < boardSize; c++)
            {
                _blocks[r, c].isForbidden = false;

                // 금수 마커 제거
                if (_blocks[r, c].GetMarkerType() == Block.MarkerType.xMarker)
                {
                    _blocks[r, c].SetMarker(Block.MarkerType.None);
                }
            }
        }
    }

    
    /// <summary>
    /// 금수 표시
    /// </summary>
    public delegate bool IsForbiddenDelegate(int row, int col);
    public void ShowForbiddenMarkers(IsForbiddenDelegate isForbiddenCheck)
    {
        for (int r = 0; r < boardSize; r++)
        {
            for (int c = 0; c < boardSize; c++)
            {
                if (_blocks[r, c].GetMarkerType() == Block.MarkerType.None && isForbiddenCheck(r, c))
                {
                    _blocks[r, c].isForbidden = true;
                    _blocks[r, c].SetMarker(Block.MarkerType.xMarker);
                }
            }
        }
    }

}