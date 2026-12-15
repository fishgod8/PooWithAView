using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScript : MonoBehaviour
{
    public void Retry()
	{
		SceneManager.LoadScene(1);
	}
	public void BackToMainMenu()
	{
		SceneManager.LoadScene(0);
	}
}
