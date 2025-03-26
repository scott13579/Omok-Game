using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
[RequireComponent(typeof(AudioSource))]
public class SwitchController : MonoBehaviour
{
    public AudioManager audioManager;
    // [SerializeField] private Image handleImage;
    [SerializeField] private AudioClip clickSound;
    
    [SerializeField] private RectTransform BGMHandleRectTransform;
    [SerializeField] private RectTransform SFXHandleRectTransform;
    
    private bool _isBGMOn;
    private bool _isSFXOn;
    public delegate void OnSwitchChangeDelegate(bool isOn);
    public OnSwitchChangeDelegate OnSwitchChanged;
    
    private RectTransform _handleRectTransform;

    private void Awake()
    {
        // _handleRectTransform = handleImage.GetComponent<RectTransform>();
    }
    
    // 스위치 초기상태
    private void Start()
    {
        _isBGMOn = UserInformations.Instance.IsPlayBGM();
        _isSFXOn = UserInformations.Instance.IsPlaySFX();
        SetOnSFX(UserInformations.Instance.IsPlaySFX(), SFXHandleRectTransform);
        SetOnBGM(UserInformations.Instance.IsPlayBGM(), BGMHandleRectTransform);
    }
    
    /// <summary>
    /// 스위치 온/오프 모션, 효과음
    /// </summary>
    /// <param name="isOn">_isOn</param>
    private void SetOnSFX(bool isOn, RectTransform go)
    {
        if (isOn)
        {
            go.DOAnchorPosX(14, 0.2f);
            // 스위치 켜질 때 효과음 재생
            if (clickSound != null)
                audioManager.PlaySFX(clickSound);
        }
        else
        {
            go.DOAnchorPosX(-14, 0.2f);
        }
        OnSwitchChanged?.Invoke(isOn);
        _isSFXOn = isOn;
    }
    
    /// <summary>
    /// 스위치 온/오프 모션, 효과음
    /// </summary>
    /// <param name="isOn">_isOn</param>
    private void SetOnBGM(bool isOn, RectTransform go)
    {
        if (isOn)
        {
            go.DOAnchorPosX(14, 0.2f);
            // 스위치 켜질 때 효과음 재생
            if (clickSound != null)
                audioManager.PlaySFX(clickSound);
        }
        else
        {
            go.DOAnchorPosX(-14, 0.2f);
        }
        OnSwitchChanged?.Invoke(isOn);
        _isBGMOn = isOn;
    }

    /// <summary>
    /// 버튼(스위치) OnClick()
    /// </summary>
    public void OnClickSwitchSFX()
    {
        SetOnSFX(!_isSFXOn, SFXHandleRectTransform);
        UserInformations.Instance.UpdateUserSFXData(_isSFXOn);
        audioManager.SetSFX(_isSFXOn);
    }

    public void OnClickSwitchBGM()
    {
        SetOnBGM(!_isBGMOn, BGMHandleRectTransform);
        UserInformations.Instance.UpdateUserBGMData(_isBGMOn);
        Debug.Log("_isOn 상태: " + _isBGMOn);
        audioManager.SetBGM(_isBGMOn);
    }
}