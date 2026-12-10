using UnityEngine;

// Lives on the OptionsCanvas prefab. Switches between the options main page, audio and graphics.
public class OptionsMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject graphicsPanel;

    // Shows the whole options canvas, starting on the main page.
    public void Open()
    {
        gameObject.SetActive(true);
        ShowMain();
    }

    // Hides the whole options canvas (the Back button on the main page).
    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void ShowMain() => Show(mainPanel);
    public void ShowAudio() => Show(audioPanel);
    public void ShowGraphics() => Show(graphicsPanel);

    private void Show(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        audioPanel.SetActive(panel == audioPanel);
        graphicsPanel.SetActive(panel == graphicsPanel);
    }
}
