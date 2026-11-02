using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField, Min(0f)] private float runSpeed = 5f;
    [SerializeField, Min(0f)] private float sprintSpeed = 8f;
    [SerializeField, Min(0f)] private float jumpSpeed = 10f;
    [SerializeField] private LayerMask groundLayers;

    public bool IsGrounded { get; private set; }
    public bool IsSprinting { get; private set; }

    private Rigidbody2D body;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
    private Vector2 startPosition;
    private Vector2 pausedVelocity;
    private bool jumpRequested;
    private bool sprintHeld;
    private bool paused;
    private bool finished;
    private bool waitForRelease;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        body.freezeRotation = true;
        startPosition = body.position;
    }

    private void Update()
    {
        if (paused || finished || Time.timeScale == 0f)
        {
            ClearInput();
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            ClearInput();
            return;
        }

        bool shiftHeld = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        if (waitForRelease)
        {
            waitForRelease = keyboard.upArrowKey.isPressed || shiftHeld;
            return;
        }

        sprintHeld = shiftHeld;
        if (keyboard.upArrowKey.wasPressedThisFrame && IsGrounded)
            jumpRequested = true;

        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (paused || finished){
            return;
        }

        bool wasGrounded = IsGrounded;
        CheckGround();
        if (!wasGrounded && IsGrounded) {
            PlayLandingSound();
        }

        SetSprinting(sprintHeld);
        float speed = IsSprinting ? Mathf.Max(runSpeed, sprintSpeed) : runSpeed;
        body.linearVelocity = new Vector2(speed, body.linearVelocity.y);

        if (jumpRequested && IsGrounded)
        {
            body.linearVelocity = new Vector2(speed, jumpSpeed);
            IsGrounded = false;
            PlayJumpSound();
        }
        jumpRequested = false;
    }

    private void CheckGround()
    {
        IsGrounded = false;
        if (body.linearVelocity.y > 0.01f){
            return;
        }

        ContactFilter2D filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayers);
        filter.useTriggers = false;
        int count = body.GetContacts(filter, contacts);
        for (int i = 0; i < count; i++)
        {
            if (contacts[i].normal.y > 0.5f)
            {
                IsGrounded = true;
                return;
            }
        }
    }

    public void SetPaused(bool value)
    {
        if (finished || paused == value){
            return;
}
        paused = value;
        ClearInput();
        if (paused)
        {
            pausedVelocity = body.linearVelocity;
            body.simulated = false;
        }
        else
        {
            body.simulated = true;
            body.linearVelocity = pausedVelocity;
        }
    }

    public void StopRun()
    {
        finished = true;
        ClearInput();
        body.linearVelocity = Vector2.zero;
        body.simulated = false;
        OnRunFinished();
    }

    public void RestartRun()
    {
        ClearInput();
        paused = false;
        finished = false;
        IsGrounded = false;
        pausedVelocity = Vector2.zero;
        body.position = startPosition;
        body.rotation = 0f;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.simulated = true;
    }

    private void ClearInput()
    {
        jumpRequested = false;
        sprintHeld = false;
        waitForRelease = true;
        SetSprinting(false);
    }

    private void SetSprinting(bool value)
    {
        if (IsSprinting == value){
            return;}
        IsSprinting = value;
        ReportSprintStatus(value);
    }

    private void UpdateAnimation()
    {

    }

    private void PlayJumpSound()
    {

    }

    private void PlayLandingSound()
    {

    }

    private void ReportSprintStatus(bool sprinting)
    {

    }

    private void OnRunFinished()
    {

    }
}
