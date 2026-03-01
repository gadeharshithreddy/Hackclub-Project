using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance;
    [SerializeField] private int empathyPoints = 0;
    

    void Awake()
    {
        // If another instance exists, destroy this one
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Optional: persist between scenes
        DontDestroyOnLoad(gameObject);
    }

    // Load scene by name
    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadSceneMain()
    {
        SceneManager.LoadScene("Level 1");
    }

    // Load next scene in build index
    public void LoadNextScene()
    {
        Invoke("NextScene", 1f);
        print(empathyPoints);
    }

    public void NextScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex + 1);
    }

    // Reload current scene
    public void ReloadScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    // Quit game
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }

    public void AddEmpathy()
    {
        empathyPoints++;
        print(empathyPoints);
    }

    public void RemoveEmpathy()
    {
        empathyPoints--;
        print(empathyPoints);
    }

    public void pickScene(int button_picked)
    {
        if (button_picked == 2)
        {
            if (empathyPoints == 2)
            {
                LoadScene("HappyEnding");
            } else
            {
                LoadScene("SadEnding");
            }
        } else if (button_picked == 1)
        {
            if (empathyPoints == 2)
            {
                LoadScene("OkayEnding");
            } else
            {
                LoadScene("SadEnding");
            }
        }
    }

    // Public API for empathy points
    // public int EmpathyPoints
    // {
    //     get => empathyPoints;
    //     set
    //     {
    //         empathyPoints = value;
    //         PlayerPrefs.SetInt(EmpathyKey, empathyPoints);
    //         PlayerPrefs.Save();
    //     }
    // }

    // public void AddEmpathy()
    // {
    //     EmpathyPoints ++;
    // }

    // public void SetEmpathy(int amount)
    // {
    //     EmpathyPoints = amount;
    // }

    // public void ResetEmpathy()
    // {
    //     empathyPoints = 0;
    //     PlayerPrefs.SetInt(EmpathyKey, empathyPoints);
    //     PlayerPrefs.Save();
    // }

    // void OnApplicationQuit()
    // {
    //     PlayerPrefs.SetInt(EmpathyKey, empathyPoints);
    //     PlayerPrefs.Save();
    // }

    // void OnApplicationPause(bool pauseStatus)
    // {
    //     if (pauseStatus)
    //     {
    //         PlayerPrefs.SetInt(EmpathyKey, empathyPoints);
    //         PlayerPrefs.Save();
    //     }
    // }
}
