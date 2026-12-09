using UnityEngine;

public class PuzzleTest : MonoBehaviour
{
    /// Hook this to On Solved
    public void OnSolved()
    {
        Debug.Log("PUZZLE SOLVED!", this);
    }

    /// Hook this to On Broken
    public void OnBroken()
    {
        Debug.Log("Puzzle broken.", this);
    }
}