using System;
using UnityEngine;
using DG.Tweening;
using TMPro;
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
        if (!string.IsNullOrEmpty(UserInformations.Instance.GetUserId()))
        {
            InitCoinCount(UserInformations.Instance.GetCoin());
        }
        else
        {
            Debug.LogWarning("코인 초기화 실패: 로그인된 유저 정보가 없습니다.");
        }
    }

    public void InitCoinCount(int coinCount)
    {
        _coinCount = coinCount;
        _coinCountText.text = _coinCount.ToString();
    }

    private void ChangeTextAnimation(int coinDelta, Action onComplete = null)
    {
        float duration = 0.2f;
        float yPos = 40f;

        _coinCountText.rectTransform.DOAnchorPosY(-yPos, duration);
        _coinCountText.DOFade(0, duration).OnComplete(() =>
        {
            var currentCoinCount = int.Parse(_coinCountText.text);
            _coinCountText.text = (currentCoinCount + coinDelta).ToString();

            var textLength = _coinCountText.text.Length;
            GetComponent<RectTransform>().sizeDelta = new Vector2(350 + textLength * 10f, 250f);

            _coinCountText.rectTransform.DOAnchorPosY(yPos, 0);
            _coinCountText.rectTransform.DOAnchorPosY(0, duration);
            _coinCountText.DOFade(1, duration).OnComplete(() =>
            {
                DOVirtual.DelayedCall(0.5f, () => onComplete?.Invoke());
            });
        });
    }

    public void AddCoin(int coinCount)
    {
        Sequence sequence = DOTween.Sequence();

        for (int i = 0; i < coinCount; i++)
        {
            sequence.AppendCallback(() =>
            {
                UserInformations.Instance.UpdateUserCoin(coinChanged: 100);
                ChangeTextAnimation(100);

                if (UserInformations.Instance.IsPlaySFX())
                    _audioSource.PlayOneShot(_coinAddAudioClip);
            });
            sequence.AppendInterval(0.5f);
        }
    }

    public void AddCoinExact(int amount)
    {
        UserInformations.Instance.UpdateUserCoin(coinChanged: amount);
        ChangeTextAnimation(amount);

        if (UserInformations.Instance.IsPlaySFX())
            _audioSource.PlayOneShot(_coinAddAudioClip);
    }

    public void EmptyCoin()
    {
        if (UserInformations.Instance.IsPlaySFX())
            _audioSource.PlayOneShot(_coinEmptyAudioClip);

        GetComponent<RectTransform>().DOPunchPosition(new Vector3(20f, 0f, 0f), 1f, 7);
    }

    public void RemoveCoin(Action onComplete = null)
    {
        if (UserInformations.Instance.IsPlaySFX())
            _audioSource.PlayOneShot(_coinAddAudioClip);

        _coinRemoveImageObject.SetActive(true);
        _coinRemoveImageObject.transform.localScale = Vector3.one;

        Sequence coinSequence = DOTween.Sequence();
        float jumpHeight = 100f;
        float jumpDuration = 0.3f;

        coinSequence.Append(_coinRemoveImageObject.GetComponent<RectTransform>()
            .DOAnchorPosY(jumpHeight, jumpDuration)
            .SetRelative(true)
            .SetEase(Ease.OutQuad));
        coinSequence.Join(_coinRemoveImageObject.GetComponent<Image>()
            .DOFade(0f, jumpDuration * 0.4f)
            .SetDelay(jumpDuration * 0.4f));

        coinSequence.AppendCallback(() =>
        {
            _coinRemoveImageObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(-50, 0);
            UserInformations.Instance.UpdateUserCoin(coinChanged: -100);
        });

        coinSequence.Append(DOTween.Sequence().Join(_coinRemoveImageObject.GetComponent<Image>()
                .DOFade(1f, 0.3f)
                .SetEase(Ease.InQuad))
            .JoinCallback(() => ChangeTextAnimation(-100, onComplete)));

        InitCoinCount(UserInformations.Instance.GetCoin());
    }
}
