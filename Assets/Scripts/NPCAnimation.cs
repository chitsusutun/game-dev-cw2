using UnityEngine;

public class NPCAnimation : MonoBehaviour
{
    [Header("Idle Breathing")]
    [Tooltip("Vertical stretch amount while standing still (0.04 = 4% taller)")]
    public float breatheStretchY = 0.04f;
    public float breatheSpeed = 3f;

    [Header("Idle Look Around (Flip X)")]
    [Tooltip("Enable periodic horizontal flipping while standing still (leave off on player Con)")]
    public bool enableIdleFlip = true;
    [Tooltip("Minimum seconds before flipping direction")]
    public float minFlipInterval = 2.5f;
    [Tooltip("Maximum seconds before flipping direction")]
    public float maxFlipInterval = 6f;

    [Header("Walk Hop (for moving characters like Con)")]
    public float pixelsPerUnit = 100f;
    public int walkHopPixels = 2;
    public float walkHopSpeed = 14f;

    SpriteRenderer spriteRenderer;
    Rigidbody2D rb;
    Vector3 baseScale;
    Vector3 lastPos;
    float timeOffset;
    float currentHopOffset;
    float nextFlipTime;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        baseScale = transform.localScale;
        lastPos = transform.position;
        timeOffset = Random.Range(0f, 10f);
        ScheduleNextFlip();
    }

    void ScheduleNextFlip()
    {
        float min = Mathf.Max(0.2f, minFlipInterval);
        float max = Mathf.Max(min, maxFlipInterval);
        nextFlipTime = Time.time + Random.Range(min, max);
    }

    void LateUpdate()
    {
        Vector3 cleanPos = transform.position - new Vector3(0f, currentHopOffset, 0f);

        // Pause breathing, hopping, and idle flipping while dialogue is open
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueOpen)
        {
            currentHopOffset = 0f;
            transform.position = cleanPos;
            transform.localScale = baseScale;
            lastPos = cleanPos;
            ScheduleNextFlip();
            return;
        }

        float speed = rb != null
            ? rb.linearVelocity.magnitude
            : (cleanPos - lastPos).magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPos = cleanPos;

        if (speed > 0.05f)
        {
            // Moving: apply walk bounce and postpone idle flipping until stopped
            transform.localScale = baseScale;
            float wave = Mathf.Abs(Mathf.Sin(Time.time * walkHopSpeed));
            float pixels = Mathf.Round(wave * walkHopPixels);
            currentHopOffset = pixels / Mathf.Max(pixelsPerUnit, 1f);
            transform.position = cleanPos + new Vector3(0f, currentHopOffset, 0f);
            ScheduleNextFlip();
        }
        else
        {
            // Standing still: apply idle breathing and periodic X flipping
            currentHopOffset = 0f;
            transform.position = cleanPos;

            float wave = (Mathf.Sin((Time.time + timeOffset) * breatheSpeed) + 1f) * 0.5f;
            float scaleY = baseScale.y * (1f + wave * breatheStretchY);
            float scaleX = baseScale.x * (1f - wave * (breatheStretchY * 0.5f));
            transform.localScale = new Vector3(scaleX, scaleY, baseScale.z);

            if (enableIdleFlip && spriteRenderer != null && Time.time >= nextFlipTime)
            {
                spriteRenderer.flipX = !spriteRenderer.flipX;
                ScheduleNextFlip();
            }
        }
    }
}