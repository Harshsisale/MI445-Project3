using System.Runtime.InteropServices;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class GravSource : MonoBehaviour
{
    [SerializeField] private Collider2D coll;
    [Tooltip("The strength of the gravitational pull")]
    [SerializeField] private float pullForce = 5f;
    [Tooltip("Softening distance to prevent gravity from being infinite at 0. Higher value -> Lower max gravity. DO NOT MAKE THIS 0 FOR THE LOVE OF ALL GODS DEAD OR ALIVE.")]
    [SerializeField] private float minPullDistance = 2f;
    [Tooltip("How fast gravity falls off, exponentially")]
    [SerializeField] private float fallOffExponent = 2f;
    [Tooltip("How far from the source gravity begins to fall off. 0.25 means a quarter of the distance between center and outer radius")]
    [SerializeField][Range(0f, 1f)] private float fadeStartFraction = 0.25f;
    [SerializeField] private Transform pullSource;

    private float outerRadius;

    public float PullForce => pullForce;
    public float MinPullDistance => minPullDistance;
    public float FallOffExponent => fallOffExponent; 
    public float OuterRadius => outerRadius;
    public float FadeStart => outerRadius * fadeStartFraction; 
    public Transform PullSource => pullSource;
    

    void Awake()
    {
        coll = GetComponent<Collider2D>();
        
        if (pullSource == null) pullSource = this.transform;

        var circle = (CircleCollider2D)coll;
        float scale = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
        outerRadius = circle.radius * scale;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.TryGetComponent(out ThrustController ship);
            if (!ship.gravSources.Contains(this)) ship.gravSources.Add(this);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.TryGetComponent(out ThrustController ship);
            if (ship.gravSources.Contains(this)) ship.gravSources.Remove(this);
        }
    }
}
