using UnityEngine;
using UnityEngine.UI;

// Lives on the OptionsCanvas prefab. Connects the three audio sliders to the AudioManager.
public class AudioOptions : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    // Show the current volumes whenever the options open.
    private void OnEnable()
    {
        if (AudioManager.Instance == null) return;

        masterSlider.SetValueWithoutNotify(AudioManager.Instance.MasterVolume);
        musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
        sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
    }

    // Hooked to each slider's On Value Changed (Dynamic float).
    public void SetMaster(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMasterVolume(value);
    }

    public void SetMusic(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
    }

    public void SetSfx(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetSfxVolume(value);
    }
}
