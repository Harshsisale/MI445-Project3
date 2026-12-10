using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using static LightPost;

public class CablePuzzleGroup : MonoBehaviour
{
    [SerializeField] private int totalCount = 3;

    [Header("Events")]
    public UnityEvent onSolved;
    public UnityEvent onBroken;

    private int currentCount;
    private bool isSolved;

    public void AddCount()
    {
        currentCount++;
        CheckCount();
    }

    public void RemoveCount()
    {
        currentCount = Mathf.Max(0, currentCount - 1);
        CheckCount();
    }

    private void CheckCount()
    {
        bool reached = totalCount > 0 && currentCount >= totalCount;
        if (reached == isSolved) return;

        isSolved = reached;
        if (isSolved) onSolved?.Invoke();
        else onBroken?.Invoke();
    }
}
