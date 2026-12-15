using UnityEngine;
using TMPro;

public class FakeBathroom : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;
	private SpriteRenderer spr;
	private void Awake()
	{
		if (text != null) text.enabled = false;
		spr = GetComponent<SpriteRenderer>();
	}
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (text != null)
		{
			text.enabled = true;
		}
		
		if (spr != null) spr.color = Color.red;
	}
}
