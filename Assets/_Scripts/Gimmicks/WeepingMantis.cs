using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RangeDetector), typeof(LightSensor))]
public class WeepingMantis : MonoBehaviour
{
    //[SerializeField] Transform player;
    //[SerializeField] LayerMask obstacleLayers;
    [SerializeField] float speed = 3f;
    [SerializeField] SceneManagement sceneManagement;
    [SerializeField] FadeToBlack fadeout;

    LightSensor sensor;
    Rigidbody2D rb;
    RangeDetector rangeDetector;

    void Awake()
    {
        sensor = GetComponent<LightSensor>();
        rb = GetComponent<Rigidbody2D>();
        rangeDetector = GetComponent<RangeDetector>();

        sceneManagement = FindAnyObjectByType<SceneManagement>();
    }

    void FixedUpdate()
    {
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
            sceneManagement.ReloadActiveScene();
        }
    }
}
