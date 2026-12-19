using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Owns every gameplay UI element: HUD (coins + hearts + level name),
/// pause menu, win screen, lose screen and the transient message banner.
/// Buttons are wired here at runtime to GameManager / AudioManager.
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("HUD")]
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI levelText;
    public Image[] heartImages;
    public Sprite heartFullSprite;
    public Sprite heartEmptySprite;

    [Header("Panels")]
    public GameObject hudPanel;
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject losePanel;
    public TextMeshProUGUI messageText;

    [Header("Buttons")]
    public Button pauseButton;
    public Button resumeButton;
    public Button restartFromPauseButton;
    public Button menuFromPauseButton;
    public Button nextLevelButton;
    public Button winRestartButton;
    public Button winMenuButton;
    public Button loseRestartButton;
    public Button loseMenuButton;

    private Coroutine messageRoutine;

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
        WireButton(pauseButton, () => GameManager.Instance.PauseGame());
        WireButton(resumeButton, () => GameManager.Instance.ResumeGame());
        WireButton(restartFromPauseButton, () => GameManager.Instance.RestartLevel());
        WireButton(menuFromPauseButton, () => GameManager.Instance.GoToMainMenu());
        WireButton(nextLevelButton, () => GameManager.Instance.StartGame());
        WireButton(winRestartButton, () => GameManager.Instance.RestartLevel());
        WireButton(winMenuButton, () => GameManager.Instance.GoToMainMenu());
        WireButton(loseRestartButton, () => GameManager.Instance.RestartLevel());
        WireButton(loseMenuButton, () => GameManager.Instance.GoToMainMenu());

        ShowPause(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (messageText != null) messageText.text = "";
        RefreshHUD();
    }

    private void WireButton(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.AddListener(() =>
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayUiClick();
            action.Invoke();
        });
    }

    public void RefreshHUD()
    {
        var gm = GameManager.Instance;
        var player = FindObjectOfType<PlayerController>();

        if (coinsText != null && gm != null)
            coinsText.text = $"{gm.CoinsCollected} / {gm.coinsToWin}";

        if (levelText != null)
            levelText.text = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        if (heartImages != null && player != null)
        {
            for (int i = 0; i < heartImages.Length; i++)
            {
                if (heartImages[i] == null) continue;
                heartImages[i].sprite =
                    i < player.Health ? heartFullSprite : heartEmptySprite;
            }
        }
    }

    public void ShowPause(bool show)
    {
        if (pausePanel != null) pausePanel.SetActive(show);
    }

    public void ShowWin()
    {
        if (winPanel != null) winPanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
    }

    public void ShowLose()
    {
        if (losePanel != null) losePanel.SetActive(true);
        if (hudPanel != null) hudPanel.SetActive(false);
    }

    public void ShowMessage(string text)
    {
        if (messageText == null) return;
        messageText.text = text;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(ClearMessageAfter(2.2f));
    }

    private IEnumerator ClearMessageAfter(float seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
        if (messageText != null) messageText.text = "";
    }
}
