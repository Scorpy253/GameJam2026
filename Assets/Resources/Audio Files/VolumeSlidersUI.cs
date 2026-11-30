using UnityEngine;
using UnityEngine.UI;

public class VolumeSlidersUI : MonoBehaviour
{
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Awake()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(OnMusicChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(OnSFXChanged);
    }

    private void Start()
    {
        SyncSlidersFromManager();
    }

    private void OnEnable()
    {
        SyncSlidersFromManager();
    }

    private void SyncSlidersFromManager()
    {
        if (MusicManager.Instance == null) return;

        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(MusicManager.Instance.musicVolume);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(MusicManager.Instance.sfxVolume);
    }

    private void OnMusicChanged(float value)
    {
        MusicManager.Instance?.SetMusicVolume(value);
    }

    private void OnSFXChanged(float value)
    {
        MusicManager.Instance?.SetSFXVolume(value);
    }
}