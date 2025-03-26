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

    private bool HasOpenThreeInLine(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int lineLength = 7;
        char[] line = new char[lineLength];
        for (int i = 0; i < lineLength; i++)
        {
            int r = row + (i - 3) * dRow;
            int c = col + (i - 3) * dCol;
            if (IsValidPosition(r, c))
            {
                if (_board[r, c] == player) line[i] = '1';
                else if (_board[r, c] == PlayerType.None) line[i] = '0';
                else line[i] = '2';
            }
            else line[i] = '2';
        }
        string lineStr = new string(line);
        string[] openThreePatterns = { "01110", "010110", "011010" };
        foreach (var pattern in openThreePatterns)
        {
            if (lineStr.Contains(pattern)) return true;
        }
        return false;
    }

    private bool HasOpenFourInLine(PlayerType player, int row, int col, int dRow, int dCol)
    {
        int lineLength = 7;
        char[] line = new char[lineLength];
        for (int i = 0; i < lineLength; i++)
        {
            int r = row + (i - 3) * dRow;
            int c = col + (i - 3) * dCol;
            if (IsValidPosition(r, c))
            {
                if (_board[r, c] == player) line[i] = '1';
                else if (_board[r, c] == PlayerType.None) line[i] = '0';
                else line[i] = '2';
            }
            else line[i] = '2';
        }
        string lineStr = new string(line);
        string[] openFourPatterns = { "011110", "0101110", "0110110", "0111010" };
        foreach (var pattern in openFourPatterns)
        {
            if (lineStr.Contains(pattern)) return true;
        }
        return false;
    }

        // 후보 위치(row, col)에서 주어진 방향(dRow, dCol)에 대해 동적으로 라인을 추출하고,
    // 그 라인에서 후보가 포함된 윈도우들을 검사하여 열린3 발생 횟수를 반환하는 함수 예제입니다.
    private int CountOpenThreeOccurrencesDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        // 1. 해당 방향의 시작점을 결정 (보드 경계까지 거슬러 올라감)
        int startRow = row, startCol = col;
        while (IsValidPosition(startRow - dRow, startCol - dCol))
        {
            startRow -= dRow;
            startCol -= dCol;
        }
        
        // 2. 시작점부터 보드 경계까지 라인을 동적으로 추출
        List<char> lineList = new List<char>();
        int candidateIndex = -1; // 후보 착수 위치의 인덱스
        int index = 0;
        int r = startRow, c = startCol;
        while (IsValidPosition(r, c))
        {
            if (r == row && c == col)
                candidateIndex = index;
            
            // 값 매핑: 빈 칸은 '0', 흑돌(현재 플레이어) '1', 백돌 '2'
            char cellChar = '0';
            if (_board[r, c] != PlayerType.None)
                cellChar = _board[r, c] == player ? '1' : '2';
            
            lineList.Add(cellChar);
            index++;
            r += dRow;
            c += dCol;
        }
        
        string lineStr = new string(lineList.ToArray());
        int count = 0;
        
        // 3. 후보 착수가 포함된 위치를 중심으로 가능한 모든 윈도우를 검사
        // (윈도우 길이는 패턴에 따라 5글자 또는 6글자)
        // 각 윈도우에 대해, 윈도우 바로 바깥쪽 셀(즉, 윈도우 왼쪽과 오른쪽)이 실제 보드에서 빈 칸('0')인지 체크합니다.
        
        // 예: 5글자 윈도우 "01110" 검사
        for (int i = 0; i <= lineStr.Length - 5; i++)
        {
            // 후보 착수가 윈도우 안에 포함되어 있는지 체크
            if (candidateIndex < i || candidateIndex >= i + 5) continue;
            
            string window = lineStr.Substring(i, 5);
            if (window == "01110")
            {
                bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : false;
                bool rightOpen = (i + 5 < lineStr.Length) ? (lineStr[i + 5] == '0') : false;
                if (leftOpen && rightOpen)
                    count++;
            }
        }
        
        // 예: 6글자 윈도우 "010110" 또는 "011010" 검사
        for (int i = 0; i <= lineStr.Length - 6; i++)
        {
            if (candidateIndex < i || candidateIndex >= i + 6) continue;
            
            string window = lineStr.Substring(i, 6);
            if (window == "010110" || window == "011010")
            {
                bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : false;
                bool rightOpen = (i + 6 < lineStr.Length) ? (lineStr[i + 6] == '0') : false;
                if (leftOpen && rightOpen)
                    count++;
            }
        }
        
        return count;
    }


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
            // 해당 방향이 열린4를 형성한다면 열린3 판정에서 제외한다.
            if (!HasOpenFourInLine(player, row, col, dir[0], dir[1]))
            {
                totalCount += CountOpenThreeOccurrencesDynamic(player, row, col, dir[0], dir[1]);
            }
        }
        return totalCount >= 2;
    }

    private bool HasOpenFourInLineDynamic(PlayerType player, int row, int col, int dRow, int dCol)
    {
        // 1. 방향에 대해 라인의 시작점 결정 (보드 경계까지 거슬러 올라감)
        int startRow = row, startCol = col;
        while (IsValidPosition(startRow - dRow, startCol - dCol))
        {
            startRow -= dRow;
            startCol -= dCol;
        }
    
        // 2. 시작점부터 보드 경계까지 라인 추출
        List<char> lineList = new List<char>();
        int candidateIndex = -1;
        int index = 0;
        int r = startRow, c = startCol;
        while (IsValidPosition(r, c))
        {
            if (r == row && c == col)
                candidateIndex = index;
            char cellChar = '0';
            if (_board[r, c] != PlayerType.None)
                cellChar = _board[r, c] == player ? '1' : '2';
            lineList.Add(cellChar);
            index++;
            r += dRow;
            c += dCol;
        }
        string lineStr = new string(lineList.ToArray());

        // 3. 후보 돌이 포함된 윈도우들을 순회하며 open four 패턴 확인
        string[] openFourPatterns = { "011110", "0101110", "0110110", "0111010" };
        foreach (var pattern in openFourPatterns)
        {
            int windowLength = pattern.Length;
            for (int i = 0; i <= lineStr.Length - windowLength; i++)
            {
                if (candidateIndex < i || candidateIndex >= i + windowLength) continue;
                string window = lineStr.Substring(i, windowLength);
                if (window == pattern)
                {
                    bool leftOpen = (i - 1 >= 0) ? (lineStr[i - 1] == '0') : false;
                    bool rightOpen = (i + windowLength < lineStr.Length) ? (lineStr[i + windowLength] == '0') : false;
                    if (leftOpen && rightOpen)
                        return true;
                }
            }
        }
        return false;
    }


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