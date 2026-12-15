using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RealBathroom : MonoBehaviour
{

	private void OnTriggerEnter2D(Collider2D collision)
	{
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 2);
	}
}
