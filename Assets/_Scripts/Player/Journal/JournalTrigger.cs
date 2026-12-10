using UnityEngine;

public class JournalTrigger : MonoBehaviour
{
    [SerializeField] JournalEntry journalEntry;

    public void UnlockEntry()
    {
        if (!journalEntry.isUnlocked) journalEntry.isUnlocked = true;
    }
}
