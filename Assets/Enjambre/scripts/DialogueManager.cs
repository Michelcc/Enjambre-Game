using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI textUI;
    [TextArea(2, 6)] public string[] lines;
    public float charDelay = 0.02f;
    public string nextSceneName = "";

    int index = 0;

    void Start()
    {
        if (lines != null && lines.Length > 0) StartCoroutine(TypeLine(lines[index]));
    }

    IEnumerator TypeLine(string line)
    {
        textUI.text = "";
        foreach (char c in line)
        {
            textUI.text += c;
            yield return new WaitForSeconds(charDelay);
        }
    }

    public void NextLine()
    {
        index++;
        if (index >= lines.Length)
        {
            if (!string.IsNullOrEmpty(nextSceneName))
                UnityEngine.SceneManagement.SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            StartCoroutine(TypeLine(lines[index]));
        }
    }
}
