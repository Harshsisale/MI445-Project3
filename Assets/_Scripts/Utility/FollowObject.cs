using UnityEngine;

public class FollowObject : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset;
    [SerializeField] private bool distanceFollow;
    [SerializeField] private float followSpeed = 5f;

    void LateUpdate()
    {
        if (player == null) return;

        GoToTarget();    
    }

    void GoToTarget()
    {
        Vector3 targetPosition = player.position + offset;
        if (distanceFollow)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
        }
        else
        {
            transform.position = targetPosition;
        }
    }
}
