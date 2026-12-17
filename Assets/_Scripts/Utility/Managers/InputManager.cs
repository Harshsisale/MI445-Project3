using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static PlayerInput playerInput;

    public static Vector2 movement;
    public static Vector2 cursor;
    public static Vector2 navigateUI;
    private Vector2 previousNavigateUI;

    public static bool usingGamepad;
    
    private static Vector2 stickAim;
    private static Vector2 lastAimDirection = Vector2.right;
    private const float AimDeadzone = 0.2f;

    // Player
    private InputAction moveAction;
    private InputAction dropCableAction;
    
    public static bool dropCablePressed;

    // Ship
    private InputAction boostAction;
    private InputAction propelAction;
    private InputAction journalAction;
    private InputAction mapAction;
    
    public static bool boostHeld;
    public static bool propelHeld;
    public static bool journalPressed;
    public static bool mapPressed;

    // General
    private InputAction interactAction;
    private InputAction cursorPos;
    private InputAction aimAction;
    private InputAction pauseAction;
    private InputAction navigateUIAction;

    public static bool interactPressed;
    public static bool pausePressed;

    public static bool navigateRightPressed;
    public static bool navigateLeftPressed;
    public static bool navigateUpPressed;
    public static bool navigateDownPressed;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
        boostAction = playerInput.actions["Boost"];
        propelAction = playerInput.actions["Propel"];

        interactAction = playerInput.actions["Interact"];
        dropCableAction = playerInput.actions["DropCable"];

        cursorPos = playerInput.actions["Cursor"];
        aimAction = playerInput.actions["Aim"];

        pauseAction = playerInput.actions["Pause"];
        journalAction = playerInput.actions["Journal"];
        mapAction = playerInput.actions["Map"];
        navigateUIAction = playerInput.actions["NavigateUI"];
    }

    private void Update()
    {
        movement = moveAction.ReadValue<Vector2>();
        cursor = cursorPos.ReadValue<Vector2>();
        stickAim = aimAction.ReadValue<Vector2>();

        boostHeld = boostAction.IsPressed();
        propelHeld = propelAction.IsPressed();
        
        interactPressed = interactAction.WasPressedThisFrame();
        dropCablePressed = dropCableAction != null && dropCableAction.WasPressedThisFrame();

        if (!RebindKey.IsRebinding) pausePressed = pauseAction.WasPressedThisFrame();
        journalPressed = journalAction.WasPressedThisFrame();
        mapPressed = mapAction.WasPressedThisFrame();

        navigateUI = navigateUIAction.ReadValue<Vector2>();
        GetUINavigation();

        if (stickAim.sqrMagnitude > AimDeadzone * AimDeadzone) 
            usingGamepad = true;
        else if (Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 0.1) 
            usingGamepad = false;
    }

    public static Vector2 GetAimDirection(Vector3 origin)
    {
        if (usingGamepad)
        {
            if (stickAim.sqrMagnitude > AimDeadzone * AimDeadzone)
            {
                lastAimDirection = stickAim.normalized;
            }
            return lastAimDirection;
        }

        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(cursor);
        Vector2 dir = (Vector2)(mouseWorldPos - origin);

        if (dir.sqrMagnitude > 0.001f)
        {
            lastAimDirection = dir.normalized;
        }
        return lastAimDirection;
    }

    public static void HandleVibration()
    {
        if (Gamepad.current == null) return;

        if (propelHeld && boostHeld) Gamepad.current.SetMotorSpeeds(0.05f, 0.1f);
        else if (propelHeld) Gamepad.current.SetMotorSpeeds(0.015f, 0.015f);
        else Gamepad.current.ResetHaptics();
    }

    private void GetUINavigation()
    {
        navigateRightPressed = navigateUI.x > 0.1f && previousNavigateUI.x <= 0.1f;
        navigateLeftPressed = navigateUI.x < -0.1f && previousNavigateUI.x >= -0.1f;

        navigateUpPressed = navigateUI.y > 0.1f && previousNavigateUI.y <= 0.1f;
        navigateDownPressed = navigateUI.y < -0.1f && previousNavigateUI.y >= -0.1f;

        previousNavigateUI = navigateUI;
    }

    private void OnDisable()
    {
        if (Gamepad.current != null) Gamepad.current.ResetHaptics();
    }
}