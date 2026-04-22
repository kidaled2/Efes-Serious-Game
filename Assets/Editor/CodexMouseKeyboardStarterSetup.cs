using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CodexMouseKeyboardStarterSetup
{
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player.prefab";

    [MenuItem("Tools/Codex/Setup Mouse Keyboard Starter")]
    public static void Setup()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        EnsureFolder("Assets/Materials");
        EnsureFolder("Assets/Prefabs");

        Material groundMaterial = GetOrCreateMaterial("Assets/Materials/MouseKeyboard_Ground.mat", new Color(0.42f, 0.42f, 0.42f));
        Material pickupMaterial = GetOrCreateMaterial("Assets/Materials/MouseKeyboard_PickupBlue.mat", new Color(0.1f, 0.35f, 0.9f));
        Material snapMaterial = GetOrCreateMaterial("Assets/Materials/MouseKeyboard_SnapGreen.mat", new Color(0.1f, 0.85f, 0.25f));

        GameObject ground = FindRootObject("Ground");
        if (ground == null)
        {
            ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
        }

        ground.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        ground.transform.localScale = new Vector3(10f, 1f, 10f);
        AssignMaterial(ground, groundMaterial);

        GameObject player = FindRootObject("Player");
        if (player == null)
        {
            player = new GameObject("Player");
        }

        player.transform.SetPositionAndRotation(new Vector3(0f, 0f, -4f), Quaternion.identity);

        CharacterController characterController = GetOrAddComponent<CharacterController>(player);
        characterController.height = 1.8f;
        characterController.radius = 0.35f;
        characterController.center = new Vector3(0f, 0.9f, 0f);
        characterController.stepOffset = 0.35f;

        Camera playerCamera = ConfigurePlayerCamera(player.transform);
        Transform holdPoint = FindOrCreateChild(playerCamera.transform, "HoldPoint");
        holdPoint.localPosition = new Vector3(0f, -0.15f, 1.6f);
        holdPoint.localRotation = Quaternion.identity;
        holdPoint.localScale = Vector3.one;

        KeyboardMouseFirstPersonController controller = GetOrAddComponent<KeyboardMouseFirstPersonController>(player);
        SetObjectReference(controller, "playerCamera", playerCamera);
        SetFloat(controller, "walkSpeed", 4f);
        SetFloat(controller, "sprintSpeed", 6.5f);
        SetFloat(controller, "jumpHeight", 1.2f);
        SetFloat(controller, "gravity", -20f);
        SetFloat(controller, "mouseSensitivity", 2f);

        MousePickupInteractor interactor = GetOrAddComponent<MousePickupInteractor>(player);
        SetObjectReference(interactor, "playerCamera", playerCamera);
        SetObjectReference(interactor, "holdPoint", holdPoint);
        SetFloat(interactor, "interactDistance", 3.25f);
        SetBool(interactor, "showCrosshair", true);

        GameObject pickupObject = FindRootObject("TestPickupObject");
        if (pickupObject == null)
        {
            pickupObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pickupObject.name = "TestPickupObject";
        }

        pickupObject.transform.SetPositionAndRotation(new Vector3(0f, 0.45f, -1.4f), Quaternion.identity);
        pickupObject.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
        AssignMaterial(pickupObject, pickupMaterial);

        Rigidbody pickupRigidbody = GetOrAddComponent<Rigidbody>(pickupObject);
        pickupRigidbody.mass = 1f;
        pickupRigidbody.useGravity = true;
        pickupRigidbody.isKinematic = false;
        pickupRigidbody.constraints = RigidbodyConstraints.None;

        GetOrAddComponent<BoxCollider>(pickupObject);
        MousePickupObject mousePickupObject = GetOrAddComponent<MousePickupObject>(pickupObject);

        GameObject snapZone = FindRootObject("TestSnapZone");
        if (snapZone == null)
        {
            snapZone = new GameObject("TestSnapZone");
        }

        snapZone.transform.SetPositionAndRotation(new Vector3(1.6f, 0f, -1.4f), Quaternion.identity);

        Transform snapPoint = FindOrCreateChild(snapZone.transform, "SnapPoint");
        snapPoint.localPosition = new Vector3(0f, 0.45f, 0f);
        snapPoint.localRotation = Quaternion.identity;
        snapPoint.localScale = Vector3.one;

        Transform snapVisual = FindOrCreateChild(snapZone.transform, "SnapZoneVisual");
        snapVisual.localPosition = new Vector3(0f, 0.025f, 0f);
        snapVisual.localRotation = Quaternion.identity;
        snapVisual.localScale = new Vector3(1f, 0.05f, 1f);

        MeshFilter visualMeshFilter = GetOrAddComponent<MeshFilter>(snapVisual.gameObject);
        visualMeshFilter.sharedMesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        MeshRenderer visualRenderer = GetOrAddComponent<MeshRenderer>(snapVisual.gameObject);
        visualRenderer.sharedMaterial = snapMaterial;

        BoxCollider snapCollider = GetOrAddComponent<BoxCollider>(snapZone);
        snapCollider.center = new Vector3(0f, 0.45f, 0f);
        snapCollider.size = new Vector3(1.2f, 0.9f, 1.2f);
        snapCollider.isTrigger = true;

        MouseSnapZone mouseSnapZone = GetOrAddComponent<MouseSnapZone>(snapZone);
        SetObjectReference(mouseSnapZone, "acceptedObject", mousePickupObject);
        SetObjectReference(mouseSnapZone, "snapPoint", snapPoint);
        SetFloat(mouseSnapZone, "snapRadius", 1.2f);
        SetBool(mouseSnapZone, "disableCollidersOnSnap", false);
        SetBool(mouseSnapZone, "freezeRigidbodyOnSnap", true);

        PrefabUtility.SaveAsPrefabAsset(player, PlayerPrefabPath);

        EditorUtility.SetDirty(player);
        EditorUtility.SetDirty(pickupObject);
        EditorUtility.SetDirty(snapZone);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("Mouse/keyboard FPS starter setup completed: Player prefab, pickup test object, and snap zone are ready.");
    }

    private static Camera ConfigurePlayerCamera(Transform player)
    {
        Camera selectedCamera = Camera.main;

        if (selectedCamera == null)
        {
            Camera[] cameras = Object.FindObjectsOfType<Camera>(true);
            selectedCamera = cameras.Length > 0 ? cameras[0] : null;
        }

        if (selectedCamera == null)
        {
            GameObject cameraObject = new GameObject("Camera");
            selectedCamera = cameraObject.AddComponent<Camera>();
        }

        selectedCamera.gameObject.name = "Camera";
        selectedCamera.gameObject.tag = "MainCamera";
        selectedCamera.enabled = true;
        selectedCamera.transform.SetParent(player, false);
        selectedCamera.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        selectedCamera.transform.localRotation = Quaternion.identity;
        selectedCamera.transform.localScale = Vector3.one;

        AudioListener listener = selectedCamera.GetComponent<AudioListener>();
        if (listener == null)
        {
            selectedCamera.gameObject.AddComponent<AudioListener>();
        }

        Camera[] allCameras = Object.FindObjectsOfType<Camera>(true);
        for (int i = 0; i < allCameras.Length; i++)
        {
            if (allCameras[i] == selectedCamera)
            {
                continue;
            }

            allCameras[i].enabled = false;

            if (allCameras[i].CompareTag("MainCamera"))
            {
                allCameras[i].gameObject.tag = "Untagged";
            }
        }

        return selectedCamera;
    }

    private static GameObject FindRootObject(string objectName)
    {
        GameObject[] roots = SceneManager.GetActiveScene().GetRootGameObjects();

        for (int i = 0; i < roots.Length; i++)
        {
            if (roots[i].name == objectName)
            {
                return roots[i];
            }
        }

        return null;
    }

    private static Transform FindOrCreateChild(Transform parent, string childName)
    {
        Transform child = parent.Find(childName);

        if (child != null)
        {
            return child;
        }

        GameObject childObject = new GameObject(childName);
        childObject.transform.SetParent(parent, false);
        return childObject.transform;
    }

    private static T GetOrAddComponent<T>(GameObject target) where T : Component
    {
        T component = target.GetComponent<T>();

        if (component == null)
        {
            component = target.AddComponent<T>();
        }

        return component;
    }

    private static void AssignMaterial(GameObject target, Material material)
    {
        Renderer renderer = target.GetComponent<Renderer>();

        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }
    }

    private static Material GetOrCreateMaterial(string path, Color color)
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        string folder = Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, folder);
    }

    private static void SetObjectReference(Object target, string propertyName, Object value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);

        if (property != null)
        {
            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void SetFloat(Object target, string propertyName, float value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);

        if (property != null)
        {
            property.floatValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void SetBool(Object target, string propertyName, bool value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(propertyName);

        if (property != null)
        {
            property.boolValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
