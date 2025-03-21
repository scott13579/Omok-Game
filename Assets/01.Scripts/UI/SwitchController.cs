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
    [SerializeField] private Image handleImage;
    [SerializeField] private AudioClip clickSound;
    
    private bool _isOn;
    public delegate void OnSwitchChangeDelegate(bool isOn);
    public OnSwitchChangeDelegate OnSwitchChanged;
    
    private RectTransform _handleRectTransform;

    private void Awake()
    {
        _handleRectTransform = handleImage.GetComponent<RectTransform>();
    }
    
    // 스위치 초기상태
    private void Start()
    {
        _handleRectTransform.anchoredPosition = new Vector2(-14, 0);
        _isOn = false;
    }
    
    /// <summary>
    /// 스위치 온/오프 모션, 효과음
    /// </summary>
    /// <param name="isOn">_isOn</param>
    private void SetOn(bool isOn)
    {
        if (isOn)
        {
            _handleRectTransform.DOAnchorPosX(14, 0.2f);
            // 스위치 켜질 때 효과음 재생
            if (clickSound != null)
                audioManager.PlaySFX(clickSound);
        }
        else
        {
            _handleRectTransform.DOAnchorPosX(-14, 0.2f);
        }
        OnSwitchChanged?.Invoke(isOn);
        _isOn = isOn;
    }

    /// <summary>
    /// 버튼(스위치) OnClick()
    /// </summary>
    public void OnClickSwitchSFX()
    {
        SetOn(!_isOn);
        audioManager.SetSFX(_isOn);
    }

    public void OnClickSwitchBGM()
    {
        SetOn(!_isOn);
        Debug.Log("_isOn 상태: " + _isOn);
        audioManager.SetBGM(_isOn);
    }
}