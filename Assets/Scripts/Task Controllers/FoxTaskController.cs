using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using RPGM.Core;
using RPGM.Gameplay;

public class FoxTaskController : MonoBehaviour
{
    [Header("Characters")]
    [SerializeField] private InteractableNPC viscountFoxNPC;
    [SerializeField] private InteractableNPC workerNPC;

    [Header("Task ID")]
    [SerializeField] private string foxTaskId = "task4";

    [Header("Kill / Slap Animation")]
    [SerializeField] private Animator conAnimator;
    [SerializeField] private string conSlapTrigger = "Slap";
    [SerializeField] private Animator workerAnimator;
    [SerializeField] private string workerDeathTrigger = "Die";
    [SerializeField] private UnityEvent onSlapAnimation;
    [SerializeField] private UnityEvent onKillAnimation;
    [SerializeField] private float actionAnimationWait = 0.8f;
    [SerializeField] private float layDownAngle = 90f;
    [SerializeField] private float layDownDuration = 0.35f;

    private bool sequenceRunning;

    private void Start()
    {
        if (viscountFoxNPC != null)
            viscountFoxNPC.onInteract.AddListener(OnViscountFoxInteract);

        if (workerNPC != null)
            workerNPC.onInteract.AddListener(OnWorkerInteract);

        if (PlayerStats.murderer)
            ApplyDeadWorkerState();

        RefreshInteractables();
    }

    private void Update()
    {
        if (!sequenceRunning)
            RefreshInteractables();
    }

    private void RefreshInteractables()
    {
        bool taskActive = IsFoxTaskActive() && !sequenceRunning;
        PlayerStats.FoxQuestStage stage = PlayerStats.foxQuestStage;

        if (viscountFoxNPC != null)
        {
            viscountFoxNPC.canInteract = taskActive &&
                (stage == PlayerStats.FoxQuestStage.TalkToFox ||
                 stage == PlayerStats.FoxQuestStage.ReturnToFox);
        }

        if (workerNPC != null)
            workerNPC.canInteract = taskActive && stage == PlayerStats.FoxQuestStage.TalkToWorker;
    }

    private bool IsFoxTaskActive()
    {
        foreach (GameTaskTracker.TaskRecord task in GameTaskTracker.GetAllTasks())
        {
            if (task.taskId == foxTaskId)
                return !task.isCompleted;
        }

        return false;
    }

    private void OnViscountFoxInteract()
    {
        if (sequenceRunning || !IsFoxTaskActive()) return;

        if (PlayerStats.foxQuestStage == PlayerStats.FoxQuestStage.TalkToFox)
            StartCoroutine(FirstFoxConversation());
        else if (PlayerStats.foxQuestStage == PlayerStats.FoxQuestStage.ReturnToFox)
            StartCoroutine(FinalFoxConversation());
    }

    private void OnWorkerInteract()
    {
        if (sequenceRunning || !IsFoxTaskActive() ||
            PlayerStats.foxQuestStage != PlayerStats.FoxQuestStage.TalkToWorker)
            return;

        StartCoroutine(WorkerConversation());
    }

    private IEnumerator FirstFoxConversation()
    {
        if (!CanStartDialogue()) yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLines(
            new[] { "Viscount Fox", "Con", "Viscount Fox", "Con", "Viscount Fox", "Viscount Fox", "Con", "Viscount Fox", "Viscount Fox", "Con", "Con" },
            new[]
            {
                "Who are you?",
                "I’m here as a plus one. Why do you ask?",
                "I’ve never seen you before. It just struck me as a little odd.",
                "Well, I’m going to become an animalistocrat by the end of the night.",
                "…",
                "And, I’m guessing you have no idea what it actually takes to become an animalistocrat.",
                "Well, I’m trying to gain the favour of everyone here tonight in order to join the group.",
                "To be an animalistocrat, you must remain humble, while keeping your dark deeds to yourself.",
                "Tell me, chicken. What are your dark deeds?",
                "I don’t have any. I haven’t really done anything dark in my life.",
                "…"
            }
        );

        yield return PlayLine("Viscount Fox", "Well, you must if you wish to become an animalistocrat.");
        yield return PlayLine("Viscount Fox", "Go do something dark and return to tell me about it. That is the only way to gain my favour.");
        yield return PlayLine("Con", "… All right.");

        HideDialogue();
        PlayerStats.foxQuestStage = PlayerStats.FoxQuestStage.TalkToWorker;
        SetObjective("Go to the alley and speak to the worker.");
        sequenceRunning = false;
        RefreshInteractables();
    }

    private IEnumerator WorkerConversation()
    {
        if (!CanStartDialogue()) yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLine("Con", "Hello, there.");
        yield return PlayLine("Worker", "Oh, it’s you again. Thank God you’re here. I can’t find my staff ID, so I haven’t been able to return to the party.");

        int choice = -1;
        DialogueManager.Instance.ShowChoice(
            "Con",
            "What do you do?",
            "Kill the worker.",
            "Slap the worker.",
            selected => choice = selected
        );
        yield return new WaitUntil(() => choice != -1);

        if (choice == 0)
        {
            yield return PlayLine("Worker", "Hey! What are you doing?");
            PlayTrigger(workerAnimator, workerDeathTrigger);
            onKillAnimation?.Invoke();
            yield return StartCoroutine(LayWorkerDown());

            float remainingWait = Mathf.Max(0f, actionAnimationWait - layDownDuration);
            if (remainingWait > 0f)
                yield return new WaitForSecondsRealtime(remainingWait);

            PlayerStats.murderer = true;
            PlayerStats.IncreasePride(20);
            PlayerStats.DecreaseRivalStatus(20);
        }
        else
        {
            yield return PlayLine("Worker", "Why’re you looking at me like that?");
            PlayTrigger(conAnimator, conSlapTrigger);
            onSlapAnimation?.Invoke();
            yield return new WaitForSecondsRealtime(actionAnimationWait);
            yield return PlayLine("Worker", "What the heck was that? What’s your problem, man?!");
            yield return PlayLine("Con", "I’m sorry, it had to be done.");
            PlayerStats.murderer = false;
            PlayerStats.DecreasePride(10);
            PlayerStats.IncreaseRivalStatus(5);
        }

        HideDialogue();
        PlayerStats.foxQuestStage = PlayerStats.FoxQuestStage.ReturnToFox;
        SetObjective("Return to the banquet hall and speak to Viscount Fox.");
        sequenceRunning = false;
        RefreshInteractables();
    }

    private IEnumerator LayWorkerDown()
    {
        Transform target = GetWorkerTransform();
        if (target == null) yield break;

        StopWorkerMovementAndIdle(target);

        Quaternion startRot = target.rotation;
        Quaternion endRot = Quaternion.Euler(0f, 0f, layDownAngle);
        float elapsed = 0f;

        while (elapsed < layDownDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / Mathf.Max(layDownDuration, 0.01f));
            target.rotation = Quaternion.Slerp(startRot, endRot, t);
            yield return null;
        }

        target.rotation = endRot;
    }

    private void ApplyDeadWorkerState()
    {
        Transform target = GetWorkerTransform();
        if (target == null) return;

        StopWorkerMovementAndIdle(target);
        target.rotation = Quaternion.Euler(0f, 0f, layDownAngle);
    }

    private Transform GetWorkerTransform()
    {
        if (workerNPC != null) return workerNPC.transform;
        if (workerAnimator != null) return workerAnimator.transform;
        return null;
    }

    private static void StopWorkerMovementAndIdle(Transform target)
    {
        NPCAnimation npcAnim = target.GetComponent<NPCAnimation>();
        if (npcAnim != null)
            npcAnim.enabled = false;

        WorkerPatrol patrol = target.GetComponent<WorkerPatrol>();
        if (patrol != null)
            patrol.enabled = false;
    }

    private IEnumerator FinalFoxConversation()
    {
        if (!CanStartDialogue()) yield break;

        sequenceRunning = true;
        RefreshInteractables();

        yield return PlayLine("Viscount Fox", "So, what have you done?");

        if (PlayerStats.murderer)
        {
            yield return PlayLine("Con", "I killed an animal.");
            yield return PlayLine("Viscount Fox", "Very well. You are truly one of us. You wouldn’t believe the things these animalistocrats get up to.");
            yield return PlayLine("Viscount Fox", "You have earned my trust. And my respect.");
        }
        else
        {
            yield return PlayLine("Con", "I slapped an animal.");
            yield return PlayLine("Viscount Fox", "I suppose that is good enough. I’ve heard much worse.");
            yield return PlayLine("Viscount Fox", "You have earned my trust.");
        }

        PlayerStats.IncreaseStatus(20);
        PlayerStats.rivalFrozenUntil = float.MaxValue;
        HideDialogue();

        GameTaskTracker.CompleteTask(foxTaskId, true);
        PlayerStats.foxQuestStage = PlayerStats.FoxQuestStage.Finished;

        if (PlayerStats.status >= 100)
            SetObjective("Your status is 100. Enter the VIP Room.");
        else
            SetObjective("Reach 100 status to unlock the VIP Room.");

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

    private static void PlayTrigger(Animator animator, string triggerName)
    {
        if (animator != null && !string.IsNullOrEmpty(triggerName))
            animator.SetTrigger(triggerName);
    }

    private static void HideDialogue()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.Hide();
    }

    private static void SetObjective(string message)
    {
        if (TaskListManager.Instance != null)
            TaskListManager.Instance.SetObjectiveText(message);
    }

    private void OnDestroy()
    {
        if (viscountFoxNPC != null)
            viscountFoxNPC.onInteract.RemoveListener(OnViscountFoxInteract);

        if (workerNPC != null)
            workerNPC.onInteract.RemoveListener(OnWorkerInteract);
    }
}