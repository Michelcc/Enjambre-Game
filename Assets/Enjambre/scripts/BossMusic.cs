using UnityEngine;

public class BossMusic : MonoBehaviour
{
    public AudioClip bossClip; // Música del jefe

    private AudioSource audioSource;

    void Start()
    {
        // Buscar el AudioSource global (music manager)
        audioSource = FindObjectOfType<AudioSource>();

        if (audioSource == null)
        {
            Debug.LogError("No se encontró ningún AudioSource en la escena.");
            return;
        }

        // Cambiar la música al tema del jefe
        if (bossClip != null)
        {
            audioSource.clip = bossClip;
            audioSource.Play();
        }
        else
        {
            Debug.LogWarning("No se asignó bossClip en el inspector.");
        }
    }
}