using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerControllingAnimated : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;

    [Header("Animation")]
    [SerializeField] private float framesPerSecond = 8f;
    [SerializeField] private Sprite idleSprite;
    [SerializeField] private Sprite[] walkDown;
    [SerializeField] private Sprite[] walkUp;
    [SerializeField] private Sprite[] walkRight;
    [SerializeField] private Sprite[] walkLeft;

    [Header("Girl Sprites")]
    [SerializeField] private Sprite girlIdleSprite;
    [SerializeField] private Sprite[] girlWalkDown;
    [SerializeField] private Sprite[] girlWalkUp;
    [SerializeField] private Sprite[] girlWalkRight;
    [SerializeField] private Sprite[] girlWalkLeft;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private PlayerControl playerControl;
    private Vector2 movement;
    private Vector2 lastDirection = Vector2.down;
    private float animationTimer;
    private int frameIndex;
    private bool inputEnabled = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerControl = new PlayerControl();
    }

    private void Start()
    {
        int gender = PlayerPrefs.GetInt("PlayerGender", 0);
        ApplyGenderSprites(gender);
    }

    private void ApplyGenderSprites(int gender)
    {
        if (gender == 1) // Girl
        {
            if (girlIdleSprite != null) idleSprite = girlIdleSprite;
            if (girlWalkDown != null && girlWalkDown.Length > 0) walkDown = girlWalkDown;
            if (girlWalkUp != null && girlWalkUp.Length > 0) walkUp = girlWalkUp;
            if (girlWalkRight != null && girlWalkRight.Length > 0) walkRight = girlWalkRight;
            if (girlWalkLeft != null && girlWalkLeft.Length > 0) walkLeft = girlWalkLeft;
        }
        // else: boy — оставляем текущие спрайты (уже назначены в инспекторе)

        if (idleSprite != null)
            spriteRenderer.sprite = idleSprite;
    }

    private void OnEnable() { playerControl.Enable(); }
    private void OnDisable() { playerControl.Disable(); }

    private void Update()
    {
        if (!inputEnabled) { if (idleSprite != null) spriteRenderer.sprite = idleSprite; return; }
        movement = playerControl.Movement.Move.ReadValue<Vector2>();
        if (movement.sqrMagnitude > 1f) movement.Normalize();
        if (movement != Vector2.zero) { lastDirection = movement; AnimateWalk(); }
        else { frameIndex = 0; animationTimer = 0f; if (idleSprite != null) spriteRenderer.sprite = idleSprite; }
    }

    public void SetInputEnabled(bool enabled) { inputEnabled = enabled; if (!enabled) movement = Vector2.zero; }
    private void FixedUpdate() { rb.linearVelocity = movement * moveSpeed; }

    private void AnimateWalk()
    {
        Sprite[] a = GetCurrentAnimation(); if (a == null || a.Length == 0) return;
        animationTimer += Time.deltaTime;
        if (animationTimer >= 1f / framesPerSecond) { animationTimer = 0f; frameIndex++; if (frameIndex >= a.Length) frameIndex = 0; }
        spriteRenderer.sprite = a[frameIndex];
    }

    private Sprite[] GetCurrentAnimation()
    {
        if (Mathf.Abs(lastDirection.x) > Mathf.Abs(lastDirection.y)) return lastDirection.x > 0 ? walkRight : walkLeft;
        return lastDirection.y > 0 ? walkUp : walkDown;
    }
}
