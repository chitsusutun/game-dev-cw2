using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using RPGM.Core;
using RPGM.Gameplay;

public class SwanTaskController : MonoBehaviour
{
    private enum QuestStage
    {
        TalkToCountess,
        TalkToCount,
        ReturnToCountess,
        Finished
    }

    [Header("Characters")]
    [SerializeField] private Transform countessSwan;
    [SerializeField] private Transform countSwan;
    [SerializeField] private RivalAI rivalAI;

    [Header("Interaction")]
    [SerializeField] private float interactionDistance = 1.5f;

    [Header("Reunion")]
    [SerializeField] private Vector2 countSwanStandOffset = new Vector2(0.8f, 0f);
    [SerializeField] private float countSwanWalkSpeed = 2f;

    private GameModel model;
    private QuestStage stage = QuestStage.TalkToCountess;
    private bool sequenceRunning;

    private void Start()
    {
        model = Schedule.GetModel<GameModel>();

        if (rivalAI == null)
            rivalAI = FindObjectOfType<RivalAI>();
    }

    private void Update()
    {
        if (sequenceRunning || stage == QuestStage.Finished)
            return;

        if (model == null)
            model = Schedule.GetModel<GameModel>();

        if (model == null || model.player == null)
            return;

        if (DialogueManager.Instance != null &&
            DialogueManager.Instance.IsDialogueOpen)
        {
            return;
        }

        if (!IsTask1Active())
            return;

        if (Keyboard.current == null ||
            !Keyboard.current.eKey.wasPressedThisFrame)
        {
            return;
        }

        Transform target = GetCurrentTarget();

        if (target == null)
            return;

        float distance = Vector2.Distance(
            model.player.transform.position,
            target.position
        );

        if (distance > interactionDistance)
            return;

        switch (stage)
        {
            case QuestStage.TalkToCountess:
                StartCoroutine(FirstCountessConversation());
                break;

            case QuestStage.TalkToCount:
                StartCoroutine(CountConversationAndReunion());
                break;

            case QuestStage.ReturnToCountess:
                StartCoroutine(FinalCountessConversation());
                break;
        }
    }

    private Transform GetCurrentTarget()
    {
        if (stage == QuestStage.TalkToCountess ||
            stage == QuestStage.ReturnToCountess)
        {
            return countessSwan;
        }

        if (stage == QuestStage.TalkToCount)
            return countSwan;

        return null;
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

        stage = QuestStage.TalkToCount;
        SetObjective("Find Count Swan and speak to him.");

        sequenceRunning = false;
    }

    private IEnumerator CountConversationAndReunion()
    {
        if (!CanStartDialogue())
            yield break;

        sequenceRunning = true;

        yield return PlayLines(
            new string[] { "Con", "Count Swan", "Count Swan", "Con",
                "Count Swan", "Count Swan", "Con", "Count Swan",
                "Con", "Count Swan", "Con", "Count Swan",
                "Con", "Count Swan", "Con", "Count Swan",
                "Con", "Count Swan", "Con", "Count Swan",
                "Count Swan" },

            new string[]
            {
                "Good day, sir. Are you Count Swan?",
                "Yes, I am. I'm also not in a great mood right now.",
                "What do you want?",
                "I just wanted to talk to you about Countess Swan.",
                "Good god. That is the one thing I do not want to talk about.",
                "Great. And now she's telling people about it.",
                "No, wait! Sir, I have some advice that may help your situation.",
                "Really?",
                "Countess Swan has already informed me about what happened between you two.",
                "I never thought she would do this to me.",
                "It's a good thing she did, because I happen to be a licensed marriage counsellor.",
                "...",
                "Yes. Forget about that. My point is, I have a sure way to bring you two back together.",
                "You do love the Countess, don't you?",
                "So you would like to stay married to her, correct?",
                "Of course I do. That's why I married her.",
                "The first thing you should know is that she doesn't even care about the other guy.",
                "So what? Why did she do that to me?",
                "I have an answer for that too! Swans are biologically designed to desire more than one mate. It's for reproduction!",
                "Is that really true?",
                "So it was out of her control? And she still loves me?"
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

        stage = QuestStage.ReturnToCountess;
        SetObjective("Speak to Countess Swan again.");

        sequenceRunning = false;
    }

    private IEnumerator FinalCountessConversation()
    {
        if (!CanStartDialogue())
            yield break;

        sequenceRunning = true;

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
        GameTaskTracker.StartTask("task2", "Speak to Lord Lion", true);

        SetObjective("Speak to Lord Lion.");

        stage = QuestStage.Finished;
        sequenceRunning = false;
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
}