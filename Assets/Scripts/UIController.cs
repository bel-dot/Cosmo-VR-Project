using UnityEngine;

public class UIController : MonoBehaviour
{
    [Header("Панелі")]
    [SerializeField] private GameObject mainMenuCanvas;
    [SerializeField] private GameObject wallInfoPanel;
    [SerializeField] private GameObject projectInfoPanel;
    [SerializeField] private GameObject menuPanel;

    [Header("Звуковий фідбек")]
    [SerializeField] private AudioSource feedbackAudioSource;
    [SerializeField] private AudioClip clickClip;

    public void PlayClickSound()
    {
        if (feedbackAudioSource != null && clickClip != null)
        {
            feedbackAudioSource.PlayOneShot(clickClip);
        }
    }

    public void StartExperience()
    {
        PlayClickSound();
        if (mainMenuCanvas != null) mainMenuCanvas.SetActive(false);
    }

    public void ToggleWallInfo()
    {
        PlayClickSound();
        if (wallInfoPanel != null) wallInfoPanel.SetActive(!wallInfoPanel.activeSelf);
    }

    public void ToggleProjectInfo()
    {
        PlayClickSound();
        if (projectInfoPanel != null) projectInfoPanel.SetActive(!projectInfoPanel.activeSelf);
        if (menuPanel != null) menuPanel.SetActive(!menuPanel.activeSelf);
    }

    public void CloseAllInfoPanels()
    {
        PlayClickSound();
        if (wallInfoPanel != null) wallInfoPanel.SetActive(false);
        if (projectInfoPanel != null) projectInfoPanel.SetActive(false);
        if (menuPanel != null && mainMenuCanvas.activeSelf) menuPanel.SetActive(true);
    }

    public void QuitApplication()
    {
        PlayClickSound();
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }    
}
