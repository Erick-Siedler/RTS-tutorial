using UnityEditor;
using UnityEditor.AI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

[InitializeOnLoad]
public static class WaveSystemSetup
{
    private const string AppliedKey = "WaveSystemSetup.Applied.v1";
    private const string BrownCoatPath = "Assets/Resources/brownCoat.prefab";
    private const string FlagZombiePath = "Assets/Resources/flagZombie.prefab";

    static WaveSystemSetup()
    {
        EditorApplication.delayCall += ApplyOnce;
    }

    [MenuItem("Tools/RTS/Setup Wave System")]
    public static void Setup()
    {
        GameObject brownCoatPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(BrownCoatPath);
        GameObject flagZombiePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FlagZombiePath);

        if (brownCoatPrefab == null || flagZombiePrefab == null)
        {
            Debug.LogWarning("Wave setup missing brownCoat or flagZombie prefab.");
            return;
        }

        ConfigureZombiePrefab(BrownCoatPath, 150, 25, 3.5f);
        ConfigureZombiePrefab(FlagZombiePath, 300, 20, 3.2f);
        ConfigureScene(brownCoatPrefab, flagZombiePrefab);

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorPrefs.SetBool(AppliedKey, true);

        Debug.Log("Wave system setup complete.");
    }

    private static void ApplyOnce()
    {
        if (EditorPrefs.GetBool(AppliedKey, false))
        {
            return;
        }

        Setup();
    }

    private static void ConfigureZombiePrefab(string prefabPath, int maxHealth, int damage, float speed)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);

        try
        {
            root.tag = "Enemy";
            root.layer = LayerMask.NameToLayer("Attackable");

            ZombieHealth health = root.GetComponent<ZombieHealth>();
            if (health == null)
            {
                health = root.AddComponent<ZombieHealth>();
            }

            SerializedObject healthObject = new SerializedObject(health);
            healthObject.FindProperty("maxHealth").intValue = maxHealth;
            healthObject.ApplyModifiedPropertiesWithoutUndo();

            ZombieBrain brain = root.GetComponent<ZombieBrain>();
            if (brain == null)
            {
                brain = root.AddComponent<ZombieBrain>();
            }

            SerializedObject brainObject = new SerializedObject(brain);
            brainObject.FindProperty("damage").intValue = damage;
            brainObject.FindProperty("plantLayer").intValue = LayerMask.GetMask("Clickable");
            brainObject.ApplyModifiedPropertiesWithoutUndo();

            NavMeshAgent agent = root.GetComponent<NavMeshAgent>();
            if (agent == null)
            {
                agent = root.AddComponent<NavMeshAgent>();
            }

            agent.speed = speed;
            agent.angularSpeed = 360f;
            agent.acceleration = 12f;
            agent.stoppingDistance = 1.2f;

            SphereCollider collider = root.GetComponent<SphereCollider>();
            if (collider == null)
            {
                collider = root.AddComponent<SphereCollider>();
            }

            collider.isTrigger = false;
            collider.radius = 0.7f;
            collider.center = new Vector3(0f, 1f, 0f);

            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void ConfigureScene(GameObject brownCoatPrefab, GameObject flagZombiePrefab)
    {
        WaveManager manager = Object.FindFirstObjectByType<WaveManager>();

        if (manager == null)
        {
            manager = new GameObject("WaveManager").AddComponent<WaveManager>();
        }

        Transform[] points = FindOrCreateWavePoints();

        SerializedObject managerObject = new SerializedObject(manager);
        managerObject.FindProperty("zombiePrefab").objectReferenceValue = brownCoatPrefab;
        managerObject.FindProperty("flagZombiePrefab").objectReferenceValue = flagZombiePrefab;
        managerObject.FindProperty("wavePoints").arraySize = points.Length;

        for (int i = 0; i < points.Length; i++)
        {
            managerObject.FindProperty("wavePoints").GetArrayElementAtIndex(i).objectReferenceValue = points[i];
        }

        managerObject.FindProperty("zombiesPerWave").intValue = 5;
        managerObject.FindProperty("spawnRadius").floatValue = 2.5f;
        managerObject.FindProperty("timeBetweenWaves").floatValue = 25f;
        managerObject.ApplyModifiedPropertiesWithoutUndo();

        EditorUtility.SetDirty(manager.gameObject);

        UnityEditor.AI.NavMeshBuilder.BuildNavMesh();
    }

    private static Transform[] FindOrCreateWavePoints()
    {
        Vector3[] positions =
        {
            new Vector3(492f, 0f, 500f),
            new Vector3(508f, 0f, 500f),
            new Vector3(500f, 0f, 492f),
            new Vector3(500f, 0f, 508f)
        };

        Transform[] points = new Transform[positions.Length];

        for (int i = 0; i < positions.Length; i++)
        {
            string name = $"WavePoint_{i + 1}";
            GameObject point = GameObject.Find(name);

            if (point == null)
            {
                point = new GameObject(name);
            }

            point.transform.position = positions[i];
            points[i] = point.transform;
            EditorUtility.SetDirty(point);
        }

        return points;
    }
}
