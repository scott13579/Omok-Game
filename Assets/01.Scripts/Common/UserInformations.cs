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
    
    
    public override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        
    }
}
