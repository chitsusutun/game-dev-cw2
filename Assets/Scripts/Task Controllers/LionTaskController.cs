using System.Collections;
using UnityEngine;
using RPGM.Core;
using RPGM.Gameplay;

public class LionTaskController : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] private Transform lordLion;
    [SerializeField] private InteractableNPC lordLionNPC;

    private bool sequenceRunning;

    private void Start()
    {
        if (lordLionNPC == null && lordLion != null)
            lordLionNPC = lordLion.GetComponent<InteractableNPC>();

        if (lordLionNPC != null)
            lordLionNPC.onInteract.AddListener(OnLionInteract);

        RefreshInteractables();
    }

    private void Update()
    {
        if (!sequenceRunning && PlayerStats.lionQuestStage != PlayerStats.LionQuestStage.Finished)
        {
            RefreshInteractables();
        }
    }

    private void RefreshInteractables()
    {
        bool taskActive = IsTask2Active() && !sequenceRunning;

        if (lordLionNPC != null)
        {
            lordLionNPC.canInteract = taskActive &&
                (PlayerStats.lionQuestStage == PlayerStats.LionQuestStage.TalkToLion ||
                 PlayerStats.lionQuestStage == PlayerStats.LionQuestStage.FoundWine);
        }
    }

    private void OnLionInteract()
    {
        if (sequenceRunning || !IsTask2Active()) return;

        if (PlayerStats.lionQuestStage == PlayerStats.LionQuestStage.TalkToLion)
        {
            StartCoroutine(FirstLionConversation());
        }
        else if (PlayerStats.lionQuestStage == PlayerStats.LionQuestStage.FoundWine)
        {
            StartCoroutine(ReturnWithWineConversation());
        }
    }

    private bool IsTask2Active()
    {
        foreach (GameTaskTracker.TaskRecord task in GameTaskTracker.GetAllTasks())
        {
            if (task.taskId == "task2")
                return !task.isCompleted;
        }
        return false;
    }

    private IEnumerator FirstLionConversation()
    {
        if (!CanStartDialogue()) yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLines(
            new string[]
            {
                "Con", "Lord Lion", "Con", "Con", "Con",
                "Lord Lion", "Lord Lion", "Con", "Lord Lion", "Lord Lion",
                "Con", "Lord Lion", "Con", "Lord Lion", "Lord Lion",
                "Con", "Con", "Lord Lion", "Lord Lion", "Con",
                "Lord Lion", "Lord Lion"
            },
            new string[]
            {
                "Good evening, sir. You seem to be agitated; may I know what is wrong?",
                "Go away, chicken. I do not know you.",
                "(Thought) What a prideful lion.",
                "Well, I just thought I might be able to help.",
                "I'll be on my way, then.",
                "Hold on.",
                "You might be able to help since you should be allowed entry into the kitchen.",
                "Are you not allowed entry into the kitchen?",
                "Well, after my drunk disaster last year, I haven't been allowed anywhere near the wine.",
                "That includes restricting my access to the kitchen.",
                "So, what do you want me to help with?",
                "I would like for you to get me a bottle of wine from the kitchen.",
                "Are you sure that's a good idea?",
                "Yes.",
                "If you are going to stand there and judge me, then just go away.",
                "No, I'm not judging you.",
                "I was just afraid for your health.",
                "My health is just fine, thanks.",
                "Will you help me or not?",
                "Sure, I can get you a bottle of wine.",
                "Fantastic!",
                "You'll be my new best friend if you can do this for me, I promise."
            }
        );

        HideDialogue();

        PlayerStats.lionQuestStage = PlayerStats.LionQuestStage.SearchKitchen;
        SetObjective("Search for the wine bottle in the kitchen.");

        sequenceRunning = false;
        RefreshInteractables();
    }

    private IEnumerator ReturnWithWineConversation()
    {
        if (!CanStartDialogue()) yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLine("Con", "Here is the bottle of wine you asked for, sir.");
        yield return PlayLine("Lord Lion", "Splendid! You truly are a reliable friend.");

        int choice = -1;

        DialogueManager.Instance.ShowChoice(
            "Con",
            "How do you respond?",
            "Keep drinking, and you might get caught again. You’ll need me at every party to save you!",
            "I hope this helps you; I wouldn’t want you to be in pain during this party.",
            selectedChoice => choice = selectedChoice
        );

        yield return new WaitUntil(() => choice != -1);

        if (choice == 0)
        {
            yield return PlayLine("Lord Lion", "Yeah, there’s a good chance that might happen.");
            yield return PlayLine("Lord Lion", "But you’re my best friend now, so you’ll have no issue saving me!");


            PlayerStats.IncreasePride(10);
            PlayerStats.DecreaseRivalStatus(5);
        }
        else
        {
            yield return PlayLine("Lord Lion", "Yeah, I was in a lot of pain. This will help a lot. Thank you.");

            PlayerStats.DecreasePride(10);
            PlayerStats.IncreaseRivalStatus(10);
        }

        HideDialogue();

        PlayerStats.IncreaseStatus(20);
        GameTaskTracker.CompleteTask("task2", true);
        GameTaskTracker.StartTask("task3", "Help Baroness Bear", true);

        SetObjective("Speak to Baroness Bear.");

        PlayerStats.lionQuestStage = PlayerStats.LionQuestStage.Finished;
        sequenceRunning = false;
        RefreshInteractables();
    }

    private IEnumerator PlayLines(string[] speakers, string[] messages)
    {
        for (int i = 0; i < messages.Length; i++)
            yield return PlayLine(speakers[i], messages[i]);
    }

    private IEnumerator PlayLine(string speaker, string message)
    {
        bool advanced = false;
        DialogueManager.Instance.ShowLine(speaker, message, "Next", () => advanced = true);
        yield return new WaitUntil(() => advanced);
    }

    private bool CanStartDialogue()
    {
        if (DialogueManager.Instance != null) return true;
        Debug.LogError("DialogueManager is missing from this scene.");
        return false;
    }

    private void HideDialogue()
    {
        if (DialogueManager.Instance != null) DialogueManager.Instance.Hide();
    }

    private void SetObjective(string message)
    {
        if (TaskListManager.Instance != null) TaskListManager.Instance.SetObjectiveText(message);
    }

    private void OnDestroy()
    {
        if (lordLionNPC != null)
            lordLionNPC.onInteract.RemoveListener(OnLionInteract);
    }
}