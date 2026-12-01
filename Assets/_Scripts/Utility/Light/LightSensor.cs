using UnityEngine;
using UnityEngine.Events;

public class LightSensor : MonoBehaviour
{
    [Tooltip("Total brightness needed to count for a trigger.")]
    [Min(0.01f)] [SerializeField] float litThreshold = 1f;

    public UnityEvent onBecameLit;
    public UnityEvent onBecameDark;

    public float LightLevel { get; private set; }
    public bool IsLit { get; private set; }

    void FixedUpdate()
    {
        DetectLight();
    }

    public void DetectLight()
    {
        float total = 0f;
        foreach (LightEmitter emitter in LightEmitter.ActiveLights)
        {
            total += emitter.GetBrightness(transform.position);
        }
        LightLevel = total;

        bool isLit = total >= litThreshold;
        if (isLit == IsLit) return;

        IsLit = isLit;
        
        if (isLit) onBecameLit?.Invoke();
        else onBecameDark?.Invoke();
    }

    public void DebugLightLit()
    {
        Debug.Log("Lit!");
    }
    public void DebugLightDark()
    {
        Debug.Log("Dark!");
    }
}
