using UnityEngine;
using UnityEngine.UI;

public class SoundEffectScript : MonoBehaviour
{
	public AudioSource audioSource;
    public AudioClip clickSound;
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

    public void PlayFartSound()
    {
        if (audioSource != null && clickSound != null)
        {
			int startTime = Random.Range(0, 10);
			audioSource.time = (float)startTime;
            audioSource.Play();
			audioSource.SetScheduledEndTime(AudioSettings.dspTime + duration);
        }
    }
}
