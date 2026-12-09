using TMPro;
using UnityEngine;

public class StatusBarUI : MonoBehaviour
{
    [Header("Con")]
    [SerializeField] private RectTransform conTrack;
    [SerializeField] private RectTransform conFill;
    [SerializeField] private TMP_Text conValueText;

    [Header("Rival")]
    [SerializeField] private RectTransform rivalTrack;
    [SerializeField] private RectTransform rivalFill;
    [SerializeField] private TMP_Text rivalValueText;

    private void Update()
    {
        UpdateBar(conTrack, conFill, conValueText, PlayerStats.status);
        UpdateBar(rivalTrack, rivalFill, rivalValueText, PlayerStats.rivalStatus);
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