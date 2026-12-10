using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public Vector2 MoveDirection { get; private set; }
    public bool IsFiring { get; private set; }

    private PlayerControls _controls;

    private void Awake()
    {
        _controls = new PlayerControls();
    }

    private void OnEnable()
    {
        _controls.Gameplay.Enable();

        // Berlangganan (subscribe) ke event input
        _controls.Gameplay.Move.performed += OnMove;
        _controls.Gameplay.Move.canceled += OnMove;

        _controls.Gameplay.Fire.performed += OnFireStarted;
        _controls.Gameplay.Fire.canceled += OnFireCanceled;
    }

    private void OnDisable()
    {
        // Wajib berhenti berlangganan (unsubscribe) agar tidak terjadi memory leak
        _controls.Gameplay.Move.performed -= OnMove;
        _controls.Gameplay.Move.canceled -= OnMove;

        _controls.Gameplay.Fire.performed -= OnFireStarted;
        _controls.Gameplay.Fire.canceled -= OnFireCanceled;

        _controls.Gameplay.Disable();
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveDirection = context.ReadValue<Vector2>();
    }

    private void OnFireStarted(InputAction.CallbackContext context)
    {
        IsFiring = true;
    }

    private void OnFireCanceled(InputAction.CallbackContext context)
    {
        IsFiring = false;
    }
}