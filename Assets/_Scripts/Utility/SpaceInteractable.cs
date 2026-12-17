using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SpaceInteractable : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] JournalEntry journalEntry;
    public Collider2D interactionCollider;
    public float interactionDistance = 2;

    [TextArea]
    public string message = "You can't land here."; //Message if no level transition
    public string relandMessage = "I've already lit up this planet...";
    public LevelTransition levelTransition;
    public PlanetLoader planetLoader;
    [SerializeField] private string planetSceneName;

    public bool ShowsInteractionMessage => planetLoader != null
        ? planetLoader.IsPlanetCleared(planetSceneName)
        : levelTransition == null;

    [Header("Aura")]
    public GameObject aura;
    public float pulseSpeed = 3f;
    public float pulseSize = 5f;
    
    private Light2D auraLight;
    private float originalAuraIntensity;
    private bool highlighted; 


    private void Awake()
    {
        if (aura != null)
        {
            auraLight = aura.GetComponentInChildren<Light2D>(true);
            if (auraLight != null)
                originalAuraIntensity = auraLight.intensity;

            aura.SetActive(false);
        }
    }

    private void Update()
    {
        if (highlighted == true && auraLight != null)
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseSize; // Equation for the pulsing effect
            auraLight.intensity = Mathf.Max(0f, originalAuraIntensity * pulse);
        }
    }

    public float GetDistance(Vector2 shipPosition)
    {
        if (interactionCollider == null ||
            !interactionCollider.enabled ||
            !interactionCollider.gameObject.activeInHierarchy)
        {
            return Mathf.Infinity;
        }

        Vector2 closestPoint =
            interactionCollider.ClosestPoint(shipPosition);

        return Vector2.Distance(shipPosition, closestPoint);
    }

    public bool IsInRange(Vector2 shipPosition)
    {
        return isActiveAndEnabled &&
               GetDistance(shipPosition) <= interactionDistance;
    }

    public void SetHighlighted(bool value)
    {
        highlighted = value;

        if (aura != null)
        {
            aura.SetActive(value);

            if (!value && auraLight != null)
                auraLight.intensity = originalAuraIntensity;
        }
    }

    public void Interact(Typewriter typewriter)
    {
        if (planetLoader != null)
        {
            if (planetLoader.IsPlanetCleared(planetSceneName))
                typewriter.showMessage(relandMessage);
            else
                planetLoader.LoadPlanet(planetSceneName);
        }
        else if (levelTransition != null)
            levelTransition.loadLevel();
        else
            typewriter.showMessage(message);

        if (journalEntry != null)
            UnlockEntry();
    }

    void UnlockEntry()
    {
        if (!journalEntry.isUnlocked) journalEntry.isUnlocked = true;
    }

    private void OnDisable()
    {
        SetHighlighted(false);
    }
}
