using UnityEngine;
using UnityEngine.UI;

public class SoundEffectScript : MonoBehaviour
{
	public AudioSource fartAudioSource;
    public AudioClip fartClickSound;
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

    private void PlaySound(AudioSource source, AudioClip clip)
    {
        if (source != null && clip != null)
        {
			int startTime = Random.Range(0, 10);
			source.time = (float)startTime;
            source.Play();
			source.SetScheduledEndTime(AudioSettings.dspTime + duration);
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
