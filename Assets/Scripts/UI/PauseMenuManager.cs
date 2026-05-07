using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class PauseMenuManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private KeyboardMouseFirstPersonController playerController;
    [SerializeField] private MousePickupInteractor pickupInteractor;
    [SerializeField] private WorldEndGameButton endGameButton;
    [SerializeField] private AssessmentQuizManager assessmentQuizManager;

    [Header("Scene")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    private bool isPaused;
    private bool previousPlayerControllerEnabled;
    private bool previousPickupInteractorEnabled;
    private bool previousEndGameButtonEnabled;

    public bool IsPaused => isPaused;

    private void Awake()
    {
        ResolveReferences();

        if (menuRoot != null)
        {
            menuRoot.SetActive(false);
        }
    }

    private void Update()
    {
        if (!Input.GetKeyDown(pauseKey))
        {
            return;
        }

        if (assessmentQuizManager != null && assessmentQuizManager.IsQuizOpen)
        {
            return;
        }

        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (isPaused)
        {
            return;
        }

        ResolveReferences();
        StoreInputStates();
        SetGameInputEnabled(false);

        isPaused = true;
        Time.timeScale = 0f;

        if (menuRoot != null)
        {
            menuRoot.SetActive(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        if (!isPaused)
        {
            return;
        }

        isPaused = false;
        Time.timeScale = 1f;

        if (menuRoot != null)
        {
            menuRoot.SetActive(false);
        }

        RestoreInputStates();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReturnToMainMenu()
    {
        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }

    private void OnDisable()
    {
        if (!isPaused)
        {
            return;
        }

        isPaused = false;
        Time.timeScale = 1f;
    }

    private void ResolveReferences()
    {
        if (playerController == null)
        {
            playerController = FindObjectOfType<KeyboardMouseFirstPersonController>(true);
        }

        if (pickupInteractor == null)
        {
            pickupInteractor = FindObjectOfType<MousePickupInteractor>(true);
        }

        if (endGameButton == null)
        {
            endGameButton = FindObjectOfType<WorldEndGameButton>(true);
        }

        if (assessmentQuizManager == null)
        {
            assessmentQuizManager = FindObjectOfType<AssessmentQuizManager>(true);
        }
    }

    private void StoreInputStates()
    {
        previousPlayerControllerEnabled = playerController != null && playerController.enabled;
        previousPickupInteractorEnabled = pickupInteractor != null && pickupInteractor.enabled;
        previousEndGameButtonEnabled = endGameButton != null && endGameButton.enabled;
    }

    private void SetGameInputEnabled(bool enabled)
    {
        if (playerController != null)
        {
            playerController.enabled = enabled;
        }

        if (pickupInteractor != null)
        {
            pickupInteractor.enabled = enabled;
        }

        if (endGameButton != null)
        {
            endGameButton.enabled = enabled;
        }
    }

    private void RestoreInputStates()
    {
        if (playerController != null)
        {
            playerController.enabled = previousPlayerControllerEnabled;
        }

        if (pickupInteractor != null)
        {
            pickupInteractor.enabled = previousPickupInteractorEnabled;
        }

        if (endGameButton != null)
        {
            endGameButton.enabled = previousEndGameButtonEnabled;
        }
    }
}
