using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeScreenManager : MonoBehaviour
{
    public string startingSceneName = "Alley";

    void Start()
    {
        Time.timeScale = 1f;
    }

    public void StartGame()
    {
        ResetGameState();
        SceneManager.LoadScene(startingSceneName);
    }

    public static void ResetGameState()
    {
        Time.timeScale = 1f;

        // Reset all static progress, quest stages, and cutscene flags
        PickpocketTarget.hasKeyCard = false;
        PlayerStats.ResetStats();

        // Destroy the auto-spawned persistent task tracker so a fresh one initializes in the new game
        if (GameTaskTracker.Instance != null)
        {
            Destroy(GameTaskTracker.Instance.gameObject);
        }

        // Destroy the auto-spawned background rival tracker so it doesn't run on the Home Screen
        if (RivalBackgroundTracker.Instance != null)
        {
            Destroy(RivalBackgroundTracker.Instance.gameObject);
        }
    }
}