using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private GameObject signinPanel;
    [SerializeField] private GameObject signupPanel;
    [SerializeField] private GameObject replayPanel;
    
    private BlockController _blockController;
    private GameUIController gameUIController;
    // private GameResult.Gameresult _gameResult;
    
    private Canvas _canvas;

    private GameType _gameType;
    public enum PlayerType { None, PlayerA, PlayerB }

    private PlayerType[,] _board;
    
    private enum TurnType { PlayerA, PlayerB }
    public enum GameType { SinglePlayer }

    private enum GameResult
    {
        None,   //Game 중
        Win,    // 승리
        Lose,   // 패배
        Draw    // 비김
    }
    
    private void Start()
    { 
        // OpenSigninPanel();          // 시작 시 로그인 창 출력
    }

    // GameScene 호출하는 메서드
    public void ChangeToGameScene(GameType gameType)
    {
        _gameType = gameType; // GameType에 대한 정보 삭제 시 삭제 필
        SceneManager.LoadScene("Game");
    }
    
    // MainScene 호출하는 메서드
    public void ChangeToMainScene()
    {
        SceneManager.LoadScene("Main");
    }

    // SettingsPanel 호출하는 메서드
    public void OpenSettingsPanel()
    {
        if (_canvas != null)
        {
            var settingsPanelObject = Instantiate(settingsPanel, _canvas.transform);
            settingsPanelObject.GetComponent<PanelController>().Show();
        }
    }
    
    // ConfirmPanel 호출하는 메서드
    public void OpenConfirmPanel(string message,
        ConfirmPanelController.OnConfirmButtonClick onConfirmButtonClick)
    {
        if (_canvas != null)
        {
            var confirmPanelObject = Instantiate(confirmPanel, _canvas.transform);
            confirmPanelObject.GetComponent<ConfirmPanelController>()
                .Show(message, onConfirmButtonClick);
        }
    }

    // SigninPanel 호출 메서드
    public void OpenSigninPanel()
    {
        if (_canvas != null)
        {
            var signinPanelObject = Instantiate(signinPanel, _canvas.transform);
        }
    }
    // SignupPanel 호출 메서드
    public void OpenSignupPanel()
    {
        if (_canvas != null)
        {
            var signupPanelObject = Instantiate(signupPanel, _canvas.transform);
        }
    }

    // ReplayPanel 호출 메서드
    public void OpenReplayPanel()
    {
        var replayPanelObject = Instantiate(replayPanel, _canvas.transform);
        replayPanelObject.GetComponent<PanelController>().Show();
    
    }

    // GameOverPanel 호출 메서드
    public void OpenGameOverPanel()
    {
        _gameUIController.SetGameUIMode(_gameUIController.GameUIMode.GameOver);
    }

    private void StartGame()
    {
        // _board 초기화
        _board = new PlayerType[15, 15];
        
        // 블록 초기화
        _blockController.InitBlocks();
        
        // Game UI 초기화
        _gameUIController.SetGameUIMode(gameUIController.GameUIMode.Init);
        
        // 턴 시작
        SetTurn(TurnType.PlayerA);
    }

    
    /// <summary>
    /// 게임 오버 시 호출되는 함수
    /// </summary>
    /// <param name="gameResult">Win, Lose, Draw</param>
    private void EndGame(GameResult gameResult)
    {
        // 게임오버 표시
        gameUIController.SetGameUIMode(gameUIController.GameUIMode.GameOver);
        _blockController.OnBlockClickedDelegate = null;
        
        //TODO: GameResult클래스에서 구현된 게임 오버(Win/Lose/Draw) 메서드 실행 

        switch (gameResult)
        {
            case GameResult.Win:
                Debug.Log("PlayerA win");
                break;
            case GameResult.Lose:
                Debug.Log("Ai win");
                break;
            case GameResult.Draw:
                Debug.Log("Draw");
                break;
        }
    }
    
    /// <summary>
    /// _board에 새로운 값을 할당하는 함수
    /// </summary>
    /// <param name="playerType">할당하게 될 플레이어 타입</param>
    /// <param name="row">Row</param>
    /// <param name="col">Col</param>
    /// <returns>False가 반환되면 할당할 수 없고, True는 할당이 완료됨</returns>
    private bool SetNewBoardValue(PlayerType playerType, int row, int col)
    {
        if (_board[row, col] != PlayerType.None) return false;
        
        if (playerType == PlayerType.PlayerA)
        {
            _board[row, col] = playerType;
            _blockController.PlaceMarker(Block.MarkerType.BlackStone, row, col);
            return true;
        }
        else if (playerType == PlayerType.PlayerB)
        {
            _board[row, col] = playerType;
            _blockController.PlaceMarker(Block.MarkerType.WhiteStone, row, col);
            return true;
        }
        return false;
    }

    private void SetTurn(TurnType turnType)
    {
        switch (turnType)
        {
            case TurnType.PlayerA:
                _gameUIController.SetGameUIMode(gameUIController.GameUIMode.TurnA);
                _blockController.OnBlockClickedDelegate = (row, col) =>
                {
                    if (SetNewBoardValue(PlayerType.PlayerA, row, col))
                    {
                        var gameResult = CheckGameResult();
                        if (gameResult == gameResult.None)
                        {
                            SetTurn(TurnType.PlayerB);
                        }
                        else
                        {
                            EndGame(gameResult);
                        }
                    }
                    else
                    {
                        // TODO: 이미 있는 곳을 터치 시 처리
                    }
                };
                break;

            case TurnType.PlayerB:
            {
                case TurnType.PlayerB:
                    _gameUIController.SetGameUIMode(gameUIController.GameUIMode.TurnB)
                    {
                        var result = MinimaxAIController.GetBestMove(_board);
                        if (result.HasValue)
                        {
                            if (SetNewBoardValue(PlayerType.PlayerB, result.Value.row,
                                    result.Value.col))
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
                                // TODO: 이미 있는 곳을 터치 시
                            }
                        }
                        else
                        {
                            EndGame(GameResult.Win);
                        }
                        break;
                    }
                    
            }
        }
    }

    private GameResult CheckGameResult()
    {
        if(CheckGameWin(PlayerType.PlayerA)) { return GameResult.Win; }
        if(CheckGameWin(PlayerType.PlayerB)) { return GameResult.Lose; }
        if(CheckGameWin(PlayerType.IsAllBlocksPlaced(_board))) { return GameResult.Draw; }

        return GameResult.None;
    }

    private bool CheckGameWin(PlayerType playerType)
    {
        for (var row = 0; row < _board.GetLength(0); row++)
        {
            if(_board[row, 0] == playerType && _board[row, 1] == playerType && _board[row, 2] == playerType && _board[row, 3] == playerType)
        }
    }
    
    
    // 씬이 로드될 때 호출
    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Game")
        {
            // 씬에 배치된 오브젝트 찾기(BlockController, GameUIController)
            var blockController = GameObject.FindObjectOfType<BlockController>();
            _gameUIController = GameObject.FindObjectOfType<GameUIController>();
            
            // 게임 시작
            StartGame();
            
            if (blockController != null)
            {
                // Block Controller 초기화
                blockController.InitBlocks();
            }
            else
            {
                Debug.Log("Block Controller is null");
            }

            if (_gameUIController != null)
            {
                _gameUIController.SetGameUIMode(GameUIController.GameUIMode.Init);
            }
            else
            {
                Debug.Log("Game UI Controller is null");
            }
            
            
        }
        _canvas = GameObject.FindObjectOfType<Canvas>();
    }
    
    
    
}
