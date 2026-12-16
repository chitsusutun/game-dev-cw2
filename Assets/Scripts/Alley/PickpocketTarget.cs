using UnityEngine;
using UnityEngine.InputSystem;
using RPGM.Core;
using RPGM.Gameplay;

[RequireComponent(typeof(CircleCollider2D))]
public class PickpocketTarget : MonoBehaviour
{
    public float holdDuration = 1.5f;
    public int maxAttempts = 3;
    public string pickpocketTaskId = "pickpocket_id";

    [Header("Prompt")]
    public string promptLabel = "Hold E";
    public Vector3 promptOffset = new Vector3(0f, 1.2f, 0f);

    public static bool hasKeyCard = false;

    WorkerPatrol patrol;
    InteractableNPC interactableNPC;
    GameModel model;
    bool playerInRange;
    float holdTimer;
    int failedAttempts;
    bool wasCaughtThisHold;

    void Start()
    {
        failedAttempts = 0;
        patrol = GetComponent<WorkerPatrol>();
        interactableNPC = GetComponent<InteractableNPC>();
        model = Schedule.GetModel<GameModel>();
        GetComponent<CircleCollider2D>().isTrigger = true;

        // Keep patrol stopped if loading a save where the key card was already stolen
        if (hasKeyCard && patrol != null)
            patrol.enabled = false;
    }

    bool IsPickpocketTaskActive()
    {
        foreach (var task in GameTaskTracker.GetAllTasks())
        {
            if (task.taskId == pickpocketTaskId)
                return !task.isCompleted;
        }
        return false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (model == null) model = Schedule.GetModel<GameModel>();

        var controller = other.GetComponentInParent<CharacterController2D>();
        if (controller != null && (model == null || model.player == null || controller == model.player))
        {
            playerInRange = true;
            if (!hasKeyCard)
                InteractionPromptUI.Instance?.Show(transform, promptLabel, promptOffset);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var controller = other.GetComponentInParent<CharacterController2D>();
        if (controller != null && (model == null || model.player == null || controller == model.player))
        {
            playerInRange = false;
            holdTimer = 0f;
            wasCaughtThisHold = false;
            InteractionPromptUI.Instance?.Hide(transform);
        }
    }

    void Update()
    {
        // Keep the worker's InteractableNPC enabled while the pickpocket task is active
        if (interactableNPC != null && IsPickpocketTaskActive())
            interactableNPC.canInteract = !hasKeyCard;

        if (hasKeyCard || !playerInRange || Keyboard.current == null)
        {
            InteractionPromptUI.Instance?.Hide(transform);
            return;
        }

        if (Keyboard.current.eKey.isPressed)
        {
            if (wasCaughtThisHold)
                return;

            if (patrol != null && patrol.isLookingAtPlayer)
            {
                wasCaughtThisHold = true;
                holdTimer = 0f;
                failedAttempts++;
                InteractionPromptUI.Instance?.Hide(transform);

                int remaining = maxAttempts - failedAttempts;

                if (remaining <= 0)
                {
                    TaskListManager.Instance?.SetObjectiveText("");
                    GameOverManager.Instance?.TriggerAlleyPickpocketCaught();
                }
                else
                {
                    TaskListManager.Instance?.SetObjectiveText(
                        $"Caught! Wait until the worker faces the wall. ({remaining} {(remaining == 1 ? "chance" : "chances")} left)"
                    );
                }
                return;
            }

            InteractionPromptUI.Instance?.Show(transform, promptLabel, promptOffset);

            holdTimer += Time.deltaTime;
            int pct = Mathf.Clamp(Mathf.RoundToInt((holdTimer / holdDuration) * 100f), 0, 100);
            TaskListManager.Instance?.SetObjectiveText($"Pickpocketing ID... {pct}% (Keep holding [E])");

            if (holdTimer >= holdDuration)
            {
                hasKeyCard = true;

                // Stop the worker patrol script once pickpocketing succeeds
                if (patrol != null)
                    patrol.enabled = false;

                if (interactableNPC != null)
                    interactableNPC.canInteract = false;

                InteractionPromptUI.Instance?.Hide(transform);
                TaskListManager.Instance?.SetObjectiveText("Got the Worker's ID! Walk up to the illuminated kitchen backdoor to enter.");

                GameTaskTracker.StartTask("enter_kitchen", "Use the Worker's ID key card to enter the illuminated kitchen backdoor.");
                GameTaskTracker.CompleteTask(pickpocketTaskId);
            }
        }
        else
        {
            wasCaughtThisHold = false;
            InteractionPromptUI.Instance?.Show(transform, promptLabel, promptOffset);

            if (holdTimer > 0f)
            {
                holdTimer = 0f;
                int remaining = maxAttempts - failedAttempts;
                TaskListManager.Instance?.SetObjectiveText(
                    $"Hold [E] while the worker isn't looking to steal their ID. ({remaining} {(remaining == 1 ? "chance" : "chances")} left)"
                );
            }
        }
    }

    void OnDisable()
    {
        InteractionPromptUI.Instance?.Hide(transform);
    }
}