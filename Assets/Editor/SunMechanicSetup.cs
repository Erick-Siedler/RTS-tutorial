using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class SunMechanicSetup
{
    private const string AppliedKey = "SunMechanicSetup.Applied.v1";
    private const string SkySunPath = "Assets/Resources/sun.prefab";
    private const string BaseSunPath = "Assets/Resources/BaseSun.prefab";

    static SunMechanicSetup()
    {
        EditorApplication.delayCall += ApplyOnce;
    }

    [MenuItem("Tools/RTS/Setup Sun Mechanics")]
    public static void Setup()
    {
        GameObject skySunPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SkySunPath);

        if (skySunPrefab == null)
        {
            Debug.LogWarning("Sky sun prefab not found.");
            return;
        }

        ConfigureSunPrefab(SkySunPath, 25, 0.1f, 1.5f, 1.8f, 8f);

        if (!AssetDatabase.CopyAsset(SkySunPath, BaseSunPath) &&
            AssetDatabase.LoadAssetAtPath<GameObject>(BaseSunPath) == null)
        {
            Debug.LogWarning("Could not create base sun prefab.");
            return;
        }

        ConfigureSunPrefab(BaseSunPath, 50, 0.16f, 2.1f, 1.4f, 10f);
        ConfigureScene(AssetDatabase.LoadAssetAtPath<GameObject>(BaseSunPath));

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorPrefs.SetBool(AppliedKey, true);

        Debug.Log("Sun mechanics setup complete.");
    }

    private static void ApplyOnce()
    {
        if (EditorPrefs.GetBool(AppliedKey, false))
        {
            return;
        }

        Setup();
    }

    private static void ConfigureSunPrefab(
        string prefabPath,
        int sunAmount,
        float visualScale,
        float colliderRadius,
        float maxFallSpeed,
        float lifetime)
    {
        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(prefabPath);

        try
        {
            prefabRoot.tag = "SunPickup";
            prefabRoot.layer = LayerMask.NameToLayer("Clickable");
            prefabRoot.transform.localScale = Vector3.one * visualScale;

            SunPickup pickup = prefabRoot.GetComponent<SunPickup>();
            if (pickup == null)
            {
                pickup = prefabRoot.AddComponent<SunPickup>();
            }

            SerializedObject pickupObject = new SerializedObject(pickup);
            pickupObject.FindProperty("sunAmount").intValue = sunAmount;
            pickupObject.FindProperty("lifetime").floatValue = lifetime;
            pickupObject.ApplyModifiedPropertiesWithoutUndo();

            SphereCollider collider = prefabRoot.GetComponent<SphereCollider>();
            if (collider == null)
            {
                collider = prefabRoot.AddComponent<SphereCollider>();
            }

            collider.isTrigger = false;
            collider.radius = colliderRadius;
            collider.center = Vector3.zero;

            Rigidbody rb = prefabRoot.GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = prefabRoot.AddComponent<Rigidbody>();
            }

            rb.useGravity = true;
            rb.isKinematic = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.linearDamping = 1.25f;

            SunPickupMotion motion = prefabRoot.GetComponent<SunPickupMotion>();
            if (motion == null)
            {
                motion = prefabRoot.AddComponent<SunPickupMotion>();
            }

            SerializedObject motionObject = new SerializedObject(motion);
            motionObject.FindProperty("maxFallSpeed").floatValue = maxFallSpeed;
            motionObject.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }
    }

    private static void ConfigureScene(GameObject baseSunPrefab)
    {
        BaseHealth mainBase = Object.FindFirstObjectByType<BaseHealth>();

        if (mainBase == null)
        {
            Debug.LogWarning("Main base with BaseHealth not found in the active scene.");
            return;
        }

        BaseSunProducer producer = mainBase.GetComponent<BaseSunProducer>();
        if (producer == null)
        {
            producer = mainBase.gameObject.AddComponent<BaseSunProducer>();
        }

        SerializedObject producerObject = new SerializedObject(producer);
        producerObject.FindProperty("sunPrefab").objectReferenceValue = baseSunPrefab;
        producerObject.FindProperty("produceInterval").floatValue = 12f;
        producerObject.FindProperty("spawnOffset").vector3Value = new Vector3(0f, 4.2f, 0f);
        producerObject.ApplyModifiedPropertiesWithoutUndo();

        BaseIdleAnimator idle = mainBase.GetComponent<BaseIdleAnimator>();
        if (idle == null)
        {
            idle = mainBase.gameObject.AddComponent<BaseIdleAnimator>();
        }

        Transform visualTarget = FindVisualTarget(mainBase.transform);
        SerializedObject idleObject = new SerializedObject(idle);
        idleObject.FindProperty("target").objectReferenceValue = visualTarget;
        idleObject.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(mainBase.gameObject);
    }

    private static Transform FindVisualTarget(Transform root)
    {
        foreach (Transform child in root)
        {
            if (child.name.Contains("SunflowerBase"))
            {
                return child;
            }
        }

        return root;
    }
}
