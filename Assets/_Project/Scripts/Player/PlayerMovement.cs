using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float padding = 0.5f; // Jarak aman dari tepi layar

    private Rigidbody2D _rb;
    private PlayerInput _input;
    private Camera _mainCamera;
    private Vector2 _minBounds;
    private Vector2 _maxBounds;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _input = GetComponent<PlayerInput>();
        _mainCamera = Camera.main;
        CalculateScreenBounds();
    }

    private void CalculateScreenBounds()
    {
        // Mengubah koordinat layar (0 sampai 1) menjadi koordinat dunia game
        _minBounds = _mainCamera.ViewportToWorldPoint(new Vector2(0, 0));
        _maxBounds = _mainCamera.ViewportToWorldPoint(new Vector2(1, 1));
    }

    private void FixedUpdate()
    {
        Vector2 targetPosition = _rb.position + _input.MoveDirection * (moveSpeed * Time.fixedDeltaTime);

        // Kunci posisi agar pesawat tidak keluar dari layar
        targetPosition.x = Mathf.Clamp(targetPosition.x, _minBounds.x + padding, _maxBounds.x - padding);
        targetPosition.y = Mathf.Clamp(targetPosition.y, _minBounds.y + padding, _maxBounds.y - padding);

        _rb.MovePosition(targetPosition);
    }
}