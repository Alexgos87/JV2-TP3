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

    [SerializeField] private string[] levels = { "MapSceneCotiere" };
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
        {
            LoadMainMenu();
        }
    }

    public void LoadMainMenu()
    {
        actualLevel = 0;
        Load("intro");
    }

    public void LoadCreditScene()
    {
        Load("Credits");
    }

    public void loadTheChoice()
    {
        Load("TheChoice");
    }

    public void loadNextLevel()
    {
        if (actualLevel >= levels.Length)
        {
            actualLevel = 0;
            Load("Classement");
            return;
        }

        Load(levels[actualLevel]);
        actualLevel++;
    }

    public void Load(string sceneName)
    {
        if (_instance != null && _instance != this)
        {
            _instance.Load(sceneName);
            return;
        }

        if (sceneName == "intro" || sceneName == "Credits" || sceneName == "Classement")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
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

    public void RestartGame()
    {
        actualLevel = 0;
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Load("TheChoice");
    }
}