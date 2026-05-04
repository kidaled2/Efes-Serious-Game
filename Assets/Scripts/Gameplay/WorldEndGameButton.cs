using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public class WorldEndGameButton : MonoBehaviour
{
    public event Action Pressed;

    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Collider interactionCollider;
    [SerializeField] private MousePickupInteractor pickupInteractor;
    [SerializeField] private AssessmentQuizManager assessmentQuizManager;

    [Header("Interaction")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private float interactDistance = 3.25f;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private LayerMask interactableLayers = ~0;
    [SerializeField] private bool ignoreWhileHoldingPickup = true;

    [Header("Prompt")]
    [SerializeField] private string promptText = "E - Ana Menüye Dön";
    [SerializeField] private Color promptColor = Color.white;
    [SerializeField] private int promptFontSize = 18;
    [SerializeField] private float promptOffsetY = 28f;

    private bool isTargeted;
    private GUIStyle promptStyle;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (interactionCollider == null)
        {
            interactionCollider = GetComponentInChildren<Collider>(true);
        }

        if (pickupInteractor == null)
        {
            pickupInteractor = FindObjectOfType<MousePickupInteractor>();
        }

        if (assessmentQuizManager == null)
        {
            assessmentQuizManager = FindObjectOfType<AssessmentQuizManager>();
        }
    }

    private void Update()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        if (pickupInteractor == null)
        {
            pickupInteractor = FindObjectOfType<MousePickupInteractor>();
        }

        if (assessmentQuizManager == null)
        {
            assessmentQuizManager = FindObjectOfType<AssessmentQuizManager>();
        }

        isTargeted = IsTargetedByPlayer();

        if (isTargeted && Input.GetKeyDown(interactKey))
        {
            ShowPostTest();
        }
    }

    private bool IsTargetedByPlayer()
    {
        if (playerCamera == null || interactionCollider == null)
        {
            return false;
        }

        if (ignoreWhileHoldingPickup && pickupInteractor != null && pickupInteractor.HeldObject != null)
        {
            return false;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit[] hits = Physics.RaycastAll(
            ray,
            Mathf.Max(0f, interactDistance),
            interactableLayers,
            QueryTriggerInteraction.Collide);

        Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

        for (int i = 0; i < hits.Length; i++)
        {
            Collider hitCollider = hits[i].collider;

            if (hitCollider == null)
            {
                continue;
            }

            if (hitCollider == interactionCollider || hitCollider.transform.IsChildOf(interactionCollider.transform))
            {
                return true;
            }
        }

        return false;
    }

    private void ShowPostTest()
    {
        Pressed?.Invoke();

        if (assessmentQuizManager != null)
        {
            assessmentQuizManager.ShowPostTest();
            return;
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
    }

    private void OnGUI()
    {
        if (!isTargeted || string.IsNullOrWhiteSpace(promptText))
        {
            return;
        }

        if (promptStyle == null || promptStyle.fontSize != promptFontSize)
        {
            promptStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = promptFontSize,
                fontStyle = FontStyle.Bold
            };
        }

        Color previousColor = GUI.color;
        GUI.color = promptColor;

        float centerY = (Screen.height + 32f) * 0.5f + promptOffsetY;
        Rect promptRect = new Rect(0f, centerY, Screen.width, 32f);
        GUI.Label(promptRect, promptText, promptStyle);

        GUI.color = previousColor;
    }
}
