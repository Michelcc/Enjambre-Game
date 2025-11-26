using UnityEngine;

public class ObjectiveTrigger : MonoBehaviour
{
    public string nextScene;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (!string.IsNullOrEmpty(nextScene)) GameManagerEnjambre.Instance.Load(nextScene);
        }
    }
}

