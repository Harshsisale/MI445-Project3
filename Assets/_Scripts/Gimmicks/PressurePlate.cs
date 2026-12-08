using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class PressurePlate : MonoBehaviour
{
    [SerializeField] private List<string> triggerTags = new List<string> { "Player" };
    [SerializeField] private UnityEvent onPressed;
    [SerializeField] private UnityEvent onLeft;
    [SerializeField] private int triggerCount = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!MatchesTag(other)) return;

        triggerCount++;
        if (triggerCount == 1) onPressed.Invoke();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!MatchesTag(other)) return;

        triggerCount = Mathf.Max(0, triggerCount - 1);
        if (triggerCount == 0) onLeft.Invoke();
    }

    private bool MatchesTag(Collider2D other)
    {
        foreach (string tag in triggerTags)
        {
            if (other.CompareTag(tag)) return true;
        }
        return false;
    }
}