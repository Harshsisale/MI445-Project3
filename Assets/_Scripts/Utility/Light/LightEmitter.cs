using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This script goes on anything that emits light. It does *not* emit light itself, but acts as a detectable object for stuff that does
/// Customize the shape of the Collider attached to this game object to the size of the light. 
/// Circle collider for 
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class LightEmitter : MonoBehaviour
{
    static readonly HashSet<LightEmitter> activeLights = new HashSet<LightEmitter>();
    static readonly RaycastHit2D[] hitBuffer = new RaycastHit2D[1];
    public static IReadOnlyCollection<LightEmitter> ActiveLights => activeLights;

    [SerializeField] private bool isEverywhere;     // This light exists in the entire scene, used for the global light
    [SerializeField] private Collider2D areaCollider;       // Area covered by this light

    [Min(0f)] public float brightness = 1f;         // How bright this light is

    [Header("Fall-off")]
    [SerializeField] bool hasFalloff = true;        // Does this light fall off?
    [Range(0f, 1f)] [SerializeField] float falloffStrength = 0.5f;
    [Min(0f)] [SerializeField] float innerDistance = 1f;
    [Min(0f)] [SerializeField] float outerDistance = 5f;

    [Header("Walls")]
    [SerializeField] LayerMask obstacleLayers;      // Stuff that obstructs the light

    void Reset() => areaCollider = GetComponent<Collider2D>();
    void OnEnable() => activeLights.Add(this);
    void OnDisable() => activeLights.Remove(this);

    public float GetBrightness(Vector2 point)
    {
        if (isEverywhere) return brightness;

        if (areaCollider == null || !areaCollider.isActiveAndEnabled || !areaCollider.OverlapPoint(point))
            return 0f;

        Vector2 origin = transform.position;
        float strength = brightness;

        if (hasFalloff)
        {
            float distance = Vector2.Distance(origin, point);
            if (distance >= outerDistance) return 0f;

            if (distance > innerDistance)
            {
                // 1 at inner, 0 at outer
                float t = 1f - Mathf.InverseLerp(innerDistance, outerDistance, distance);

                float curve = Mathf.Lerp(0.25f, 0.75f, falloffStrength);
                float exponent = Mathf.Log(1f - curve) / Mathf.Log(curve);

                strength *= Mathf.Pow(t, exponent);
            }
        }

        ContactFilter2D filter = new ContactFilter2D {useTriggers = false};
        filter.SetLayerMask(obstacleLayers);

        return Physics2D.Linecast(point, origin, filter, hitBuffer) > 0 ? 0f : strength;
    }
}
