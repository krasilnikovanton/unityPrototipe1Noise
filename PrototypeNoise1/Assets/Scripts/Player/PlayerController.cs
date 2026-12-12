using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Контроллер игрока: ходьба / бег (Shift) / красться (Ctrl).
/// Эмитит шум шагов с учётом поверхности под ногами.
/// Использует Input System package (com.unity.inputsystem).
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Скорость ходьбы (м/с)")]
    public float walkSpeed = 3f;

    [Tooltip("Скорость бега (м/с)")]
    public float runSpeed = 5f;

    [Tooltip("Скорость красться (м/с)")]
    public float sneakSpeed = 1.5f;

    [Header("Camera")]
    [Tooltip("Чувствительность мыши")]
    public float mouseSensitivity = 2f;

    [Header("Step Settings")]
    [Tooltip("Длина шага для таймера (м)")]
    public float stepLength = 0.7f;

    [Header("Layers")]
    [Tooltip("Layer для определения поверхности под ногами")]
    public LayerMask surfaceLayer = 1 << 3;

    // Состояние
    private float _yaw = 0f;
    private float _pitch = 0f;
    private float _stepDistanceAccumulator = 0f;
    private bool _isHidden = false;

    // Reference на камеру игрока
    private Camera _playerCamera;

    // Reference на HideController для проверки скрытия
    private HideController _hideController;

    // Reference на FootstepAudio для воспроизведения звука
    private FootstepAudio _footstepAudio;

    private void Awake()
    {
        _playerCamera = GetComponentInChildren<Camera>();
        _hideController = GetComponent<HideController>();
        _footstepAudio = GetComponent<FootstepAudio>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (_isHidden) return;

        HandleMouseLook();
        HandleMovement();
    }

    private void HandleMouseLook()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        Vector2 delta = mouse.delta.ReadValue();
        _yaw += delta.x * mouseSensitivity;
        _pitch -= delta.y * mouseSensitivity;
        _pitch = Mathf.Clamp(_pitch, -90f, 90f);

        // Поворот тела по Y (направление движения)
        transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

        // Поворот камеры по X (вверх/вниз)
        if (_playerCamera != null)
        {
            _playerCamera.transform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }

    private void HandleMovement()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        bool isRunning = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        bool isSneaking = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;

        float speed = GetSpeed(isRunning, isSneaking);
        float currentStepLength = isSneaking ? stepLength * 0.7f : stepLength;

        // Получаем направление движения
        float moveX = keyboard.dKey.isPressed ? 1f : (keyboard.aKey.isPressed ? -1f : 0f);
        float moveZ = keyboard.wKey.isPressed ? 1f : (keyboard.sKey.isPressed ? -1f : 0f);
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized;

        if (moveDirection.sqrMagnitude < 0.01f) return;

        // Движение относительно поворота камеры
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 worldMoveDirection = (forward * moveZ + right * moveX).normalized;

        // Применяем движение
        transform.position += worldMoveDirection * speed * Time.deltaTime;

        // Проверка поверхности под ногами
        CheckSurface();

        // Таймер шагов
        _stepDistanceAccumulator += speed * Time.deltaTime;

        if (_stepDistanceAccumulator >= currentStepLength)
        {
            _stepDistanceAccumulator -= currentStepLength;
            EmitStep(isRunning, isSneaking);
        }
    }

    private float GetSpeed(bool isRunning, bool isSneaking)
    {
        if (isSneaking) return sneakSpeed;
        if (isRunning) return runSpeed;
        return walkSpeed;
    }

    private void EmitStep(bool isRunning, bool isSneaking)
    {
        // Определяем множитель поверхности
        float surfaceMultiplier = GetSurfaceMultiplier();

        if (isSneaking)
        {
            // Красться — радиус 0, не эмитим (или эмитим с радиусом из profile)
            NoiseEmitter.EmitSneakStep(transform.position);
        }
        else if (isRunning)
        {
            NoiseEmitter.EmitRunStep(transform.position, surfaceMultiplier);
        }
        else
        {
            NoiseEmitter.EmitWalkStep(transform.position, surfaceMultiplier);
        }

        // Воспроизвести звук шага
        _footstepAudio?.PlayStep(isRunning, isSneaking);
    }

    private void CheckSurface()
    {
        // Raycast вниз для определения поверхности
        if (Physics.Raycast(transform.position, Vector3.down, out var hit, 1.1f, surfaceLayer))
        {
            // Поверхность определена — в будущем можно использовать hit.collider.sharedMaterial
            // для выбора SurfaceProfile
            _currentSurfacePhysicMaterial = hit.collider.sharedMaterial;
        }
    }

    /// <summary>
    /// Получить множитель радиуса шума для текущей поверхности.
    /// По умолчанию 1f, если материал имеет SurfaceProfile — используем его.
    /// </summary>
    private float GetSurfaceMultiplier()
    {
        // Простая реализация: по умолчанию 1f
        // В будущем: raycast вниз → материал → SurfaceProfile → multiplier
        return 1f;
    }

    private PhysicsMaterial _currentSurfacePhysicMaterial;

    /// <summary>
    /// Вызывается HideController при входе в укрытие.
    /// </summary>
    public void SetHidden(bool hidden)
    {
        _isHidden = hidden;
        if (hidden)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Сброс yaw/pitch при выходе из укрытия
            _yaw = 0f;
            _pitch = 0f;
            transform.rotation = Quaternion.identity;
            
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
