using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputSystem_Actions controls;
	private Rigidbody2D rb;
	private Vector2 moveInput;
	[SerializeField] private Transform groundCheckPoint;
    [SerializeField] private LayerMask groundLayer;
	[SerializeField] private int stage = 0;
	[SerializeField] private ProgressBar pb;
	[SerializeField] private LevelManager lm;
	[SerializeField] private SoundEffectScript se;
	private Animator anim;
	private float jumpForce = 6f;
	private float moveSpeed = 6f;
	private bool isFacingRight = true;
	private void Awake()
	{
		anim = GetComponent<Animator>();
		rb = GetComponent<Rigidbody2D>();
		controls = new InputSystem_Actions();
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
		if (IsGrounded())
		{
			rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
			lm.UpdateIncrement(2);
			se.PlayFartSound();
		}
	}
	private void FixedUpdate()
	{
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
		rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
		if ((moveInput.x < 0 && isFacingRight) || (moveInput.x > 0 && !isFacingRight))
		{
			Flip();
		}
	}
	public void Flip()
	{
		isFacingRight = !isFacingRight;
		Vector3 localScale = transform.localScale;
		localScale.x *= -1f;
		transform.localScale = localScale;
	}
}
