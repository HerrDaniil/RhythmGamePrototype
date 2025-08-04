using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    public Toggle toggleMaster;
    public Toggle toggleMusic;
    public Toggle toggleSFX;

    public Slider sliderMaster;
    public Slider sliderMusic;
    public Slider sliderSFX;

    public AudioSource audioMusic;
    public AudioSource audioSFX;

    private float masterVolume = 1f;
    private float musicVolume = 1f;
    private float sfxVolume = 1f;

    void Start()
    {
        Load();
        ApplyVolumes();
        UpdateUI();
    }

    public void OnMasterSliderChanged()
    {
        masterVolume = sliderMaster.value;
        Save();
        ApplyVolumes();
    }

    public void OnMusicSliderChanged()
    {
        musicVolume = sliderMusic.value;
        Save();
        ApplyVolumes();
    }

    public void OnSFXSliderChanged()
    {
        sfxVolume = sliderSFX.value;
        Save();
        ApplyVolumes();
    }

    public void OnMasterToggleChanged()
    {
        masterVolume = toggleMaster.isOn ? 1f : 0f;
        sliderMaster.value = masterVolume;
        Save();
        ApplyVolumes();
    }

    public void OnMusicToggleChanged()
    {
        musicVolume = toggleMusic.isOn ? 1f : 0f;
        sliderMusic.value = musicVolume;
        Save();
        ApplyVolumes();
    }

    public void OnSFXToggleChanged()
    {
        sfxVolume = toggleSFX.isOn ? 1f : 0f;
        sliderSFX.value = sfxVolume;
        Save();
        ApplyVolumes();
    }

    private void ApplyVolumes()
    {
        // Громкость применяется с учётом masterVolume
        audioMusic.volume = musicVolume * masterVolume;
        audioSFX.volume = sfxVolume * masterVolume;
    }

    private void Save()
    {
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
    }

    private void Load()
    {
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    private void UpdateUI()
    {
        sliderMaster.value = masterVolume;
        sliderMusic.value = musicVolume;
        sliderSFX.value = sfxVolume;

        toggleMaster.isOn = masterVolume > 0;
        toggleMusic.isOn = musicVolume > 0;
        toggleSFX.isOn = sfxVolume > 0;
    }
}
