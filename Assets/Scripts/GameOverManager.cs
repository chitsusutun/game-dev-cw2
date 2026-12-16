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
    public string homeSceneName = "Home Screen";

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

    /// Shows Game Over with the supplied description and freezes gameplay.
    public void TriggerGameOver(string reasonSubtitle)
    {
        if (isGameOver)
            return;

        isGameOver = true;

        if (subtitleText != null)
            subtitleText.text = reasonSubtitle;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            foreach (Transform child in gameOverPanel.transform)
            {
                child.gameObject.SetActive(true);
            }
        }
            

        Time.timeScale = 0f;

        if (model == null)
            model = Schedule.GetModel<GameModel>();

        if (model != null && model.input != null)
            model.input.ChangeState(InputController.State.DialogControl);
    }

    /// Call when a worker catches Con pickpocketing their ID in the alley.
    public void TriggerAlleyPickpocketCaught()
    {
        TriggerGameOver(AlleyPickpocketDescription);
    }

    /// Call when Con's lie is exposed during the Countess Swan task.
    public void TriggerSwanTaskLieExposed()
    {
        TriggerGameOver(SwanTaskDescription);
    }

    public void ReturnToHome()
    {
        Time.timeScale = 1f;
        HomeScreenManager.ResetGameState();

        // idk why this wouldn't work otherwise it kept doing it wrong unless its hardcoded
        SceneManager.LoadScene("Home Screen");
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