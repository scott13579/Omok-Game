using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TierManager : MonoBehaviour
{
    private int _currentScore;
    private int _currentTier;

    private int[] _pointsToPromote = { 3, 5, 10 };
    private int[] _pointsToDemote = { -3, -5, -10 };

    public void InitializeTier(int score, int tier)
    {
        _currentScore = score;
        _currentTier = tier;
        
    }
}
