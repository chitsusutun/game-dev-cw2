using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using RPGM.Core;
using RPGM.Gameplay;
using RPGM.UI;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance { get; private set; }

    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI subtitleText;
    public Button homeButton;

    [Header("Scene Settings")]
    public string homeSceneName = "HomeScreen";

    private GameModel model;
    private bool isGameOver;

    private const string AlleyPickpocketDescription =
        "The worker caught you reaching for their ID.";

    private const string SwanTaskDescription =
        "Count Swan saw through your lie.";

    private void Awake()
    {
        Instance = this;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (homeButton != null)
            homeButton.onClick.AddListener(ReturnToHome);
    }

    private void Start()
    {
        model = Schedule.GetModel<GameModel>();
    }

    /// <summary>
    /// Shows Game Over with the supplied description and freezes gameplay.
    /// </summary>
    public void TriggerGameOver(string reasonSubtitle)
    {
        if (isGameOver)
            return;

        isGameOver = true;

        if (subtitleText != null)
            subtitleText.text = reasonSubtitle;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        Time.timeScale = 0f;

        if (model == null)
            model = Schedule.GetModel<GameModel>();

        if (model != null && model.input != null)
            model.input.ChangeState(InputController.State.DialogControl);
    }

    /// <summary>
    /// Call when a worker catches Con pickpocketing their ID in the alley.
    /// </summary>
    public void TriggerAlleyPickpocketCaught()
    {
        TriggerGameOver(AlleyPickpocketDescription);
    }

    /// <summary>
    /// Call when Con's lie is exposed during the Countess Swan task.
    /// </summary>
    public void TriggerSwanTaskLieExposed()
    {
        TriggerGameOver(SwanTaskDescription);
    }

    public void ReturnToHome()
    {
        Time.timeScale = 1f;
        HomeScreenManager.ResetGameState();

        if (!string.IsNullOrEmpty(homeSceneName))
            SceneManager.LoadScene(homeSceneName);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;

        if (homeButton != null)
            homeButton.onClick.RemoveListener(ReturnToHome);

        if (Instance == this)
            Instance = null;
    }
}