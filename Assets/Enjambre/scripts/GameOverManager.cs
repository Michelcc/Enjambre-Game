using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Botón: Reintentar
    public void Retry()
    {
        // Recarga la escena donde el jugador murió
        SceneManager.LoadScene(PlayerPrefs.GetString("LastLevel"));
    }

    // Botón: Ir al menú
    public void GoToMenu()
    {
        SceneManager.LoadScene("00_Menu");
    }
}
