using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Main menu UI - handles scene navigation, settings panel, high score display, and volume persistence
// Volume settings sync with AudioManager and are saved to PlayerPrefs
public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("High Score")]
    [SerializeField] private TMP_Text highScoreText;

    [Header("Settings Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private void Start()
    {
        RefreshHighScore();

        // Show main menu, hide settings
        if (mainPanel != null) mainPanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        // Sync sliders with AudioManager's current volumes, hook them up to persist changes
        if (AudioManager.Instance != null)
        {
            if (musicSlider != null)
            {
                musicSlider.value = AudioManager.Instance.MusicVolume;
                musicSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
            }
            if (sfxSlider != null)
            {
                sfxSlider.value = AudioManager.Instance.SfxVolume;
                sfxSlider.onValueChanged.AddListener(AudioManager.Instance.SetSfxVolume);
            }
        }
    }

    // Load gameplay scene
    public void OnStartClicked()
    {
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene("Gameplay");
    }

    // Slide in settings panel
    public void OnSettingsClicked()
    {
        AudioManager.Instance?.PlayUIClick();
        if (mainPanel != null) mainPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    // Return to main panel
    public void OnBackClicked()
    {
        AudioManager.Instance?.PlayUIClick();
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (mainPanel != null) mainPanel.SetActive(true);
    }

    // Wipe saved high score (admin function, design choice whether to expose to players)
    public void OnResetHighScoreClicked()
    {
        AudioManager.Instance?.PlayUIClick();
        SaveSystem.ResetHighScore();
        RefreshHighScore();
    }

    // Quit application (graceful on built builds, Editor exit on dev)
    public void OnExitClicked()
    {
        AudioManager.Instance?.PlayUIClick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Load and display high score from encrypted save file
    private void RefreshHighScore()
    {
        if (highScoreText != null)
        {
            highScoreText.text = $"High Score: {SaveSystem.LoadHighScore()}";
        }
    }
}
