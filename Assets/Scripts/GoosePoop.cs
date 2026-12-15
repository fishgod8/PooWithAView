using Unity.VisualScripting;
using UnityEngine;

public class GoosePoop : MonoBehaviour
{
	[SerializeField] private SoundEffectScript se;
	[SerializeField] private AudioSource aud;
	[SerializeField] private AudioClip clip;
	void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.gameObject.TryGetComponent<PlayerMovement>(out PlayerMovement pm))
		{
			pm.SlowMovement();
			se.PlaySound(aud, clip);
			Destroy(gameObject);
		}
	}
}
