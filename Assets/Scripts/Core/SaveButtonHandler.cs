using System.Collections;
using UnityEngine;
using TMPro;

public class SaveButtonHandler : MonoBehaviour
{
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private float displayDuration = 2f;

    private Coroutine hideRoutine;

    private void Awake()
    {
        if (feedbackText != null)
        {
            feedbackText.text = "";
        }
    }

    private void OnDisable()
    {
        if (feedbackText != null)
        {
            feedbackText.text = "";
        }
        hideRoutine = null;
    }

    public void SaveCurrentProgress()
    {
        PlayerStats.SaveGame();
        Debug.Log("Game progress saved.");

        if (feedbackText != null)
        {
            feedbackText.text = "Progress Saved!";

            if (hideRoutine != null)
            {
                StopCoroutine(hideRoutine);
            }

            hideRoutine = StartCoroutine(ClearFeedbackAfterDelay());
        }
    }

    private IEnumerator ClearFeedbackAfterDelay()
    {
        yield return new WaitForSecondsRealtime(displayDuration);

        if (feedbackText != null)
        {
            feedbackText.text = "";
        }

        hideRoutine = null;
    }
}