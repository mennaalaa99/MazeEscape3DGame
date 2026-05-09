using UnityEngine;
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 15f;
    public float gravity = -9.81f;
    public float smoothTime = 0.1f;
    public Animator animator;
    public Transform cameraTransform;
    private CharacterController characterController;
    private Vector3 velocity;
    private Vector3 currentMove;
    private Vector3 moveVelocity;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        if (animator == null)
            animator = GetComponent<Animator>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        Move();
    }

    void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 targetMove = forward * v + right * h;
        if (targetMove.magnitude > 1f)
            targetMove.Normalize();

        currentMove = Vector3.SmoothDamp(
            currentMove,
            targetMove,
            ref moveVelocity,
            smoothTime
        );

        characterController.Move(
            currentMove * moveSpeed * Time.deltaTime
        );
       

        // الجاذبية
        if (characterController.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);

        // الأنيميشن بس بدون تدوير الشخصية ✅
        bool isMoving = targetMove.magnitude > 0.1f;
        
        if (animator != null)
            animator.SetBool("isRunning", isMoving);
    }
}