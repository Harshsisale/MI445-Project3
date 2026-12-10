using System.Collections.Generic;
using UnityEngine;

public class LightPost : MonoBehaviour
{
    [SerializeField] private Transform anchorPoint;
    [SerializeField] private PostType postType = PostType.Normal;
    [SerializeField] private PostColor colorType = PostColor.White;

    public enum PostType { Normal, End }
    public enum PostColor { White, Red, Blue, Green }

    public PostType Type => postType;
    public PostColor ColorType => colorType;

    /// Every enabled post in scene
    public static readonly List<LightPost> All = new List<LightPost>();

    /// True while at least one cable attached to post
    public bool IsConnected { get; private set; }

    /// World position where cables attach
    public Vector3 AnchorPosition => anchorPoint != null ? anchorPoint.position : transform.position;

    /// Registers post in static list when becomes active
    void OnEnable() => All.Add(this);

    /// Removes post from static list when disabled or destroyed
    void OnDisable() => All.Remove(this);

    /// Called by CableController to light/unlight post
    public void SetConnected(bool connected)
    {
        IsConnected = connected;
    }

    /// Same color, or either post is White (universal).
    public bool CanConnectTo(LightPost other)
    {
        return colorType == PostColor.White
            || other.colorType == PostColor.White
            || colorType == other.colorType;
    }
}