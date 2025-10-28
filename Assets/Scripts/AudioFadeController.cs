using UnityEngine;
using System.Collections;

public class AudioFadeController : MonoBehaviour
{
    public AudioSource audioSource;
    public float fadeDuration = 1.0f; // Длительность затухания в секундах

    public void PauseWithFade()
    {
        StartCoroutine(FadeOutAndPause());
    }
    public void StopFade()
    {
        StopAllCoroutines();
        audioSource.volume = 1; 
    }
    private IEnumerator FadeOutAndPause()
    {
        float startVolume = audioSource.volume;

        while (audioSource.volume > 0)
        {
            audioSource.volume -= startVolume * Time.unscaledDeltaTime / fadeDuration;
            yield return null;
        }

        audioSource.Pause();
        audioSource.volume = startVolume; // Восстановление громкости для последующего воспроизведения
    }
}
