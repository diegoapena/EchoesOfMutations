using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [SerializeField] private CinemachineBrain brain;
    [SerializeField] private CinemachineCamera driverCamera;
    [SerializeField] private Light[] headlights;
    [SerializeField, Min(0f)] private float headlightCooldown = 0.4f;
    [SerializeField, Range(0f, 90f)] private float yawLimit = 38f;
    [SerializeField, Range(0f, 45f)] private float lookUpLimit = 12f;
    [SerializeField, Range(0f, 45f)] private float lookDownLimit = 16f;
    [SerializeField, Min(0f)] private float pointerSensitivity = 0.12f;
    [SerializeField, Min(0f)] private float stickSpeed = 85f;
    [SerializeField, Min(1f)] private float lookResponsiveness = 17f;

    private InputSystem_Actions inputs;
    private Quaternion forwardRotation;
    private Vector2 targetAngles;
    private Vector2 currentAngles;
    private bool hasLookControl;
    private float nextHeadlightToggle;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;

    private void Awake()
    {
        forwardRotation = transform.localRotation;
        inputs = new InputSystem_Actions();
    }

    private void Update()
    {
        if (!Application.isFocused || brain == null || driverCamera == null ||
            brain.ActiveVirtualCamera != driverCamera)
        {
            ReleaseLookControl();
            return;
        }

        if (!hasLookControl)
        {
            AcquireLookControl();
            return;
        }

        if (inputs.Player.FlashLight.WasPressedThisFrame() && Time.unscaledTime >= nextHeadlightToggle)
            ToggleHeadlights();

        var look = inputs.Player.Look;
        float deltaTime = Time.unscaledDeltaTime;
        float sensitivity = look.activeControl?.device is Pointer
            ? pointerSensitivity
            : stickSpeed * deltaTime;
        Vector2 delta = look.ReadValue<Vector2>() * sensitivity;

        targetAngles.x = Mathf.Clamp(targetAngles.x + delta.x, -yawLimit, yawLimit);
        targetAngles.y = Mathf.Clamp(targetAngles.y - delta.y, -lookUpLimit, lookDownLimit);
        float blend = 1f - Mathf.Exp(-lookResponsiveness * deltaTime);
        currentAngles = Vector2.Lerp(currentAngles, targetAngles, blend);
        transform.localRotation = forwardRotation * Quaternion.Euler(currentAngles.y, currentAngles.x, 0f);
    }

    private void AcquireLookControl()
    {
        hasLookControl = true;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        targetAngles = Vector2.zero;
        currentAngles = Vector2.zero;
        transform.localRotation = forwardRotation;
        inputs.Player.Look.Enable();
        inputs.Player.FlashLight.Enable();
    }

    private void ReleaseLookControl()
    {
        if (!hasLookControl)
            return;

        hasLookControl = false;
        inputs.Player.Look.Disable();
        inputs.Player.FlashLight.Disable();
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;
    }

    private void ToggleHeadlights()
    {
        if (headlights == null || headlights.Length == 0)
            return;

        bool anyHeadlightOn = false;
        foreach (var headlight in headlights)
            anyHeadlightOn |= headlight != null && headlight.enabled;

        foreach (var headlight in headlights)
            if (headlight != null)
                headlight.enabled = !anyHeadlightOn;

        nextHeadlightToggle = Time.unscaledTime + headlightCooldown;
    }

    private void OnDisable()
    {
        ReleaseLookControl();
    }

    private void OnDestroy()
    {
        inputs?.Dispose();
    }
}
