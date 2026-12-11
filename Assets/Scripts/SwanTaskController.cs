using System.Collections;
using UnityEngine;
using RPGM.Core;
using RPGM.Gameplay;

public class SwanTaskController : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] private Transform countessSwan;
    [SerializeField] private Transform countSwan;
    [SerializeField] private RivalAI rivalAI;

    [Header("Interaction")]
    [SerializeField] private InteractableNPC countessSwanNPC;
    [SerializeField] private InteractableNPC countSwanNPC;

    [Header("Reunion")]
    [SerializeField] private Vector2 countSwanStandOffset = new Vector2(0.8f, 0f);
    [SerializeField] private float countSwanWalkSpeed = 2f;

    private bool sequenceRunning;

    private void Start()
    {
        if (rivalAI == null)
            rivalAI = FindObjectOfType<RivalAI>();

        // Auto-grab InteractableNPC from the Transforms if not manually assigned
        if (countessSwanNPC == null && countessSwan != null)
            countessSwanNPC = countessSwan.GetComponent<InteractableNPC>();

        if (countSwanNPC == null && countSwan != null)
            countSwanNPC = countSwan.GetComponent<InteractableNPC>();

        if (countessSwanNPC != null)
            countessSwanNPC.onInteract.AddListener(OnCountessInteract);

        if (countSwanNPC != null)
            countSwanNPC.onInteract.AddListener(OnCountInteract);

        // Keep Count Swan beside Countess Swan if the scene reloads after their reunion
        if ((PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.ReturnToCountess ||
             PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.Finished) &&
            countSwan != null && countessSwan != null)
        {
            Vector3 reunionPosition = countessSwan.position +
                new Vector3(countSwanStandOffset.x, countSwanStandOffset.y, 0f);
            reunionPosition.z = countSwan.position.z;
            countSwan.position = reunionPosition;
        }

        RefreshInteractables();
    }

    private void Update()
    {
        // Keep interactable states synced in case Task 1 becomes active mid-scene
        if (!sequenceRunning && PlayerStats.swanQuestStage != PlayerStats.SwanQuestStage.Finished)
        {
            RefreshInteractables();
        }
    }

    private void RefreshInteractables()
    {
        bool taskActive = IsTask1Active() && !sequenceRunning;

        if (countessSwanNPC != null)
        {
            countessSwanNPC.canInteract = taskActive &&
                (PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.TalkToCountess ||
                 PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.ReturnToCountess);
        }

        if (countSwanNPC != null)
        {
            countSwanNPC.canInteract = taskActive &&
                (PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.TalkToCount);
        }
    }

    private void OnCountessInteract()
    {
        if (sequenceRunning || !IsTask1Active()) return;

        if (PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.TalkToCountess)
        {
            StartCoroutine(FirstCountessConversation());
        }
        else if (PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.ReturnToCountess)
        {
            StartCoroutine(FinalCountessConversation());
        }
    }

    private void OnCountInteract()
    {
        if (sequenceRunning || !IsTask1Active()) return;

        if (PlayerStats.swanQuestStage == PlayerStats.SwanQuestStage.TalkToCount)
        {
            StartCoroutine(CountConversationAndReunion());
        }
    }

    private bool IsTask1Active()
    {
        foreach (GameTaskTracker.TaskRecord task in GameTaskTracker.GetAllTasks())
        {
            if (task.taskId == "task1")
                return !task.isCompleted;
        }

        return false;
    }

    private IEnumerator FirstCountessConversation()
    {
        if (!CanStartDialogue())
            yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLines(
            new string[] { "Con", "Countess Swan", "Countess Swan", "Countess Swan",
                "Countess Swan", "Countess Swan", "Countess Swan", "Con",
                "Countess Swan", "Countess Swan", "Con", "Con",
                "Countess Swan", "Countess Swan", "Con" },

            new string[]
            {
                "Hey ma'am. I heard you crying. Is there any way I can help?",
                "Oh, my dear, thank you so much for offering!",
                "My husband, Count Swan, has just threatened to leave me over my infidelity!",
                "I never meant for him to find out.",
                "And I don't even love the guy I cheated on him with.",
                "At least I don't think I do.",
                "How could he do this to me?",
                "Are you really confused about why he wants to leave you?",
                "Hey! You said you wanted to help!",
                "Where do you get off judging me?!",
                "Right. Right. I apologise.",
                "How can I help your situation, ma'am?",
                "Please talk to my husband for me.",
                "Tell him not to leave me!",
                "Alright, I will try my best."
            }
        );

        HideDialogue();

        PlayerStats.swanQuestStage = PlayerStats.SwanQuestStage.TalkToCount;
        SetObjective("Find Count Swan and speak to him.");

        sequenceRunning = false;
        RefreshInteractables();
    }

    private IEnumerator CountConversationAndReunion()
    {
        if (!CanStartDialogue())
            yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLines(
            new string[] { "Con", "Count Swan", "Count Swan", "Con", "Count Swan", "Con", "Con", "Count Swan",
            "Con", "Count Swan", "Con", "Con","Con","Con", "Count Swan", "Con", "Count Swan", "Con", "Count Swan", 
            "Con", "Con", "Count Swan", "Con", "Con", "Con", "Count Swan", "Con", "Count Swan"},

            new string[]
            {
                "Good day, sir. Are you Count Swan?",
                "Yes, I am. I'm also not in a great mood right now.",
                "What do you want?",
                "I just wanted to talk to you about Countess Swan.",
                "Good god. That is the one thing I do not want to talk about.",
                "No, wait! Sir, I have some advice that may help your situation.",
                "Countess Swan has already informed me about what happened between you two.",
                "Great. And now she's telling people about it.",
                "It's a good thing she did, because I happen to be a licensed marriage counsellor.",
                "Really?",
                "...",
                "Yes.", 
                "Forget about that. My point is, I have a sure way to bring you two back together.",
                "You do love the Countess, don't you?",
                "Of course I do. That's why I married her.",
                "So you would like to stay married to her, correct?",
                "Yes, I would. I never thought she would do this to me.",
                "The first thing you should know is that she doesn't even care about the other guy.",
                "So what? Why did she do that to me?",
                "I have an answer for that too! Swans are biologically designed to desire more than one mate (this is not true).", 
                "It's for reproduction!",
                "Is that really true?",
                "Of course it is! (It is not).",
                "This is only because of biology; it is not her fault.",
                "And, it has nothing to do with you, or her feelings for you.",
                "So it was out of her control? And she still loves me?",
                "Yes!",
                "Thank you so much, I feel so much better now!"
            }
        );

        yield return PlayLine("Con", "Of course it is! It's only biology; it isn't her fault. It has nothing to do with you or her feelings for you.");

        yield return PlayLine("Count Swan", "Thank you so much. I feel much better now!");

        HideDialogue();

        // Move Count Swan beside Countess Swan for their reunion.
        if (countSwan != null && countessSwan != null)
        {
            Vector3 reunionPosition = countessSwan.position +
                new Vector3(countSwanStandOffset.x, countSwanStandOffset.y, 0f);

            yield return MoveCountTo(reunionPosition);
        }

        yield return PlayLines(
            new string[] { "Count Swan", "Countess Swan", "Count Swan", "Countess Swan" },
            new string[]
            {
                "My love! I heard that it was out of your control!",
                "What?",
                "Your infidelity! That good sir told me about your biological nature. I know it wasn't in your control.",
                "Yes! It was out of my control!"
            }
        );

        yield return PlayLine("Count Swan", "I am so happy! Let's remain together, forever!");
        yield return PlayLine("Countess Swan", "Yes, of course!");

        HideDialogue();

        PlayerStats.swanQuestStage = PlayerStats.SwanQuestStage.ReturnToCountess;
        SetObjective("Speak to Countess Swan again.");

        sequenceRunning = false;
        RefreshInteractables();
    }

    private IEnumerator FinalCountessConversation()
    {
        if (!CanStartDialogue())
            yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLine("Con", "So, how'd it go?");
        yield return PlayLine("Countess Swan", "It went amazing.");
        yield return PlayLine("Countess Swan", "He wishes to remain married to me and seems to believe that I am not able to control myself.");
        yield return PlayLine("Countess Swan", "Now I can continue cheating on him, and he'll never blame me!");
        yield return PlayLine("Countess Swan", "This is amazing! Thank you for all your help.");

        int choice = -1;

        DialogueManager.Instance.ShowChoice(
            "Con",
            "How do you respond?",
            "Great, go ahead and keep cheating on him. Soon you'll need me to help you again.",
            "I helped because I believe in true love. May you two last forever.",
            selectedChoice => choice = selectedChoice
        );

        yield return new WaitUntil(() => choice != -1);

        if (choice == 0)
        {
            yield return PlayLine("Countess Swan", "That is true. I will need you again. I am so glad you were here.");

            PlayerStats.IncreasePride(10);

            if (rivalAI != null)
                rivalAI.FreezeRival(10f);
        }
        else
        {
            yield return PlayLine("Countess Swan", "I'm not too sure about true love, but I do love him. Regardless, I also hope we last forever.");

            PlayerStats.DecreasePride(5);
            PlayerStats.IncreaseRivalStatus(5);
        }

        HideDialogue();

        PlayerStats.IncreaseStatus(20);
        GameTaskTracker.CompleteTask("task1", true);
        GameTaskTracker.StartTask("task2", "Help Lord Lion", true);

        SetObjective("Speak to Lord Lion.");

        PlayerStats.swanQuestStage = PlayerStats.SwanQuestStage.Finished;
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

        DialogueManager.Instance.ShowLine(
            speaker,
            message,
            "Next",
            () => advanced = true
        );

        yield return new WaitUntil(() => advanced);
    }

    private IEnumerator MoveCountTo(Vector3 target)
    {
        if (countSwan == null)
            yield break;

        target.z = countSwan.position.z;

        while (Vector2.Distance(countSwan.position, target) > 0.05f)
        {
            countSwan.position = Vector3.MoveTowards(
                countSwan.position,
                target,
                countSwanWalkSpeed * Time.deltaTime
            );

            yield return null;
        }

        countSwan.position = target;
    }

    private bool CanStartDialogue()
    {
        if (DialogueManager.Instance != null)
            return true;

        Debug.LogError("DialogueManager is missing from this scene.");
        return false;
    }

    private void HideDialogue()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.Hide();
    }

    private void SetObjective(string message)
    {
        if (TaskListManager.Instance != null)
            TaskListManager.Instance.SetObjectiveText(message);
    }

    private void OnDestroy()
    {
        if (countessSwanNPC != null)
            countessSwanNPC.onInteract.RemoveListener(OnCountessInteract);

        if (countSwanNPC != null)
            countSwanNPC.onInteract.RemoveListener(OnCountInteract);
    }
}