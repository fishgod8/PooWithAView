using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private InputSystem_Actions controls;
	private Rigidbody2D rb;
	private InputAction moveAction;
	private Vector2 moveInput;
	private float jumpForce = 6f;
	private float moveSpeed = 6f;
	private void Awake()
	{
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
	private void OnJump(InputAction.CallbackContext context)
	{
		Debug.Log("I jumped!");
	}
	private void FixedUpdate()
	{
		rb.linearVelocity = moveInput * moveSpeed;
	}
}
