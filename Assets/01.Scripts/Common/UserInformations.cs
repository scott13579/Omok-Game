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
}

public class UserInformations : Singleton<UserInformations>
{
    public string currentUserId
    {
        get {return PlayerPrefs.GetString("currentUserId", "");}
        set { PlayerPrefs.SetString("currentUserId", value);}
    }

    private UserData _currentUserData;

    
    
    public override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        
    }
}
