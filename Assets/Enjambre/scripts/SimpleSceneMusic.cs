using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class SimpleSceneMusic : MonoBehaviour
{
    public float fadeInTime = 0.5f;
    public float fadeOutTime = 0.5f;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (audioSource.clip != null)
        {
            audioSource.volume = 0f;
            audioSource.Play();
            StartCoroutine(FadeTo(1f, fadeInTime));
        }
    }

    // Llamar para detener con fade y destruir
    public void StopAndDestroy()
    {
        StartCoroutine(FadeAndDestroy(fadeOutTime));
    }

    private IEnumerator FadeTo(float target, float time)
    {
        float start = audioSource.volume;
        float t = 0f;
        while (t < time)
        {
            t += Time.unscaledDeltaTime;
            audioSource.volume = Mathf.Lerp(start, target, t / time);
            yield return null;
        }
        audioSource.volume = target;
    }

    private IEnumerator FadeAndDestroy(float time)
    {
        yield return FadeTo(0f, time);
        audioSource.Stop();
        Destroy(gameObject);
    }
}

