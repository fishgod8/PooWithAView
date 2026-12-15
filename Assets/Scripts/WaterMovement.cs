using Unity.VisualScripting;
using UnityEngine;

public class WaterMovement : MonoBehaviour
{
	[SerializeField] private PlayerMovement pm;
	private float old_move_val;
	private float old_jump_val;
	public bool inWater {get; set;} = false;
	private void Awake()
	{
		if (pm != null)
		{
			old_move_val = pm.moveSpeed;
			old_jump_val = pm.jumpForce;
		}
		
	} 
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.CompareTag("Player"))
		{
			inWater = true;
			if (pm != null)
			{
				pm.moveSpeed = 2f;
				pm.jumpForce = 4f;
			}
		}
	}
	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.CompareTag("Player"))
		{
			inWater = false;
			if (pm != null)
			{
				pm.moveSpeed = old_move_val;
				pm.jumpForce = old_jump_val;
			}
		}
	}
}
