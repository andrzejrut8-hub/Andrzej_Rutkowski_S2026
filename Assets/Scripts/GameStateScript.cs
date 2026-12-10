using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStateScript : MonoBehaviour
{
    public static GameStateScript Instance;
    public List<string> scenes = new List<string>();
    public string currentScene;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        if (currentScene.Length<=0) {
            currentScene = SceneManager.GetActiveScene().name;
        }
    }
    public void Loadscene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
