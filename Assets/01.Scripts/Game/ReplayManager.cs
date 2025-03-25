using System;
using System.Collections.Generic;
using UnityEngine;

public class ReplayManager : MonoBehaviour
{
    [SerializeField] private BlockController blockController;
    [SerializeField] private GameObject replayPanel;
    
    // 선택된 게임 속 플레이어의 수 데이터
    private List<MoveData> _currentMoves;
    private int _currentMoveIndex;
    private const int boardSize = 15;

    private void Awake()
    {
        if (blockController == null)
        {
            blockController.GetComponent<BlockController>();
        }
        _currentMoveIndex = -1;
    }

    private void Start()
    {
        blockController.GenerateBoard();
    }

    public void StartReplay(int gameCount)
    {
        _currentMoves = UserInformations.Instance.GetGameRecord(gameCount);
        if (_currentMoves == null || _currentMoves.Count == 0)
        {
            return;
        }

        ResetBoard();
    }

    private void ResetBoard()
    {
        _currentMoveIndex = -1;
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                blockController.PlaceMarker(Block.MarkerType.None, row, col);
            }
        }
    }

    public void OnNextMoveButton()
    {
        if (_currentMoves == null || _currentMoveIndex >= _currentMoves.Count -1) return;
        _currentMoveIndex++;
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
        _currentMoveIndex = _currentMoves.Count - 1;
        UpdateBoard();
    }

    public void OnRestartButton()
    {
        ResetBoard();
    }
    
    private void UpdateBoard()
    {
        ResetBoard();
        for (int i = 0; i < _currentMoveIndex; i++)
        {
            var move = _currentMoves[i];
            blockController.PlaceMarker(
                move.playerType == GameManager.PlayerType.PlayerA ? Block.MarkerType.Black : Block.MarkerType.White, 
                move.row, move.col);
        }
    }
}
