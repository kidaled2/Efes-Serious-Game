using System;
using UnityEngine;

public class MousePickupInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private StatueInfoPanel infoPanel;

    [Header("Interaction")]
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableLayers = ~0;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private KeyCode rotateHeldObjectKey = KeyCode.R;
    [SerializeField] private int dropMouseButton = 0;

    [Header("Crosshair")]
    [SerializeField] private bool showCrosshair = true;
    [SerializeField] private Color crosshairColor = Color.white;

    private MousePickupObject heldObject;
    private GUIStyle crosshairStyle;

    public MousePickupObject HeldObject => heldObject;

    private void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }
    }

    private void Update()
    {
        if (heldObject == null)
        {
            if (Input.GetKeyDown(interactKey))
            {
                TryPickup();
            }

            return;
        }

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

    private void TryPickup()
    {
        if (playerCamera == null || holdPoint == null)
        {
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        RaycastHit[] hits = Physics.RaycastAll(ray, interactDistance, interactableLayers, QueryTriggerInteraction.Ignore);

        if (hits.Length == 0)
        {
            return;
        }

        Array.Sort(hits, (left, right) => left.distance.CompareTo(right.distance));

        for (int i = 0; i < hits.Length; i++)
        {
            MousePickupObject pickupObject = hits[i].collider.GetComponentInParent<MousePickupObject>();

            if (pickupObject == null || !pickupObject.BeginHold())
            {
                continue;
            }

            heldObject = pickupObject;
            infoPanel?.Show(heldObject);
            return;
        }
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
        if (!showCrosshair)
        {
            return;
        }

        if (crosshairStyle == null)
        {
            crosshairStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };
        }

        Color previousColor = GUI.color;
        GUI.color = crosshairColor;

        float size = 32f;
        Rect rect = new Rect((Screen.width - size) * 0.5f, (Screen.height - size) * 0.5f, size, size);
        GUI.Label(rect, "+", crosshairStyle);

        GUI.color = previousColor;
    }
}
