using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using RPGM.Core;
using RPGM.Gameplay;
using RPGM.UI;

public class RivalAI : MonoBehaviour
{
    public static RivalAI ActiveInstance { get; private set; }

    [Header("Movement & Waypoints")]
    public Transform[] partyWaypoints;      // near banquet guests/tables
    public float moveSpeed = 2.5f;
    public float workDuration = 4.0f;       // Seconds spent at each table before earning status

    [Header("Status Progression")]
    public int statusPerTask = 5;          // Points gained each time Rival finishes at a table
    public Slider rivalStatusSlider;        // Rival UI Slider here to auto-update

    [Header("Obstacle Avoidance")]
    public string obstacleTag = "Obstacle"; // Walls/Tables layer in Inspector
    public float avoidDistance = 1.2f;

    [Header("Story Engine Modifiers")]
    private float speedMultiplier = 1f;

    private int currentWaypointIndex = 0;
    private bool isWorking = false;
    private GameModel model;

    private bool IsFrozen => Time.time < PlayerStats.rivalFrozenUntil;

    private void OnEnable()
    {
        ActiveInstance = this;
    }

    private void OnDisable()
    {
        if (ActiveInstance == this)
            ActiveInstance = null;
    }

    void Start()
    {
        model = Schedule.GetModel<GameModel>();

        if (rivalStatusSlider != null)
        {
            rivalStatusSlider.minValue = 0;
            rivalStatusSlider.maxValue = 100;
            rivalStatusSlider.value = PlayerStats.rivalStatus;
        }

        // If returning to the Banquet scene after Rival was already activated, resume immediately
        if (PlayerStats.rivalActivated)
        {
            gameObject.SetActive(true);
            RivalBackgroundTracker.EnsureExists();

            if (partyWaypoints != null && partyWaypoints.Length > 0)
            {
                PickNextWaypoint();
            }
        }
    }

    public void ActivateRivalAI()
    {
        PlayerStats.rivalActivated = true;
        RivalBackgroundTracker.EnsureExists();

        if (partyWaypoints != null && partyWaypoints.Length > 0)
        {
            PickNextWaypoint();
        }
    }

    void Update()
    {
        // Keep UI slider synced
        if (rivalStatusSlider != null)
        {
            rivalStatusSlider.value = PlayerStats.rivalStatus;
        }

        // Do not move if not activated yet, currently working at a table, frozen, or if player is in dialogue
        if (!PlayerStats.rivalActivated || isWorking || IsFrozen || IsDialogueActive())
            return;

        if (partyWaypoints == null || partyWaypoints.Length == 0)
            return;

        // Stop if either player or rival has already reached 100
        if (PlayerStats.rivalStatus >= 100 || PlayerStats.status >= 100)
            return;

        MoveTowardCurrentWaypoint();
    }

    private void MoveTowardCurrentWaypoint()
    {
        Transform target = partyWaypoints[currentWaypointIndex];
        Vector2 currentPos = transform.position;
        Vector2 targetPos = target.position;
        Vector2 dirToTarget = (targetPos - currentPos).normalized;

        Vector2 moveDir = dirToTarget;

        if (IsObstacleInDirection(currentPos, dirToTarget))
        {
            // Steer 90 degrees left or right around the obstacle
            Vector2 leftDir = new Vector2(-dirToTarget.y, dirToTarget.x);
            Vector2 rightDir = new Vector2(dirToTarget.y, -dirToTarget.x);

            bool leftBlocked = IsObstacleInDirection(currentPos, leftDir);
            moveDir = leftBlocked ? rightDir : leftDir;
        }

        // Flip sprite based on horizontal movement
        if (moveDir.x < -0.05f)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (moveDir.x > 0.05f)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        Vector2 nextPos = currentPos + moveDir * (moveSpeed * speedMultiplier * Time.deltaTime);
        if (rb != null && rb.bodyType != RigidbodyType2D.Static)
            rb.MovePosition(nextPos);
        else
            transform.position = new Vector3(nextPos.x, nextPos.y, transform.position.z);

        if (Vector2.Distance(currentPos, targetPos) <= 0.2f)
        {
            StartCoroutine(PerformPartyTask());
        }
    }

    private bool IsObstacleInDirection(Vector2 origin, Vector2 direction)
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(origin, 0.35f, direction, avoidDistance);
        foreach (RaycastHit2D hit in hits)
        {
            // Ignore the Rival's own collider and trigger zones
            if (hit.collider != null && hit.collider.gameObject != gameObject && !hit.collider.isTrigger)
            {
                if (hit.collider.CompareTag(obstacleTag))
                    return true;
            }
        }
        return false;
    }

    private IEnumerator PerformPartyTask()
    {
        isWorking = true;

        // Wait while "helping" a guest (pauses timer if dialogue opens or rival is frozen)
        float timer = 0f;
        while (timer < workDuration)
        {
            if (!IsDialogueActive() && !IsFrozen)
            {
                timer += Time.deltaTime * speedMultiplier;
            }
            yield return null;
        }

        PlayerStats.IncreaseRivalStatus(statusPerTask);

        // Check if Rival beat the player to 100
        if (PlayerStats.rivalStatus >= 100 && PlayerStats.status < 100)
        {
            TriggerRivalVictoryLoseState();
            yield break;
        }

        PickNextWaypoint();
        isWorking = false;
    }

    private void PickNextWaypoint()
    {
        if (partyWaypoints.Length == 1)
        {
            currentWaypointIndex = 0;
            return;
        }

        int nextIndex = currentWaypointIndex;
        while (nextIndex == currentWaypointIndex)
        {
            nextIndex = Random.Range(0, partyWaypoints.Length);
        }
        currentWaypointIndex = nextIndex;
    }

    // --- STORY ENGINE HOOKS ---

    public void FreezeRival(float duration)
    {
        PlayerStats.rivalFrozenUntil = Mathf.Max(PlayerStats.rivalFrozenUntil, Time.time + duration);
    }

    public void ModifyRivalSpeed(float multiplier, float duration)
    {
        StartCoroutine(SpeedRoutine(multiplier, duration));
    }

    private IEnumerator SpeedRoutine(float multiplier, float duration)
    {
        speedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        speedMultiplier = 1f;
    }

    private bool IsDialogueActive()
    {
        if (model == null) model = Schedule.GetModel<GameModel>();
        if (model != null && model.input != null)
        {
            return model.input.state == InputController.State.DialogControl;
        }
        return false;
    }

    private void TriggerRivalVictoryLoseState()
    {
        Debug.Log("[RivalAI] The Rival reached 100 Status first! Game Over.");
        TaskListManager.Instance?.SetObjectiveText("");
        GameOverManager.Instance?.TriggerGameOver(
            "Your rival has outshined you at the banquet! You have lost the competition."
        );
    }
}