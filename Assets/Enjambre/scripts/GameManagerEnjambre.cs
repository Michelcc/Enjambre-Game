using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerEnjambre : MonoBehaviour
{
    public static GameManagerEnjambre Instance;

    public int score = 0;
    public string finalChoice = "";
    public bool isGameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    public void SetFinalChoice(string choice)
    {
        finalChoice = choice;
    }

    public void Load(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 🔥 LLAMA A TU ESCENA DE GAME OVER
    public void LoadGameOver()
    {
        SceneManager.LoadScene("GameOverScene"); // asegúrate del nombre exacto
    }
}
