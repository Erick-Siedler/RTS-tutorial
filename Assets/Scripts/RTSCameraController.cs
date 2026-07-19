using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RTSCameraController : MonoBehaviour
{
    public static RTSCameraController Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Camera targetCamera;
    [SerializeField] private Transform cameraTransform;

    [Header("Follow Target")]
    [SerializeField] private Transform followTransform;
    [SerializeField] private bool allowEscapeToStopFollowing = true;

    [Header("Optional Movement")]
    [SerializeField] private bool moveWithKeyboard = true;
    [SerializeField] private bool moveWithEdgeScrolling = true;
    [SerializeField] private bool moveWithMouseDrag = true;
    [SerializeField] private bool zoomWithScroll = true;

    [Header("Keyboard Movement")]
    [SerializeField] private float normalSpeed = 8f;
    [SerializeField] private float fastSpeed = 18f;
    [SerializeField] private float movementSmoothness = 10f;

    [Header("Mouse Drag Movement")]
    [SerializeField] private MouseButton dragMouseButton = MouseButton.Middle;

    [Header("Edge Scrolling")]
    [SerializeField] private float edgeSize = 50f;
    [SerializeField] private bool confineCursor = true;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 4f;
    [SerializeField] private float minZoomY = 8f;
    [SerializeField] private float maxZoomY = 100f;

    [Header("Map Limits")]
    [SerializeField] private bool useMapLimits = true;
    [SerializeField] private Vector2 minMapPosition = new Vector2(416f, 544f);
    [SerializeField] private Vector2 maxMapPosition = new Vector2(916f, 1044f);

    [Header("Edge Cursors")]
    [SerializeField] private Texture2D cursorArrowUp;
    [SerializeField] private Texture2D cursorArrowDown;
    [SerializeField] private Texture2D cursorArrowLeft;
    [SerializeField] private Texture2D cursorArrowRight;

    private Vector3 targetPosition;
    private Vector3 dragStartPosition;
    private Vector3 dragCurrentPosition;

    private CursorArrow currentCursor = CursorArrow.Default;

    private enum CursorArrow
    {
        Up,
        Down,
        Left,
        Right,
        Default
    }

    public enum MouseButton
    {
        Left,
        Right,
        Middle
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (cameraTransform == null && targetCamera != null)
        {
            cameraTransform = targetCamera.transform;
        }

        targetPosition = transform.position;
    }

    private void Start()
    {
        if (confineCursor)
        {
            Cursor.lockState = CursorLockMode.Confined;
        }
    }

    private void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
        {
            return;
        }

        if (followTransform != null)
        {
            FollowTarget();
        }
        else
        {
            HandleCameraMovement();
        }

        if (allowEscapeToStopFollowing && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            StopFollowing();
        }
    }

    private void FollowTarget()
    {
        Vector3 followPosition = followTransform.position;

        targetPosition = new Vector3(
            followPosition.x,
            transform.position.y,
            followPosition.z
        );

        ApplyMapLimits();

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * movementSmoothness
        );
    }

    private void HandleCameraMovement()
    {
        if (moveWithMouseDrag)
        {
            HandleMouseDragInput();
        }

        if (moveWithKeyboard)
        {
            HandleKeyboardMovement();
        }

        if (moveWithEdgeScrolling)
        {
            HandleEdgeScrolling();
        }

        if (zoomWithScroll)
        {
            HandleZoom();
        }

        ApplyMapLimits();

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Time.deltaTime * movementSmoothness
        );
    }

    private void HandleKeyboardMovement()
    {
        float currentSpeed = IsFastMovementPressed() ? fastSpeed : normalSpeed;

        Vector3 inputDirection = Vector3.zero;

        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
        {
            inputDirection += GetFlatForward();
        }

        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
        {
            inputDirection -= GetFlatForward();
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            inputDirection += GetFlatRight();
        }

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            inputDirection -= GetFlatRight();
        }

        if (inputDirection.sqrMagnitude > 1f)
        {
            inputDirection.Normalize();
        }

        targetPosition += inputDirection * currentSpeed * Time.deltaTime;
    }

    private void HandleEdgeScrolling()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        float currentSpeed = IsFastMovementPressed() ? fastSpeed : normalSpeed;

        bool cursorChanged = false;

        if (mousePosition.x >= Screen.width - edgeSize)
        {
            targetPosition += GetFlatRight() * currentSpeed * Time.deltaTime;
            ChangeCursor(CursorArrow.Right);
            cursorChanged = true;
        }
        else if (mousePosition.x <= edgeSize)
        {
            targetPosition -= GetFlatRight() * currentSpeed * Time.deltaTime;
            ChangeCursor(CursorArrow.Left);
            cursorChanged = true;
        }
        else if (mousePosition.y >= Screen.height - edgeSize)
        {
            targetPosition += GetFlatForward() * currentSpeed * Time.deltaTime;
            ChangeCursor(CursorArrow.Up);
            cursorChanged = true;
        }
        else if (mousePosition.y <= edgeSize)
        {
            targetPosition -= GetFlatForward() * currentSpeed * Time.deltaTime;
            ChangeCursor(CursorArrow.Down);
            cursorChanged = true;
        }

        if (!cursorChanged)
        {
            ChangeCursor(CursorArrow.Default);
        }
    }

    private void HandleZoom()
    {
        Vector2 scroll = Mouse.current.scroll.ReadValue();

        if (Mathf.Approximately(scroll.y, 0f))
        {
            return;
        }

        Vector3 zoomDirection = cameraTransform.forward;
        Vector3 newCameraPosition = cameraTransform.position + zoomDirection * scroll.y * zoomSpeed * Time.deltaTime;

        newCameraPosition.y = Mathf.Clamp(newCameraPosition.y, minZoomY, maxZoomY);

        cameraTransform.position = newCameraPosition;
    }

    private void HandleMouseDragInput()
    {
        if (IsPointerOverUI())
        {
            return;
        }

        if (WasDragButtonPressedThisFrame())
        {
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            Ray ray = targetCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (plane.Raycast(ray, out float entry))
            {
                dragStartPosition = ray.GetPoint(entry);
            }
        }

        if (IsDragButtonPressed())
        {
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            Ray ray = targetCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (plane.Raycast(ray, out float entry))
            {
                dragCurrentPosition = ray.GetPoint(entry);

                Vector3 difference = dragStartPosition - dragCurrentPosition;
                targetPosition = transform.position + difference;
            }
        }
    }

    private bool IsFastMovementPressed()
    {
        return Keyboard.current.leftShiftKey.isPressed ||
               Keyboard.current.rightShiftKey.isPressed ||
               Keyboard.current.leftCtrlKey.isPressed ||
               Keyboard.current.rightCtrlKey.isPressed;
    }

    private bool WasDragButtonPressedThisFrame()
    {
        return dragMouseButton switch
        {
            MouseButton.Left => Mouse.current.leftButton.wasPressedThisFrame,
            MouseButton.Right => Mouse.current.rightButton.wasPressedThisFrame,
            MouseButton.Middle => Mouse.current.middleButton.wasPressedThisFrame,
            _ => false
        };
    }

    private bool IsDragButtonPressed()
    {
        return dragMouseButton switch
        {
            MouseButton.Left => Mouse.current.leftButton.isPressed,
            MouseButton.Right => Mouse.current.rightButton.isPressed,
            MouseButton.Middle => Mouse.current.middleButton.isPressed,
            _ => false
        };
    }

    private bool IsPointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    private Vector3 GetFlatForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0f;
        return forward.normalized;
    }

    private Vector3 GetFlatRight()
    {
        Vector3 right = transform.right;
        right.y = 0f;
        return right.normalized;
    }

    private void ApplyMapLimits()
    {
        if (!useMapLimits)
        {
            return;
        }

        targetPosition.x = Mathf.Clamp(targetPosition.x, minMapPosition.x, maxMapPosition.x);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minMapPosition.y, maxMapPosition.y);
    }

    private void ChangeCursor(CursorArrow newCursor)
    {
        if (currentCursor == newCursor)
        {
            return;
        }

        switch (newCursor)
        {
            case CursorArrow.Up:
                Cursor.SetCursor(cursorArrowUp, Vector2.zero, CursorMode.Auto);
                break;

            case CursorArrow.Down:
                Cursor.SetCursor(
                    cursorArrowDown,
                    cursorArrowDown != null ? new Vector2(cursorArrowDown.width, cursorArrowDown.height) : Vector2.zero,
                    CursorMode.Auto
                );
                break;

            case CursorArrow.Left:
                Cursor.SetCursor(cursorArrowLeft, Vector2.zero, CursorMode.Auto);
                break;

            case CursorArrow.Right:
                Cursor.SetCursor(
                    cursorArrowRight,
                    cursorArrowRight != null ? new Vector2(cursorArrowRight.width, cursorArrowRight.height) : Vector2.zero,
                    CursorMode.Auto
                );
                break;

            case CursorArrow.Default:
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                break;
        }

        currentCursor = newCursor;
    }

    public void FollowTransform(Transform target)
    {
        followTransform = target;
    }

    public void StopFollowing()
    {
        followTransform = null;
        targetPosition = transform.position;
    }
}