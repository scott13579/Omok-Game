using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ReplayManager : MonoBehaviour
{
    [SerializeField] private TMP_Text nicknameText;
    [SerializeField] private TMP_Text tierText;
    
    [SerializeField] private GameObject blockPrefab;
    // SpriteRenderer 대신 Image 사용
    [SerializeField] private Image boardImage;
    
    private float _stoneScale = 1f; // 오목 알 크기
    private ReplayBlock[,] _blocks; // 블록 배열
    private ReplayBlock.MarkerType[,] _board;
    
    // 선택된 게임 속 플레이어의 수 데이터
    private List<MoveData> _currentMoves;
    private int _currentMoveIndex;
    private const int boardSize = 15;
    
    private void Start()
    {
        SetUserInfoUI();
    }

    private void SetUserInfoUI()
    {
        var user = UserInformations.Instance;
        nicknameText.text = user.GetUserName();
        tierText.text = $"Tier {user.GetTier()}";
    }
    
    public void StartReplay(int gameCount)
    {
        _currentMoves = UserInformations.Instance.GetGameRecord(gameCount);
        Debug.Log($"게임 카운트 : {gameCount}");
        
        GenerateBoard();
        Debug.Log("보드 생성");

        ResetBoard();
    }

    private void ResetBoard()
    {
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                PlaceMarker(ReplayBlock.MarkerType.None, row, col);
            }
        }
    }

    public void OnNextMoveButton()
    {
        if (_currentMoves == null || _currentMoveIndex >= _currentMoves.Count) return;
        _currentMoveIndex++;
        
        Debug.Log($"현재 수 : {_currentMoveIndex}");
        UpdateBoard();
    }

    public void OnPreviousMoveButton()
    {
        if (_currentMoves == null || _currentMoveIndex <= 0) return;
        _currentMoveIndex--;
        UpdateBoard();
    }

    public void OnLastMoveButton()
    {
        if (_currentMoves == null) return;
        _currentMoveIndex = _currentMoves.Count;
        UpdateBoard();
    }

    public void OnRestartButton()
    {
        _currentMoveIndex = 0;
        ResetBoard();
    }

    public void OnClickExitButton()
    {
        Destroy(this.gameObject);
    }
    
    private void UpdateBoard()
    {
        ResetBoard();
        for (int i = 0; i < _currentMoveIndex; i++)
        {
            var move = _currentMoves[i];
            PlaceMarker(
                move.playerType == GameManager.PlayerType.PlayerA ? ReplayBlock.MarkerType.Black : ReplayBlock.MarkerType.White, 
                move.row, move.col);
        }
    }
    
     public void GenerateBoard()
    {
        // _board 초기화
        _board = new ReplayBlock.MarkerType[boardSize, boardSize];
        _blocks = new ReplayBlock[boardSize, boardSize];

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
                ReplayBlock block = blockObject.GetComponent<ReplayBlock>();
                block.transform.localScale *= _stoneScale;
                
                // 각 블록에 좌표 할당
                block.row = r;
                block.col = c;
                
                _blocks[r, c] = block;
            }
        }
    }

    /// <summary>
    /// 특정 위치에 오목 알 놓기
    /// </summary>
    public void PlaceMarker(ReplayBlock.MarkerType markerType, int row, int col)
    {
        if (row >= 0 && row < boardSize && col >= 0 && col < boardSize)
        {
            _blocks[row, col].SetMarker(markerType);
            _board[row, col] = markerType;
        }
    }
}
