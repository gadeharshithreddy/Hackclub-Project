using UnityEngine;
using UnityEngine.SceneManagement;

public class CollectFile : MonoBehaviour
{
    GameSceneManager myGameSceneManager;

    void Start()
    {
        myGameSceneManager = FindFirstObjectByType<GameSceneManager>().GetComponent<GameSceneManager>();;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            myGameSceneManager.AddEmpathy();
            Destroy(gameObject);
        }
    }
}
