using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Main menu buttons: Start, How to Play, Quit (spec: functional menu).</summary>
public class MainMenuUI : MonoBehaviour
{
    public Button startButton;
    public Button howToButton;
    public Button quitButton;
    public GameObject howToPanel;
    public Button closeHowToButton;

    private void Start()
    {
        if (howToPanel != null) howToPanel.SetActive(false);

        if (startButton != null) startButton.onClick.AddListener(StartGame);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
        if (howToButton != null) howToButton.onClick.AddListener(() => ToggleHowTo(true));
        if (closeHowToButton != null) closeHowToButton.onClick.AddListener(() => ToggleHowTo(false));
    }

    private void Click()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
    }

    public void StartGame()
    {
        Click();
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level 1");
    }

    public void QuitGame()
    {
        Click();
#if UNITY_EDITOR
        Debug.Log("Quit pressed (in Editor the game keeps running).");
#else
        Application.Quit();
#endif
    }

    public void ToggleHowTo(bool show)
    {
        Click();
        if (howToPanel != null) howToPanel.SetActive(show);
    }
}
