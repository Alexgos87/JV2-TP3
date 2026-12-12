using UnityEngine;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private InputActionReference pauseAction;
    
    public bool isPaused => Time.timeScale == 0;

    private void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.Disable();
        }
    }

    public void Update()
    {
        if (pauseAction != null && pauseAction.action.triggered)
        {
            if (isPaused) Resume();
            else Pause();
        }
        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(isPaused);
        }
    }

    public void Pause()
    {
        Time.timeScale = 0;
        AudioListener.pause = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Resume()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
    
    public void MainMenu()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;

        AppController.Instance.LoadMainMenu();
    }

    private void Awake()
    {
        if (pauseCanvas == null)
        {
            Debug.LogError("PauseController : le champ pauseCanvas n'est pas assigné.", this);
        }

        if (pauseAction == null)
        {
            Debug.LogError("PauseController : le champ pauseAction n'est pas assignï¿½.", this);
        }
    }
}
