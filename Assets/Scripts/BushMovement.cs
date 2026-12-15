using Unity.VisualScripting;
using UnityEngine;

public class BushMovement : MonoBehaviour
{
    [SerializeField] private PlayerMovement pm;
	[SerializeField] private SoundEffectScript se;
	[SerializeField] private AudioSource aud;
	[SerializeField] private AudioClip clip;
	private float old_move_val;
	private void Awake()
	{
		if (pm != null)
		{
			old_move_val = pm.moveSpeed;
		}
		
	} 
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.CompareTag("Player"))
		{
			se.PlaySound(aud, clip);
			if (pm != null)
			{
				pm.moveSpeed = pm.moveSpeed == 2f ? pm.moveSpeed / 2f : 2f;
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
			}
		}
	}
}
