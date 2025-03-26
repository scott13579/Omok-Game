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
    
    private int _currentGameCount;

    public enum PlayerType
    {
        None,
        PlayerA,
        PlayerB
    }

    public enum GameType
    {
        SinglePlayer
    }

    // 내부적으로 턴 관리를 위한 열거형
    private enum TurnType
    {
        PlayerA,
        PlayerB
    }

    // 게임 결과 열거형
    public enum GameResult
    {
        None,
        Win,
        Lose,
        Draw
    }

    private GameType _gameType;
    private PlayerType[,] _board;
    private const int boardSize = 15; // 15x15 보드
    private const int winCondition = 5; // 5목 승리 조건

    private void Awake()
    {
        _board = new PlayerType[boardSize, boardSize];
        _blockController = GameObject.FindObjectOfType<BlockController>();
        // Debug.Log("GameManager: Board initialized in Awake()");
        SceneManager.sceneLoaded += OnSceneLoaded;
        
    }

    private void Start()
    {
        _board ??= new PlayerType[boardSize, boardSize];

        /*
        if (_blockController != null)
        {
            _blockController.GenerateBoard();
        }
        else
        {
            Debug.LogError("_blockController가 할당되지 않았습니다!");
        }
        */
        
        _canvas = FindObjectOfType<Canvas>();
        
        // 씬 로드 전 또는 Start에서 게임 시작
        if (_board != null && _blockController != null)
        {
            StartGame();
        }
    }

    // GameScene으로 전환
    public void ChangeToGameScene(GameType gameType)
    {
        _gameType = gameType;
        SceneManager.LoadScene("Game_syr2_block");
    }

    // MainScene으로 전환
    public void ChangeToMainScene()
    {
        SceneManager.LoadScene("Main_KWS");
    }
    
    // OpenConfirmPanel을 호출 - GameUIController 오류를 임시 차단을 위해 작성
    public void OpenConfirmPanel(string message, Action onConfirmButtonClick)
    {
        if (_canvas != null)
        {
            var confirmPanelObject = Instantiate(confirmPanel, _canvas.transform);
            confirmPanelObject.GetComponent<ConfirmPanelController>()
                .Show(message, onConfirmButtonClick);
        }
    }
    
    private void StartGame()
    {
        _tierManager = FindObjectOfType<TierManager>();
        
        // 게임 시작 시 현재 판 수 증가
        _currentGameCount = UserInformations.Instance.StartNewGame();
        
        // 보드 재초기화
        _board = new PlayerType[boardSize, boardSize];
        _blockController.GenerateBoard();
        // UI 초기화
        _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.Init);
        // PlayerA(User)부터 시작
        SetTurn(TurnType.PlayerA);
    }

    /// <summary>
    /// 보드에 돌을 놓고, 성공 시 true 반환
    /// </summary>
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

        _board[row, col] = playerType;
        _blockController.PlaceMarker(
            playerType == PlayerType.PlayerA ? Block.MarkerType.Black : Block.MarkerType.White,
            row, col);
        
        Debug.Log($"[SetNewBoardValue] {playerType}가 {row}, {col} 위치에 착수했습니다.");
        
        // 턴마다 기록
        RecordMove(row, col, playerType);
        Debug.Log($"착수 : {row}, {col}, {playerType}");

        return true;
    }

    private void RecordMove(int row, int col, PlayerType playerType)
    {
        var move = new MoveData { row = row, col = col, playerType = playerType };
        UserInformations.Instance.RecordMove(_currentGameCount, move);
    }

    
    /// <summary>
    /// 턴 전환 처리: PlayerA(User)와 PlayerB(AI)를 구분하여 처리
    /// </summary>
    private void SetTurn(TurnType turnType)
    {
        switch (turnType)
        {
            case TurnType.PlayerA:
                _gameUIController?.SetGameUIMode(GameUIController.GameUIMode.TurnA);
                _blockController.OnBlockClickedDelegate = (row, col) =>
                {
                    if (SetNewBoardValue(PlayerType.PlayerA, row, col))
                    {
                        var gameResult = CheckGameResult();
                        if (gameResult == GameResult.None)
                        {
                            SetTurn(TurnType.PlayerB);
                        }
                        else
                        {
                            EndGame(gameResult);
                        }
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
            //             var gameResult = CheckGameResult();
            //             if (gameResult == GameResult.None)
            //             {
            //                 SetTurn(TurnType.PlayerA);
            //             }
            //             else
            //             {
            //                 EndGame(gameResult);
            //             }
            //         }
            //     };
            //     break;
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
            else
            {
                EndGame(GameResult.Win); // AI가 둘 수 없으면 인간 승리 처리
            }
        }
    }

    /// <summary>
    /// 승리, 패배, 무승부 여부를 결정
    /// </summary>
    private GameResult CheckGameResult()
    {
        if (CheckGameWin(PlayerType.PlayerA))
        {
            return GameResult.Win;
        }

        if (CheckGameWin(PlayerType.PlayerB))
        {
            return GameResult.Lose;
        }

        if (IsBoardFull())
        {
            return GameResult.Draw;
        }

        return GameResult.None;
    }

    /// <summary>
    /// 보드가 전부 채워졌는지 검사
    /// </summary>
    private bool IsBoardFull()
    {
        for (int row = 0; row < boardSize; row++)
        for (int col = 0; col < boardSize; col++)
            if (_board[row, col] == PlayerType.None)
                return false;
        return true;
    }

    /// <summary>
    /// 주어진 좌표가 보드 내 유효한지 검사
    /// </summary>
    private bool IsValidPosition(int row, int col)
    {
        return row >= 0 && row < boardSize && col >= 0 && col < boardSize;
    }

    /// <summary>
    /// 오목 승리 및 금수(렌주룰) 체크  
    /// PlayerA-User(흑, 금수 적용): 장목, 3-3, 4-4 금수 (현재 미구현) 
    /// PlayerB-AI(백): 오목 승리만 검사 (렌주룰 미적용)
    /// </summary>
    private bool CheckGameWin(PlayerType playerType)
    {
        // 기본 승리 조건: 가로, 세로, 두 대각선에 대해 오목 확인
        bool basicWin = false;

        // 가로 검사
        for (int row = 0; row < boardSize; row++)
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

            if (basicWin)
            {
                break;
            }
        }

        // 세로 검사
        if (!basicWin)
        {
            for (int col = 0; col < boardSize; col++)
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

                if (basicWin)
                {
                    break;
                }
            }
        }

        // 우하단 대각선 검사
        if (!basicWin)
        {
            for (int row = 0; row <= boardSize - winCondition; row++)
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

                if (basicWin)
                {
                    break;
                }
            }
        }

        // 좌하단 대각선 검사
        if (!basicWin)
        {
            for (int row = 0; row <= boardSize - winCondition; row++)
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

                if (basicWin)
                {
                    break;
                }
            }
        }

        // 기본 승리 조건이 만족되지 않으면 false
        if (!basicWin)
        {
            return false;
        }

        return true;
    }

    // 지정한 방향으로 연속된 돌의 개수를 센다. 렌주룰 적용 시에 확인
    // private int CountConsecutive(PlayerType playerType, int row, int col, int dRow, int dCol)
    // {
    //     int count = 0;
    //     while (IsValidPosition(row, col) && _board[row, col] == playerType)
    //     {
    //         count++;
    //         row += dRow;
    //         col += dCol;
    //     }
    //
    //     return count;
    // }

    /// <summary>
    /// 게임 오버 처리: UI 업데이트 및 사용자 입력 차단
    /// </summary>
    private void EndGame(GameResult gameResult)
    {
        _blockController.OnBlockClickedDelegate = null;
        //_gameUIController?.SetGameUIMode(GameUIController.GameUIMode.GameOverAWin);
        
        UserInformations.Instance.SaveUserData(_currentGameCount, gameResult);
        Debug.Log($"게임 결과 : {gameResult}");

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

    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // OnSceneLoaded에 불려올 씬 이름이 일치해야 합니다.
        if (scene.name == "Game_syr2_block")
        {
            _blockController = GameObject.FindObjectOfType<BlockController>();
            _gameUIController = GameObject.FindObjectOfType<GameUIController>();

            StartGame();

            if (_blockController != null)
            {
                _blockController.GenerateBoard();
            }
            else
            {
                Debug.Log("BlockController is null");
            }

            if (_gameUIController != null)
            {
                _gameUIController.SetGameUIMode(GameUIController.GameUIMode.Init);
                _gameUIController.InitializeUserUI(); // 유저 UI 초기화
            }
            else
            {
                Debug.Log("GameUIController is null");
            }
        }

        _canvas = GameObject.FindObjectOfType<Canvas>();
    }
    
    
    // 필요시 어플리케이션 종료 처리 (Pc버전에 맞게 적용할 예정)
    // private void OnApplicationQuit()
    // {
    //     //게임을 종료 시 현재 UserData를 UserInformation으로 전달할 코드 작성
    // }
}