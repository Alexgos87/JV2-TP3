using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private InputActionReference pauseAction;

    private InputAction pauseInput;
    private int lastPauseFrame = -1;

    public bool isPaused => Time.timeScale == 0;

    private void OnEnable()
    {
        pauseInput = pauseAction != null ? pauseAction.action : null;
        if (pauseInput != null)
        {
            pauseInput.performed += OnPausePerformed;
            pauseInput.Enable();
        }
    }

    private void OnDisable()
    {
        if (pauseInput != null)
        {
            pauseInput.performed -= OnPausePerformed;
            pauseInput.Disable();
            pauseInput = null;
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null
            && (keyboard.escapeKey.wasPressedThisFrame || keyboard.pKey.wasPressedThisFrame))
        {
            TogglePause();
        }
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    private void TogglePause()
    {
        if (lastPauseFrame == Time.frameCount) return;
        lastPauseFrame = Time.frameCount;

        if (isPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        SetPaused(true);
    }

    public void Resume()
    {
        SetPaused(false);
    }

    private void SetPaused(bool paused)
    {
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(paused);
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;

        AppController.Instance.LoadMainMenu();
    }

    private void WirePauseButtons()
    {
        if (pauseCanvas == null) return;

        foreach (Button button in pauseCanvas.GetComponentsInChildren<Button>(true))
        {
            switch (button.name)
            {
                case "ContinueButton":
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(Resume);
                    break;
                case "ExitButton":
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(MainMenu);
                    break;

            }
        }
    }

    private void Awake()
    {
        if (pauseCanvas == null)
        {
            Debug.LogError("PauseController : le champ pauseCanvas n'est pas assigné.", this);
        }

        if (pauseAction == null || pauseAction.action == null)
        {
            Debug.LogError("PauseController : le champ pauseAction n'est pas assigné.", this);
        }

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(false);
        }

        WirePauseButtons();
    }
}
