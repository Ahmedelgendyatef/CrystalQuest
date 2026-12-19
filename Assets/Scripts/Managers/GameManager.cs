using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Central game state manager: coins, health handled by player,
/// scene transitions, pause, win / lose flow.
/// One instance per level scene (created by the ProjectBuilder).
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level Flow")]
    public string nextSceneName = "Level 2"; // empty = final level -> Win screen
    public int coinsToWin = 5;

    [Header("Audio")]
    public AudioClip levelMusic;

    public int CoinsCollected { get; private set; }
    public bool IsPaused { get; private set; }
    public bool LevelFinished { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        Time.timeScale = 1f;
        if (AudioManager.Instance != null && levelMusic != null)
            AudioManager.Instance.PlayMusic(levelMusic);
        if (UIManager.Instance != null)
            UIManager.Instance.RefreshHUD();
    }

    // ---------- Coins / score ----------
    public void AddCoin(int value)
    {
        CoinsCollected += value;
        if (UIManager.Instance != null)
            UIManager.Instance.RefreshHUD();
    }

    // ---------- Win / Lose ----------
    /// <returns>true if the level is complete.</returns>
    public bool TryCompleteLevel()
    {
        if (LevelFinished) return false;

        if (CoinsCollected < coinsToWin)
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage(
                    $"Collect {coinsToWin - CoinsCollected} more coin(s) first!");
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySfx(AudioManager.Instance.hurtSfx);
            return false;
        }

        LevelFinished = true;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlaySfx(AudioManager.Instance.winSfx);
        }

        if (string.IsNullOrEmpty(nextSceneName))
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ShowWin();
        }
        else
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ShowWin();
            Invoke(nameof(LoadNextLevel), 1.6f);
        }
        return true;
    }

    public void PlayerDied()
    {
        if (LevelFinished) return;
        LevelFinished = true;
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlaySfx(AudioManager.Instance.loseSfx);
        }
        if (UIManager.Instance != null)
            UIManager.Instance.ShowLose();
    }

    private void LoadNextLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextSceneName);
    }

    // ---------- Pause ----------
    public void PauseGame()
    {
        if (LevelFinished) return;
        IsPaused = true;
        Time.timeScale = 0f;
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPause(true);
    }

    public void ResumeGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (UIManager.Instance != null)
            UIManager.Instance.ShowPause(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused) ResumeGame();
            else PauseGame();
        }
    }

    // ---------- Scene buttons (UI) ----------
    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Level 1");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("Quit pressed (in Editor the game keeps running).");
#else
        Application.Quit();
#endif
    }
}
