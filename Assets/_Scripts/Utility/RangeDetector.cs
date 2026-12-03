using UnityEngine;

public class RangeDetector : MonoBehaviour
{
    [SerializeField] Transform target;
    [Min(0f)] [SerializeField] private float enterRange = 10f;
    [Min(0f)] [SerializeField] private float exitRange = 15f;

    public Transform Target => target;
    public bool IsInRange { get; private set; }

    public bool CheckRange()
    {
        if (target == null)
        {
            IsInRange = false;
            return false;
        }

        float range = IsInRange ? exitRange : enterRange;
        float sqrDist = ((Vector2)target.position - (Vector2)transform.position).sqrMagnitude;
        
        if (sqrDist <= range * range)
        {
            IsInRange = true;
        }
        else
        {
            IsInRange = false;
        }

        return IsInRange;
    }
}
