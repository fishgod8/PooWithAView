using Unity.VisualScripting;
using UnityEngine;

public class BushMovement : MonoBehaviour
{
    [SerializeField] private PlayerMovement pm;
	[SerializeField] private SoundEffectScript se;
	[SerializeField] private AudioSource aud;
	[SerializeField] private AudioClip clip;
	private float old_move_val;
	private float old_jump_val;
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
			se.PlaySound(aud, clip);
			if (pm != null)
			{
				pm.moveSpeed = 4f;
				pm.jumpForce = 4f;
			}
		}
	}
	private void OnTriggerExit2D(Collider2D collision)
	{
		if (collision.gameObject.CompareTag("Player"))
		{
			if (pm != null)
			{
				pm.moveSpeed = old_move_val;
				pm.jumpForce = old_jump_val;
			}
		}
	}
}
