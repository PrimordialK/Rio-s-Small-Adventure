using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;
using UnityEngine.ProBuilder.MeshOperations;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviour
{
    private CharacterController characterController;
    private Camera mainCamera;
    private Animator animator;

    private float curSpeed = 1.0f;
    [Header("Movement Settings")]
    [SerializeField] private float initSpeed = 1.0f;
    [SerializeField] private float rotationSpeed = 5.0f;
    [SerializeField] private float sprintSpeed = 5.0f;

    [Header("Jump Settings")]
    [SerializeField] private float jumpHeight = 2.0f;
    [SerializeField] private float timeToJumpApex = 0.4f;
    [SerializeField] private int maxJumpCount = 1;  
    private int jumpCount = 1;

    [Header("Barrel HoldPoint")]
    [SerializeField] private Transform holdPoint; // Assign in inspector (e.g., an empty GameObject on the player)

    [Header("LaunchPad Settings")]
    [SerializeField] private float wasLaunchedBeforeReset = 1.0f; // Duration to consider the player as launched
    //Movement variables
    float gravity;
    float initialJumpVelocity;

    Vector2 direction; //direction of movement - no gravity is applied here
    Vector3 velocity;

    bool jumpPressed = false;
    
    private bool Sprinting = false;
    private bool wasLaunched = false;

    private Transform currentPlatform;
    private Vector3 lastPlatformPosition;

    // Add this field to track the launch pad
    private LaunchPad launchPadInContact;

    // Add these fields at the top
    private Barrel heldBarrel;
    [SerializeField] private float throwForce = 10f;

    private bool isAiming = false;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        mainCamera = Camera.main;
        CalculateJumpVariables();

        InputManager.Instance.OnAttackEvent += OnAttack;
        InputManager.Instance.OnMoveEvent += OnMove;
        InputManager.Instance.OnJumpEvent += OnJump;
        InputManager.Instance.OnSprintEvent += OnSprint;
        InputManager.Instance.OnPickUpEvent += OnPickUp;
        InputManager.Instance.OnAimEvent += OnAim;
    }

    void OnValidate()
    {
        CalculateJumpVariables();
    }
    #region BarrelPickup
    // Modify TryPickUp to store the barrel reference
    public void TryPickUp(Barrel barrel)
    {
        if (holdPoint != null && barrel != null)
        {
            barrel.PickUp(holdPoint);
            heldBarrel = barrel;
        }
    }
    #endregion


    // Add this method to handle throwing
    public void ThrowHeldBarrel()
    {
        if (heldBarrel != null)
        {
            // Aim direction: forward from player/camera
            Vector3 aimDirection = mainCamera.transform.forward;
            heldBarrel.Throw(aimDirection * throwForce);
            heldBarrel = null;
            if (animator != null)
                animator.SetTrigger("Throw");
        }
    }

    public void OnAttack()
    {
        ThrowHeldBarrel();
    }


    public void OnJump(bool pressed)
    {
        jumpPressed = pressed;
        if (pressed && jumpCount < maxJumpCount)
        {
            jumpCount++;
            if (animator != null)
            {
                animator.SetTrigger("Jump");
            }

            // Launch if on launch pad and jump is pressed
            if (launchPadInContact != null)
            {
                Launch(launchPadInContact.GetLaunchVelocity());
                Debug.Log("Launched from LaunchPad!");
            }

            // Start coroutine to reset jumpCount when grounded
            StartCoroutine(ResetJumpCountCoroutine());
        }
    }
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

        // Move with platform
        if (currentPlatform != null)
        {
            Vector3 platformDelta = currentPlatform.position - lastPlatformPosition;
            characterController.Move(platformDelta);
            lastPlatformPosition = currentPlatform.position;
        }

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
        if (hit.gameObject.CompareTag("MovingPlatform"))
        {
            if (currentPlatform != hit.transform)
            {
                currentPlatform = hit.transform;
                lastPlatformPosition = currentPlatform.position;
            }
        }
        else
        {
            currentPlatform = null;
        }

        // Track launch pad contact
        if (hit.gameObject.CompareTag("LaunchPad"))
            launchPadInContact = hit.gameObject.GetComponent<LaunchPad>();
        else if (launchPadInContact != null && !hit.gameObject.CompareTag("LaunchPad"))
            launchPadInContact = null;

        if (hit.gameObject.CompareTag("Ocean"))
        {
            GameManager.Instance.lives -= 1;
            Debug.Log("Collided with Ocean. Lost a life.");
        }
    }

    #region MovementCalculations
    private void UpdateCharacterVelocity(Vector3 projectedMoveDir)
    {
        if (direction == Vector2.zero) curSpeed = 0.0f;
        else if (curSpeed == 0.0f) curSpeed = Sprinting ? sprintSpeed : initSpeed;
        else curSpeed = Sprinting ? sprintSpeed : initSpeed;

        // If airborne and launched from a launchpad, use launchpad's X/Z velocity
        if (wasLaunched)
        {
            Vector3 launchVelocity = launchPadInContact.GetLaunchVelocity();
            velocity.x = launchVelocity.x;
            velocity.z = launchVelocity.z;

            // Reset the launch state after a duration
            StartCoroutine(ResetLaunchState());
        }
        else
        {
            velocity.x = projectedMoveDir.x * curSpeed;
            velocity.z = projectedMoveDir.z * curSpeed;
        }
       
        if (!characterController.isGrounded)
                velocity.y += gravity * Time.fixedDeltaTime;
            else
                velocity.y = CheckJump();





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

    public void Launch(Vector3 launchVelocity)
    {
        wasLaunched = true;
        velocity = launchVelocity;
    }

    public void OnSprint(bool isSprinting)
    {
        if (animator != null)
            animator.SetBool("Sprinting", isSprinting);
        Sprinting = isSprinting;



    }

    private System.Collections.IEnumerator ResetLaunchState()
    {
        // Wait for the specified duration before resetting launch state
        yield return new WaitForSeconds(wasLaunchedBeforeReset);
        wasLaunched = false;
    }

    private System.Collections.IEnumerator ResetJumpCountCoroutine()
    {
        // Wait until the player is grounded, then reset jumpCount
        while (!characterController.isGrounded)
        {
            yield return null;
        }
        jumpCount = 1;
    }

    #region BarrelMethods
    private void OnPickUp()
    {
        Barrel barrel = FindClosestBarrel();
        Debug.Log("Trying to pick up barrel: " + (barrel != null));
        if (barrel != null && heldBarrel == null)
        {
            TryPickUp(barrel);
            Debug.Log("Picked up barrel!");
        }
    }

    private void OnAim(bool aiming)
    {
        isAiming = aiming;
        if (animator != null)
            animator.SetBool("Aiming", isAiming);
        // Optionally show/hide aiming UI here
    }

    // Example helper to find the closest barrel
    private Barrel FindClosestBarrel()
    {
        // Use the new API and no sorting for performance
        Barrel[] barrels = GameObject.FindObjectsByType<Barrel>(FindObjectsSortMode.None);
        Barrel closest = null;
        float minDist = 2.0f; // pickup range
        foreach (var barrel in barrels)
        {
            float dist = Vector3.Distance(transform.position, barrel.transform.position);
            if (dist < minDist && barrel.transform.parent == null)
            {
                closest = barrel;
                minDist = dist;
            }
        }
        return closest;
    }
    #endregion 
}

