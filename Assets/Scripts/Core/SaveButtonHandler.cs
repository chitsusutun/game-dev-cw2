using UnityEngine;
using TMPro;

public class SaveButtonHandler : MonoBehaviour
{
    [SerializeField] private TMP_Text feedbackText;

    public void SaveCurrentProgress()
    {
        PlayerStats.SaveGame();
        Debug.Log("Game progress saved.");

        if (feedbackText != null)
        {
            feedbackText.text = "Progress Saved!";
        }
    }
}