using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DetectionRangeView : MonoBehaviour
{
    [SerializeField] private Color safeColor = new Color(0f, 1f, 0.3f, 0.45f);
    [SerializeField] private Color detectedColor = new Color(1f, 0.1f, 0.1f, 0.6f);
    [SerializeField, Range(3, 60)] private int segments = 30; // 클수록 곡선이 매끄러움

    private RobotDetector detector;
    private Material material;

    private void Start()
    {
        detector = GetComponentInParent<RobotDetector>();
        material = GetComponent<MeshRenderer>().material;
        GetComponent<MeshFilter>().mesh = CreateFanMesh();
    }

    // RobotDetector의 Update에서 판정이 끝난 뒤 색을 바꿈
    private void LateUpdate()
    {
        material.color = detector.IsDetected ? detectedColor : safeColor;
    }

    private Mesh CreateFanMesh()
    {
        Vector3[] vertices = new Vector3[segments + 2];
        int[] triangles = new int[segments * 3];
        float halfAngle = detector.DetectionAngle * 0.5f;

        vertices[0] = Vector3.zero; // 부채꼴의 꼭짓점 = 로봇 위치

        // 왼쪽 끝부터 오른쪽 끝까지 호 위에 점을 찍음
        for (int i = 0; i <= segments; i++)
        {
            float angle = Mathf.Lerp(-halfAngle, halfAngle, i / (float)segments);
            vertices[i + 1] = Quaternion.AngleAxis(angle, Vector3.up)
                              * Vector3.forward * detector.DetectionRadius;
        }

        // 꼭짓점과 이웃한 두 점을 이어 삼각형을 만듦
        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        Mesh mesh = new Mesh { name = "DetectionFan" };
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }
}
