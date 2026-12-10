using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static LightPost;

public class CablePuzzleGroup : MonoBehaviour
{

    /// Set List of Cable Puzzles
    [SerializeField] private List<CablePuzzle> puzzles = new List<CablePuzzle>();




    [Header("Events")]
    public UnityEvent onSolved;
    public UnityEvent onBroken;
    private int currentCount;
    private bool isComplete;




    public void AddSolved()
    {
        currentCount++;
        CheckCount();
    }

    public void RemoveSolved()
    {
        currentCount = Mathf.Max(0, currentCount - 1);
        CheckCount();
    }

    private void CheckCount()
    {
        bool reached = puzzles.Count > 0 && currentCount >= puzzles.Count;
        if (reached == isSolved) return;

        isSolved = reached;
        if (isSolved) onSolved?.Invoke();
        else onBroken?.Invoke();
    }
}

