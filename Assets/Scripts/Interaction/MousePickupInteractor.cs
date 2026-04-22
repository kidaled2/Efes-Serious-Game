using UnityEngine;

public class MousePickupInteractor : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform holdPoint;

    [Header("Interaction")]
    [SerializeField] private float interactDistance = 3f;
    [SerializeField] private LayerMask interactableLayers = ~0;
    [SerializeField] private KeyCode interactKey = KeyCode.E;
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

        if (!Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayers, QueryTriggerInteraction.Ignore))
        {
            return;
        }

        MousePickupObject pickupObject = hit.collider.GetComponentInParent<MousePickupObject>();

        if (pickupObject == null || !pickupObject.BeginHold())
        {
            return;
        }

        heldObject = pickupObject;
    }

    private void DropOrSnapHeldObject()
    {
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
