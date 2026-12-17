using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Journal Entry", menuName = "Journal/Journal Entry")]
public class JournalEntry : ScriptableObject 
{
    public string entryTitle;
    public string entryData;
    public Sprite entryImage;
    public bool unlockOnAwake;
    public bool isUnlocked;


}
