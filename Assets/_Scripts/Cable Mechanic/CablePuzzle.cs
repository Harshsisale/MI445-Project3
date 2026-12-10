using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static LightPost;

public class CablePuzzle : MonoBehaviour
{
    [SerializeField] private LightPost endA;
    [SerializeField] private LightPost endB;

    [Header("Events")]
    public UnityEvent onSolved;
    public UnityEvent onBroken;

    /// Every enabled puzzle in  scene
    public static readonly List<CablePuzzle> All = new List<CablePuzzle>();

    public LightPost EndA => endA;
    public LightPost EndB => endB;

    /// True while two ends are connected
    public bool IsSolved { get; private set; }

    /// Registers puzzle so CableController can find
    void OnEnable() => All.Add(this);

    /// Unregisters puzzle when disabled/destroyed
    void OnDisable() => All.Remove(this);

    /// Called by CableController whenever cables change
    public void SetSolved(bool solved)
    {
        if (solved == IsSolved) return;

        IsSolved = solved;
        if (solved) onSolved?.Invoke();
        else onBroken?.Invoke();
    }

    /// Warns if assigned posts aren't set to End type
    void OnValidate()
    {
        if (endA != null && endA.Type != PostType.End)
            Debug.LogWarning($"{name}: End A ({endA.name}) is not set to PostType.End", this);
        if (endB != null && endB.Type != PostType.End)
            Debug.LogWarning($"{name}: End B ({endB.name}) is not set to PostType.End", this);
        if (endA != null && endB != null && endA.ColorType != endB.ColorType)
            Debug.LogWarning($"{name}: End A and End B are different colors", this);
    }
}