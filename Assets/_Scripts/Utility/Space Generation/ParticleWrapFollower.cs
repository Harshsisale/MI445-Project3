using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleWrapFollower : MonoBehaviour
{
    private ParticleSystem ps;
    private ParticleSystem.Particle[] buffer;
    private bool subscribed;

    void Awake()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void Start()
    {
        if (SpaceBounds.Instance == null)
        {
            Debug.LogWarning("ParticleWrapFollower: no SpaceBounds in the scene.", this);
            return;
        }

        SpaceBounds.Instance.Wrapped += OnWrapped;
        subscribed = true;
    }

    void OnDestroy()
    {
        if (subscribed && SpaceBounds.Instance != null)
        {
            SpaceBounds.Instance.Wrapped -= OnWrapped;
        }
    }

    private void OnWrapped(Vector2 offset)
    {
        int max = ps.main.maxParticles;
        if (buffer == null || buffer.Length < max)
        {
            buffer = new ParticleSystem.Particle[max];
        }

        int count = ps.GetParticles(buffer);
        Vector3 shift = offset;

        for (int i = 0; i < count; i++)
        {
            buffer[i].position += shift;
        }

        ps.SetParticles(buffer, count);
    }
}