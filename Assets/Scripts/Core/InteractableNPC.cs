using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using RPGM.Core;
using RPGM.Gameplay;

public class InteractableNPC : MonoBehaviour
{
    [Header("Prompt Settings")]
    [SerializeField] private string promptLabel = "Press E";
    [SerializeField] private float interactionDistance = 1.5f;
    [SerializeField] private Vector3 promptOffset = new Vector3(0f, 1.2f, 0f);

    [Header("State")]
    public bool canInteract = true;

    [Header("Events")]
    public UnityEvent onInteract;

    private GameModel model;

    private void Start()
    {
        model = Schedule.GetModel<GameModel>();
    }

    private void Update()
    {
        if (!canInteract || IsDialogueOpen())
        {
            InteractionPromptUI.Instance?.Hide(transform);
            return;
        }

        if (model == null)
            model = Schedule.GetModel<GameModel>();

        if (model == null || model.player == null)
            return;

        float distance = Vector2.Distance(model.player.transform.position, transform.position);

        if (distance <= interactionDistance)
        {
            InteractionPromptUI.Instance?.Show(transform, promptLabel, promptOffset);

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                InteractionPromptUI.Instance?.Hide(transform);
                onInteract?.Invoke();
            }
        }
        else
        {
            InteractionPromptUI.Instance?.Hide(transform);
        }
    }

    private bool IsDialogueOpen()
    {
        return DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueOpen;
    }

    private void OnDisable()
    {
        InteractionPromptUI.Instance?.Hide(transform);
    }
}