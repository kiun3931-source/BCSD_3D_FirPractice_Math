using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float turnSpeed = 720f; // 초당 회전 각도

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private CharacterController controller;
    private Animator animator;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    private void OnEnable() => moveAction.action.Enable();
    private void OnDisable() => moveAction.action.Disable();

    private void Update()
    {
        // W/S = y(+1/-1), D/A = x(+1/-1)
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 direction = new Vector3(input.x, 0f, input.y);

        // SimpleMove는 중력과 deltaTime을 자동으로 적용
        controller.SimpleMove(direction * moveSpeed);

        bool isMoving = direction.sqrMagnitude > 0.01f;
        if (isMoving)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        // 0 = 대기, 1 = 달리기
        animator.SetFloat(SpeedHash, isMoving ? 1f : 0f);
    }
}
