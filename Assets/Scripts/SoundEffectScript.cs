using UnityEngine;
using UnityEngine.UI;

public class SoundEffectScript : MonoBehaviour
{
	public AudioSource fartAudioSource;
    public AudioClip fartClickSound;
	[SerializeField] private AudioClip goosePoopStep;
	private float goosePoopStepDuration = 0.5f;
	// [SerializeField] private AudioSource reliefAudioSource;
	// [SerializeField] private AudioClip reliefClip;

	public float duration = 1.0f;

    void Start()
    {
        // Finds all buttons in the scene (including inactive ones)
        Button[] buttons = FindObjectsByType<Button>();

        foreach (Button btn in buttons)
        {
            btn.onClick.AddListener(() => PlayFartSound());
        }
    }

    public void PlaySound(AudioSource source, AudioClip clip)
    {
        if (source != null && clip != null)
        {
			if (clip == fartClickSound)
			{
				int startTime = Random.Range(0, 10);
				source.time = (float)startTime;
			} else if (clip == goosePoopStep)
			{
				source.time = 2;
			}
			source.clip = clip;
			source.Play();
			if (clip == fartClickSound) source.SetScheduledEndTime(AudioSettings.dspTime + duration);
			if (clip == goosePoopStep) source.SetScheduledEndTime(AudioSettings.dspTime + goosePoopStepDuration);
        }
    }
	public void PlayFartSound()
	{
		PlaySound(fartAudioSource, fartClickSound);
	} 
	// public void PlayReliefSound()
	// {
	// 	PlaySound(reliefAudioSource, reliefClip);
	// }
}
