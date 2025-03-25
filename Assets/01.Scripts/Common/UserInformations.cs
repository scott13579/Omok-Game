using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
}

public class UserInformations : Singleton<UserInformations>
{
    private string _currentUserId;
    private UserData _currentUserData;

    public void InitalizeUser(string id, UserData data)
    {
        _currentUserId = id;
        _currentUserData = data;
    }
    
    public int GetCoin() => _currentUserData.coin;
    public int GetScore() => _currentUserData.score;
    public int GetTier() => _currentUserData.tier;
    public bool IsPlayBGM() => _currentUserData.isPlayBGM;
    public bool IsPlaySFX() => _currentUserData.isPlaySFX;
    public string GetUserName() => _currentUserData.userNickname;
    public string GetUserId() => _currentUserId;

    /// <summary>
    /// 유저 데이터 업데이트
    /// </summary>
    /// <param name="scoreChanged">점수 정보</param>
    /// <param name="tierChanged">급수 정보</param>
    /// <param name="coinChanged">코인 정보</param>
    public void UpdateUserData(int scoreChanged, int tierChanged)
    {
        if (string.IsNullOrEmpty(_currentUserId)) return;
        
        _currentUserData.score = scoreChanged;
        _currentUserData.tier = tierChanged;
        
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }

    public void UpdateUserCoin(int coinChanged = 0)
    {
        if (string.IsNullOrEmpty(_currentUserId)) return;
        _currentUserData.coin += coinChanged;
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }

    /// <summary>
    /// 세팅 변경
    /// </summary>
    /// <param name="isPlayBGM">배경음 설정</param>
    /// <param name="isPlaySFX">효과음 설정</param>
    public void UpdateUserSettingsData(bool isPlayBGM, bool isPlaySFX)
    {
        _currentUserData.isPlayBGM = isPlayBGM;
        _currentUserData.isPlaySFX = isPlaySFX;
        
        PlayerPrefs.SetString(_currentUserId, JsonUtility.ToJson(_currentUserData));
        PlayerPrefs.Save();
    }
    
    // 로그아웃 시 초기화(게임 종료)
    public void Clear()
    {
        _currentUserId = "";
        _currentUserData = null;
    }
    
    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        
    }
}
