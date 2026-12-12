using UnityEngine;

/// <summary>
/// Патруль жильца: вайпоинты, паузы на точках.
/// Может переключаться между патрулем и движением к цели.
/// </summary>
public class ResidentPatrol : MonoBehaviour
{
    [Header("Waypoints")]
    [Tooltip("Точки патруля (пустые GameObjects в сцене)")]
    public Transform[] waypoints;

    [Header("Patrol Settings")]
    [Tooltip("Время паузы на точке патруля (сек)")]
    public float pauseTime = 2f;

    [Tooltip("Скорость патруля (м/с)")]
    public float patrolSpeed = 1.5f;

    [Header("Investigate Settings")]
    [Tooltip("Скорость исследования (м/с)")]
    public float investigateSpeed = 2.5f;

    // Состояние
    private int _currentWaypointIndex = 0;
    private float _pauseTimer = 0f;
    private bool _movingToTarget = false;
    private Vector3 _targetPosition;
    private bool _isPaused = false;

    private void Update()
    {
        if (_isPaused)
        {
            _pauseTimer -= Time.deltaTime;
            if (_pauseTimer <= 0f)
            {
                _isPaused = false;
            }
            return;
        }

        if (_movingToTarget)
        {
            MoveToTarget();
        }
        else
        {
            PatrolToNextWaypoint();
        }
    }

    /// <summary>
    /// Движение к произвольной точке (для Investigate).
    /// Вызывается каждый кадр!
    /// </summary>
    public void MoveTo(Vector3 target, bool useInvestigateSpeed = false)
    {
        _movingToTarget = true;
        _targetPosition = target;
    }

    /// <summary>
    /// Вернуть к патрулю.
    /// </summary>
    public void ResumePatrol()
    {
        _movingToTarget = false;
    }

    private void MoveToTarget()
    {
        float speed = investigateSpeed;
        Vector3 direction = (_targetPosition - transform.position).normalized;

        // Движение вперёд
        float step = speed * Time.deltaTime;
        transform.position += direction * step;

        // Поворот к цели
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }

        // Проверка: дошли?
        float distance = Vector3.Distance(transform.position, _targetPosition);
        if (distance < 0.3f)
        {
            _movingToTarget = false;
            _pauseTimer = 1f; // Короткая пауза на точке
            _isPaused = true;
        }
    }

    private void PatrolToNextWaypoint()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform target = waypoints[_currentWaypointIndex];
        Vector3 direction = (target.position - transform.position).normalized;

        // Движение
        float step = patrolSpeed * Time.deltaTime;
        transform.position += direction * step;

        // Поворот
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }

        // Проверка: дошли?
        float distance = Vector3.Distance(transform.position, target.position);
        if (distance < 0.5f)
        {
            // Пауза на точке
            _isPaused = true;
            _pauseTimer = pauseTime;

            // Следующая точка
            _currentWaypointIndex = (_currentWaypointIndex + 1) % waypoints.Length;
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        // Рисуем вайпоинты
        for (int i = 0; i < waypoints.Length; i++)
        {
            var wp = waypoints[i];
            if (wp == null) continue;

            Gizmos.color = i == _currentWaypointIndex ? Color.yellow : Color.green;
            Gizmos.DrawWireSphere(wp.position, 0.3f);

            // Линии между вайпоинтами
            if (i < waypoints.Length - 1 && waypoints[i + 1] != null)
            {
                Gizmos.color = new Color(0, 1, 0, 0.3f);
                Gizmos.DrawLine(wp.position, waypoints[i + 1].position);
            }
            else
            {
                // Замыкаем на первый
                if (waypoints[0] != null)
                {
                    Gizmos.color = new Color(0, 1, 0, 0.3f);
                    Gizmos.DrawLine(wp.position, waypoints[0].position);
                }
            }
        }
    }
#endif
}
