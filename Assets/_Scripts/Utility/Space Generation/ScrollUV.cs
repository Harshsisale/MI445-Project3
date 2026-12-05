using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class ScrollUV : MonoBehaviour
{
    [Tooltip("Determines the base scroll speed")]
    [SerializeField][Range(0f, 1f)] private float scrollRatio = 0.2f;
    [SerializeField] private Transform playerTransform;

    private Material spaceMat;
    private Vector2 uvPerUnit;

    void Awake()
    {
        spaceMat = GetComponent<MeshRenderer>().material;
    }

    void Start()
    {
        Vector2 worldSize = SpaceBounds.Instance.worldSize;
        Vector2 tilingSize = spaceMat.mainTextureScale;
        Vector3 quadSize = transform.lossyScale;

        float desiredX = scrollRatio * tilingSize.x / quadSize.x;
        float desiredY = scrollRatio * tilingSize.y / quadSize.y;

        uvPerUnit = new Vector2(SnapUVToWorldWarp(desiredX, worldSize.x), SnapUVToWorldWarp(desiredY, worldSize.y));
    }

    static float SnapUVToWorldWarp(float desired, float worldLength)
    {
        if (desired <= 0f) return 0f;

        int laps = Mathf.Max(1, Mathf.RoundToInt(desired * worldLength));
        return laps / worldLength;
    }

    void LateUpdate()
    {
        Vector3 playerPos = playerTransform.position;
        transform.position = new Vector3(playerPos.x, playerPos.y, transform.position.z); // keep the quad's depth
        spaceMat.mainTextureOffset = new Vector2(playerPos.x * uvPerUnit.x, playerPos.y * uvPerUnit.y);
    }

    void OnDestroy()
    {
        if (spaceMat != null) Destroy(spaceMat);
    }
}