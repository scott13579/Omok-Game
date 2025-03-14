using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TierManager : MonoBehaviour
{
    private int _currentScore;
    private int _currentTier;

    private int[] _pointsToPromote = { 3, 5, 10 };

    private void Start()
    {
        // 최초 로그인 시 점수
        InitializeTier(0,18);
    }

    /// <summary>
    /// 현재 점수를 유저 정보의 점수로 초기화 하는 함수
    /// </summary>
    /// <param name="score">유저 현재 점수</param>
    /// <param name="tier">유저 현재 급수</param>
    public void InitializeTier(int score, int tier)
    {
        _currentScore = score;
        _currentTier = tier;
    }

    /// <summary>
    /// 게임에서 이기거나 지면 점수 변경 및 승급,강등 조건 체크
    /// </summary>
    /// <param name="isWin">게임 결과</param>
    public void UpdateTier(bool isWin)
    {
        if (isWin)
        {
            _currentScore += 1;
            CheckPromotion(_currentScore);
        }
        else
        {
            _currentScore -= 1;
            CheckDemotion(_currentScore);
        }
        
        // 유저 정보에 현재 점수와 티어 전달
        // GameManager.Instance.userScore = _currentScore;
        // GameManager.Instance.userTier = _currentTier;
    }

    /// <summary>
    /// 승급 조건 체크
    /// </summary>
    /// <param name="score">유저 점수</param>
    private void CheckPromotion(int score)
    {
        int promotionCondition= GetPromotionPoints(_currentTier);
        if (score >= promotionCondition)
        {
            _currentScore = 0;
            if (_currentTier >= 2 && _currentTier <= 18)
            {
                _currentTier -= 1;
            }
        }
    }

    /// <summary>
    /// 강등 조건 체크
    /// </summary>
    /// <param name="score">유저 점수</param>
    private void CheckDemotion(int score)
    {
        int demotionCondition= -3;
        if (score <= demotionCondition)
        {
            _currentScore = 0;
            
            if (_currentTier >= 1 && _currentTier <= 17)
            {
                _currentTier += 1;
            }
        }
    }

    /// <summary>
    /// 승급에 필요한 포인트를 가져오는 함수
    /// </summary>
    /// <param name="tier">현재 급수</param>
    /// <returns>승급에 필요한 포인트</returns>
    private int GetPromotionPoints(int tier)
    {
        if (tier >= 10 && tier <= 18) return _pointsToPromote[0];
        if (tier >= 5 && tier <= 9) return _pointsToPromote[1];
        if (tier >= 2 && tier <= 4) return _pointsToPromote[2];
        return int.MaxValue;
    }
}

