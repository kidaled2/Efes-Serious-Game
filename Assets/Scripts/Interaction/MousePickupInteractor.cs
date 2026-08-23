using System;
using UnityEngine;

public class MousePickupInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private StatueInfoPanel infoPanel;
    [SerializeField] private DigToolAnimator digToolAnimator;

    [Header("Interaction")]
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableLayers = ~0;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private KeyCode rotateHeldObjectKey = KeyCode.R;
    [SerializeField] private int dropMouseButton = 0;

    [Header("Crosshair")]
    [SerializeField] private bool showCrosshair = true;
    [SerializeField] private Color crosshairColor = Color.white;

    [Header("Grab Prompt")]
    [SerializeField] private bool showGrabPrompt = true;
    [SerializeField] private string grabPromptText = "E to grab";
    [SerializeField] private string digPromptText = "E to dig";
    [SerializeField] private Color grabPromptColor = Color.white;
    [SerializeField] private int grabPromptFontSize = 18;
    [SerializeField] private float grabPromptOffsetY = 28f;

    private MousePickupObject heldObject;
    private MousePickupObject currentPickupTarget;
    private ArchaeologyDigSite currentDigTarget;
    private GUIStyle crosshairStyle;
    private GUIStyle grabPromptStyle;

    public MousePickupObject HeldObject => heldObject;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (digToolAnimator == null)
        {
            digToolAnimator = GetComponent<DigToolAnimator>();
        }

        if (digToolAnimator == null)
        {
            digToolAnimator = gameObject.AddComponent<DigToolAnimator>();
        }
    }

    private void Update()
    {
        if (heldObject == null)
        {
            currentDigTarget = FindDigTarget();
            currentPickupTarget = currentDigTarget == null ? FindPickupTarget() : null;

            if (Input.GetKeyDown(interactKey))
            {
                if (TryDig())
                {
                    return;
                }

                TryPickup();
            }

            return;
        }

        currentDigTarget = null;
        currentPickupTarget = null;

        if (Input.GetKeyDown(rotateHeldObjectKey))
        {
            heldObject.RequestHeldYawStep();
        }

        heldObject.TickHold(holdPoint, Time.deltaTime);

        if (Input.GetKeyDown(interactKey) || Input.GetMouseButtonDown(dropMouseButton))
        {
            DropOrSnapHeldObject();
        }
    }

    private bool TryDig()
    {
        ArchaeologyDigSite digSite = currentDigTarget != null ? currentDigTarget : FindDigTarget();
        if (digSite == null || (digToolAnimator != null && digToolAnimator.IsSwinging))
        {
            return false;
        }

        if (digToolAnimator == null)
        {
            return CompleteDig(digSite);
        }

        ArchaeologyDigSite capturedDigSite = digSite;
        if (!digToolAnimator.PlaySwing(() => CompleteDig(capturedDigSite)))
        {
            return false;
        }

        currentPickupTarget = null;
        return true;
    }

    private bool CompleteDig(ArchaeologyDigSite digSite)
    {
        if (digSite == null || !digSite.DigOnce())
        {
            return false;
        }

        currentDigTarget = digSite.CanDig ? digSite : null;
        currentPickupTarget = null;
        return true;
    }

    private void TryPickup()
    {
        MousePickupObject pickupObject = currentPickupTarget != null ? currentPickupTarget : FindPickupTarget();
        if (pickupObject == null || !pickupObject.BeginHold())
        {
            return;
        }

        heldObject = pickupObject;
        currentPickupTarget = null;
        infoPanel?.Show(heldObject);
    }

    private MousePickupObject FindPickupTarget()
    {
        if (playerCamera == null || holdPoint == null)
        {
            return null;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance, interactableLayers, QueryTriggerInteraction.Ignore);

        Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

        for (int i = 0; i < hits.Length; i++)
        {
            MousePickupObject pickupObject = hits[i].collider.GetComponentInParent<MousePickupObject>();

            if (pickupObject == null || !pickupObject.CanBePickedUp)
            {
                continue;
            }

            return pickupObject;
        }

        return null;
    }

    private ArchaeologyDigSite FindDigTarget()
    {
        if (playerCamera == null)
        {
            return null;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance, interactableLayers, QueryTriggerInteraction.Ignore);

        Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

        for (int i = 0; i < hits.Length; i++)
        {
            ArchaeologyDigSite digSite = hits[i].collider.GetComponentInParent<ArchaeologyDigSite>();

            if (digSite == null || !digSite.CanDigFromCollider(hits[i].collider))
            {
                continue;
            }

            return digSite;
        }

        return null;
    }

    private void DropOrSnapHeldObject()
    {
        infoPanel?.Hide();

        MouseSnapZone snapZone = MouseSnapZone.FindBestZoneFor(heldObject);

        if (snapZone != null && snapZone.TrySnap(heldObject))
        {
            heldObject = null;
            return;
        }

        heldObject.Drop();
        heldObject = null;
    }

    private void OnGUI()
    {
        if (!showCrosshair && !showGrabPrompt)
        {
            return;
        }

        if (showCrosshair && crosshairStyle == null)
        {
            crosshairStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };
        }

        Color previousColor = GUI.color;

        float size = 32f;
        Rect rect = new Rect((Screen.width - size) * 0.5f, (Screen.height - size) * 0.5f, size, size);

        if (showCrosshair)
        {
            GUI.color = crosshairColor;
            GUI.Label(rect, "+", crosshairStyle);
        }

        bool hasPromptTarget = heldObject == null && (currentDigTarget != null || currentPickupTarget != null);

        if (showGrabPrompt && hasPromptTarget)
        {
            if (grabPromptStyle == null || grabPromptStyle.fontSize != grabPromptFontSize)
            {
                grabPromptStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = grabPromptFontSize,
                    fontStyle = FontStyle.Bold
                };
            }

            string promptText = currentDigTarget != null
                ? (!string.IsNullOrWhiteSpace(currentDigTarget.PromptText) ? currentDigTarget.PromptText : digPromptText)
                : grabPromptText;

            GUI.color = grabPromptColor;
            Rect promptRect = new Rect(0f, rect.yMax + grabPromptOffsetY, Screen.width, 32f);
            GUI.Label(promptRect, promptText, grabPromptStyle);
        }

        GUI.color = previousColor;
    }
}
