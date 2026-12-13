using System;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour
{
	[SerializeField] private Image fillImage;
	private void Awake()
	{
		if (fillImage != null) SetProgress(0f);
	}
	public float GetProgress()
	{
		if (fillImage == null) return -1f;
		return fillImage.fillAmount;
	}
	public void SetProgress(float val)
	{
		if (fillImage == null) return;
		fillImage.fillAmount = Mathf.Clamp01(val);
	}
	public void UpdateProgress(float val) 
	{
		if (fillImage == null) return;
		fillImage.fillAmount = Mathf.Clamp01(GetProgress() + val);
	}
}
