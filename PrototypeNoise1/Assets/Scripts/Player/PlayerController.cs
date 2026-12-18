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

    [Header("Step Intervals (seconds)")]
    [Tooltip("Интервал шага при ходьбе")]
    public float walkStepInterval = 0.55f;

    [Tooltip("Интервал шага при беге")]
    public float runStepInterval = 0.32f;

    [Tooltip("Интервал шага при движении красться")]
    public float crouchStepInterval = 0.9f;

    [Header("Surface Detection")]
    [Tooltip("Layer для определения поверхности под ногами")]
    public LayerMask surfaceLayer = 1 << 3;

    [Tooltip("Расстояние рейкаста для определения поверхности (м)")]
    public float surfaceRaycastDistance = 1.1f;

    // Состояние
    private float _yaw = 0f;
    private float _pitch = 0f;
    private float _stepTimer = 0f;
    private bool _isHidden = false;

    // Reference на камеру игрока
    private Camera _playerCamera;
    private Transform _cameraTransform;

    // Reference на HideController для проверки скрытия
    private HideController _hideController;

    // Reference на FootstepAudio для воспроизведения звука
    private FootstepAudio _footstepAudio;

    // Reference на NoiseHUD для обновления шкалы
    private NoiseHUD _noiseHud;

    private void Awake()
    {
        // Ищем камеру: сначала как дочерний объект, потом как Main Camera
        _playerCamera = GetComponentInChildren<Camera>();
        if (_playerCamera == null)
        {
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                _playerCamera = mainCam;
            }
        }
        _cameraTransform = _playerCamera != null ? _playerCamera.transform : null;

        _hideController = GetComponent<HideController>();
        _footstepAudio = GetComponent<FootstepAudio>();
        _noiseHud = GetComponent<NoiseHUD>();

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
        if (_cameraTransform != null)
        {
            _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }

    private void HandleMovement()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        bool isRunning = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        bool isSneaking = keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed;

        float speed = GetSpeed(isRunning, isSneaking);

        // Получаем направление движения
        float moveX = keyboard.dKey.isPressed ? 1f : (keyboard.aKey.isPressed ? -1f : 0f);
        float moveZ = keyboard.wKey.isPressed ? 1f : (keyboard.sKey.isPressed ? -1f : 0f);
        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ).normalized;

        if (moveDirection.sqrMagnitude < 0.01f)
        {
            // Нет движения — сбрасываем таймер шагов
            _stepTimer = 0f;
            return;
        }

        // Движение относительно поворота камеры
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 worldMoveDirection = (forward * moveZ + right * moveX).normalized;

        // Применяем движение
        transform.position += worldMoveDirection * speed * Time.deltaTime;

        // Time-based step timer
        float stepInterval = isSneaking ? crouchStepInterval : (isRunning ? runStepInterval : walkStepInterval);
        _stepTimer += Time.deltaTime;

        // Обновляем шкалу шума в HUD
        int mode = isSneaking ? 0 : (isRunning ? 2 : 1);
        _noiseHud?.SetMovementMode(mode);

        if (_stepTimer >= stepInterval)
        {
            _stepTimer = 0f;
            EmitStep(isRunning, isSneaking, speed);
        }
    }

    private float GetSpeed(bool isRunning, bool isSneaking)
    {
        if (isSneaking) return sneakSpeed;
        if (isRunning) return runSpeed;
        return walkSpeed;
    }

    private void EmitStep(bool isRunning, bool isSneaking, float speed)
    {
        // M3: Эмитим только при фактическом движении (скорость > порога)
        if (speed < 0.05f) return;

        if (isSneaking)
        {
            // M3: Красться = 0 на любой поверхности — событие не публикуется
            return;
        }

        // Определяем множитель поверхности
        float surfaceMultiplier = GetSurfaceMultiplier();

        if (isRunning)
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

    /// <summary>
    /// Рейкаст вниз для определения поверхности.
    /// Ищет NoiseSurface компонент на объекте под ногами.
    /// Если не найден — возвращает 1f.
    /// </summary>
    private float GetSurfaceMultiplier()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out var hit, surfaceRaycastDistance, surfaceLayer))
        {
            // Пробуем NoiseSurface компонент
            var noiseSurface = hit.collider.GetComponent<NoiseSurface>();
            if (noiseSurface != null)
            {
                return noiseSurface.GetStepMultiplier();
            }
        }

        // Дефолт: нет профиля поверхности = без множителя
        return 1f;
    }

    /// <summary>
    /// Вызывается HideController при входе в укрытие.
    /// </summary>
    public void SetHidden(bool hidden)
    {
        _isHidden = hidden;
        if (hidden)
        {
            // Синхронизируем _yaw/_pitch с текущим поворотом тела/камеры
            // чтобы при выходе из укрытия управление не ломалось.
            _yaw = transform.eulerAngles.y;
            _pitch = _cameraTransform != null ? _cameraTransform.localEulerAngles.x : 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Синхронизируем _yaw с реальным поворотом тела после выхода из укрытия.
            _yaw = transform.eulerAngles.y;
            _pitch = _cameraTransform != null ? _cameraTransform.localEulerAngles.x : 0f;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    /// <summary>
    /// Телепортировать камеру вместе с игроком.
    /// Вызывается HideableSpot при входе/выходе из укрытия.
    /// </summary>
    public void TeleportCamera(Vector3 position, Quaternion rotation)
    {
        if (_cameraTransform != null)
        {
            _cameraTransform.position = position;
            _cameraTransform.rotation = rotation;
        }
    }
}
