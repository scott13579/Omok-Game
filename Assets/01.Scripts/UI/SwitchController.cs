using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(AudioSource))]
public class SwitchController : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private RectTransform BGMHandleRectTransform;
    [SerializeField] private RectTransform SFXHandleRectTransform;

    private bool _isBGMOn;
    private bool _isSFXOn;

    public delegate void OnSwitchChangeDelegate(bool isOn);
    public OnSwitchChangeDelegate OnSwitchChanged;

    private void Start()
    {
        // 🎯 AudioManager 기준으로 실제 상태 확인
        _isBGMOn = AudioManager.Instance.IsBGMOn();
        _isSFXOn = AudioManager.Instance.IsSFXOn();

        // 🔇 클릭 소리 없이 핸들 위치만 반영
        MoveHandle(BGMHandleRectTransform, _isBGMOn);
        MoveHandle(SFXHandleRectTransform, _isSFXOn);
    }

    private void MoveHandle(RectTransform handle, bool isOn)
    {
        handle.anchoredPosition = new Vector2(isOn ? 14 : -14, handle.anchoredPosition.y);
    }

    private void SetOnSFX(bool isOn, RectTransform handle, bool playClick = true)
    {
        if (_isSFXOn == isOn) return;

        handle.DOAnchorPosX(isOn ? 14 : -14, 0.2f);

        if (playClick)
            AudioManager.Instance.PlaySFX(clickSound);

        AudioManager.Instance.SetSFX(isOn);
        UserInformations.Instance.UpdateUserSFXData(isOn);
        OnSwitchChanged?.Invoke(isOn);
        _isSFXOn = isOn;
    }

    private void SetOnBGM(bool isOn, RectTransform handle, bool playClick = true)
    {
        if (_isBGMOn == isOn) return;

        handle.DOAnchorPosX(isOn ? 14 : -14, 0.2f);

        if (playClick)
            AudioManager.Instance.PlaySFX(clickSound);

        AudioManager.Instance.SetBGM(isOn);
        UserInformations.Instance.UpdateUserBGMData(isOn);
        OnSwitchChanged?.Invoke(isOn);
        _isBGMOn = isOn;
    }

    public void OnClickSwitchSFX()
    {
        SetOnSFX(!_isSFXOn, SFXHandleRectTransform);
    }

    public void OnClickSwitchBGM()
    {
        SetOnBGM(!_isBGMOn, BGMHandleRectTransform);
        Debug.Log("_isBGMOn 상태: " + _isBGMOn);
    }
}
