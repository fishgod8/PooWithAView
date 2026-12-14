using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class RealBathroom : MonoBehaviour
{
	[SerializeField] private TextMeshPro text;
   private void Awake()
	{
		if (text != null) text.enabled = false;
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (text != null) text.enabled = true;
	}
}
