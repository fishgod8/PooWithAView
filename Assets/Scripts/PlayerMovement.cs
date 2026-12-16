using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerMovement : MonoBehaviour
{
    private InputSystem_Actions controls;
	private Rigidbody2D rb;
	private Vector2 moveInput;
	[SerializeField] private WaterMovement wm;
	[SerializeField] private Transform groundCheckPoint;
    [SerializeField] private LayerMask groundLayer;
	[SerializeField] private int stage = 0;
	[SerializeField] private ProgressBar pb;
	[SerializeField] private LevelManager lm;
	[SerializeField] private SoundEffectScript se;
	private Difficulty diff;
	private Animator anim;
	public float jumpForce {get; set;} = 9f;
	public float moveSpeed {get; set;} = 6f;
	public float increment {get; set;} = 0.00001f;
	private float knockBackDuration = 1f;
	private float knockBackTimer = 0f;
	private float slowedMoveSpeed = 1f;
	private float slowedTimer = 0f;
	private float slowedDuration = 3f;
	private bool isFacingRight = true;
	private void Awake()
	{
		anim = GetComponent<Animator>();
		rb = GetComponent<Rigidbody2D>();
		diff = FindAnyObjectByType<Difficulty>();
		controls = new InputSystem_Actions();
		if (diff != null)
		{
			switch (diff.currDifficulty)
			{
				case Difficulty.Option.Easy:
					increment = 0.000001f;
					break;
				case Difficulty.Option.Medium:
					increment = 0.000005f;
					break;
				case Difficulty.Option.Hard:
					increment = 0.000012f;
					break;
			}
		}
	}
	private void OnEnable()
	{
		controls.Enable();
		controls.Player.Jump.performed += OnJump;
		controls.Player.Move.performed += OnMove;
		controls.Player.Move.canceled += OnMove;
	}
	private void OnDisable()
	{
		controls.Player.Jump.performed -= OnJump;
		controls.Player.Move.performed -= OnMove;
		controls.Player.Move.canceled -= OnMove;
		controls.Disable();
	}
	private void OnMove(InputAction.CallbackContext context)
	{
		moveInput = context.ReadValue<Vector2>();
	}
	private bool IsGrounded()
	{
		return Physics2D.OverlapCircle(groundCheckPoint.position, 0.25f, groundLayer);
	}
	private void OnJump(InputAction.CallbackContext context)
	{
		if (IsGrounded() || wm.inWater)
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
			lm.UpdateIncrement(lm.pb_increment + increment, false);
			se.PlayFartSound();
		}
	}
	private void FixedUpdate()
	{
		// Knockback for LaunchBackwards
		if (knockBackTimer > 0f)
		{
			knockBackTimer -= Time.deltaTime;
			return;
		}
		// Running Movement
		if (IsGrounded())
		{
			if (moveInput.x != 0)
			{
				anim.SetBool("isRunning", true);
			} else
			{
				anim.SetBool("isRunning", false);
			}
		}
		anim.SetBool("isJumping", !IsGrounded());
		if (slowedTimer > 0f)
		{
			rb.linearVelocity = new Vector2(moveInput.x * slowedMoveSpeed, rb.linearVelocity.y);
			slowedTimer -= Time.deltaTime;
		} else
		{
			rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
		}
		// Facing Direction
		if ((moveInput.x < 0 && isFacingRight) || (moveInput.x > 0 && !isFacingRight))
		{
			Flip();
		}
		// Poop Meter Stage Increase
		float curr_progress = pb.GetProgress();
		bool changed = false;
		int old_stage = stage;
		if (curr_progress < 0.33f)
		{
			stage = 0;
			changed = stage == old_stage ? false : true;
		} else if (curr_progress >= 0.33f && curr_progress < 0.66f)
		{
			stage = 1;
			moveSpeed = 4f;
			changed = stage == old_stage ? false : true;
		} else
		{
			stage = 2;
			moveSpeed = 2f;
			changed = stage == old_stage ? false : true;
		}
		if (changed) anim.SetInteger("stageNum", stage);
	}
	public void Flip()
	{
		isFacingRight = !isFacingRight;
		Vector3 localScale = transform.localScale;
		localScale.x *= -1f;
		transform.localScale = localScale;
	}
	public void LaunchBackwards(float launchBack, float launchHeight, float launchPoopIncrease)
	{
		knockBackTimer = knockBackDuration;
		rb.linearVelocity = new Vector2(launchBack, launchHeight);
		pb.UpdateProgress(launchPoopIncrease);
	}
	public void SlowMovement()
	{
		slowedTimer = slowedDuration;
	}
}
