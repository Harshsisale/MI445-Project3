using UnityEngine;

[DefaultExecutionOrder(200)]
public class ParallaxObject : MonoBehaviour
{
    [SerializeField][Range(0f, 1f)] private float scroll = 0.2f;

    private Transform mainCam;
    private Vector2 basePos;

    void Start()
    {
        mainCam = Camera.main.transform;
        basePos = transform.position;
    }

    void LateUpdate()
    {
        Vector2 camPos = mainCam.position;
        Vector2 relativePos = basePos - camPos * scroll;

        if (scroll > 0.0001f)
        {
            Vector2 tile = SpaceBounds.Instance.worldSize * scroll;
            relativePos.x -= tile.x * Mathf.Round(relativePos.x / tile.x);
            relativePos.y -= tile.y * Mathf.Round(relativePos.y / tile.y);
        }

        transform.position = new Vector3(camPos.x + relativePos.x, camPos.y + relativePos.y, transform.position.z);
    }
}
