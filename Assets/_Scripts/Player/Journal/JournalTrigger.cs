using UnityEngine;

public class JournalTrigger : MonoBehaviour
{
    [SerializeField] JournalEntry journalEntry;

    void UnlockEntry()
    {
        if (!journalEntry.isUnlocked) journalEntry.isUnlocked = true;
    }
}
