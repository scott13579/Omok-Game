using System;
using System.Collections.Generic;
using UnityEngine;

public class ReplayManager : MonoBehaviour
{
    [SerializeField] private BlockController blockController;

    // 선택된 게임 속 플레이어의 수 데이터
    private List<MoveData> _currentMoves;
    private int _currentMoveIndex;
    private const int boardSize = 15;

    private void Awake()
    {
        blockController.GetComponent<BlockController>();
        _currentMoveIndex = -1;
    }

    private void Start()
    {
        blockController.GenerateBoard();
    }
    
}
