using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public GameObject victoryPanel;
    public string nextScene;

    private bool enemiesStarted = false;
    private bool victoryShown = false;

    void Start()
    {
        Time.timeScale = 1f; // ← Garantiza que la escena empieza normal

        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    void Update()
    {
        if (victoryShown) return; // ← evita repetir

        Enemy[] enemies = FindObjectsOfType<Enemy>();

        // Esperar hasta que realmente aparezcan enemigos
        if (!enemiesStarted)
        {
            if (enemies.Length > 0)
                enemiesStarted = true;

            return;
        }

        // Si ya hubo enemigos y ahora quedan 0 → victoria
        if (enemiesStarted && enemies.Length == 0)
        {
            ShowVictory();
        }
    }

    void ShowVictory()
    {
        victoryShown = true;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Time.timeScale = 0f; // Pausa el juego
    }


    // ---------- BOTÓN: RETRY ----------
    public void RetryLevel()
    {
        StartCoroutine(ReloadCurrentScene());
    }

    private IEnumerator ReloadCurrentScene()
    {
        Time.timeScale = 1f;
        yield return null; // ← esperar 1 frame
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


    // ---------- BOTÓN: NEXT LEVEL ----------
    public void NextLevel()
    {
        StartCoroutine(LoadNextLevel());
    }

    private IEnumerator LoadNextLevel()
    {
        Time.timeScale = 1f;
        yield return null;
        SceneManager.LoadScene(nextScene);
    }
}
