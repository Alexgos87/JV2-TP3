using System;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AppController : MonoBehaviour
{
    private static AppController _instance;
    public static AppController Instance => _instance;
    public bool twoPlayers;
    public int actualLevel = 0;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }


    private void Start()
    {
        if (!SceneManager.GetSceneByName("intro").isLoaded)
            loadNextLevel();
    }

    private void LoadMainMenu()
    {
        SceneManager.LoadSceneAsync("intro", LoadSceneMode.Single);
    }

    public void loadTheChoice()
    {
      Load("TheChoice");
    }

    public void loadNextLevel()
    {
        actualLevel++;
        if (actualLevel > 5)
        {
            Load("Credit");
            actualLevel = 0;
        }
            
        Load("MapSceneCotiere");
    }

    public void Load(string sceneName)
    {
        if (_instance != null && _instance != this)
        {
            _instance.Load(sceneName);
            return;
        }


        IEnumerator Routine(string sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

        }

        StartCoroutine(Routine(sceneName));
    }



    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}