using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class MoveData
{
    public GameManager.PlayerType playerType;
    public int row;
    public int col;
}
public class GameManager : Singleton<GameManager>
{
    #region Fields & Enums

    [HideInInspector] public int coinCount;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject confirmPanel;

    private BlockController _blockController;
    private GameUIController _gameUIController;
    private Canvas _canvas;
    private TierManager _tierManager;
    private GoyaTimer _goyaTimer;

    public enum PlayerType { None, PlayerA, PlayerB }
    public enum GameType { SinglePlayer }
    private enum TurnType { PlayerA, PlayerB }
    public enum GameResult { None, Win, Lose, Draw }

    private GameType _gameType;
    private PlayerType[,] _board;
    private const int boardSize = 15;
    private const int winCondition = 5;

    private int _currentGameCount;
    
    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        base.Awake();
        _board = new PlayerType[boardSize, boardSize];
        _blockController = GameObject.FindObjectOfType<BlockController>();
    }

    private void Start()
    {
        _board ??= new PlayerType[boardSize, boardSize];
        _canvas = FindObjectOfType<Canvas>();

        if (_board != null && _blockController != null)
        {
            StartGame();
        }
    }

    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Game_syr2_block")
        {
            _blockController = GameObject.FindObjectOfType<BlockController>();
            _gameUIController = GameObject.FindObjectOfType<GameUIController>();

            StartGame();
            _blockController?.GenerateBoard();
            _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnA);
            _gameUIController?.InitializeUserUI();
        }
        _canvas = GameObject.FindObjectOfType<Canvas>();
    }

    #endregion

    #region Scene Management

    public void ChangeToGameScene(GameType gameType)
    {
        _gameType = gameType;
        SceneManager.LoadScene("Game_syr2_block");
    }

    public void ChangeToMainScene()
    {
        SceneManager.LoadScene("Main_KWS");
    }

    public void OpenConfirmPanel(string message, Action onConfirmButtonClick, Action onCancelButtonClick = null)
    {
        if (_canvas != null)
        {
            var panel = Instantiate(confirmPanel, _canvas.transform);
            panel.GetComponent<ConfirmPanelController>().Show(message, onConfirmButtonClick, onCancelButtonClick);
        }
    }

    #endregion

    #region Game Flow

    private void StartGame()
    {
        _goyaTimer = FindObjectOfType<GoyaTimer>();
        _tierManager = FindObjectOfType<TierManager>();

        // 게임 시작 시 현재 판 수 증가
        _currentGameCount = UserInformations.Instance.StartNewGame();
        
        if (_goyaTimer != null)
        {
            _goyaTimer.OnTimeout += GoyaTimeout;
            _goyaTimer.InitTimer();
            _goyaTimer.StartTimer();
        }

        _board = new PlayerType[boardSize, boardSize];
        _blockController.GenerateBoard();
        _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.Init);
        SetTurn(TurnType.PlayerA);
    }

    private void GoyaTimeout()
    {
        Debug.Log("[GoyaTimer] 시간 초과: 흑돌(PlayerA) 패배");
        EndGame(GameResult.Lose);
    }

    private void SetTurn(TurnType turnType)
    {
        switch (turnType)
        {
            case TurnType.PlayerA:
                _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnA);
                _blockController.ClearForbiddenMarkers();
                _blockController.ShowForbiddenMarkers((row, col) => IsForbiddenAt(PlayerType.PlayerA, row, col));
                _blockController.OnBlockClickedDelegate = (row, col) =>
                {
                    if (SetNewBoardValue(PlayerType.PlayerA, row, col))
                    {
                        var result = CheckGameResult();
                        if (result == GameResult.None)
                        {
                            SetTurn(TurnType.PlayerB);
                            _blockController.ClearForbiddenMarkers();
                        }
                        else EndGame(result);
                    }
                };
                break;

            case TurnType.PlayerB:
                _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnB);
                // AI 턴에는 사용자 입력 비활성화
                _blockController.OnBlockClickedDelegate = null;
                // 약간의 지연 후 AI 이동 실행
                Invoke("AIMove", 0.5f);
                break;
            
            // case TurnType.PlayerB:
            //     _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnB);
            //     _blockController.OnBlockClickedDelegate = (row, col) =>
            //     {
            //         if (SetNewBoardValue(PlayerType.PlayerB, row, col))
            //         {
            //             var result = CheckGameResult();
            //             if (result == GameResult.None)
            //             {
            //                 SetTurn(TurnType.PlayerA);
            //             }
            //             else EndGame(result);
            //         }
            //     };
            //     break;
        }
    }
    
    private MinimaxAIController.DifficultyLevel ConvertTierToDifficulty(int tier)
    {
        // 티어 1 ~ 7 : Hard
        if (tier >= 1 && tier <= 7)
        {
            return MinimaxAIController.DifficultyLevel.Hard;
        }
        // 티어 8 ~ 13 : Normal
        else if (tier >= 8 && tier <= 13)
        {
            return MinimaxAIController.DifficultyLevel.Normal;
        }
        // 티어 14 ~ 18 (및 그 외 예외): Easy
        else // (tier >= 14)
        {
            return MinimaxAIController.DifficultyLevel.Easy;
        }
    }
    
    /// <summary>
    /// PlayerB(AI)의 이동: 최적의 수를 계산하여 돌을 놓고 결과를 처리
    /// (Activate if MiniMaxAIController has finished.)
    /// </summary>
    private void AIMove()
    {
        int currentTier = UserInformations.Instance.GetTier(); // 현재 유저 티어 가져오기
        MinimaxAIController.DifficultyLevel difficulty = ConvertTierToDifficulty(currentTier); // 타입 확인
        Debug.Log($"[AIMove] Current Tier: {currentTier}, AI Difficulty: {difficulty}");

        var result = MinimaxAIController.GetBestMove(_board, difficulty);
        if (result.HasValue)
        {
            if (SetNewBoardValue(PlayerType.PlayerB, result.Value.row, result.Value.col))
            {
                var gameResult = CheckGameResult();
                if (gameResult == GameResult.None)
                {
                    SetTurn(TurnType.PlayerA);
                }
                else
                {
                    EndGame(gameResult);
                }
            }
        }
        else
        {
            EndGame(GameResult.Win); // AI가 둘 수 없으면 인간 승리 처리
        }
    }

    private bool SetNewBoardValue(PlayerType playerType, int row, int col)
    {
        if (!IsValidPosition(row, col))
        {
            Debug.Log($"[SetNewBoardValue] 유효하지 않은 위치: {row}, {col}");
            return false;
        }
        if (_board[row, col] != PlayerType.None)
        {
            Debug.Log($"[SetNewBoardValue] {row}, {col} 이미 놓여 있음.");
            return false;
        }

        // 흑(플레이어A)은 금수 검사 (장목, 33금, 44금)
        if (playerType == PlayerType.PlayerA)
        {
            _board[row, col] = playerType;

            // 5목이면 금수 예외로 인정
            if (IsFiveInARow(playerType, row, col))
            {
                Debug.Log($"[SetNewBoardValue] 금수지만 5목이므로 허용: {row}, {col}");
                // 그대로 착수 허용
            }
            else
            {
                // 일반 금수 검사
                if (IsOverlineAt(playerType, row, col))
                {
                    Debug.Log($"[SetNewBoardValue] 장목 금수입니다. {row}, {col}");
                    _board[row, col] = PlayerType.None;
                    return false;
                }
                if (CheckDoubleThree(playerType, row, col))
                {
                    Debug.Log($"[SetNewBoardValue] 33금수입니다. {row}, {col}");
                    _board[row, col] = PlayerType.None;
                    return false;
                }
                if (CheckDoubleFour(playerType, row, col))
                {
                    Debug.Log($"[SetNewBoardValue] 44금수입니다. {row}, {col}");
                    _board[row, col] = PlayerType.None;
                    return false;
                }
            }
            _board[row, col] = PlayerType.None; // 임시 제거
        }


        _board[row, col] = playerType;
        _blockController.PlaceMarker(
            playerType == PlayerType.PlayerA ? Block.MarkerType.Black : Block.MarkerType.White,
            row, col);
        Debug.Log($"[SetNewBoardValue] {playerType}가 {row}, {col}에 착수");
        
        // 턴마다 기록
        RecordMove(row, col, playerType);

        return true;
    }
    
    private void RecordMove(int row, int col, PlayerType playerType)
    {
        var move = new MoveData { row = row, col = col, playerType = playerType };
        UserInformations.Instance.RecordMove(_currentGameCount, move);
    }

    private GameResult CheckGameResult()
    {
        if (CheckGameWin(PlayerType.PlayerA)) return GameResult.Win;
        if (CheckGameWin(PlayerType.PlayerB)) return GameResult.Lose;
        if (IsBoardFull()) return GameResult.Draw;
        return GameResult.None;
    }

    private bool IsBoardFull()
    {
        for (int row = 0; row < boardSize; row++)
            for (int col = 0; col < boardSize; col++)
                if (_board[row, col] == PlayerType.None)
                    return false;
        return true;
    }

    private void EndGame(GameResult gameResult)
    {
        _blockController.OnBlockClickedDelegate = null;
        // _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.GameOver);
        
        UserInformations.Instance.SaveUserData(_currentGameCount, gameResult);
        
        switch (gameResult)
        {
            case GameResult.Win:
                Debug.Log("PlayerA wins.");
                _tierManager.ShowGameOverScreen(gameResult);
                break;
            case GameResult.Lose:
                Debug.Log("AI wins.");
                _tierManager.ShowGameOverScreen(gameResult);
                break;
            case GameResult.Draw:
                Debug.Log("Game Draw.");
                _tierManager.ShowGameOverScreen(gameResult);
                break;
        }
    }

    #endregion

    #region Board & Win/Forbidden Checks

    private bool IsValidPosition(int row, int col)
    {
        return row >= 0 && row < boardSize && col >= 0 && col < boardSize;
    }

    private bool CheckGameWin(PlayerType playerType)
    {
        // 흑의 경우 금수(장목)가 있으면 승리 판정 안 함
        if (playerType == PlayerType.PlayerA && CheckOverline(playerType))
        {
            Debug.Log("장목입니다.");
            return false;
        }

        bool basicWin = false;
        // 가로 검사
        for (int row = 0; row < boardSize && !basicWin; row++)
        {
            for (int col = 0; col <= boardSize - winCondition; col++)
            {
                bool win = true;
                for (int i = 0; i < winCondition; i++)
                {
                    if (_board[row, col + i] != playerType)
                    {
                        win = false;
                        break;
                    }
                }
                if (win)
                {
                    basicWin = true;
                    break;
                }
            }
        }
        // 세로 검사
        if (!basicWin)
        {
            for (int col = 0; col < boardSize && !basicWin; col++)
            {
                for (int row = 0; row <= boardSize - winCondition; row++)
                {
                    bool win = true;
                    for (int i = 0; i < winCondition; i++)
                    {
                        if (_board[row + i, col] != playerType)
                        {
                            win = false;
                            break;
                        }
                    }
                    if (win)
                    {
                        basicWin = true;
                        break;
                    }
                }
            }
        }
        // 우하단 대각선 검사
        if (!basicWin)
        {
            for (int row = 0; row <= boardSize - winCondition && !basicWin; row++)
            {
                for (int col = 0; col <= boardSize - winCondition; col++)
                {
                    bool win = true;
                    for (int i = 0; i < winCondition; i++)
                    {
                        if (_board[row + i, col + i] != playerType)
                        {
                            win = false;
                            break;
                        }
                    }
                    if (win)
                    {
                        basicWin = true;
                        break;
                    }
                }
            }
        }
        // 좌하단 대각선 검사
        if (!basicWin)
        {
            for (int row = 0; row <= boardSize - winCondition && !basicWin; row++)
            {
                for (int col = winCondition - 1; col < boardSize; col++)
                {
                    bool win = true;
                    for (int i = 0; i < winCondition; i++)
                    {
                        if (_board[row + i, col - i] != playerType)
                        {
                            win = false;
                            break;
                        }
                    }
                    if (win)
                    {
                        basicWin = true;
                        break;
                    }
                }
            }
        }
        return basicWin;
    }

    private int CountConsecutive(PlayerType playerType, int row, int col, int dRow, int dCol)
    {
        int count = 0;
        while (IsValidPosition(row, col) && _board[row, col] == playerType)
        {
            count++;
            row += dRow;
            col += dCol;
        }
        return count;
    }

    private bool CheckOverline(PlayerType playerType)
    {
        int[][] directions = { new int[] { 0, 1 }, new int[] { 1, 0 }, new int[] { 1, 1 }, new int[] { 1, -1 } };
        for (int row = 0; row < boardSize; row++)
        {
            for (int col = 0; col < boardSize; col++)
            {
                foreach (var dir in directions)
                {
                    int count = CountConsecutive(playerType, row, col, dir[0], dir[1]);
                    if (count >= 6) return true;
                }
            }
        }
        return false;
    }

    private bool IsOverlineAt(PlayerType playerType, int row, int col)
    {
        int[][] directions = { new int[] { 0, 1 }, new int[] { 1, 0 }, new int[] { 1, 1 }, new int[] { 1, -1 } };
        foreach (var dir in directions)
        {
            int count = 1;
            count += CountConsecutive(playerType, row + dir[0], col + dir[1], dir[0], dir[1]);
            count += CountConsecutive(playerType, row - dir[0], col - dir[1], -dir[0], -dir[1]);
            if (count >= 6) return true;
        }
        return false;
    }
    
    private bool IsForbiddenAt(PlayerType playerType, int row, int col)
    {
        if (_board[row, col] != PlayerType.None) return false;
        _board[row, col] = playerType;

        bool isForbidden = false;
        if (playerType == PlayerType.PlayerA)
        {
            _board[row, col] = playerType;

            // 오목이면 금수 예외
            if (IsFiveInARow(playerType, row, col))
            {
                _board[row, col] = PlayerType.None;
                return false;
            }

            bool overline = IsOverlineAt(playerType, row, col);
            bool doubleThree = CheckDoubleThree(playerType, row, col);
            bool doubleFour = CheckDoubleFour(playerType, row, col);

            isForbidden = overline || doubleThree || doubleFour;
    
            if (isForbidden)
            {
                Debug.Log($"[금수 검사] ({row},{col}) → 장목: {overline}, 33: {doubleThree}, 44: {doubleFour}");
            }

            _board[row, col] = PlayerType.None;
        }

        _board[row, col] = PlayerType.None;
        return isForbidden;
    }

    
    #endregion

    #region Pattern Detection Helpers (기본 OpenThree 기반 금수)

    private static readonly string[] OpenThreePatterns = { "01110", "010110", "011010" };
    private static readonly string[] OpenFourPatterns = { "011110", "0101110", "0110110", "0111010" };
    private static readonly string[] FourPatterns =
    {
        "011110", "0101110", "0110110", "0111010",
        "211110", "011112", "2101110", "0101112",
        "2110110", "0110112", "2111010", "0111012"
    };

    private static readonly int[][] Directions = new int[][]
    {
        new int[] { 0, 1 },   // 가로
        new int[] { 1, 0 },   // 세로
        new int[] { 1, 1 },   // 대각 ↘
        new int[] { 1, -1 }   // 대각 ↙
    };

    // 방향 따라 줄 추출 (후보 포함)
    private string GetDynamicLineString(PlayerType player, int row, int col, int dRow, int dCol, out int candidateIndex)
    {
        int startRow = row, startCol = col;
        while (IsValidPosition(startRow - dRow, startCol - dCol))
        {
            startRow -= dRow;
            startCol -= dCol;
        }

        List<char> lineList = new List<char>();
        candidateIndex = -1;
        int index = 0;
        int r = startRow, c = startCol;

        while (IsValidPosition(r, c))
        {
            if (r == row && c == col) candidateIndex = index;
            char cellChar = _board[r, c] == PlayerType.None ? '0' :
                            (_board[r, c] == player ? '1' : '2');
            lineList.Add(cellChar);
            index++;
            r += dRow;
            c += dCol;
        }

        return new string(lineList.ToArray());
    }

    // Open Four(STRAIGHT FOUR) 판별
    private bool HasOpenFourInLineDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int candidateIndex;
        string lineStr = GetDynamicLineString(player, row, col, dRow, dCol, out candidateIndex);

        foreach (var pattern in OpenFourPatterns)
        {
            int patternLength = pattern.Length;
            for (int i = 0; i <= lineStr.Length - patternLength; i++)
            {
                if (candidateIndex < i || candidateIndex >= i + patternLength) continue;

                string window = lineStr.Substring(i, patternLength);
                if (window == pattern)
                {
                    bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : true;
                    bool rightOpen = (i + patternLength < lineStr.Length) ? (lineStr[i + patternLength] == '0') : true;
                    if (leftOpen && rightOpen)
                        return true;
                }
            }
        }
        return false;
    }

    // Open Three 카운트
    private int CountOpenThreeOccurrencesDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int candidateIndex;
        string lineStr = GetDynamicLineString(player, row, col, dRow, dCol, out candidateIndex);
        int count = 0;

        foreach (var pattern in OpenThreePatterns)
        {
            int patternLen = pattern.Length;
            for (int i = 0; i <= lineStr.Length - patternLen; i++)
            {
                if (candidateIndex < i || candidateIndex >= i + patternLen) continue;

                string window = lineStr.Substring(i, patternLen);
                if (window == pattern)
                {
                    bool leftBlocked = (i - 1 >= 0) && (lineStr[i - 1] == '2');
                    bool rightBlocked = (i + patternLen < lineStr.Length) && (lineStr[i + patternLen] == '2');

                    // 양쪽 모두 백돌이 아니라면 Open Three
                    if (!(leftBlocked && rightBlocked))
                        count++;
                }
            }
        }
        return count;
    }

    // 33금수 검사
    private bool CheckDoubleThree(PlayerType player, int row, int col)
    {
        int totalCount = 0;
        foreach (var dir in Directions)
        {
            if (!HasOpenFourInLineDynamic(player, row, col, dir[0], dir[1]))
            {
                totalCount += CountOpenThreeOccurrencesDynamic(player, row, col, dir[0], dir[1]);
            }
        }
        return totalCount >= 2;
    }

    
    
    private int CountFourInLineDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int candidateIndex;
        string lineStr = GetDynamicLineString(player, row, col, dRow, dCol, out candidateIndex);
        int count = 0;

        foreach (var pattern in FourPatterns)
        {
            int patternLength = pattern.Length;
            for (int i = 0; i <= lineStr.Length - patternLength; i++)
            {
                if (candidateIndex < i || candidateIndex >= i + patternLength) continue;

                string window = lineStr.Substring(i, patternLength);
                if (window == pattern)
                {
                    if (pattern == "011110")
                    {
                        bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : true;
                        bool rightOpen = (i + patternLength < lineStr.Length) ? (lineStr[i + patternLength] == '0') : true;
                        if (leftOpen || rightOpen)
                            count++;
                    }
                    else
                    {
                        count++;
                    }
                }
            }
        }
        return count;
    }
    
    // 44금수 검사
    private bool CheckDoubleFour(PlayerType player, int row, int col)
    {
        int totalCount = 0;
        foreach (var dir in Directions)
        {
            totalCount += CountFourInLineDynamic(player, row, col, dir[0], dir[1]);
        }
        return totalCount >= 2;
    }
    
    // 오목 시 금수 무시
    private bool IsFiveInARow(PlayerType playerType, int row, int col)
    {
        int[][] directions = Directions;
        foreach (var dir in directions)
        {
            int count = 1; // 현재 착수 포함
            count += CountConsecutive(playerType, row + dir[0], col + dir[1], dir[0], dir[1]);
            count += CountConsecutive(playerType, row - dir[0], col - dir[1], -dir[0], -dir[1]);

            if (count == 5) return true; // 정확히 5목
        }
        return false;
    }

    
    #endregion
    
}