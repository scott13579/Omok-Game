using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : Singleton<AudioManager>
{
    private AudioSource bgmSource;
    private AudioSource sfxSource;

    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip clickClip;

    [Range(0f, 1f)]
    [SerializeField] private float bgmVolume = 0.5f;
    
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.5f;

    private bool isBGMOn;
    private bool isSFXOn;

    protected override void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 필요 시 씬별 처리 가능
    }

    public void InitAudio()
    {
        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.volume = bgmVolume;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.volume = sfxVolume;
        }

        isBGMOn = UserInformations.Instance.IsPlayBGM();
        isSFXOn = UserInformations.Instance.IsPlaySFX();

        SetBGM(isBGMOn);
        SetSFX(isSFXOn);
    }

    public void SetBGM(bool isOn)
    {
        if (isBGMOn == isOn && bgmSource.isPlaying == isOn) return;

        isBGMOn = isOn;

        if (isOn && bgmClip != null)
        {
            if (!bgmSource.isPlaying)
            {
                bgmSource.clip = bgmClip;
                bgmSource.Play();
            }
        }
        else
        {
            bgmSource.Stop();
        }
    }

    public void SetSFX(bool isOn)
    {
        if (isSFXOn == isOn) return;

        isSFXOn = isOn;
        sfxSource.enabled = isOn;
    }

    public void PlaySFX(AudioClip clip)
    {
        if (isSFXOn && sfxSource.enabled && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayClickSFX()
    {
        PlaySFX(clickClip);
    }

    // 🔍 SwitchController가 현재 상태 확인할 수 있도록 추가
    public bool IsBGMOn() => isBGMOn;
    public bool IsSFXOn() => isSFXOn;
}
