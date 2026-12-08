using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class PressurePlate : MonoBehaviour
{
    [SerializeField] private List<string> triggerTags = new List<string> { "Player" };
    [SerializeField] private UnityEvent onPressed;
    [SerializeField] private UnityEvent onLeft;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggerTags.Contains(other.tag)) return;

        onPressed.Invoke();
    }

    void OnTriggerExit2D(Collider2D other) 
    {
        if (!triggerTags.Contains(other.tag)) return;

        onLeft.Invoke();
    }
}