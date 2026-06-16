using UnityEngine;

public class ArrowGuide : MonoBehaviour
{
    [Header("References")]
    public SpriteRenderer arrowSprite;
    public Transform playerTransform;

    [Header("Settings")]
    public float floatAmplitude = 0.3f;
    public float floatSpeed = 2f;
    public float distanceFromPlayer = 2f;
    public float arrowAngleOffset = 0f; // adjust if arrow points wrong way (try 90, 180, 270)

    private Transform target;
    private Vector3 basePosition;
    private float floatTimer;

    void Start()
    {
        if (arrowSprite != null)
            arrowSprite.enabled = false;

        if (playerTransform == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) playerTransform = p.transform;
        }
    }

    void Update()
    {
        if (target == null || playerTransform == null)
        {
            if (arrowSprite != null) arrowSprite.enabled = false;
            return;
        }

        if (arrowSprite != null && !arrowSprite.enabled)
            arrowSprite.enabled = true;

        // Position arrow between player and target
        Vector2 dir = ((Vector2)(target.position - playerTransform.position)).normalized;
        transform.position = (Vector2)playerTransform.position + dir * distanceFromPlayer;

        // Rotate arrow toward target
        // If arrow points the wrong way, adjust arrowAngleOffset (try 0, 90, 180, 270)
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + arrowAngleOffset;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Float animation
        floatTimer += Time.deltaTime * floatSpeed;
        float offset = Mathf.Sin(floatTimer) * floatAmplitude;
        transform.position += transform.right * offset;
    }

    public void PointTo(Transform t)
    {
        target = t;
        if (arrowSprite != null)
            arrowSprite.enabled = true;
    }

    public void Hide()
    {
        target = null;
        if (arrowSprite != null)
            arrowSprite.enabled = false;
    }
}
