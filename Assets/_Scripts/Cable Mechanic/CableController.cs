using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CableController : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactRange = 1.5f;
    [SerializeField] private float cableGrabDistance = 0.5f;
    [SerializeField] private Transform cableOrigin;

    [Header("Cable Look")]
    [SerializeField] private Material cableMaterial;
    [SerializeField] private float cableWidth = 0.08f;
    [SerializeField] private Color cableColor = new Color(0.45f, 0.35f, 1f, 1f);
    [SerializeField] private int sortingOrder = 10;
    [SerializeField] private string sortingLayerName = "Player";

    [Header("Cable Light")]
    [SerializeField] private bool emitLight = true;
    [SerializeField] private Color lightColor = new Color(0.45f, 0.35f, 1f, 1f);
    [SerializeField] private float lightIntensity = 1f;
    [SerializeField] private float lightFalloffSize = 1.5f;
    [SerializeField][Range(0f, 1f)] private float lightFalloffStrength = 0.5f;

    [SerializeField] private LayerMask obstacleLayers = ~0;
    private readonly RaycastHit2D[] obstacleHits = new RaycastHit2D[16];

    /// Cable between two posts. A is outgoing end, B is incoming end
    private class Segment
    {
        public LightPost a;
        public LightPost b;
        public LineRenderer line;
    }

    private readonly List<Segment> lockedSegments = new List<Segment>();

    private LightPost heldFromPost;
    private LineRenderer heldLine;
    private Light2D heldLight;
    private Material runtimeMaterial;

    /// Picks material used for cables
    void Awake()
    {
        runtimeMaterial = cableMaterial != null
            ? cableMaterial
            : new Material(Shader.Find("Sprites/Default"));
    }

    /// Reads input each frame, keeps carried cable following player
    void Update()
    {
        if (InputManager.interactPressed) TryConnect();
        if (InputManager.dropCablePressed) HandleDrop();
        UpdateHeldLine();
    }

    /// Called when Interact pressed
    /// If not holding cable, picks up from nearest valid post. If holding cable, tries to lock to nearest valid post
    private void TryConnect()
    {
        if (heldFromPost == null)
        {
            LightPost post = FindNearestPost(p => !HasOutgoing(p));
            if (post != null) StartHolding(post);
        }
        else
        {
            LightPost post = FindNearestPost(p => p != heldFromPost && !HasIncoming(p) && !WouldCreateLoop(heldFromPost, p) && !CrossesLockedCable(heldFromPost.AnchorPosition, p.AnchorPosition, heldFromPost, p) && !HitsObstacle(heldFromPost.AnchorPosition, p.AnchorPosition, heldFromPost, p));
            if (post != null) LockHeldCableTo(post);
        }
    }

    /// Begins carrying new cable from given post. Creates line/light & marks post as connected
    private void StartHolding(LightPost post)
    {
        heldFromPost = post;
        heldLine = CreateLine(out heldLight);
        post.SetConnected(true);
    }

    /// Locks currently held cable between posts, records as finished segment
    /// If target post can still send out cable, player carries new cable. Otherwise player stops carrying
    private void LockHeldCableTo(LightPost post)
    {
        heldLine.SetPosition(0, heldFromPost.AnchorPosition);
        heldLine.SetPosition(1, post.AnchorPosition);
        UpdateLightShape(heldLight, heldFromPost.AnchorPosition, post.AnchorPosition);

        lockedSegments.Add(new Segment { a = heldFromPost, b = post, line = heldLine });
        post.SetConnected(true);

        if (HasOutgoing(post))
        {
            heldFromPost = null;
            heldLine = null;
            heldLight = null;
        }
        else
        {
            heldFromPost = post;
            heldLine = CreateLine(out heldLight);
        }
    }

    /// Called when drop button pressed
    /// If player is standing on finished cable, it is removed. Otherwise, current cable being held (if any) dropped
    private void HandleDrop()
    {
        Segment underPlayer = FindSegmentUnderPlayer();
        if (underPlayer != null)
        {
            RemoveSegment(underPlayer);
            return;
        }

        DropHeldCable();
    }

    /// Destroys cable being carried. Used automatically when held cable crosses another cable/hits collider
    private void DropHeldCable()
    {
        if (heldFromPost == null) return;

        Destroy(heldLine.gameObject);
        heldLine = null;
        heldLight = null;

        LightPost post = heldFromPost;
        heldFromPost = null;

        RefreshPostConnected(post);
    }

    /// Deletes finished cable and updates lit state of posts at both ends
    private void RemoveSegment(Segment seg)
    {
        lockedSegments.Remove(seg);
        Destroy(seg.line.gameObject);

        RefreshPostConnected(seg.a);
        RefreshPostConnected(seg.b);
    }

    /// Returns finished cable closest to player, as long as within cableGrabDistance
    private Segment FindSegmentUnderPlayer()
    {
        Segment best = null;
        float bestDist = cableGrabDistance;
        Vector2 playerPos = transform.position;

        foreach (Segment s in lockedSegments)
        {
            float d = DistanceToSegment(playerPos, s.a.AnchorPosition, s.b.AnchorPosition);
            if (d <= bestDist) { bestDist = d; best = s; }
        }
        return best;
    }

    /// Shortest distance from point p to line segment a-b
    private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float lenSq = ab.sqrMagnitude;
        if (lenSq < 0.0001f) return Vector2.Distance(p, a);

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
        return Vector2.Distance(p, a + ab * t);
    }

    /// Sets a connected post's state
    private void RefreshPostConnected(LightPost post)
    {
        if (post == null) return;
        post.SetConnected(IsPostUsed(post) || post == heldFromPost);
    }

    /// True if finished cable attached to post
    private bool IsPostUsed(LightPost post)
    {
        foreach (Segment s in lockedSegments)
            if (s.a == post || s.b == post) return true;
        return false;
    }

    /// True if post already has one outgoing cable
    private bool HasOutgoing(LightPost post)
    {
        foreach (Segment s in lockedSegments)
            if (s.a == post) return true;
        return false;
    }

    /// True if post already has one incoming cable
    private bool HasIncoming(LightPost post)
    {
        foreach (Segment s in lockedSegments)
            if (s.b == post) return true;
        return false;
    }

    /// Follows post's outgoing cable, returns the post at the other end
    private LightPost GetNext(LightPost post)
    {
        foreach (Segment s in lockedSegments)
            if (s.a == post) return s.b;
        return null;
    }

    /// Checks if connecting cable will make loop
    private bool WouldCreateLoop(LightPost from, LightPost to)
    {
        LightPost current = to;
        int guard = lockedSegments.Count + 1;

        while (current != null && guard-- > 0)
        {
            if (current == from) return true;
            current = GetNext(current);
        }
        return false;
    }

    /// Checks if connecting cable crosses finished cable
    private bool CrossesLockedCable(Vector2 start, Vector2 end, LightPost ignoreA, LightPost ignoreB)
    {
        foreach (Segment s in lockedSegments)
        {
            if (s.a == ignoreA || s.b == ignoreA || s.a == ignoreB || s.b == ignoreB) continue;

            if (SegmentsIntersect(start, end, s.a.AnchorPosition, s.b.AnchorPosition))
                return true;
        }
        return false;
    }

    /// Checks if cable hits a collider
    private bool HitsObstacle(Vector2 start, Vector2 end, LightPost ignoreA, LightPost ignoreB)
    {
        ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(obstacleLayers);

        int count = Physics2D.Linecast(start, end, filter, obstacleHits);
        for (int i = 0; i < count; i++)
        {
            Collider2D col = obstacleHits[i].collider;

            if (col.transform.IsChildOf(transform)) continue;

            LightPost post = col.GetComponentInParent<LightPost>();
            if (post != null && (post == ignoreA || post == ignoreB)) continue;

            return true;
        }
        return false;
    }

    /// True if segment p1-p2 properly crosses segment p3-p4
    private static bool SegmentsIntersect(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
    {
        float d1 = Cross(p4 - p3, p1 - p3);
        float d2 = Cross(p4 - p3, p2 - p3);
        float d3 = Cross(p2 - p1, p3 - p1);
        float d4 = Cross(p2 - p1, p4 - p1);
        return d1 * d2 < 0f && d3 * d4 < 0f;
    }

    /// 2D cross product
    private static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

    /// Returns the closest eligible post within interactRange 
    private LightPost FindNearestPost(System.Func<LightPost, bool> isEligible)
    {
        LightPost best = null;
        float bestDist = interactRange;

        foreach (LightPost post in LightPost.All)
        {
            if (!isEligible(post)) continue;

            float d = Vector2.Distance(transform.position, post.AnchorPosition);
            if (d <= bestDist) { bestDist = d; best = post; }
        }
        return best;
    }

    /// Drops cable if crosses finished cable or collider. Otherwise, stretches cable from start post to player
    private void UpdateHeldLine()
    {
        if (heldLine == null) return;

        Vector3 start = heldFromPost.AnchorPosition;
        Vector3 end = cableOrigin.position;

        if (CrossesLockedCable(start, end, heldFromPost, null) || HitsObstacle(start, end, heldFromPost, null))
        {
            DropHeldCable();
            return;
        }

        heldLine.SetPosition(0, start);
        heldLine.SetPosition(1, end);
        UpdateLightShape(heldLight, start, end);
    }

    /// Creates new cable GameObject with LineRenderer 
    private LineRenderer CreateLine(out Light2D light)
    {
        GameObject go = new GameObject("CableSegment");
        LineRenderer lr = go.AddComponent<LineRenderer>();

        lr.useWorldSpace = true;
        lr.positionCount = 2;
        lr.startWidth = cableWidth;
        lr.endWidth = cableWidth;
        lr.numCornerVertices = 4;
        lr.numCapVertices = 4;
        lr.sharedMaterial = runtimeMaterial;
        lr.startColor = cableColor;
        lr.endColor = cableColor;
        lr.sortingLayerName = sortingLayerName;
        lr.sortingOrder = sortingOrder;

        light = emitLight ? CreateLight(go.transform) : null;
        return lr;
    }

    /// Creates freeform Light2D as child of given cable object
    private Light2D CreateLight(Transform parent)
    {
        GameObject go = new GameObject("CableLight");
        go.transform.SetParent(parent, false);

        Light2D l = go.AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Freeform;
        l.color = lightColor;
        l.intensity = lightIntensity;
        l.shapeLightFalloffSize = lightFalloffSize;
        l.falloffIntensity = lightFalloffStrength;
        return l;
    }

    /// Reshapes cable's light so the glow follows the cable
    private void UpdateLightShape(Light2D l, Vector3 a, Vector3 b)
    {
        if (l == null) return;

        a.z = 0f;
        b.z = 0f;

        Vector3 dir = b - a;
        if (dir.sqrMagnitude < 0.0001f) return;

        dir.Normalize();
        float half = Mathf.Max(cableWidth * 0.5f, 0.05f);
        Vector3 n = new Vector3(-dir.y, dir.x, 0f) * half;

        l.SetShapePath(new[] { a + n, b + n, b - n, a - n });
    }
}