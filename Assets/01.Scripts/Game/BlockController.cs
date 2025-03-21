using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockController : MonoBehaviour
{
    [SerializeField] private GameObject blockPrefab;
    [SerializeField] private SpriteRenderer boardSprite;
    [SerializeField] private int boardSize = 15; // 오목판 크기

    private float stoneScale = 1.5f; // 오목 알 크기
    private Block[,] _blocks; // 블록 배열
    private bool _isBlackTurn = true; // 흑/백 차례 제어

    public delegate void OnBlockClicked(int row, int col);
    public OnBlockClicked OnBlockClickedDelegate;

    private Block.MarkerType[,] _board;
    
    public void GenerateBoard()
    {
        // _board 초기화: boardSize x boardSize 크기로 생성 - 가변형으로 제작
        _board = new Block.MarkerType[boardSize, boardSize];
        
        // 블록 배열 초기화
        _blocks = new Block[boardSize, boardSize];

        // 오목판의 스프라이트 크기 계산
        Bounds boardBounds = boardSprite.bounds;
        float cellSize = boardBounds.size.x / boardSize; // 한 블록의 크기 (오목판 너비를 기준으로 계산)
        Vector3 boardOrigin = boardBounds.min; // 블록을 좌하단부터 배치

        // 블록 생성 및 배치
        for (int r = 0; r < boardSize; r++)
        {
            for (int c = 0; c < boardSize; c++)
            {
                // 블록의 위치 계산
                Vector3 position = new Vector3(boardOrigin.x + cellSize * (c + 0.5f), boardOrigin.y + cellSize * (r + 0.5f), 0);
                // 블록 생성
                GameObject blockObject = Instantiate(blockPrefab, position, Quaternion.identity, transform);
                // 블록 크기 조정
                blockObject.transform.localScale = Vector3.one * cellSize;
                // 블록 초기화
                Block block = blockObject.GetComponent<Block>();
                block.transform.localScale *= stoneScale; // 알 크기 조정
                
                // 각 블록에 좌표 할당 ( YSH 추가 부분)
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
    /// <param name="markerType">마커 타입</param>
    /// <param name="row">Row</param>
    /// <param name="col">Col</param>
    public void PlaceMarker(Block.MarkerType markerType, int row, int col)
    {
        // SetMarker실행 전 Board판 내에 유효한지 검사
        if (row >= 0 && row < boardSize && col >= 0 && col < boardSize)
        {
            _blocks[row, col].SetMarker(markerType);
            _board[row, col] = markerType;
        }
    }

   /// <summary>
   /// 블록 클릭했을 때 호출
   /// </summary>
   /// <param name="block"></param>
    private void HandleBlockClick(Block block)
    {
        // 이미 마커가 있는 경우 클릭 무시
        if (block.GetMarkerType() != Block.MarkerType.None)
            return;

        // 현재 차례의 마커 설정
        var markerType = _isBlackTurn ? Block.MarkerType.Black : Block.MarkerType.White;
        block.SetMarker(markerType);
        
        // BlockController의 내부 row, col이 아니라, 클릭한 블록의 좌표 사용
        OnBlockClickedDelegate?.Invoke(block.row, block.col);

        // 차례 전환
        _isBlackTurn = !_isBlackTurn;
    }
}