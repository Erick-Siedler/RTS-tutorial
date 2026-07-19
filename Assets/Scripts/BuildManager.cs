using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class BuildManager : MonoBehaviour
{
    public static BuildManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Camera cam;

    [Header("Build Settings")]
    [SerializeField] private LayerMask groundLayer;

    private GameObject selectedPrefab;
    private int selectedCost;
    private bool isBuilding;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    private void Update()
    {
        if (!isBuilding)
        {
            return;
        }

        HandleCancelBuild();
        HandlePlaceBuild();
    }

    public void SelectBuild(GameObject prefab, int cost)
    {
        selectedPrefab = prefab;
        selectedCost = cost;
        isBuilding = selectedPrefab != null;
    }

    public void CancelBuild()
    {
        selectedPrefab = null;
        selectedCost = 0;
        isBuilding = false;
    }

    private void HandleCancelBuild()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CancelBuild();
            return;
        }

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelBuild();
        }
    }

    private void HandlePlaceBuild()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (!Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundLayer))
        {
            return;
        }

        TryBuild(hit.point);
    }

    private void TryBuild(Vector3 position)
    {
        if (selectedPrefab == null)
        {
            CancelBuild();
            return;
        }

        if (ResourceManager.Instance == null)
        {
            Debug.LogWarning("ResourceManager não encontrado na cena.");
            return;
        }

        if (!ResourceManager.Instance.SpendSun(selectedCost))
        {
            Debug.Log("Sun insuficiente.");
            return;
        }

        GameObject createdUnit = Instantiate(selectedPrefab, position, Quaternion.identity);

        UnitSelectionManager selectionManager = UnitSelectionManager.Instance;

        if (selectionManager != null && !selectionManager.AllUnitsList.Contains(createdUnit))
        {
            selectionManager.AllUnitsList.Add(createdUnit);
        }

        CancelBuild();
    }
}