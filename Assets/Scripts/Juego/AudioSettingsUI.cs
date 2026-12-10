
using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        if (SettingsManager.Instance == null)
            return;

        musicSlider.SetValueWithoutNotify(
            SettingsManager.Instance.MusicVolume
        );

        sfxSlider.SetValueWithoutNotify(
            SettingsManager.Instance.SFXVolume
        );

        musicSlider.onValueChanged.AddListener(
            SettingsManager.Instance.SetMusicVolume
        );

        sfxSlider.onValueChanged.AddListener(
            SettingsManager.Instance.SetSFXVolume
        );
    }

    private void OnDestroy()
    {
        if (SettingsManager.Instance == null)
            return;

        musicSlider.onValueChanged.RemoveListener(
            SettingsManager.Instance.SetMusicVolume
        );

        sfxSlider.onValueChanged.RemoveListener(
            SettingsManager.Instance.SetSFXVolume
        );
    }
}
