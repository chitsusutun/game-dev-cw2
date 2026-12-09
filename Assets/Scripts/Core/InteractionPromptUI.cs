using UnityEngine;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    public static InteractionPromptUI Instance { get; private set; }

    [SerializeField] private GameObject promptObject;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private Vector3 defaultOffset = new Vector3(0f, 1.2f, 0f);

    private Transform currentTarget;
    private Vector3 currentOffset;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Hide();
    }

    private void LateUpdate()
    {
        if (currentTarget == null || promptObject == null || !promptObject.activeSelf)
            return;

        if (Camera.main != null)
        {
            Vector3 worldPos = currentTarget.position + currentOffset;
            promptObject.transform.position = Camera.main.WorldToScreenPoint(worldPos);
        }
    }

    public void Show(Transform target, string label = "Press E", Vector3? customOffset = null)
    {
        if (promptObject == null) return;

        currentTarget = target;
        currentOffset = customOffset ?? defaultOffset;

        if (promptText != null)
            promptText.text = label;

        if (!promptObject.activeSelf)
            promptObject.SetActive(true);
    }

    public void Hide(Transform requester = null)
    {
        // Prevent one NPC from hiding the prompt while another NPC is actively showing it
        if (requester != null && currentTarget != requester)
            return;

        currentTarget = null;
        if (promptObject != null && promptObject.activeSelf)
            promptObject.SetActive(false);
    }
}