using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private CharacterController characterController;
    private Camera mainCamera; 
    private Animator animator;

    private float curSpeed = 1.0f;
    [Header("Movement Settings")]
    [SerializeField] private float initSpeed = 1.0f;
    [SerializeField] private float maxSpeed = 8.0f;
    [SerializeField] private float moveAccel = 1f;
    [SerializeField] private float rotationSpeed = 5.0f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 2.0f;
    [SerializeField] private float timeToJumpApex = 0.4f;

    //Movement variables
    float gravity;
    float initialJumpVelocity;

    Vector2 direction; //direction of movement - no gravity is applied here
    Vector3 velocity;

    bool jumpPressed = false;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        mainCamera = Camera.main;
        CalculateJumpVariables();

        InputManager.Instance.OnMoveEvent += OnMove;
        InputManager.Instance.OnJumpEvent += OnJump;
    }

    void OnValidate()
    {
        CalculateJumpVariables();
    }

    public void OnJump(bool pressed) => jumpPressed = pressed;
    public void OnMove(Vector2 movementDir) => direction = movementDir;

    void Update()
    {
        // Optionally, you can keep the debug ray
        Ray newRay = new Ray(transform.position, transform.forward);
        Debug.DrawRay(newRay.origin, newRay.direction * 10f, Color.red, 0.1f);
    }

    void FixedUpdate()
    {
        //apply movement
        Vector3 projectedMoveDir = ProjectedMoveDirection();
        UpdateCharacterVelocity(projectedMoveDir);

        characterController.Move(velocity * Time.fixedDeltaTime);
        
        animator.SetBool("Walking", direction != Vector2.zero);

        //apply rotation
        if (direction != Vector2.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(projectedMoveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Ocean"))
        {
            // Lose a life when colliding with the ocean
            GameManager.Instance.lives -= 1;
            Debug.Log("Collided with Ocean. Lost a life.");
        }
    }

    #region MovementCalculations
    private void UpdateCharacterVelocity(Vector3 projectedMoveDir)
    {
        if (direction == Vector2.zero) curSpeed = 0.0f;
        else if (curSpeed == 0.0f) curSpeed = initSpeed;
        else curSpeed = Mathf.MoveTowards(curSpeed, maxSpeed, moveAccel * Time.fixedDeltaTime);

        velocity.x = projectedMoveDir.x * curSpeed;
        velocity.z = projectedMoveDir.z * curSpeed;

        if (!characterController.isGrounded) velocity.y += gravity * Time.fixedDeltaTime;
        else velocity.y = CheckJump();
    }
    float CheckJump() => jumpPressed ? initialJumpVelocity : -characterController.skinWidth;
    void CalculateJumpVariables()
    {
        gravity = -(2 * jumpHeight) / Mathf.Pow(timeToJumpApex, 2);
        initialJumpVelocity = Mathf.Abs(gravity) * timeToJumpApex;
    }
    private Vector3 ProjectedMoveDirection()
    {
        Vector3 cameraFwd = mainCamera.transform.forward;
        Vector3 cameraRight = mainCamera.transform.right;

        cameraFwd.y = 0;
        cameraRight.y = 0;

        cameraFwd.Normalize();
        cameraRight.Normalize();

        return cameraFwd * direction.y + cameraRight * direction.x;
    }
    #endregion
}

