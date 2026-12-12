using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pauseCanvas;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private InputActionReference pauseAction;
    [SerializeField] private string mainMenuSceneName = "intro";
    [SerializeField] private bool forceOverlayCanvas = true;

    private int lastToggleFrame = -1;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (pauseCanvas == null)
        {
            Debug.LogError("PauseController : pauseCanvas n'est pas assigné.", this);
            return;
        }

        if (pauseCanvas == gameObject)
        {
            Debug.LogError("PauseController : le script ne doit pas être sur le PauseCanvas lui-même !", this);
        }

        SetupCanvas();
        WireButtons();
        EnsureEventSystem();
    }

    private void Start()
    {
        SetPaused(false);
    }

    private void OnEnable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.performed += OnPausePerformed;
            pauseAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.performed -= OnPausePerformed;
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    private void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame))
        {
            Toggle();
        }
    }

    private void OnPausePerformed(InputAction.CallbackContext ctx) => Toggle();

    private void Toggle()
    {
        if (lastToggleFrame == Time.frameCount) return;
        lastToggleFrame = Time.frameCount;

        SetPaused(!IsPaused);
    }

    public void Pause() => SetPaused(true);
    public void Resume() => SetPaused(false);

    private void SetPaused(bool paused)
    {
        IsPaused = paused;

        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;

        Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = paused;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(paused);
        }
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (AppController.Instance != null)
        {
            AppController.Instance.LoadMainMenu();
        }
        else
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    private void SetupCanvas()
    {
        Canvas canvas = pauseCanvas.GetComponent<Canvas>();
        if (canvas == null) return;

        if (forceOverlayCanvas)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            pauseCanvas.transform.localScale = Vector3.one;
        }

        if (pauseCanvas.GetComponent<GraphicRaycaster>() == null)
        {
            pauseCanvas.AddComponent<GraphicRaycaster>();
        }

        CanvasGroup group = pauseCanvas.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 1f;
            group.interactable = true;
            group.blocksRaycasts = true;
        }
    }

    private void WireButtons()
    {
        if (continueButton == null || exitButton == null)
        {
            foreach (Button b in pauseCanvas.GetComponentsInChildren<Button>(true))
            {
                string n = b.name.ToLowerInvariant();
                if (continueButton == null && (n.Contains("continu") || n.Contains("resume")))
                    continueButton = b;
                else if (exitButton == null && (n.Contains("exit") || n.Contains("quit")))
                    exitButton = b;
            }
        }

        if (continueButton != null)
        {
            continueButton.onClick.RemoveListener(Resume);
            continueButton.onClick.AddListener(Resume);
        }
        else Debug.LogWarning("PauseController : bouton Continuer introuvable.", this);

        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(MainMenu);
            exitButton.onClick.AddListener(MainMenu);
        }
        else Debug.LogWarning("PauseController : bouton Quitter introuvable.", this);
    }

    private void EnsureEventSystem()
    {
        EventSystem es = FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            es = new GameObject("EventSystem", typeof(EventSystem)).GetComponent<EventSystem>();
        }

        if (es.GetComponent<InputSystemUIInputModule>() == null)
        {
            StandaloneInputModule old = es.GetComponent<StandaloneInputModule>();
            if (old != null) Destroy(old);

            es.gameObject.AddComponent<InputSystemUIInputModule>();
        }
    }
}