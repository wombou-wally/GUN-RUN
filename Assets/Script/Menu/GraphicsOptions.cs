using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Lives on the OptionsCanvas prefab. Dropdown: 0 = Low, 1 = Medium, 2 = High.
public class GraphicsOptions : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    // Static so the choice survives scene loads (saving to disk comes later).
    private static int qualityLevel = 2;

    // Re-apply the choice every time a scene loads, so the game scene's Volume gets it too.
    [RuntimeInitializeOnLoadMethod]
    private static void RegisterSceneLoad()
    {
        SceneManager.sceneLoaded += (scene, mode) => Apply();
    }

    private void OnEnable()
    {
        qualityDropdown.SetValueWithoutNotify(qualityLevel);
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }

    // Hook to the dropdown's On Value Changed (Dynamic int).
    public void SetQuality(int level)
    {
        qualityLevel = level;
        Apply();
    }

    // Hook to the toggle's On Value Changed (Dynamic bool).
    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    private static void Apply()
    {
        // Unity's own quality levels (clamped in case the project has fewer than 3).
        QualitySettings.SetQualityLevel(Mathf.Min(qualityLevel, QualitySettings.names.Length - 1));

        // The Global Volume is the post-processing of the game scene.
        Volume volume = FindFirstObjectByType<Volume>();
        if (volume == null) return;

        volume.enabled = qualityLevel > 0;                 // Low: no post-processing
        volume.weight = qualityLevel == 1 ? 0.5f : 1f;     // Medium: half strength, High: full
    }
}
