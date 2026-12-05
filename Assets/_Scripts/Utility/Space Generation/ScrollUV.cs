using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ScrollUV : MonoBehaviour
{
    [Tooltip("Determines the base scroll speed")]
    [SerializeField][Range(0f, 1f)] private float scrollFactor = 1f;
    [Tooltip("Higher parallax factor means slower relative movement")]
    [SerializeField] private float parallaxFactor = 5f;
    [SerializeField] private Transform playerTransform;

    private Material spaceMat;
    private Vector2 uvPerUnit;

    void Awake()
    {
        spaceMat = GetComponent<MeshRenderer>().material;
    }

    void Start()
    {
        float desired = scrollFactor / parallaxFactor;
        Vector2 world = SpaceBounds.Instance.worldSize;
        uvPerUnit = new Vector2(SnapUVToWorldWarp(desired, world.x), SnapUVToWorldWarp(desired, world.y));
    }

    static float SnapUVToWorldWarp(float desired, float worldLength)
    {
        int laps = Mathf.Max(1, Mathf.RoundToInt(desired * worldLength));
        return laps / worldLength;
    }

    void LateUpdate()
    {
        Vector3 p = playerTransform.position;
        transform.position = new Vector3(p.x, p.y, transform.position.z); // keep the quad's depth
        spaceMat.mainTextureOffset = new Vector2(p.x * uvPerUnit.x, p.y * uvPerUnit.y);
    }

    void OnDestroy()
    {
        if (spaceMat != null) Destroy(spaceMat);
    }
}