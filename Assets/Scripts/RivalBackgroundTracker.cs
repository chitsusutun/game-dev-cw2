using UnityEngine;
using RPGM.Core;
using RPGM.Gameplay;
using RPGM.UI;

public class RivalBackgroundTracker : MonoBehaviour
{
    public static RivalBackgroundTracker Instance { get; private set; }

    [Header("Off-Scene Progression")]
    [Tooltip("Average seconds it takes the rival to walk to a table + finish a task while off-screen.")]
    public float offSceneTaskInterval = 6.5f;
    public int statusPerTask = 5;

    private float backgroundTimer = 0f;
    private GameModel model;

    public static void EnsureExists()
    {
        if (Instance != null) return;

        GameObject go = new GameObject("RivalBackgroundTracker");
        Instance = go.AddComponent<RivalBackgroundTracker>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Update()
    {
        // Only run background progress when Rival is active, not frozen, and NOT currently in the active scene
        if (!PlayerStats.rivalActivated) return;
        if (RivalAI.ActiveInstance != null && RivalAI.ActiveInstance.isActiveAndEnabled) return;
        if (PlayerStats.rivalStatus >= 100 || PlayerStats.status >= 100) return;
        if (Time.time < PlayerStats.rivalFrozenUntil || IsDialogueActive()) return;

        backgroundTimer += Time.deltaTime;

        if (backgroundTimer >= offSceneTaskInterval)
        {
            backgroundTimer = 0f;
            PlayerStats.IncreaseRivalStatus(statusPerTask);

            if (PlayerStats.rivalStatus >= 100 && PlayerStats.status < 100)
            {
                TaskListManager.Instance?.SetObjectiveText("");
                GameOverManager.Instance?.TriggerGameOver(
                    "Your rival has outshined you at the banquet! You have lost the competition."
                );
            }
        }
    }

    private bool IsDialogueActive()
    {
        if (model == null) model = Schedule.GetModel<GameModel>();
        if (model != null && model.input != null)
        {
            return model.input.state == InputController.State.DialogControl;
        }
        return false;
    }
}