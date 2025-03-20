using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class UserData
{
    public string userPassword;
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
    public string GetUserId() => _currentUserId;

    // 로그아웃 시 초기화(게임 종료)
    public void Clear()
    {
        _currentUserId = "";
        _currentUserData = null;
    }
    
    public override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        
    }
}
