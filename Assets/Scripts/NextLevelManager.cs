using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevelManager : MonoBehaviour
{
    [SerializeField] private string nextSceneName;
    SceneManager mySceneManager;

    bool alreadyCalled = false;

    void Start()
    {
        mySceneManager = FindFirstObjectByType<GameSceneManager>().GetComponent<SceneManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !alreadyCalled)
        {
            GameSceneManager.Instance.LoadNextScene();
            alreadyCalled = true;
        }
    }
}