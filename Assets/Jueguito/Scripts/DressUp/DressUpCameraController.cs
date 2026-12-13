
using UnityEngine;
using UnityEngine.InputSystem;

public class DressUpCameraController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform customer;
    [SerializeField] private RectTransform wardrobePanel;

    [Header("Movement")]
    [SerializeField] private float panSpeed = 1.5f;
    [SerializeField] private float horizontalLimit = 0.45f;
    [SerializeField] private float verticalLimit = 0.7f;

    [Header("Zoom")]
    [SerializeField] private float zoomSpeed = 0.1f;
    [SerializeField] private float minZoom = 0.5f;
    [SerializeField] private float maxZoom = 1.3f;

    [Header("Framing")]
    [SerializeField] private float focusHeight = 1f;

    private Vector3 focusPoint;
    private Vector3 initialOffset;

    private Vector2 panOffset = Vector2.zero;
    private float zoomFactor = 1f;

    private void Start()
    {
        if (customer == null || wardrobePanel == null)
        {
            Debug.LogError("Faltan referencias en DressUpCameraController");
            enabled = false;
            return;
        }

        focusPoint = customer.position + Vector3.up * focusHeight;
        initialOffset = transform.position - focusPoint;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            ResetView();
            return;
        }

        MoveCamera();
        ZoomCamera();
        ApplyCameraPosition();
    }

    private void MoveCamera()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;
        }

        Vector2 movement = Vector2.zero;

        if (keyboard.wKey.isPressed)
            movement.y += 1f;

        if (keyboard.sKey.isPressed)
            movement.y -= 1f;

        if (keyboard.dKey.isPressed)
            movement.x += 1f;

        if (keyboard.aKey.isPressed)
            movement.x -= 1f;

        movement = movement.normalized;

        panOffset += movement * panSpeed * Time.deltaTime;

        panOffset.x = Mathf.Clamp(
            panOffset.x,
            -horizontalLimit,
            horizontalLimit
        );

        panOffset.y = Mathf.Clamp(
            panOffset.y,
            -verticalLimit,
            verticalLimit
        );
    }

    private void ZoomCamera()
    {
        Mouse mouse = Mouse.current;

        if (mouse == null)
        {
            return;
        }

        bool overPanel =
            RectTransformUtility.RectangleContainsScreenPoint(
                wardrobePanel,
                mouse.position.ReadValue(),
                null
            );

        if (overPanel)
        {
            return;
        }

        float scroll = mouse.scroll.ReadValue().y;

        if (scroll != 0f)
        {
            zoomFactor -= Mathf.Sign(scroll) * zoomSpeed;
        }

        zoomFactor = Mathf.Clamp(
            zoomFactor,
            minZoom,
            maxZoom
        );
    }

    private void ApplyCameraPosition()
    {
        Vector3 movement = new Vector3(
            panOffset.x,
            panOffset.y,
            0f
        );

        transform.position = focusPoint
            + initialOffset * zoomFactor
            + movement * zoomFactor;
    }

    public void ResetView()
    {
        panOffset = Vector2.zero;
        zoomFactor = 1f;

        ApplyCameraPosition();
    }
}
