using System.Collections;
using TMPro;
using UnityEngine;
using RPGM.Core;
using RPGM.Gameplay;

/// <summary>
/// Starts the King Eagle finale when Con enters the VIP room, reveals the
/// current pride score, and displays the corresponding ending panel.
/// Place this on a trigger collider at the VIP room entrance.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class VIPRoomEndingController : MonoBehaviour
{
    [Header("Finale UI")]
    [SerializeField] private GameObject prideRevealPanel;
    [SerializeField] private TextMeshProUGUI prideValueText;
    [SerializeField] private GameObject goodEndingPanel;
    [SerializeField] private GameObject badEndingPanel;

    [Header("Score Animation")]
    [SerializeField, Min(0)] private int pointsPerTick = 1;
    [SerializeField, Min(0)] private float tickInterval = 0.04f;
    [SerializeField, Min(0)] private float endingDelay = 0.5f;

    [Header("Dialogue")]
    [SerializeField] private string kingName = "King Eagle";
    [SerializeField] private string lockedMessage = "I need 100 status before I can enter the VIP Room.";

    private GameModel model;
    private bool sequenceStarted;

    private void Awake()
    {
        GetComponent<Collider2D>().isTrigger = true;
        if (prideRevealPanel != null) prideRevealPanel.SetActive(false);
        if (goodEndingPanel != null) goodEndingPanel.SetActive(false);
        if (badEndingPanel != null) badEndingPanel.SetActive(false);
    }

    private void Start()
    {
        model = Schedule.GetModel<GameModel>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (sequenceStarted || DialogueManager.Instance == null)
            return;

        if (model == null)
            model = Schedule.GetModel<GameModel>();

        CharacterController2D enteringCharacter = other.GetComponentInParent<CharacterController2D>();
        if (model == null || model.player == null || enteringCharacter != model.player)
            return;

        if (PlayerStats.status < 100)
        {
            DialogueManager.Instance.ShowLine("Con", lockedMessage, "OK", () => DialogueManager.Instance.Hide());
            return;
        }

        sequenceStarted = true;
        // FoxTaskController also freezes the rival on task completion. Set this
        // here as a safeguard so no rival progress can resume during the finale.
        PlayerStats.rivalFrozenUntil = float.MaxValue;
        StartCoroutine(PlayFinale());
    }

    private IEnumerator PlayFinale()
    {
        yield return PlayLine("Con", "Wow. This is it.");
        yield return PlayLine(kingName, "Hello there, Con. I have heard of you.");
        yield return PlayLine("Con", "Really?");
        yield return PlayLine(kingName, "Yes, I have watched you working tirelessly all night to become an animalistocrat.");
        yield return PlayLine(kingName, "Despite everything you have faced tonight, you have achieved a place in this room.");
        yield return PlayLine(kingName, "But, remember, animalistocrats must maintain a certain status; they cannot always act as they please.");
        yield return PlayLine("Con", "So? Have I done well enough to become an animalistocrat?");
        yield return PlayLine(kingName, "Let’s see.");

        int actualPride = Mathf.Clamp(PlayerStats.pride, 0, 100);
        if (prideRevealPanel != null) prideRevealPanel.SetActive(true);

        int shownPride = 0;
        if (prideValueText != null) prideValueText.text = shownPride.ToString();

        while (shownPride < actualPride)
        {
            yield return new WaitForSecondsRealtime(tickInterval);
            shownPride = Mathf.Min(shownPride + Mathf.Max(1, pointsPerTick), actualPride);
            if (prideValueText != null) prideValueText.text = shownPride.ToString();
        }

        yield return new WaitForSecondsRealtime(endingDelay);
        if (prideRevealPanel != null) prideRevealPanel.SetActive(false);

        // Implementing the requested rule literally: pride below 50 is good;
        // pride equal to or above 50 is bad.
        bool getsGoodEnding = actualPride < 50;
        if (getsGoodEnding)
        {
            if (goodEndingPanel != null) goodEndingPanel.SetActive(true);
            else Debug.LogError("VIPRoomEndingController: Good Ending Panel is not assigned.");
        }
        else
        {
            if (badEndingPanel != null) badEndingPanel.SetActive(true);
            else Debug.LogError("VIPRoomEndingController: Bad Ending Panel is not assigned.");
        }
    }

    private IEnumerator PlayLine(string speaker, string message)
    {
        bool advanced = false;
        DialogueManager.Instance.ShowLine(speaker, message, "Next", () => advanced = true);
        yield return new WaitUntil(() => advanced);
    }
}
