
using System;
using UnityEngine;
using UnityEngine.Events;

public enum SequenceInput { Up, Down, Left, Right, Interact, DropCable }

public class CheatCode : MonoBehaviour
{
    [SerializeField] private SequenceInput[] sequence;
    [SerializeField] private float timeout = 2f;
    [SerializeField] private bool ignoreWhilePaused = true;
    [SerializeField] private UnityEvent onCompleted;

    private int progress = 0;
    private float lastPressTime;

    void Update()
    {
        if (sequence == null || sequence.Length == 0) return;
        if (ignoreWhilePaused && PauseManager.IsPaused) return;

        if (timeout > 0 && Time.unscaledTime - lastPressTime > timeout)
        {
            progress = 0;
        }

        foreach (SequenceInput input in Enum.GetValues(typeof(SequenceInput)))
        {
            if (IsPressed(input)) CountInput(input);
        }
    }

    void CountInput(SequenceInput input)
    {
        lastPressTime = Time.unscaledTime;

        if (input == sequence[progress])
        {
            progress++;
        }
        else
        {
            progress = input == sequence[0] ? 1 : 0;
        }

        if (progress == sequence.Length)
        {
            progress = 0;
            onCompleted.Invoke();
        }
    }

    bool IsPressed(SequenceInput input)
    {
        switch (input)
        {
            case SequenceInput.Up:        
                return InputManager.navigateUpPressed;
            case SequenceInput.Down:      
                return InputManager.navigateDownPressed;
            case SequenceInput.Left:      
                return InputManager.navigateLeftPressed;
            case SequenceInput.Right:     
                return InputManager.navigateRightPressed;
            case SequenceInput.Interact:  
                return InputManager.interactPressed;
            case SequenceInput.DropCable: 
                return InputManager.dropCablePressed;

            default:                      
                return false;
        }
    }
}
