using UnityEngine;
using TMPro;

public class UIManagerEnjambre : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI hpText;
    public GameObject gameOverPanel;
    public GameObject winPanel;

    void Start()
    {
        UpdateScore(GameManagerEnjambre.Instance != null ? GameManagerEnjambre.Instance.score : 0);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (winPanel) winPanel.SetActive(false);
    }

    public void UpdateScore(int s)
    {
        if (scoreText) scoreText.text = $"Score: {s}";
    }

    public void UpdateHP(int hp)
    {
        if (hpText) hpText.text = $"HP: {hp}";
    }

    public void ShowGameOver()
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
    }

    public void ShowWin()
    {
        if (winPanel) winPanel.SetActive(true);
    }
}

