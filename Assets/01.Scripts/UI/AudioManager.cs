using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private AudioSource bgmSource;
    private AudioSource sfxSource;
    [SerializeField] private AudioClip bgmClip; 
    
    private bool isSFXOn;


    private void Awake()
    {
        bgmSource = gameObject.AddComponent<AudioSource>();
        sfxSource = gameObject.AddComponent<AudioSource>();
        isSFXOn = false;
    }
    
    // 배경음 스위치 온/오프 값 저장 및 배경음 재생
    public void SetBGM(bool isOn)
    {
        if (isOn)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }
        else
        {
            bgmSource.Stop();
        }
    }

    // 효과음 스위치 온/오프 값 저장
    public void SetSFX(bool isOn)
    {
        isSFXOn = isOn;
        sfxSource.enabled = isOn;
    }

    // 효과음 재생할 오브젝트의 스크립트에 오디오매니저와 오디오 클립 넣어놓고
    // audioManager.PlaySFX(재생할 오디오클립); 로 호출하여 효과음 재생
    public void PlaySFX(AudioClip clip)
    {
        if (isSFXOn && sfxSource.enabled && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
