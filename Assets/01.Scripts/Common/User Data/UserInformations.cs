using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

[Serializable]
public class UserData
{
    public string userPassword;
    public string userNickname;
    public int coin;
    public int score;
    public int tier;
    public bool isPlayBGM;
    public bool isPlaySFX;
    public string gameRecordsJson; // 딕셔너리를 JSON으로 저장
    public string profileImageId;
    [NonSerialized] 
    public Dictionary<int, List<MoveData>> gameRecords = new Dictionary<int, List<MoveData>>();
    [NonSerialized]
    public Dictionary<int, GameManager.GameResult> gameResults = new Dictionary<int, GameManager.GameResult>(); // 승패 저장
}

public class UserInformations : Singleton<UserInformations>
{
    private string _currentUserId;
    private const int MaxGameRecords = 15;
    private UserData _currentUserData;
    
    /// <summary>
    /// 로그인 시 유저 데이터 초기화
    /// </summary>
    /// <param name="id">Id</param>
    /// <param name="data">패스워드, 닉네임, 코인, 점수, 급수, 설정값, 전적</param>
    public void InitalizeUser(string id, UserData data)
    {
        _currentUserId = id;
        _currentUserData = data;
        
        // JSON에서 딕셔너리 로드
        if (!string.IsNullOrEmpty(_currentUserData.gameRecordsJson))
        {
            var wrapper = JsonUtility.FromJson<GameRecordsWrapper>(_currentUserData.gameRecordsJson);
            _currentUserData.gameRecords = wrapper.ToDictionary();
            _currentUserData.gameResults = wrapper.ToResultsDictionary();
            Debug.Log($"로드 후 게임 수: {_currentUserData.gameRecords.Count}, 키: {string.Join(", ", _currentUserData.gameRecords.Keys.OrderBy(k => k))}");
            TrimGameRecords();
        }
        else
        {
            _currentUserData.gameRecords = new Dictionary<int, List<MoveData>>();
            _currentUserData.gameResults = new Dictionary<int, GameManager.GameResult>();
            Debug.Log("gameRecordsJson 없음 - 새 딕셔너리 생성");
        }
    }
    
    public int GetCoin() => _currentUserData.coin;
    public int GetScore() => _currentUserData.score;
    public int GetTier() => _currentUserData.tier;
    public int GetGameCount() => _currentUserData.gameRecords.Count;
    public bool IsPlayBGM() => _currentUserData.isPlayBGM;
    public bool IsPlaySFX() => _currentUserData.isPlaySFX;
    public string GetUserName() => _currentUserData.userNickname;
    public string GetUserId() => _currentUserId;
    public string GetUserProfileImageId() => _currentUserData.profileImageId;
    public IReadOnlyDictionary<int, List<MoveData>> GetAllGameRecords() => _currentUserData.gameRecords;

    /// <summary>
    /// 유저 점수, 급수 업데이트
    /// </summary>
    /// <param name="scoreChanged">점수 정보</param>
    /// <param name="tierChanged">급수 정보</param>
    public void UpdateUserData(int scoreChanged, int tierChanged)
    {
        if (string.IsNullOrEmpty(_currentUserId)) return;
        
        _currentUserData.score = scoreChanged;
        _currentUserData.tier = tierChanged;
        
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }

    /// <summary>
    /// 유저 코인 업데이트
    /// </summary>
    /// <param name="coinChanged">코인 정보</param>
    public void UpdateUserCoin(int coinChanged = 0)
    {
        if (string.IsNullOrEmpty(_currentUserId)) return;
        
        _currentUserData.coin += coinChanged;
        
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }

    /// <summary>
    /// BGM 변경
    /// </summary>
    /// <param name="isPlayBGM">배경음 설정</param>
    
    public void UpdateUserBGMData(bool isPlayBGM)
    {
        _currentUserData.isPlayBGM = isPlayBGM;
        
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// SFX 변경
    /// </summary>
    /// <param name="isPlaySFX"></param>
    public void UpdateUserSFXData(bool isPlaySFX)
    {
        _currentUserData.isPlaySFX = isPlaySFX;
        
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// 게임이 새로 시작 될 때마다 현재 게임 카운트 증가
    /// </summary>
    /// <returns>현재 게임 카운트</returns>
    public int StartNewGame()
    {
        if (string.IsNullOrEmpty(_currentUserId)) return -1;
        Debug.Log($"StartNewGame 시작 - 현재 기록 수: {_currentUserData.gameRecords.Count}, 키: {string.Join(", ", _currentUserData.gameRecords.Keys.OrderBy(k => k))}");
        
        int gameCount = _currentUserData.gameRecords.Keys.Any() ? _currentUserData.gameRecords.Keys.Max() + 1 : 1;
        _currentUserData.gameRecords[gameCount] = new List<MoveData>();
        Debug.Log($"새 게임 추가 후 - 게임 번호: {gameCount}, 기록 수: {_currentUserData.gameRecords.Count}, 키: {string.Join(", ", _currentUserData.gameRecords.Keys.OrderBy(k => k))}");
        
        TrimGameRecords();
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
        
        Debug.Log($"StartNewGame 종료 - 저장 후 키: {string.Join(", ", _currentUserData.gameRecords.Keys.OrderBy(k => k))}");
        return gameCount;
    }
    
    /// <summary>
    /// 플레이어의 수를 저장하는 함수
    /// </summary>
    /// <param name="gameCount">현재 게임 카운트</param>
    /// <param name="moveData">플레이어 타입, 돌 좌표</param>
    public void RecordMove(int gameCount, MoveData moveData)
    {
        if (_currentUserData.gameRecords.ContainsKey(gameCount))
        {
            _currentUserData.gameRecords[gameCount].Add(moveData);
        }
    }
    
    /// <summary>
    /// 플레이어의 수를 저장한 딕셔너리를 Json으로 변환 후 유저 정보에 저장
    /// </summary>
    public void SaveUserData(int gameCount, GameManager.GameResult gameResult)
    {
        if (string.IsNullOrEmpty(_currentUserId)) return;
        Debug.Log($"게임 저장 : {gameCount}, 결과 : {gameResult}");

        _currentUserData.gameResults[gameCount] = gameResult; // 승패 저장
        
        _currentUserData.gameRecordsJson = JsonUtility.ToJson
            (new GameRecordsWrapper(_currentUserData.gameRecords, _currentUserData.gameResults));
        
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }
    
    /// <summary>
    /// 유저 정보에 저장되어 있는 Json을 딕셔너리로 변환
    /// </summary>
    /// <param name="gameCount">n번째 게임</param>
    /// <returns>플레이어의 수</returns>
    public List<MoveData> GetGameRecord(int gameCount)
    {
        return _currentUserData.gameRecords.ContainsKey(gameCount) ? _currentUserData.gameRecords[gameCount] : null;
    }

    /// <summary>
    /// 유저 정보에 저장되어 있는 Json을 딕셔너리로 변환
    /// </summary>
    /// <param name="gameCount">n번째 게임</param>
    /// <returns>승패 결과</returns>
    public GameManager.GameResult GetGameResult(int gameCount)
    {
        return _currentUserData.gameResults.ContainsKey(gameCount) 
            ? _currentUserData.gameResults[gameCount] : GameManager.GameResult.None;
    }

    // 직렬화를 위한 래퍼 클래스
    [Serializable]
    private class GameRecordsWrapper
    {
        public List<GameRecordEntry> entries;

        public GameRecordsWrapper(Dictionary<int, List<MoveData>> records, 
            Dictionary<int, GameManager.GameResult> results)
        {
            entries = new List<GameRecordEntry>();
            foreach (var kvp in records)
            {
                entries.Add(new GameRecordEntry 
                    { gameCount = kvp.Key,
                        moves = kvp.Value,
                        gameResult = results.ContainsKey(kvp.Key) ? results[kvp.Key] : GameManager.GameResult.None
                    });
            }
        }

        public Dictionary<int, List<MoveData>> ToDictionary()
        {
            var dict = new Dictionary<int, List<MoveData>>();
            foreach (var entry in entries)
            {
                dict[entry.gameCount] = entry.moves;
            }
            return dict;
        }
        
        public Dictionary<int, GameManager.GameResult> ToResultsDictionary()
        {
            var dict = new Dictionary<int, GameManager.GameResult>();
            foreach (var entry in entries)
            {
                dict[entry.gameCount] = entry.gameResult;
            }
            return dict;
        }
    }

    [Serializable]
    private class GameRecordEntry
    {
        public int gameCount;
        public List<MoveData> moves;
        public GameManager.GameResult gameResult;
    }
    
    // 로그아웃 시 초기화(게임 종료)
    public void Clear()
    {
        _currentUserId = "";
        _currentUserData = null;
    }
    
    /// <summary>
    /// 게임 기록을 15판으로 제한
    /// </summary>
    private void TrimGameRecords()
    {
        Debug.Log($"TrimGameRecords 호출 - 현재 게임 수: {_currentUserData.gameRecords.Count}, 키: {string.Join(", ", _currentUserData.gameRecords.Keys.OrderBy(k => k))}");
        while (_currentUserData.gameRecords.Count > MaxGameRecords)
        {
            int minGameCount = _currentUserData.gameRecords.Keys.Min();
            Debug.Log($"삭제: Game {minGameCount}");
            _currentUserData.gameRecords.Remove(minGameCount);
            _currentUserData.gameResults.Remove(minGameCount);
        }
        _currentUserData.gameRecordsJson = JsonUtility.ToJson(new GameRecordsWrapper(_currentUserData.gameRecords, _currentUserData.gameResults));
        Debug.Log($"TrimGameRecords 종료 - 남은 게임 수: {_currentUserData.gameRecords.Count}, 키: {string.Join(", ", _currentUserData.gameRecords.Keys.OrderBy(k => k))}");
    }

    
    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        
    }
}
