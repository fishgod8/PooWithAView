using System;
using Unity.VisualScripting;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private ProgressBar pb;
	[SerializeField] private float pb_increment = 0.0001f;
	private void Awake()
	{
		
	}
	private void FixedUpdate()
	{
		if (pb != null)
		{
			pb.UpdateProgress(pb_increment);
		}
	}
	// if multi true, val is a factor to multiply by,
	// else just substitute val
	public void UpdateIncrement(float val, bool multi = true)
	{
		pb_increment = multi ? val * GetIncrement() : val;
	}
	public float GetIncrement()
	{
		return pb_increment;
	}
}
