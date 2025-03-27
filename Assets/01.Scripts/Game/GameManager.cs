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
    [SerializeField] private GameObject signinPanel;
    [SerializeField] private GameObject signupPanel;
    [SerializeField] private GameObject replayPanel;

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
        // Debug.Log("GameManager: Board initialized in Awake()");
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        _board ??= new PlayerType[boardSize, boardSize];
        _canvas = FindObjectOfType<Canvas>();

        // if (_board != null && _blockController != null)
        // {
        //     StartGame();
        // }
    }

    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Game_syr2_block")
        {
            _blockController = GameObject.FindObjectOfType<BlockController>();
            _gameUIController = GameObject.FindObjectOfType<GameUIController>();
        
            _blockController?.GenerateBoard();
            _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnA);
            _gameUIController?.InitializeUserUI(); // 유저 UI 초기화
        }
        _canvas = GameObject.FindObjectOfType<Canvas>();
    }

    #endregion

    #region Scene Management

    public void ChangeToGameScene(GameType gameType)
    {
        _gameType = gameType;
        SceneManager.LoadScene("Game_syr2_block");
        StartGame();
    }

    public void ChangeToMainScene()
    {
        SceneManager.LoadScene("Main_KWS");
    }

    public void OpenConfirmPanel(string message, Action onConfirmButtonClick)
    {
        if (_canvas != null)
        {
            var panel = Instantiate(confirmPanel, _canvas.transform);
            panel.GetComponent<ConfirmPanelController>().Show(message, onConfirmButtonClick);
        }
    }

    #endregion

    #region Game Flow

    public void StartGame()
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
                _blockController.ShowForbiddenMarkers((row, col) => IsForbiddenAtPosition(PlayerType.PlayerA, row, col));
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

            // case TurnType.PlayerB:
            //     _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnB);
            //     // AI 턴에는 사용자 입력 비활성화
            //     _blockController.OnBlockClickedDelegate = null;
            //     // 약간의 지연 후 AI 이동 실행
            //     Invoke("AIMove", 0.5f);
            //     break;
            
            case TurnType.PlayerB:
                _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnB);
                _blockController.OnBlockClickedDelegate = (row, col) =>
                {
                    if (SetNewBoardValue(PlayerType.PlayerB, row, col))
                    {
                        var result = CheckGameResult();
                        if (result == GameResult.None)
                        {
                            SetTurn(TurnType.PlayerA);
                        }
                        else EndGame(result);
                    }
                };
                break;

        }
    }
    
    /// <summary>
    /// PlayerB(AI)의 이동: 최적의 수를 계산하여 돌을 놓고 결과를 처리
    /// (Activate if MiniMaxAIController has finished.)
    /// </summary>
    private void AIMove()
    {
        var result = MinimaxAIController.GetBestMove(_board);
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
            if (IsOverlineAtPosition(playerType, row, col))
            {
                Debug.Log($"[SetNewBoardValue] 장목 금수입니다. {row}, {col}");
                _board[row, col] = PlayerType.None;
                return false;
            }
            if (CheckDoubleThreeAccurate(playerType, row, col))
            {
                Debug.Log($"[SetNewBoardValue] 33금수입니다. {row}, {col}");
                _board[row, col] = PlayerType.None;
                return false;
            }
            if (CheckDoubleFourAccurate(playerType, row, col))
            {
                Debug.Log($"[SetNewBoardValue] 44금수입니다. {row}, {col}");
                _board[row, col] = PlayerType.None;
                return false;
            }
            _board[row, col] = PlayerType.None; // 임시 돌 제거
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

    private bool IsOverlineAtPosition(PlayerType playerType, int row, int col)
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

    private bool IsForbiddenAtPosition(PlayerType playerType, int row, int col)
    {
        if (_board[row, col] != PlayerType.None) return false;
        _board[row, col] = playerType;
        bool isForbidden = false;
        if (playerType == PlayerType.PlayerA)
        {
            bool overline = IsOverlineAtPosition(playerType, row, col);
            bool doubleThree = CheckDoubleThreeAccurate(playerType, row, col);
            bool doubleFour = CheckDoubleFourAccurate(playerType, row, col);
            isForbidden = overline || doubleThree || doubleFour;
        }
        _board[row, col] = PlayerType.None;
        return isForbidden;
    }

    #endregion

    #region Pattern Detection Helpers

    // 후보 돌이 포함된 전체 라인을 동적으로 추출하는 헬퍼 함수입니다.
    private string GetDynamicLineString(PlayerType player, int row, int col, int dRow, int dCol, out int candidateIndex)
    {
        int startRow = row, startCol = col;
        // 방향 반대쪽으로 보드 경계까지 이동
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
            if (r == row && c == col)
                candidateIndex = index;
            // 빈 칸은 '0', 현재 플레이어의 돌은 '1', 상대 돌은 '2'
            char cellChar = '0';
            if (_board[r, c] != PlayerType.None)
                cellChar = (_board[r, c] == player) ? '1' : '2';
            lineList.Add(cellChar);
            index++;
            r += dRow;
            c += dCol;
        }
        return new string(lineList.ToArray());
    }

    // 동적 슬라이딩 윈도우 방식을 이용하여 open three 패턴을 판정하는 함수입니다.
    private bool HasOpenThreeInLineDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int candidateIndex;
        string lineStr = GetDynamicLineString(player, row, col, dRow, dCol, out candidateIndex);
        // open three 패턴 배열 (고정 패턴 외에 필요하면 추가 가능)
        string[] openThreePatterns = { "01110", "010110", "011010" };

        foreach (var pattern in openThreePatterns)
        {
            int patternLength = pattern.Length;
            for (int i = 0; i <= lineStr.Length - patternLength; i++)
            {
                // 후보 돌이 윈도우 안에 포함되어 있어야 함
                if (candidateIndex < i || candidateIndex >= i + patternLength)
                    continue;
                string window = lineStr.Substring(i, patternLength);
                if (window == pattern)
                {
                    // 양쪽 경계: 보드 끝이면 open으로 간주(필요시 false로 처리 가능)
                    bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : true;
                    bool rightOpen = (i + patternLength < lineStr.Length) ? (lineStr[i + patternLength] == '0') : true;
                    if (leftOpen && rightOpen)
                        return true;
                }
            }
        }
        return false;
    }

    // 동적 슬라이딩 윈도우 방식을 이용하여 open four 패턴을 판정하는 함수입니다.
    private bool HasOpenFourInLineDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int candidateIndex;
        string lineStr = GetDynamicLineString(player, row, col, dRow, dCol, out candidateIndex);
        // open four 패턴 배열
        string[] openFourPatterns = { "011110", "0101110", "0110110", "0111010" };

        foreach (var pattern in openFourPatterns)
        {
            int patternLength = pattern.Length;
            for (int i = 0; i <= lineStr.Length - patternLength; i++)
            {
                if (candidateIndex < i || candidateIndex >= i + patternLength)
                    continue;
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

    // 기존 함수와 동일하게, 후보 돌을 기준으로 동적 슬라이딩 윈도우를 적용해 open three 발생 횟수를 세는 함수입니다.
    private int CountOpenThreeOccurrencesDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int candidateIndex;
        string lineStr = GetDynamicLineString(player, row, col, dRow, dCol, out candidateIndex);
        int count = 0;
        // 윈도우 길이를 고정값(예, 5글자, 6글자)로 검사합니다.
        // 필요에 따라 동적 윈도우 크기를 적용할 수 있도록 개선 가능합니다.
        // 5글자 윈도우 "01110" 검사
        for (int i = 0; i <= lineStr.Length - 5; i++)
        {
            if (candidateIndex < i || candidateIndex >= i + 5) continue;
            string window = lineStr.Substring(i, 5);
            if (window == "01110")
            {
                bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : true;
                bool rightOpen = (i + 5 < lineStr.Length) ? (lineStr[i + 5] == '0') : true;
                if (leftOpen && rightOpen)
                    count++;
            }
        }
        // 6글자 윈도우 "010110" 또는 "011010" 검사
        for (int i = 0; i <= lineStr.Length - 6; i++)
        {
            if (candidateIndex < i || candidateIndex >= i + 6) continue;
            string window = lineStr.Substring(i, 6);
            if (window == "010110" || window == "011010")
            {
                bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : true;
                bool rightOpen = (i + 6 < lineStr.Length) ? (lineStr[i + 6] == '0') : true;
                if (leftOpen && rightOpen)
                    count++;
            }
        }
        return count;
    }

    // 개선된 double three 판정 함수 – open four 판정을 동적 버전으로 사용합니다.
    private bool CheckDoubleThreeAccurate(PlayerType player, int row, int col)
    {
        int totalCount = 0;
        int[][] directions = {
            new int[]{ 0, 1 },
            new int[]{ 1, 0 },
            new int[]{ 1, 1 },
            new int[]{ 1, -1 }
        };

        foreach (var dir in directions)
        {
            // 동적 슬라이딩 윈도우 방식의 open four 판정을 사용하여,
            // open four가 아니라면 open three 횟수를 추가합니다.
            if (!HasOpenFourInLineDynamic(player, row, col, dir[0], dir[1]))
            {
                totalCount += CountOpenThreeOccurrencesDynamic(player, row, col, dir[0], dir[1]);
            }
        }
        return totalCount >= 2;
    }

    // 개선된 double four 판정 함수 – 동적 방식의 open four 판정을 사용합니다.
    private bool CheckDoubleFourAccurate(PlayerType player, int row, int col)
    {
        int count = 0;
        int[][] directions = {
            new int[]{ 0, 1 },
            new int[]{ 1, 0 },
            new int[]{ 1, 1 },
            new int[]{ 1, -1 }
        };

        foreach (var dir in directions)
        {
            if (HasOpenFourInLineDynamic(player, row, col, dir[0], dir[1]))
                count++;
        }
        return count >= 2;
    }

#endregion

    
}