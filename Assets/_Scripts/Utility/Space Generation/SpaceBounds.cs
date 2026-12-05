using UnityEngine;
using Unity.Cinemachine;

[DefaultExecutionOrder(-1000)] // wrap before camera/parallax scripts run in LateUpdate
public class SpaceBounds : MonoBehaviour
{
    public static SpaceBounds Instance { get; private set; }

    [Tooltip("Full dimensions of the world")]
    public Vector2 worldSize = new Vector2(500f, 500f);

    [Tooltip("The ship")]
    public Transform target;

    [Tooltip("Anything that must warp with the ship (just the camera for now)")]
    public Transform[] moveWithTarget;

    public CinemachineVirtualCameraBase cinemachineVirtualCamera;

    public event System.Action<Vector2> Wrapped;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (target == null) return;

        Vector2 playerPos = target.position;
        Vector2 halfWorldSize = worldSize * 0.5f;
        Vector2 offset = Vector2.zero;

        if (playerPos.x > halfWorldSize.x) 
        {
            offset.x = -worldSize.x;
        }
        else if (playerPos.x < -halfWorldSize.x) 
        {
            offset.x = worldSize.x;
        }

        if (playerPos.y > halfWorldSize.y)
        {
            offset.y = -worldSize.y;
        }
        else if (playerPos.y < -halfWorldSize.y)
        {
            offset.y = worldSize.y;
        }

        if (offset != Vector2.zero) ApplyOffset(offset);
    }

    void ApplyOffset(Vector2 offset)
    {
        Vector3 offsetAmount = offset;
        target.position += offsetAmount;
        foreach (var obj in moveWithTarget)
        {
            if (obj != null) 
            {
                obj.position += offsetAmount;
            }
        }

        Physics2D.SyncTransforms();
        if (cinemachineVirtualCamera != null) cinemachineVirtualCamera.OnTargetObjectWarped(target, offsetAmount);

        Wrapped?.Invoke(offset);
    }

    /// <summary>
    /// Shortest vector from a to b on the looping world. Use this for distance checks, 
    /// pickups near the seam, etc.
    /// </summary>
    public Vector2 ShortestDelta(Vector2 a, Vector2 b)
    {
        Vector2 delta = b - a;
        delta.x -= worldSize.x * Mathf.Round(delta.x / worldSize.x);
        delta.y -= worldSize.y * Mathf.Round(delta.y / worldSize.y);

        return delta;
    }
}