using System.Collections.Generic;
using UnityEngine;

public class ThrustController : MonoBehaviour
{
    public ThrustStats thrustStats;
    public ThrustStats slowedThrustStats;
    private ThrustStats currentStats;

    public List<GravSource> gravSources = new List<GravSource>();

    private Rigidbody2D rb;
    public static Transform Instance;

    [SerializeField] private float turnSpeed = 360f;
    [Tooltip("Drag will only slow you down to this speed. Anything above 0, and the ship can drift forever. Keep it below max walk speed.")]
    [SerializeField] private float minDragSpeed = 0f; 
    [SerializeField] private LayerMask overlapLayer;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentStats = thrustStats;

        Instance = this.transform;
    }

    void FixedUpdate()
    {
        currentStats = IsOverlapping() ? slowedThrustStats : thrustStats;

        FaceCursor();
        Move();

        ApplyPullForce();
    }

    private void Move()
    {
        float maxSpeed = InputManager.boostHeld ? currentStats.MaxRunSpeed : currentStats.MaxWalkSpeed;
        InputManager.HandleVibration();

        Vector2 velocity = rb.linearVelocity;
        float speed = velocity.magnitude;

        if (InputManager.propelHeld)
        {
            Vector2 forward = Quaternion.Euler(0f, 0f, rb.rotation) * Vector2.up;
            Vector2 newVelocity = velocity + forward * currentStats.Acceleration * Time.fixedDeltaTime;

            velocity = Vector2.ClampMagnitude(newVelocity, Mathf.Max(maxSpeed, speed));
        }
        
        float dragFloor = InputManager.propelHeld ? maxSpeed : minDragSpeed;
        float newSpeed = velocity.magnitude;
        float dragSpeed = newSpeed - currentStats.Drag * Time.fixedDeltaTime;
        
        if (newSpeed > dragFloor)
        {
            velocity = velocity / newSpeed * Mathf.Max(dragFloor, dragSpeed);
        }

        rb.linearVelocity = velocity;
    }

    private void FaceCursor()
    {
        Vector2 aim = InputManager.GetAimDirection(transform.position);

        // -90 because the sprite points up
        float targetAngle = Mathf.Atan2(aim.y, aim.x) * Mathf.Rad2Deg - 90f;

        float newAngle = turnSpeed > 0f ? Mathf.MoveTowardsAngle(rb.rotation, targetAngle, turnSpeed * Time.fixedDeltaTime) : targetAngle;

        rb.MoveRotation(newAngle);
    }

    private void ApplyPullForce()
    {
        if (gravSources.Count == 0) { return; }

        Vector2 totalPullForce = Vector2.zero;

        // Pull direction
        foreach (var gravSource in gravSources)
        {
            if (gravSource == null) continue;


            Vector2 toGravSource = (Vector2)gravSource.PullSource.position - rb.position;
            float distance = toGravSource.magnitude;

            if (distance >= gravSource.OuterRadius) { continue; }  // beyond influence

            float softEdge = gravSource.MinPullDistance;
            float gravFallOff = distance * distance + softEdge * softEdge;
            float forceStrength = gravSource.PullForce / Mathf.Pow(gravFallOff, gravSource.FallOffExponent * 0.5f);  // magic math bs
                     
            float edge = 1f - Mathf.InverseLerp(gravSource.FadeStart, gravSource.OuterRadius, distance);
            forceStrength *= Mathf.SmoothStep(0f, 1f, edge) * distance / Mathf.Sqrt(gravFallOff);

            totalPullForce += toGravSource / Mathf.Max(distance, 0.001f) * forceStrength;
        }

        rb.AddForce(totalPullForce, ForceMode2D.Force);
    }

    private bool IsOverlapping()
    {
        float radius = 0.3f;
        Collider2D overlapCheck = Physics2D.OverlapCircle(transform.position, radius, overlapLayer);

        if (overlapCheck != null)
        {
            return true;
        }
        return false;
    }

    void OnCollisionEnter2D(Collision2D other) 
    {
        rb.linearVelocity = Vector2.zero; //maybe change this later?
    }
}