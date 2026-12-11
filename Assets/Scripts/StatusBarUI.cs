using TMPro;
using UnityEngine;

public class StatusBarUI : MonoBehaviour
{
    [Header("Container")]
    [Tooltip("Assign the child GameObject holding both status bars so this script stays active to check task completion.")]
    [SerializeField] private GameObject statusBarsContainer;

    [Header("Con")]
    [SerializeField] private RectTransform conTrack;
    [SerializeField] private RectTransform conFill;
    [SerializeField] private TMP_Text conValueText;

    [Header("Rival")]
    [SerializeField] private RectTransform rivalTrack;
    [SerializeField] private RectTransform rivalFill;
    [SerializeField] private TMP_Text rivalValueText;

    private void Start()
    {
        RefreshVisibility();
    }

    private void Update()
    {
        if (!RefreshVisibility())
            return;

        UpdateBar(conTrack, conFill, conValueText, PlayerStats.status);
        UpdateBar(rivalTrack, rivalFill, rivalValueText, PlayerStats.rivalStatus);
    }

    private bool RefreshVisibility()
    {
        bool isUnlocked = GameTaskTracker.IsTaskCompleted("explore_kitchen");

        if (statusBarsContainer != null && statusBarsContainer.activeSelf != isUnlocked)
        {
            statusBarsContainer.SetActive(isUnlocked);
        }

        return isUnlocked;
    }

    private void UpdateBar(
        RectTransform track,
        RectTransform fill,
        TMP_Text valueText,
        int value)
    {
        value = Mathf.Clamp(value, 0, 100);

        if (track != null && fill != null)
        {
            Vector2 size = fill.sizeDelta;
            size.x = track.rect.width * value / 100f;
            fill.sizeDelta = size;
        }

        if (valueText != null)
        {
            valueText.text = value + "/100";
        }
    }
}