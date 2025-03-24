using UnityEngine;
using TMPro;

public class ReplayItem : MonoBehaviour
{
    [SerializeField] private TMP_Text matchText;
    [SerializeField] private TMP_Text resultText;

    /// <summary>
    /// 리플레이 정보를 설정하는 함수.
    /// </summary>
    public void SetReplayData(string opponent, string result)
    {
        matchText.text = opponent;  // 예: "vs CPU"
        resultText.text = result;   // 예: "승리", "무승부", "패배"
    }
}