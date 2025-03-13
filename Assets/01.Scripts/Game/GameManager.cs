// using System;
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.SceneManagement;
//
// public class GameManager : Singleton<GameManager>
// {
//     [SerializeField] private GameObject settingsPanel;
//     [SerializeField] private GameObject confirmPanel;
//     [SerializeField] private GameObject signinPanel;
//     [SerializeField] private GameObject signupPanel;
//     [SerializeField] private GameObject replayPanel;
//     
//     private GameUIController gameUIController;
//     private Canvas _canvas;
//
//     private GameType _gameType;
//     public enum PlayerType { None, PlayerA, PlayerB }
//     public enum GameType { SinglePlayer }
//     
//     private void Start()
//     { 
//         // OpenSigninPanel();
//     }
//
//     // GameScene 호출하는 메서드
//     public void ChangeToGameScene(GameType gameType)
//     {
//         _gameType = gameType;
//         SceneManager.LoadScene("Game");
//     }
//     
//     // MainScene 호출하는 메서드
//     public void ChangeToMainScene()
//     {
//         SceneManager.LoadScene("Main");
//     }
//
//     // SettingsPanel 호출하는 메서드
//     public void OpenSettingsPanel()
//     {
//         if (_canvas != null)
//         {
//             var settingsPanelObject = Instantiate(settingsPanel, _canvas.transform);
//             settingsPanelObject.GetComponent<PanelController>().Show();
//         }
//     }
//     
//     /// <summary>
//     /// OpenConfirmPanel 호출 메서드
//     /// </summary>
//     /// <param name="message"> 출력될 메세지 </param>
//     /// <param name="onConfirmButtonClick">Confirm버튼을 눌렀을 때 Callback해줄 함수</param>
//     public void OpenConfirmPanel(string message,
//         ConfirmPanelController.OnConfirmButtonClick onConfirmButtonClick)
//     {
//         if (_canvas != null)
//         {
//             var confirmPanelObject = Instantiate(confirmPanel, _canvas.transform);
//             confirmPanelObject.GetComponent<ConfirmPanelController>().Show(message, onConfirmButtonClick);
//         }
//     }
//
//     // SigninPanel 호출 메서드
//     public void OpenSigninPanel()
//     {
//         if (_canvas != null)
//         {
//             var signinPanelObject = Instantiate(signinPanel, _canvas.transform);
//         }
//     }
//     // SignupPanel 호출 메서드
//     public void OpenSignupPanel()
//     {
//         if (_canvas != null)
//         {
//             var signupPanelObject = Instantiate(signupPanel, _canvas.transform);
//         }
//     }
//
//     // ReplayPanel 호출 메서드
//     public void OpenReplayPanel()
//     {
//         var replayPanelObject = Instantiate(replayPanel, _canvas.transform);
//         replayPanelObject.GetComponent<PanelController>().Show();
//     
//     }
//
//     // GameOverPanel 호출 메서드
//     public void OpenGameOverPanel()
//     {
//         _gameUIController.SetGameUIMode(_gameUIController.GameUIMode.GameOver);
//     }
//
//     
//     // 씬이 로드될 때 호출
//     protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//     {
//         if (scene.name == "Game")
//         {
//             // 씬에 배치된 오브젝트 찾기(BlockController, GameUIController)
//             var blockController = GameObject.FindObjectOfType<BlockController>();
//             _gameUIController = GameObject.FindObjectOfType<GameUIController>();
//             
//             if (blockController != null)
//             {
//                 // Block Controller 초기화
//                 blockController.InitBlocks();
//             }
//             else
//             {
//                 Debug.Log("Block Controller is null");
//             }
//
//             if (_gameUIController != null)
//             {
//                 _gameUIController.SetGameUIMode(GameUIController.GameUIMode.Init);
//             }
//             else
//             {
//                 Debug.Log("Game UI Controller is null");
//             }
//             
//             
//         }
//         _canvas = GameObject.FindObjectOfType<Canvas>();
//     }
//     
//     
// }
