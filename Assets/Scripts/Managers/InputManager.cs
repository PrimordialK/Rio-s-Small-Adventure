using UnityEngine;

public class InputManager : Singleton<InputManager>, InputSystem_Actions.IPlayerActions
{
    private InputSystem_Actions input;
    public event System.Action<Vector2> OnMoveEvent;
    public event System.Action<bool> OnJumpEvent;
    public event System.Action OnAttackEvent;
    public event System.Action<bool> OnSprintEvent;
    public event System.Action OnPickUpEvent;
    public event System.Action<bool> OnAimEvent; // bool: true when aiming, false when released



    #region Input Action Callbacks
    public void OnAttack(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
            OnAttackEvent?.Invoke();
    }

    public void OnCrouch(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        //throw new System.NotImplementedException();
    }

    public void OnInteract(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        // Fire the event when the interact button is pressed
        
    }

    public void OnJump(UnityEngine.InputSystem.InputAction.CallbackContext context) => OnJumpEvent?.Invoke(context.ReadValueAsButton());
    public void OnLook(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        //throw new System.NotImplementedException();
    }

    public void OnMove(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
        {
            OnMoveEvent?.Invoke(context.ReadValue<Vector2>());
            return;
        }

        OnMoveEvent?.Invoke(Vector2.zero);
    }
    public void OnDeath(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        
    }

    public void OnNext(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        //throw new System.NotImplementedException();
    }

    public void OnPrevious(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        //throw new System.NotImplementedException();
    }

    public void OnDrop(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {

    }
    public void OnDefend(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
       
    }
    public void OnSprint(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        OnSprintEvent?.Invoke(context.ReadValueAsButton());
    }

    public void OnPickUp(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
            OnPickUpEvent?.Invoke();
    }

    public void OnAim(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (context.started)
            OnAimEvent?.Invoke(true);
        else if (context.canceled)
            OnAimEvent?.Invoke(false);
    }
    #endregion

    #region Input Callback Setup
    void Awake()
    {
        input = new InputSystem_Actions();
        input.Player.SetCallbacks(this);

        // If not using SetCallbacks, you can also do:
        // input.Player.PickUp.started += OnPickUp;
        // input.Player.PickUp.performed += OnPickUp;
        // input.Player.Aim.started += OnAim;
        // input.Player.Aim.canceled += OnAim;
    }
    void OnEnable()
    {
        input.Enable();
    }
    void OnDisable()
    {
        input.Disable();
    }

    void OnDestroy()
    {
        input.Dispose();
    }
    #endregion

    
    
}

