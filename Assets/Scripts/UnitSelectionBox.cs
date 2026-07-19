using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UnitSelectionBox : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform boxVisual;

    [Header("Settings")]
    [SerializeField] private float minDragDistance = 10f;
    [SerializeField] private bool clearSelectionBeforeDragSelect = true;

    private Camera myCam;
    private bool isSelecting;

    private Rect selectionBox;

    private Vector2 startPosition;
    private Vector2 endPosition;

    private bool isDragging;

    private void Awake()
    {
        myCam = Camera.main;
    }

    private void Start()
    {
        ResetSelectionBox();
    }

    private void Update()
    {
        HandleMouseInput();
    }

    private void HandleMouseInput()
    {
        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Evita iniciar seleção clicando em botão/UI
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            StartSelection();
        }

        if (Mouse.current.leftButton.isPressed)
        {
            if (!isSelecting)
            {
                return;
            }

            UpdateSelection();
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            if (!isSelecting)
            {
                return;
            }

            EndSelection();
        }
    }

    private void StartSelection()
    {
        isSelecting = true;

        startPosition = Mouse.current.position.ReadValue();
        endPosition = startPosition;

        isDragging = false;

        selectionBox = new Rect();

        if (boxVisual != null)
        {
            boxVisual.gameObject.SetActive(false);
            boxVisual.sizeDelta = Vector2.zero;
        }
    }

    private void UpdateSelection()
    {
        endPosition = Mouse.current.position.ReadValue();

        float dragDistance = Vector2.Distance(startPosition, endPosition);

        if (dragDistance >= minDragDistance)
        {
            isDragging = true;

            if (boxVisual.rect.width > 0 || boxVisual.rect.height > 0)
            {
                UnitSelectionManager.Instance.DeselectAll();
                SelectUnits();
            }
            

            if (boxVisual != null && !boxVisual.gameObject.activeSelf)
            {
                boxVisual.gameObject.SetActive(true);
            }

            DrawVisual();
            DrawSelection();
        }
    }

    private void EndSelection()
    {
        if (isDragging)
        {
            SelectUnits();
        }

        ResetSelectionBox();
    }

    private void DrawVisual()
    {
        Vector2 boxStart = startPosition;
        Vector2 boxEnd = endPosition;

        Vector2 boxCenter = (boxStart + boxEnd) / 2f;

        Vector2 boxSize = new Vector2(
            Mathf.Abs(boxStart.x - boxEnd.x),
            Mathf.Abs(boxStart.y - boxEnd.y)
        );

        boxVisual.position = boxCenter;
        boxVisual.sizeDelta = boxSize;
    }

    private void DrawSelection()
    {
        float xMin = Mathf.Min(startPosition.x, endPosition.x);
        float xMax = Mathf.Max(startPosition.x, endPosition.x);

        float yMin = Mathf.Min(startPosition.y, endPosition.y);
        float yMax = Mathf.Max(startPosition.y, endPosition.y);

        selectionBox.xMin = xMin;
        selectionBox.xMax = xMax;
        selectionBox.yMin = yMin;
        selectionBox.yMax = yMax;
    }

    private void SelectUnits()
    {
        if (UnitSelectionManager.Instance == null)
        {
            Debug.LogWarning("UnitSelectionManager.Instance não encontrado.");
            return;
        }

        if (clearSelectionBeforeDragSelect)
        {
            UnitSelectionManager.Instance.DeselectAll();
        }

        foreach (GameObject unit in UnitSelectionManager.Instance.AllUnitsList)
        {
            if (unit == null)
            {
                continue;
            }

            Vector3 screenPosition3D = myCam.WorldToScreenPoint(unit.transform.position);

            // Evita selecionar unidades atrás da câmera
            if (screenPosition3D.z < 0)
            {
                continue;
            }

            Vector2 screenPosition = new Vector2(screenPosition3D.x, screenPosition3D.y);

            if (selectionBox.Contains(screenPosition))
            {
                UnitSelectionManager.Instance.DragSelect(unit);
            }
        }
    }

    private void ResetSelectionBox()
    {
        isSelecting = false;

        startPosition = Vector2.zero;
        endPosition = Vector2.zero;
        isDragging = false;

        selectionBox = new Rect();

        if (boxVisual != null)
        {
            boxVisual.sizeDelta = Vector2.zero;
            boxVisual.gameObject.SetActive(false);
        }
    }
}