using UnityEngine;
using UnityEngine.XR;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance { get; private set; }

    [SerializeField] private AudioClip sliderSFX;

    public float MasterVolume = 1f;
    public float SFXVolume = 1f;
    public float MusicVolume = 1f;

    [SerializeField] private AudioSource soundFXObject;

    [SerializeField] private float soundCooldown = 0.2f;
    private float lastPlayTime = -Mathf.Infinity;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.Play();
        float clipLength = audioSource.clip.length;
        Destroy(audioSource.gameObject, clipLength);
    }

    public void SetMasterVolume(float volume)
    {
        MasterVolume = volume;
        PlaySliderSFX();
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = volume;
        PlaySliderSFX();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = volume;
        PlaySliderSFX();
    }

    public void PlaySliderSFX()
    {
        if (sliderSFX != null)
        {
            if (Time.unscaledTime - lastPlayTime >= soundCooldown)
            {
                lastPlayTime = Time.unscaledTime;
                PlaySFX(sliderSFX, transform, SFXVolume);
            }
        }
    }
}
