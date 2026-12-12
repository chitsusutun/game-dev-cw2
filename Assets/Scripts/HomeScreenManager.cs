using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HomeScreenManager : MonoBehaviour
{
    public string startingSceneName = "Alley";

    [Header("Optional UI")]
    [Tooltip("Assign your Continue / Load Game button to auto-disable it when no save exists.")]
    public Button continueButton;

    void Start()
    {
        Time.timeScale = 1f;

        if (continueButton != null)
        {
            continueButton.interactable = PlayerStats.HasSaveData();
        }
    }

    public void StartGame()
    {
        ResetGameState();
        SceneManager.LoadScene(startingSceneName);
    }

    public void ContinueGame()
    {
        if (!PlayerStats.HasSaveData())
        {
            Debug.Log("No save data!");
            return;
        }

        // Clean up any leftover runtime trackers before loading the saved state
        if (GameTaskTracker.Instance != null)
            Destroy(GameTaskTracker.Instance.gameObject);

        if (RivalBackgroundTracker.Instance != null)
            Destroy(RivalBackgroundTracker.Instance.gameObject);

        PlayerStats.LoadGame();
    }

    public static void ResetGameState()
    {
        Time.timeScale = 1f;

        PickpocketTarget.hasKeyCard = false;
        PlayerStats.ResetStats();

        if (GameTaskTracker.Instance != null)
            Destroy(GameTaskTracker.Instance.gameObject);

        if (RivalBackgroundTracker.Instance != null)
            Destroy(RivalBackgroundTracker.Instance.gameObject);
    }
}