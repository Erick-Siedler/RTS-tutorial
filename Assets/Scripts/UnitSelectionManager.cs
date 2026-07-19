using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class UnitSelectionManager : MonoBehaviour
{
    public static UnitSelectionManager Instance { get; set; }

    public List<GameObject> AllUnitsList = new List<GameObject>();
    public List<GameObject> unitsSelected = new List<GameObject>();

    [SerializeField] private Camera cam;
    public LayerMask clickable;
    public LayerMask ground;
    public LayerMask attackable;

    public GameObject GroundMarker;
    public bool attackCursorVisible;
    private float distanceC = 0.8f;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        if(cam == null)
        {
            cam = Camera.main;
        }

        RegisterAllUnits();
    }

    private void RegisterAllUnits()
    {
        AllUnitsList.Clear();

        UnitMovement[] units = FindObjectsByType<UnitMovement>(FindObjectsSortMode.None);

        foreach (UnitMovement unitMovement in units)
        {
            AllUnitsList.Add(unitMovement.gameObject);
        }
    }

    private void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }

        CleanupSelectionLists();

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(mousePosition);

        HandleLeftClick(ray);
        HandleRightClick(ray);
        
    }

    private void HandleLeftClick(Ray ray)
    {
        if (!Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Physics.Raycast(ray, out RaycastHit sunHit) &&
            sunHit.collider.GetComponentInParent<SunPickup>() != null)
        {
            return;
        }

        bool shiftPressed =
        Keyboard.current != null &&
        Keyboard.current.leftShiftKey.isPressed;

        if (Physics.Raycast( ray, out RaycastHit hit, Mathf.Infinity, clickable))
        {

            if (shiftPressed)
            {
                SelectMultipleUnitsByClicking(hit.collider.gameObject);
            }
            else
            {
                SelectUnitByClicking(hit.collider.gameObject);
            }

        }
        else if (!shiftPressed)
        {
            DeselectAll();
        }
    }

    private void HandleRightClick(Ray ray)
    {
        if (!Mouse.current.rightButton.wasPressedThisFrame )
        {
            return;
        }

        if (unitsSelected.Count > 0 && atLeastOneOffensiveUnit() &&
            Physics.Raycast(ray, out RaycastHit attackHit, Mathf.Infinity, attackable))
        {
            Transform target = GetAttackTarget(attackHit.collider);

            if (target != null)
            {
                attackCursorVisible = true;
                SendSelectedUnitsToAttack(target);
                return;
            }
        }

        attackCursorVisible = false;

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, ground))
        {
            Vector3 markerPosition = hit.point;
            markerPosition.y = 0.2f;
            GroundMarker.transform.position = markerPosition;

            sendSelectedUnits(hit.point);

            GroundMarker.SetActive(false);
            GroundMarker.SetActive(true);
        }
        
    }

    private Transform GetAttackTarget(Collider collider)
    {
        ZombieHealth zombie = collider.GetComponentInParent<ZombieHealth>();

        if (zombie != null && !zombie.IsDestroyed)
        {
            return zombie.transform;
        }

        if (collider.CompareTag("Enemy"))
        {
            return collider.transform.root;
        }

        return null;
    }

    private void SendSelectedUnitsToAttack(Transform target)
    {
        foreach(GameObject unit in unitsSelected)
        {
            if (unit == null)
            {
                continue;
            }

            AttackController attackController = unit.GetComponent<AttackController>();

            if (attackController == null)
            {
                continue;
            }

            UnitMovement movement = unit.GetComponent<UnitMovement>();

            if (movement != null)
            {
                movement.enabled = true;
                movement.StopCommandedMovement();
            }

            attackController.targetToAttack = target;

            Animator animator = unit.GetComponent<Animator>();

            if (animator != null)
            {
                animator.SetBool("isWalking", false);
                animator.SetBool("isFollowing", true);
                animator.SetBool("isAttacking", false);
            }
        }
    }

    private bool atLeastOneOffensiveUnit()
    {
        foreach(GameObject unit in unitsSelected)
        {
            if(unit.GetComponent<AttackController>())
            {
                return true;
            }
        }

        return false;
    }

    private void sendSelectedUnits(Vector3 hit)
    {
        CleanupSelectionLists();

        int unitsCount = unitsSelected.Count;
        int edgeCount = unitsCount - 1;

        if (unitsCount == 0)
        {
            return;
        }
        else if(unitsCount == 1)
        {
            UnitMovement movement = unitsSelected[0].GetComponent<UnitMovement>();
            movement.moveTo(hit);
        }
        else if (unitsCount < 7 && unitsCount != 1)
        {
            switch (unitsCount)
            {

                case < 4:

                    runThroughSelectedUnits(unitsCount, hit);
                    break;

                case 4:

                    runThroughSelectedUnits(unitsCount, hit);
                    break;

                case 5:

                    runThroughSelectedUnitsCentral(edgeCount, unitsCount, hit);
                    break;
                case 6:

                    runThroughSelectedUnitsCentral(edgeCount, unitsCount, hit);
                    break;



            }

        }
        else if(unitsCount >= 7 && unitsCount < 20)
        {
            runThroughSelectedUnitsCentral(edgeCount, unitsCount, hit);
        }
        else if (unitsCount >= 20)
        {
            runThroughSelectedUnitsGrid(unitsCount, hit);
        }

        
    }

    private void runThroughSelectedUnits(int unitsCount, Vector3 hit)
    {
        for (int i = 0; i < unitsCount; i++)
        {
            UnitMovement movement = unitsSelected[i].GetComponent<UnitMovement>();

            switch (unitsCount) 
            {
                case < 4:
                    movement.moveTo(GetPointLine(hit,distanceC,unitsCount,i));
                    break;
                case 4:
                    movement.moveTo(GetPointSquare(hit, distanceC, unitsCount, i));
                    break;
            }
        }
    }

    private void runThroughSelectedUnitsCentral(int edgeCount, int unitsCount, Vector3 hit)
    {
        for (int i = 0; i < unitsCount; i++)
        {
            UnitMovement movement = unitsSelected[i].GetComponent<UnitMovement>();
            if (i == 0)
            {
                movement.moveTo(hit);
            }
            else
            {
                int edgeIndex = i - 1;

                switch (unitsCount)
                {
                    case 5:
                        movement.moveTo(GetPointSquare(hit, distanceC, edgeCount,edgeIndex));
                        break;
                    case >= 6:
                        float angle = (edgeIndex * 2 * Mathf.PI) / edgeCount;

                        movement.moveTo(GetPoint(hit, distanceC, edgeCount, angle: angle));
                        break;
                }

                    
                }
        }
    }

    private void runThroughSelectedUnitsGrid(int unitsCount, Vector3 hit)
    {
        for (int i = 0; i < unitsCount; i++)
        {
            UnitMovement movement = unitsSelected[i].GetComponent<UnitMovement>();

            if (movement == null)
            {
                continue;
            }

            movement.moveTo(GetPointGrid(hit, distanceC, unitsCount, i));
        }
    }

    private Vector3 GetPointLine(Vector3 central, float distance, int totalUnits, int unit)
    {
        Vector3 point;

        float centerOffset = (totalUnits - 1) / 2f;

        float offsetX = (unit - centerOffset) * distance;

        point.x = central.x + offsetX;
        point.z = central.z;
        point.y = central.y;

        return point;
    }
    private Vector3 GetPointSquare(Vector3 central, float distance, int totalUnits, int unit)
    {
        Vector3 point;

        int columnsSquare = 0;

        columnsSquare = Mathf.CeilToInt(Mathf.Sqrt(totalUnits));

        int row = unit / columnsSquare;
        int column = unit % columnsSquare;

        float offsetX = (column - (columnsSquare - 1) / 2f) * distance;
        float offsetZ = (row - (columnsSquare - 1) / 2f) * distance;

        point.x = central.x + offsetX;
        point.z = central.z + offsetZ;
        point.y = central.y;

        return point;
    }

    private Vector3 GetPointGrid(Vector3 central, float distance, int totalUnits, int unit)
    {
        Vector3 point;

        int columns = Mathf.CeilToInt(Mathf.Sqrt(totalUnits));
        int rows = Mathf.CeilToInt((float)totalUnits / columns);

        int row = unit / columns;
        int column = unit % columns;

        float offsetX = (column - (columns - 1) / 2f) * distance;
        float offsetZ = (row - (rows - 1) / 2f) * distance;

        point.x = central.x + offsetX;
        point.z = central.z + offsetZ;
        point.y = central.y;

        return point;
    }

    private Vector3 GetPoint(Vector3 central, float distance, int totalUnits, float angle)
    {
        Vector3 point;
                
        float centralX = central.x;
        float centralZ = central.z;

        point.x = centralX + (distance * Mathf.Cos(angle));
        point.z = centralZ + (distance * Mathf.Sin(angle));
        point.y = central.y;

        return point;

    }

    private void SelectUnitByClicking(GameObject unit)
    {
        DeselectAll();

        unitsSelected.Add(unit);

        EnableUnit(unit, true);
    }

    private void SelectMultipleUnitsByClicking(GameObject unit)
    {
        if (!unitsSelected.Contains(unit))
        {
            unitsSelected.Add(unit);

            EnableUnit(unit, true);
        }
        else
        {
            EnableUnit(unit, false);
            unitsSelected.Remove(unit);
        }
    }

    private void EnableUnitMovement(GameObject unit, bool shouldMove)
    {
        unit.GetComponent<UnitMovement>().enabled = shouldMove;
    }

    public void DeselectAll()
    {
        CleanupSelectionLists();

        foreach (GameObject unit in unitsSelected)
        {

            UnitMovement movement = unit.GetComponent<UnitMovement>();

            if (movement != null)
            {
                movement.enabled = false;
            }

            if (unit.transform.childCount > 0)
            {
                unit.transform.GetChild(0).gameObject.SetActive(false);
            }
        }

        if (GroundMarker != null)
        {
            GroundMarker.SetActive(false);
        }

    unitsSelected.Clear();
    }

    private void TriggerSelectionIndicator(GameObject unit, bool shouldIndicate)
    {
        if (unit.transform.childCount == 0)
        {
            return;
        }

        unit.transform.GetChild(0).gameObject.SetActive(shouldIndicate);
    }

    public void DragSelect(GameObject unit)
    {
        if(!unitsSelected.Contains(unit))
        {
            unitsSelected.Add(unit);
            EnableUnit(unit, true);
        }
    }

    private void EnableUnit(GameObject unit, bool enabled)
    {
        if (unit == null)
        {
            return;
        }

        TriggerSelectionIndicator(unit, enabled);

        UnitMovement movement = unit.GetComponent<UnitMovement>();

        if (movement != null)
        {
            movement.enabled = enabled;
        }
    }

    private void CleanupSelectionLists()
    {
        AllUnitsList.RemoveAll(unit => unit == null);
        unitsSelected.RemoveAll(unit => unit == null);
    }

}
