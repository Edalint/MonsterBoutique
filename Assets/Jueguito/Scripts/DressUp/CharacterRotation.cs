
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterRotation : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 0.35f;
    [SerializeField] private RectTransform wardrobePanel;

    private Quaternion initialRotation;
    private bool isDragging;

    private void Start()
    {
        initialRotation = transform.rotation;
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;

        // Restablecer la rotacion
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
        {
            ResetRotation();
            return;
        }

        if (mouse == null)
        {
            isDragging = false;
            return;
        }

        // Comprobar si el raton esta sobre el catalogo
        bool overPanel = wardrobePanel != null &&
            RectTransformUtility.RectangleContainsScreenPoint(
                wardrobePanel,
                mouse.position.ReadValue(),
                null
            );

        // Iniciar el arrastre
        if (mouse.rightButton.wasPressedThisFrame)
        {
            isDragging = !overPanel;
        }

        // Terminar el arrastre
        if (!mouse.rightButton.isPressed)
        {
            isDragging = false;
        }

        // Rotar al personaje
        if (isDragging && !overPanel)
        {
            float mouseX = mouse.delta.ReadValue().x;

            transform.Rotate(
                Vector3.up,
                -mouseX * rotationSpeed,
                Space.World
            );
        }
    }

    public void ResetRotation()
    {
        transform.rotation = initialRotation;
        isDragging = false;
    }
}
