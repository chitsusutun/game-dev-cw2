using System.Collections;
using UnityEngine;
using RPGM.Core;
using RPGM.Gameplay;

public class AlleyGrateController : MonoBehaviour
{
    [Header("Grate Location")]
    [Tooltip("Empty Transform placed over the grate on the map (with InteractableNPC attached).")]
    [SerializeField] private Transform grateTransform;
    [SerializeField] private InteractableNPC grateNPC;

    [Header("Quest Settings")]
    [SerializeField] private string requiredTaskId = "task4";

    private bool sequenceRunning;

    private void Start()
    {
        if (grateNPC == null && grateTransform != null)
            grateNPC = grateTransform.GetComponent<InteractableNPC>();

        if (grateNPC != null)
            grateNPC.onInteract.AddListener(OnGrateInteract);

        RefreshGrate();
    }

    private void Update()
    {
        if (!sequenceRunning)
        {
            RefreshGrate();
        }
    }

    private void RefreshGrate()
    {
        if (grateNPC == null) return;

        grateNPC.canInteract = !sequenceRunning && CanSearchGrate();
    }

    private bool CanSearchGrate()
    {
        if (PlayerStats.bearQuestStage != PlayerStats.BearQuestStage.CollectMoneyInAlley)
            return false;

        foreach (GameTaskTracker.TaskRecord task in GameTaskTracker.GetAllTasks())
        {
            if (task.taskId == requiredTaskId)
                return !task.isCompleted;
        }

        return false;
    }

    private void OnGrateInteract()
    {
        if (sequenceRunning || !CanSearchGrate()) return;

        StartCoroutine(CollectMoneyRoutine());
    }

    private IEnumerator CollectMoneyRoutine()
    {
        sequenceRunning = true;
        RefreshGrate();

        if (DialogueManager.Instance != null)
        {
            bool advanced = false;

            DialogueManager.Instance.ShowLine(
                "Con",
                "Found it! Here's Baroness Bear's money hidden inside the grate.",
                "Next",
                () => advanced = true
            );

            yield return new WaitUntil(() => advanced);
            DialogueManager.Instance.Hide();
        }

        PlayerStats.bearQuestStage = PlayerStats.BearQuestStage.ReturnToBear;

        if (TaskListManager.Instance != null)
        {
            TaskListManager.Instance.SetObjectiveText("Talk to Baroness Bear.");
        }

        sequenceRunning = false;
        RefreshGrate();
    }

    private void OnDestroy()
    {
        if (grateNPC != null)
            grateNPC.onInteract.RemoveListener(OnGrateInteract);
    }
}