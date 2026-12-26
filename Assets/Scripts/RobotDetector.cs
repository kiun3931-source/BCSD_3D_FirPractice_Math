using UnityEngine;

public class RobotDetector : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField, Range(1f, 180f)] private float detectionAngle = 60f; // 좌우 합계

    public bool IsDetected { get; private set; }

    private void Update()
    {
        bool detected = CanSeePlayer();

        // 상태가 바뀌는 순간에만 출력
        if (detected != IsDetected)
            Debug.Log(detected ? "플레이어 발각!" : "플레이어를 놓침");

        IsDetected = detected;
    }

    private bool CanSeePlayer()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f; // 높이 차이는 무시

        // ① 거리: 제곱끼리 비교
        if (toPlayer.sqrMagnitude > detectionRadius * detectionRadius) return false;

        // ② 전방: 내적이 0 이하이면 옆이나 뒤
        Vector3 dir = toPlayer.normalized;
        if (Vector3.Dot(transform.forward, dir) <= 0f) return false;

        // ③ 시야각: 외적 크기 = sinθ
        float crossMagnitude = Vector3.Cross(transform.forward, dir).magnitude;
        float sinAngle = Mathf.Sin(detectionAngle * 0.5f * Mathf.Deg2Rad);
        return crossMagnitude <= sinAngle;
    }

    // 감지 범위를 부채꼴로 표시 (초록 = 안전, 빨강 = 발각)
    private void OnDrawGizmos()
    {
        Gizmos.color = IsDetected ? Color.red : Color.green;

        const int segments = 20;
        Vector3 origin = transform.position + Vector3.up * 0.05f;
        Vector3 previous = origin;

        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.Lerp(-detectionAngle * 0.5f, detectionAngle * 0.5f, i / (float)segments);
            Vector3 point = origin + Quaternion.AngleAxis(angle, Vector3.up) * transform.forward * detectionRadius;
            Gizmos.DrawLine(previous, point);
            previous = point;
        }
        Gizmos.DrawLine(previous, origin);
    }
}