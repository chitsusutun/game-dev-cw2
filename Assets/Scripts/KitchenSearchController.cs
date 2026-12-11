using System.Collections;
using UnityEngine;
using RPGM.Core;
using RPGM.Gameplay;

public class KitchenSearchController : MonoBehaviour
{
    [Header("Searchable Cabinets")]
    [Tooltip("Drag all cabinet objects with InteractableNPC components here.")]
    [SerializeField] private InteractableNPC[] cabinets;

    [Header("Search Settings")]
    [SerializeField] private float searchDuration = 2.0f;

    private bool isSearching;

    private void Start()
    {
        for (int i = 0; i < cabinets.Length; i++)
        {
            if (cabinets[i] != null)
            {
                int index = i;
                cabinets[i].onInteract.AddListener(() => OnCabinetInteract(index));
            }
        }

        RefreshCabinets();
    }

    private void RefreshCabinets()
    {
        bool canSearch = (PlayerStats.lionQuestStage == PlayerStats.LionQuestStage.SearchKitchen)
                         && !isSearching;

        for (int i = 0; i < cabinets.Length; i++)
        {
            if (cabinets[i] != null)
            {
                cabinets[i].canInteract = canSearch && !PlayerStats.searchedCabinetIndices.Contains(i);
            }
        }
    }

    private void OnCabinetInteract(int cabinetIndex)
    {
        if (isSearching || PlayerStats.searchedCabinetIndices.Contains(cabinetIndex)) return;
        if (PlayerStats.lionQuestStage != PlayerStats.LionQuestStage.SearchKitchen) return;

        StartCoroutine(SearchCabinetRoutine(cabinetIndex));
    }

    private IEnumerator SearchCabinetRoutine(int cabinetIndex)
    {
        isSearching = true;
        RefreshCabinets();

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowLine("Con", "Searching the cabinet...", "", null);
        }

        yield return new WaitForSeconds(searchDuration);

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.Hide();
        }

        PlayerStats.searchedCabinetIndices.Add(cabinetIndex);

        if (PlayerStats.searchedCabinetIndices.Count >= cabinets.Length)
        {
            yield return PlayLine("Con", "Aha! There's a bottle of wine hidden in the back!");
            HideDialogue();

            PlayerStats.lionQuestStage = PlayerStats.LionQuestStage.FoundWine;

            if (TaskListManager.Instance != null)
            {
                TaskListManager.Instance.SetObjectiveText("Return the wine bottle to Lord Lion.");
            }
        }
        else
        {
            yield return PlayLine("Con", "Nothing in here. I should check the other cabinets.");
            HideDialogue();
        }

        isSearching = false;
        RefreshCabinets();
    }

    private IEnumerator PlayLine(string speaker, string message)
    {
        if (DialogueManager.Instance == null) yield break;

        bool advanced = false;
        DialogueManager.Instance.ShowLine(speaker, message, "Next", () => advanced = true);
        yield return new WaitUntil(() => advanced);
    }

    private void HideDialogue()
    {
        if (DialogueManager.Instance != null)
            DialogueManager.Instance.Hide();
    }
}