using System.Collections;
using UnityEngine;
using RPGM.Core;
using RPGM.Gameplay;

public class BearTaskController : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] private Transform baronessBear;
    [SerializeField] private InteractableNPC baronessBearNPC;

    [Header("Task IDs")]
    [SerializeField] private string currentTaskId = "task3";
    [SerializeField] private string nextTaskId = "task4";

    private bool sequenceRunning;

    private void Start()
    {
        if (baronessBearNPC == null && baronessBear != null)
            baronessBearNPC = baronessBear.GetComponent<InteractableNPC>();

        if (baronessBearNPC != null)
            baronessBearNPC.onInteract.AddListener(OnBearInteract);

        RefreshInteractables();
    }

    private void Update()
    {
        if (!sequenceRunning && PlayerStats.bearQuestStage != PlayerStats.BearQuestStage.Finished)
        {
            RefreshInteractables();
        }
    }

    private void RefreshInteractables()
    {
        bool taskActive = IsTaskActive() && !sequenceRunning;

        if (baronessBearNPC != null)
        {
            baronessBearNPC.canInteract = taskActive &&
                (PlayerStats.bearQuestStage == PlayerStats.BearQuestStage.TalkToBear ||
                 PlayerStats.bearQuestStage == PlayerStats.BearQuestStage.ReturnToBear);
        }
    }

    private void OnBearInteract()
    {
        if (sequenceRunning || !IsTaskActive()) return;

        if (PlayerStats.bearQuestStage == PlayerStats.BearQuestStage.TalkToBear)
        {
            StartCoroutine(FirstBearConversation());
        }
        else if (PlayerStats.bearQuestStage == PlayerStats.BearQuestStage.ReturnToBear)
        {
            StartCoroutine(FinalBearConversation());
        }
    }

    private bool IsTaskActive()
    {
        foreach (GameTaskTracker.TaskRecord task in GameTaskTracker.GetAllTasks())
        {
            if (task.taskId == currentTaskId)
                return !task.isCompleted;
        }
        return false;
    }

    private IEnumerator FirstBearConversation()
    {
        if (!CanStartDialogue()) yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLines(
            new string[]
            {
                "Baroness Bear", "Con", "Baroness Bear", "Con", "Baroness Bear",
                "Con", "Baroness Bear", "Baroness Bear", "Con", "Baroness Bear",
                "Baroness Bear", "Baroness Bear", "Con", "Baroness Bear", "Con"
            },
            new string[]
            {
                "Hey, you! Come over here for a second.",
                "Yes, Baroness Bear. You called?",
                "You seem like an outsider. Are you sure you're supposed to be here?",
                "What?! Yes, of course I'm meant to be here. What are you talking about?",
                "Relax, I don't care if you're an animalistocrat or not. I actually need the help of a non-animalistocrat.",
                "What do you need help with?",
                "Well, no animalistocrats would dare to go out into the alleyway unless they have some shady business to do.",
                "I left some money in the alley for someone, but unfortunately the recipient never picked up the money.",
                "Why didn't the recipient pick up the money? Why is the money in the alley anyway?",
                "If I were you, I'd stop asking so many questions. Just help me out.",
                "I can't be seen entering the alley or my reputation will be destroyed. I have many enemies watching my every move.",
                "I need you to collect the money from a grate in the alleyway. You'll know it when you see it.",
                "... Can I refuse to help you with this?",
                "Not if you know what's good for you.",
                "Alright then, I'll be back with your money soon."
            }
        );

        HideDialogue();

        PlayerStats.bearQuestStage = PlayerStats.BearQuestStage.CollectMoneyInAlley;
        SetObjective("Go to the alley and look for the money.");

        sequenceRunning = false;
        RefreshInteractables();
    }

    private IEnumerator FinalBearConversation()
    {
        if (!CanStartDialogue()) yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLine("Baroness Bear", "Oh good, you found my money.");
        yield return PlayLine("Baroness Bear", "I would've been ruined if anyone saw me collecting this.");

        int choice = -1;

        DialogueManager.Instance.ShowChoice(
            "Con",
            "How do you respond?",
            "Remember who saved your reputation. You'll owe me a favour.",
            "Happy to help. Enjoy the party.",
            selectedChoice => choice = selectedChoice
        );

        yield return new WaitUntil(() => choice != -1);

        if (choice == 0)
        {
            // Prideful choice
            yield return PlayLine("Baroness Bear", "I suppose I do owe you one. I won't forget it.");

            PlayerStats.IncreasePride(15);
            PlayerStats.DecreaseRivalStatus(10);
            PlayerStats.IncreaseStatus(20);
        }
        else
        {
            // Humble choice
            yield return PlayLine("Baroness Bear", "That's kind of you. I'll leave a good word for you among the animalistocrats.");

            PlayerStats.DecreasePride(10);
            PlayerStats.IncreaseRivalStatus(5);
            PlayerStats.IncreaseStatus(20);
        }

        HideDialogue();

        GameTaskTracker.CompleteTask(currentTaskId, true);
        GameTaskTracker.StartTask(nextTaskId, "Speak to Viscount Fox", true);
        SetObjective("Speak to Viscount Fox.");

        PlayerStats.bearQuestStage = PlayerStats.BearQuestStage.Finished;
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
        if (baronessBearNPC != null)
            baronessBearNPC.onInteract.RemoveListener(OnBearInteract);
    }
}