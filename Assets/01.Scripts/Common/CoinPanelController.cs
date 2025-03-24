using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class CoinPanelController : MonoBehaviour
{
    [SerializeField] private GameObject _coinRemoveImageObject;
    [SerializeField] private TMP_Text _coinCountText;
    
    [SerializeField] private AudioClip _coinRemoveAudioClip;
    [SerializeField] private AudioClip _coinAddAudioClip;
    [SerializeField] private AudioClip _coinEmptyAudioClip;
    
    private AudioSource _audioSource;
    
    private int _coinCount;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
<<<<<<< Updated upstream:Assets/01.Scripts/Common/CoinPanelCotroller.cs
        // 유저인포, 게임 매니저 작성 시 삭제
        InitCoinCount(1000);
        
        // 유저 정보의 코인 갯수로 초기화
        // InitCoinCount(GameManager.Instance.coinCount);
=======
        // 현재 로그인된 유저가 있는지 확인
        if (!string.IsNullOrEmpty(UserInformations.Instance.GetUserId()))
        {
            // 로그인된 유저라면 코인 값을 초기화해서 화면에 표시
            InitCoinCount(UserInformations.Instance.GetCoin());
        }
        else
        {
            // 로그인되지 않은 상태라면 초기화 생략 + 경고 로그 출력
            Debug.LogWarning("코인 초기화 실패: 로그인된 유저 정보가 없습니다.");
        }
>>>>>>> Stashed changes:Assets/01.Scripts/Common/CoinPanelController.cs
    }

    /// <summary>
    /// Coin Panel에 코인 수 초기화
    /// </summary>
    /// <param name="coinCount">코인 수</param>
    public void InitCoinCount(int coinCount)
    {
        _coinCount = coinCount;
        _coinCountText.text = _coinCount.ToString();
    }

    private void ChangeTextAnimation(bool isAdd, Action onComplete = null)
    {
        float duration = 0.2f;
        float yPos = 40f;
        
        _coinCountText.rectTransform.DOAnchorPosY(-yPos, duration);
        _coinCountText.DOFade(0, duration).OnComplete(() =>
        {
            if (isAdd)
            {
                var currentCoinCount = _coinCountText.text;
                _coinCountText.text = (int.Parse(currentCoinCount) + 100).ToString();
            }
            else
            {
                var currentCoinCount = _coinCountText.text;
                _coinCountText.text = (int.Parse(currentCoinCount) - 100).ToString();
            }
            
            // Coin Panel의 Width를 글자 수에 따라 변경
            var textLength = _coinCountText.text.Length;
            GetComponent<RectTransform>().sizeDelta = new Vector2(350 + textLength * 10f, 250f);
            
            // 새로운 코인 수 추가 애니메이션
            _coinCountText.rectTransform.DOAnchorPosY(yPos, 0);
            _coinCountText.rectTransform.DOAnchorPosY(0, duration);
            _coinCountText.DOFade(1, duration).OnComplete(() =>
            {
                DOVirtual.DelayedCall(0.5f, () => onComplete?.Invoke());
            });
        });
    }
    
    /// <summary>
    /// 코인을 구매했을 때 코인 갯수 증가
    /// </summary>
    /// <param name="coinCount">얼마 구매했는지에 대한 정보</param>
    public void AddCoin(int coinCount)
    {
        Sequence sequence = DOTween.Sequence();

        for (int i = 0; i < coinCount; i++)
        {
            sequence.AppendCallback(() =>
            {
                // 유저인포, 게임 매니저 작성 시 삭제
                _coinCount += 100;
                
                // 코인을 구매했을 때 유저 정보의 코인 갯수 증가
                // GameManager.Instance.coinCount += 100;
                
                ChangeTextAnimation(true);

                // 효과음 재생
                // 세팅 패널, 유저 인포메이션 작성 시 주석 해제
                // if (UserInformations.IsPlaySFX)
                _audioSource.PlayOneShot(_coinAddAudioClip);
            });
            sequence.AppendInterval(0.5f);
        }
    }

    public void EmptyCoin()
    {
        // 효과음 재생
        // 세팅 패널, 유저 인포메이션 작성 시 주석 해제
        // if (UserInformations.IsPlaySFX)
        _audioSource.PlayOneShot(_coinEmptyAudioClip);
        
        GetComponent<RectTransform>().DOPunchPosition(new Vector3(20f, 0f, 0f), 1f, 7);
    }

    public void RemoveCoin(Action onComplete = null)
    {
        // 효과음 재생 
        // 세팅 패널, 유저 인포메이션 작성 시 주석 해제
        // if (UserInformations.IsPlaySFX) 
        _audioSource.PlayOneShot(_coinRemoveAudioClip);
        
        // 코인 사라지는 연출
        _coinRemoveImageObject.SetActive(true);
        _coinRemoveImageObject.transform.localScale = Vector3.one;

        Sequence coinSequence = DOTween.Sequence();
        float jumpHeight = 100f;
        float jumpDuration = 0.3f;

        // 코인 점프
        coinSequence.Append(_coinRemoveImageObject.GetComponent<RectTransform>()
            .DOAnchorPosY(jumpHeight, jumpDuration)
            .SetRelative(true)
            .SetEase(Ease.OutQuad));
        coinSequence.Join(_coinRemoveImageObject.GetComponent<Image>()
            .DOFade(0f, jumpDuration * 0.4f)
            .SetDelay(jumpDuration * 0.4f));

        // 코인 복귀, 텍스트 변경
        coinSequence.AppendCallback(() =>
        {
            _coinRemoveImageObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(-50, 0);
            
            // 유저인포, 게임 매니저 작성 시 삭제
            _coinCount -= 100;
            
            // 코인을 구매했을 때 유저 정보의 코인 갯수 감소
            // GameManager.Instance.coinCount -= 100;
        });
        coinSequence.Append(DOTween.Sequence().Join(_coinRemoveImageObject.GetComponent<Image>()
                .DOFade(1f, 0.3f)
                .SetEase(Ease.InQuad))
            .JoinCallback(() => ChangeTextAnimation(false, onComplete)));
    }
}
