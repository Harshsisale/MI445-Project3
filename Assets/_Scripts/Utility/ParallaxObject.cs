using UnityEngine;

[DefaultExecutionOrder(200)]
public class ParallaxObject : MonoBehaviour
{
    [SerializeField][Range(0f, 1f)] private float scroll = 0.2f;
    [Tooltip("Draws the 8 neighboring copies so the object never pops when it swaps to the next tile. " +
             "Turn on if the object is large relative to (world size x scroll). ")]
    [SerializeField] private bool drawNeighborCopies = false;

    private Transform mainCam;
    private Vector2 basePos;
    private bool isCopy;
    private Transform[] copies;

    private static readonly Vector2Int[] Neighbors =
    {
        new Vector2Int(-1, -1), new Vector2Int(0, -1), new Vector2Int(1, -1),
        new Vector2Int(-1,  0),                        new Vector2Int(1,  0),
        new Vector2Int(-1,  1), new Vector2Int(0,  1), new Vector2Int(1,  1),
    };

    void Start()
    {
        if (isCopy) return;

        mainCam = Camera.main.transform;
        basePos = transform.position;
        WarnIfTooBig();

        if (drawNeighborCopies && scroll > 0.0001f)
        {
            copies = new Transform[Neighbors.Length];
            for (int i = 0; i < copies.Length; i++)
            {
                GameObject go = Instantiate(gameObject, transform.parent);
                go.name = name + " (copy)";
                go.GetComponent<ParallaxObject>().isCopy = true;
                copies[i] = go.transform;
            }
        }
    }

    void LateUpdate()
    {
        if (isCopy) return;

        Vector2 camPos = mainCam.position;
        Vector2 relativePos = basePos - camPos * scroll;
        Vector2 tile = Vector2.zero;

        if (scroll > 0.0001f)
        {
            tile = SpaceBounds.Instance.worldSize * scroll;
            relativePos.x -= tile.x * Mathf.Round(relativePos.x / tile.x);
            relativePos.y -= tile.y * Mathf.Round(relativePos.y / tile.y);
        }

        float z = transform.position.z;
        Vector2 pos = camPos + relativePos;
        transform.position = new Vector3(pos.x, pos.y, z);

        if (copies != null)
        {
            for (int i = 0; i < copies.Length; i++)
            {
                copies[i].position = new Vector3(
                    pos.x + Neighbors[i].x * tile.x,
                    pos.y + Neighbors[i].y * tile.y,
                    z);
            }
        }
    }

    void WarnIfTooBig()
    {
        Renderer r = GetComponentInChildren<Renderer>();
        Camera cam = Camera.main;
        if (r == null || cam == null || scroll <= 0.0001f) return;

        Vector2 tile = SpaceBounds.Instance.worldSize * scroll;
        Vector2 size = r.bounds.size;
        float screenH = cam.orthographicSize * 2f;
        float screenW = screenH * cam.aspect;

        if (size.x > tile.x || size.y > tile.y)
        {
            Debug.LogWarning($"{name} is larger than one parallax tile ({tile.x:0}x{tile.y:0}); copies would overlap. ", this);
        }
        else if (!drawNeighborCopies && (size.x + screenW > tile.x || size.y + screenH > tile.y))
        {
            Debug.LogWarning($"{name} will visibly pop when swapping tiles. Enable drawNeighborCopies.", this);
        }
    }
}