using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RPGM.Core;
using RPGM.Gameplay;
using RPGM.UI;

public class BanquetEntry : MonoBehaviour
{
    [Header("Story Engine & Cutscene References")]
    public GameObject rivalChicken;
    public GameObject rivalStatusBarUI;
    public Transform conMeetPoint;          // Where Con stops near the Swan
    public Transform rivalMeetPoint;        // Where Rival meets Con
    public Transform rivalExitPoint;        // Off-screen or across the hall where Rival runs off
    public float cutsceneWalkSpeed = 3f;

    GameModel model;
    bool advanceRequested;

    void Awake()
    {
        bool alreadyPlayed = PlayerStats.banquetEntryPlayed || GameTaskTracker.IsTaskCompleted("explore_kitchen");

        if (rivalStatusBarUI != null)
            rivalStatusBarUI.SetActive(alreadyPlayed);

        if (alreadyPlayed)
            return;

        // Only clear the objective when playing the banquet entry cutscene for the first time
        SetObjectiveText("");
    }

    IEnumerator Start()
    {
        yield return new WaitForSeconds(0.4f);

        model = Schedule.GetModel<GameModel>();

        if (PlayerStats.banquetEntryPlayed || GameTaskTracker.IsTaskCompleted("explore_kitchen"))
        {
            if (model != null && model.input != null)
                model.input.ChangeState(InputController.State.CharacterControl);

            yield break;
        }

        if (DialogueManager.Instance == null)
        {
            Debug.LogError("[BanquetEntry] DialogueManager.Instance is null! Make sure DialogueManager is in the scene.");
            yield break;
        }

        PlayerStats.banquetEntryPlayed = true;
        LockPlayerMovement();

        // Con enters the banquet hall & notices Swan crying
        yield return ShowDialogueLine("Con", "Wow. This party is greater than anything I have ever seen.");
        yield return ShowDialogueLine("Con", "Yes... this is where I truly belong.");
        yield return ShowDialogueLine("Countess Swan", "(Crying)");
        yield return ShowDialogueLine("Con", "Oh. Is that animalistocrat crying?");
        yield return ShowDialogueLine("Con", "Maybe I should help her.");
        yield return ShowDialogueLine("Con", "...");
        yield return ShowDialogueLine("Con", "Nah, I think I should use this as an opportunity to further my agenda.");
        yield return ShowDialogueLine("Con", "Let's see what that swan is crying about so I can gain her trust.");

        DialogueManager.Instance.Hide();

        // Both Con and the Rival walk toward the Swan at the same time and bump into each other
        if (rivalChicken != null)
            rivalChicken.SetActive(true);

        Coroutine conMove = null;
        Coroutine rivalMove = null;

        if (model != null && model.player != null && conMeetPoint != null)
        {
            conMove = StartCoroutine(MoveCharacterTo(model.player.transform, conMeetPoint.position, cutsceneWalkSpeed));
        }

        if (rivalChicken != null && rivalMeetPoint != null)
        {
            rivalMove = StartCoroutine(MoveCharacterTo(rivalChicken.transform, rivalMeetPoint.position, cutsceneWalkSpeed));
        }

        if (conMove != null) yield return conMove;
        if (rivalMove != null) yield return rivalMove;

        // Con and Rival confrontation
        yield return ShowDialogueLine("Rival", "Hey, watch it chicken!");
        yield return ShowDialogueLine("Con", "Are you kidding?");
        yield return ShowDialogueLine("Rival", "Do I look like I'm kidding... chicken?");
        yield return ShowDialogueLine("Con", "Why are you saying chicken like it's an insult? You're a chicken too.");
        yield return ShowDialogueLine("Rival", "Whatever...chicken. I'm going to be an animalistocrat by the end of the night, so don't even think about putting us in the same category.");
        yield return ShowDialogueLine("Con", "What?! No way, I'm going to be an animalistocrat by the end of the night.");
        yield return ShowDialogueLine("Rival", "Yeah, right. We'll see about that.");

        DialogueManager.Instance.Hide();

        // Rival runs off & Rival's status bar appears
        if (rivalChicken != null && rivalExitPoint != null)
        {
            yield return MoveCharacterTo(rivalChicken.transform, rivalExitPoint.position, cutsceneWalkSpeed * 1.5f);
        }

        if (rivalStatusBarUI != null)
            rivalStatusBarUI.SetActive(true);

        // Con's final reaction before gameplay resumes
        yield return ShowDialogueLine("Con", "What the heck! I can't let him win! they won't let 2 chickens become animalistocrats!");
        yield return ShowDialogueLine("Con", "I have to be the first and only chicken to become an animalistocrat!");
        yield return ShowDialogueLine("Con", "I better hurry up and help that swan before my rival gets ahead.");

        DialogueManager.Instance.Hide();

        // Complete Kitchen task, award +20 Status, unlock controls & start Task 1
        GameTaskTracker.CompleteTask("explore_kitchen");
        PlayerStats.IncreaseStatus(20);

        if (model != null && model.input != null)
            model.input.ChangeState(InputController.State.CharacterControl);

        if (rivalChicken != null)
        {
            var ai = rivalChicken.GetComponent<RivalAI>();
            if (ai != null) ai.ActivateRivalAI();
            else Debug.LogError("[BanquetEntry] RivalAI component missing on rivalChicken!");
        }

        GameTaskTracker.StartTask("task1", "Help Countess Swan");
        SetObjectiveText("Help Countess Swan");
    }

    IEnumerator MoveCharacterTo(Transform character, Vector3 targetPos, float speed)
    {
        targetPos.z = character.position.z;

        while (Vector2.Distance(character.position, targetPos) > 0.05f)
        {
            character.position = Vector2.MoveTowards(character.position, targetPos, speed * Time.deltaTime);
            yield return null;
        }

        character.position = targetPos;
    }

    void LockPlayerMovement()
    {
        if (model == null)
            model = Schedule.GetModel<GameModel>();

        if (model != null)
        {
            if (model.input != null)
                model.input.ChangeState(InputController.State.DialogControl);

            if (model.player != null)
            {
                model.player.nextMoveCommand = Vector3.zero;
                var rb = model.player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }
        }
    }

    IEnumerator ShowDialogueLine(string speakerName, string text)
    {
        advanceRequested = false;
        DialogueManager.Instance.ShowLine(speakerName, text, "Next", () => advanceRequested = true);
        yield return new WaitUntil(() => advanceRequested);
    }

    public void SetObjectiveText(string message)
    {
        PlayerStats.currentObjective = message ?? "";
        TaskListManager.Instance?.SetObjectiveText(message);
    }
}