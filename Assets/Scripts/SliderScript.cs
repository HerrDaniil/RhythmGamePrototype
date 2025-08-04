using UnityEngine;
using UnityEngine.UI;

public class SliderScript : MonoBehaviour
{
    private Slider slider;

    public enum VolumeType
    {
        Master,
        Music,
        SFX
    }
    public VolumeType type;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        if (SFXManager.Instance == null) Debug.LogWarning("SFXManager not found");

        switch (type)
        {
            case VolumeType.Master:
                slider.value = SFXManager.Instance.MasterVolume;
                slider.onValueChanged.AddListener(SFXManager.Instance.SetMasterVolume);
                break;
            case VolumeType.Music:
                slider.value = SFXManager.Instance.MusicVolume;
                slider.onValueChanged.AddListener(SFXManager.Instance.SetMusicVolume);
                break;

            case VolumeType.SFX:
                slider.value = SFXManager.Instance.SFXVolume;
                slider.onValueChanged.AddListener(SFXManager.Instance.SetSFXVolume);
                break;

        }
    }
}
