using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class WaterMovement : MonoBehaviour
{
	[SerializeField] private PlayerMovement pm;
	[SerializeField] private SoundEffectScript se;
	[SerializeField] private AudioSource aud;
	[SerializeField] private AudioClip clip;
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
			se.PlaySound(aud, clip);
			if (pm != null)
			{
				pm.moveSpeed = pm.moveSpeed == 2f ? pm.moveSpeed / 2f : 2f;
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
