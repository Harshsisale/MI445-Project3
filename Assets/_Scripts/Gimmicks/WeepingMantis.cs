using UnityEngine;

[RequireComponent(typeof(RangeDetector), typeof(LightSensor))]
public class WeepingMantis : MonoBehaviour
{
    //[SerializeField] Transform player;
    //[SerializeField] LayerMask obstacleLayers;
    [SerializeField] float speed = 3f;
    [SerializeField] FadeToBlack fadeout;

    LightSensor sensor;
    Rigidbody2D rb;
    RangeDetector rangeDetector;

    void Awake()
    {
        sensor = GetComponent<LightSensor>();
        rb = GetComponent<Rigidbody2D>();
        rangeDetector = GetComponent<RangeDetector>();

        if (fadeout == null)
        {
            foreach (FadeToBlack candidate in FindObjectsByType<FadeToBlack>())
            {
                if (candidate.gameObject.scene == gameObject.scene)
                {
                    fadeout = candidate;
                    break;
                }
            }
        }
    }

    void FixedUpdate()
    {
        if (fadeout != null && fadeout.IsRespawning)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        sensor.DetectLight();
        bool inRange = rangeDetector.CheckRange();

        if (!inRange || sensor.IsLit)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer = (Vector2)rangeDetector.Target.position - rb.position;
        rb.linearVelocity = toPlayer.normalized * speed;
    }

    void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Player"))
        {
            TopDownPlayerController player = coll.gameObject.GetComponentInParent<TopDownPlayerController>();
            if (player == null) return;

            if (fadeout == null)
            {
                Debug.LogError("Weeping Mantis requires a FadeToBlack component in its scene.", this);
                return;
            }

            fadeout.Respawn(player);
        }
    }
}
