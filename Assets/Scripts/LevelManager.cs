using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private ProgressBar pb;
	public float pb_increment {get; set;} = 0.0001f;
	private void Awake()
	{
		pb.SetProgress(0);
	}
	private void FixedUpdate()
	{
		if (pb != null)
		{
			pb.UpdateProgress(pb_increment);
			if (pb.GetProgress() >= 1)
			{
				SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
			}
		}
	}
	// if multi true, val is a factor to multiply by,
	// else just substitute val
	public void UpdateIncrement(float val, bool multi = true)
	{
		pb_increment = multi ? val * pb_increment : val;
	}
}
