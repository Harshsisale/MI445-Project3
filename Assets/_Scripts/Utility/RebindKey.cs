using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System;

public class RebindKey : MonoBehaviour
{
    private const string SaveKey = "input_rebinds";

    [Tooltip("The name of the action this is supposed to bind. Must match the control map")]
    [SerializeField] private string actionName;
    [Tooltip("Index of binding within the action. Eg: Boost[0] is shift, Boost[1] is right trigger")]
    [SerializeField] private int bindingIdx = 0;
    [SerializeField] private TMP_Text keyLabel;

    private InputAction inputAction;
    private InputActionRebindingExtensions.RebindingOperation rebindOperation;

    public static bool IsRebinding { get; private set; }

    void Start()
    {
        inputAction = InputManager.playerInput.actions[actionName];
        RefreshLabel();
    }

    void Update()
    {
        if (rebindOperation == null) return;

        bool cancel =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.selectButton.wasPressedThisFrame);

        if (cancel) rebindOperation.Cancel();
    }

    public void StartRebinding()
    {
        if (rebindOperation != null) return;

        IsRebinding = true;

        inputAction.Disable();                                  // An action needs to be disable while being rebound

        string currentPath = inputAction.bindings[bindingIdx].effectivePath;
        bool isGamepad = currentPath.StartsWith("<Gamepad>");

        keyLabel.text = "Press a key... (Esc/Select to cancel)";

        var op = inputAction.PerformInteractiveRebinding(bindingIdx)
            .WithControlsExcluding("<Keyboard>/escape")
            .WithControlsExcluding("<Gamepad>/select")
            .WithControlsExcluding("<Mouse>/position")
            .WithControlsExcluding("<Mouse>/delta")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(_ => FinishRebinding(true))
            .OnCancel(_ => FinishRebinding(false));

        if (isGamepad)
        {
            op.WithControlsHavingToMatchPath("<Gamepad>");
        }
        else
        {
            op.WithControlsHavingToMatchPath("<Keyboard>");
            op.WithControlsHavingToMatchPath("<Mouse>");
        }

        rebindOperation = op.Start();
            
    }

    // For defaults, apparently. So fancy
    public void ResetBinding()
    {
        inputAction.RemoveBindingOverride(bindingIdx);
        
        SaveBinding();
        RefreshLabel();

    }

    private void FinishRebinding(bool save)
    {
        rebindOperation.Dispose();
        rebindOperation = null;
        inputAction.Enable();

        if (save) SaveBinding();
        RefreshLabel();

        IsRebinding = false;
    }

    void RefreshLabel()
    {
        keyLabel.text = inputAction.GetBindingDisplayString(bindingIdx);
    }

    private static void SaveBinding()
    {
        string json = InputManager.playerInput.actions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public static void LoadSaved()
    {
        string json = PlayerPrefs.GetString(SaveKey, "");
        if (!string.IsNullOrEmpty(json))
        {
            InputManager.playerInput.actions.LoadBindingOverridesFromJson(json);
        }
    }

    void OnDisable()
    {
        if (rebindOperation != null) rebindOperation.Cancel();
    }

    void OnDestroy() 
    {
        if (rebindOperation != null)
        {
            rebindOperation.Dispose();
            inputAction.Enable();
        }    

        IsRebinding = false;
    }
}
