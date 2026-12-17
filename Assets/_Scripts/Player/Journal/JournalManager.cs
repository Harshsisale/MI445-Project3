using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JournalManager : MonoBehaviour
{
    [SerializeField] private GameObject journal;    
    [SerializeField] private JournalEntry[] entries;
    [SerializeField] private int activeEntryIdx = 0;
    
    [SerializeField] private Image entryImage;
    [SerializeField] private TMP_Text entryTitleText;
    [SerializeField] private TMP_Text entryDataText;

    [SerializeField] private Sprite lockedEntrySprite;
    [SerializeField] private string lockedEntryTitleText;
    [SerializeField] private string lockedEntryText;

    private int maxEntryCount;

    public static bool JournalActive { get; private set; }

    void Awake()
    {
        journal.SetActive(false);
        activeEntryIdx = 0;
        maxEntryCount = entries.Length;

        for (int entryIdx = 0; entryIdx < maxEntryCount; entryIdx++)
        {
            entries[entryIdx].isUnlocked = entries[entryIdx].unlockOnAwake;
        }
    }

    void Update()
    {
        if (InputManager.journalPressed)
        {
            if (journal != null) ToggleJournal();
        }

        NavigateJournal();
    }

    void NavigateJournal()
    {
        if (!JournalActive) return;

        if (InputManager.navigateRightPressed)          // right input
        {
            activeEntryIdx = (activeEntryIdx + 1) % entries.Length;
        }
        else if (InputManager.navigateLeftPressed)      // left input
        {
            activeEntryIdx = (activeEntryIdx - 1 + entries.Length) % entries.Length;
        }

        SetEntryData();
    }

    void SetEntryData()
    {   
        if (!entries[activeEntryIdx].isUnlocked)
        {
            entryImage.sprite = lockedEntrySprite;
            entryTitleText.text = lockedEntryTitleText;
            entryDataText.text = lockedEntryText;
        }
        else
        {
            JournalEntry activeEntry = entries[activeEntryIdx];

            entryImage.sprite = activeEntry.entryImage;
            entryTitleText.text = activeEntry.entryTitle;
            entryDataText.text = activeEntry.entryData;
        }
    }

    void ToggleJournal()
    {
        JournalActive = !JournalActive;

        if (JournalActive)
        {
            if (journal != null) journal.SetActive(true);
        }
        else
        {
            if (journal != null) journal.SetActive(false);
        }
    }
}
