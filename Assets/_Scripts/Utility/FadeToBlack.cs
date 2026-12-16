using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class FadeToBlack : MonoBehaviour
{
    [Tooltip("A separate Canvas with the CanvasGroup component, and a solid-black Panel covering the entire screen as a child")]
    [SerializeField] private CanvasGroup fadeOverlay; 
    [Tooltip("How long the fade sequence lasts")]   
    [SerializeField] private float fadeDuration = 0.7f;

    [Tooltip("Minimum time to stay completely black after teleporting.")]
    [Min(0f)] [SerializeField] private float minimumBlackDuration = 0.2f;
    [Tooltip("How long the player and camera must remain still before revealing the scene.")]
    [Min(0.01f)] [SerializeField] private float cameraStableDuration = 0.15f;
    [Tooltip("Maximum camera movement in world units per second to count as settled.")]
    [Min(0.001f)] [SerializeField] private float cameraSettleSpeed = 0.01f;
    [Tooltip("Safety limit if another camera effect keeps moving indefinitely.")]
    [Min(0.1f)] [SerializeField] private float maximumBlackDuration = 5f;

    public bool IsRespawning { get; private set; }

    private TopDownPlayerController respawnPlayer;
    private Rigidbody2D playerBody;
    private Vector3 startingPosition;

    void Start()
    {
        // Capture the scene's original spawn before the player can move.
        foreach (TopDownPlayerController candidate in FindObjectsByType<TopDownPlayerController>())
        {
            if (candidate.gameObject.scene == gameObject.scene)
            {
                respawnPlayer = candidate;
                playerBody = candidate.GetComponent<Rigidbody2D>();
                startingPosition = candidate.transform.position;
                break;
            }
        }
    }

    public void Respawn(TopDownPlayerController player)
    {
        if (IsRespawning) return;

        if (player == null || player != respawnPlayer || playerBody == null || fadeOverlay == null)
        {
            Debug.LogError("FadeToBlack requires a player with a Rigidbody2D in its scene and a fade overlay.", this);
            return;
        }

        IsRespawning = true;
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        bool movementWasEnabled = respawnPlayer.enabled;
        bool wasSimulated = playerBody.simulated;
        float previousTimeScale = Time.timeScale;
        PauseManager pauseManager = FindAnyObjectByType<PauseManager>();
        bool pauseWasEnabled = pauseManager != null && pauseManager.enabled;

        respawnPlayer.enabled = false;
        playerBody.linearVelocity = Vector2.zero;
        playerBody.angularVelocity = 0f;
        playerBody.simulated = false;
        if (pauseManager != null) pauseManager.enabled = false;

        try
        {
            yield return Fadein();

            Vector3 teleportOffset = startingPosition - respawnPlayer.transform.position;
            respawnPlayer.transform.position = startingPosition;
            playerBody.position = startingPosition;
            Physics2D.SyncTransforms();

            foreach (CinemachineVirtualCameraBase camera in FindObjectsByType<CinemachineVirtualCameraBase>())
            {
                Transform target = camera.Follow;
                if (target != null && (target == respawnPlayer.transform || target.IsChildOf(respawnPlayer.transform)))
                {
                    camera.OnTargetObjectWarped(target, teleportOffset);
                    camera.PreviousStateIsValid = false;
                }
            }

            // Let camera damping and confinement update at normal speed under black.
            Time.timeScale = previousTimeScale > 0f ? previousTimeScale : 1f;
            yield return WaitForCameraToSettle();
            yield return Fadeout();
        }
        finally
        {
            if (fadeOverlay != null) fadeOverlay.alpha = 0f;
            if (playerBody != null) playerBody.simulated = wasSimulated;
            if (respawnPlayer != null) respawnPlayer.enabled = movementWasEnabled;
            if (pauseManager != null) pauseManager.enabled = pauseWasEnabled;
            Time.timeScale = previousTimeScale;
            IsRespawning = false;
        }
    }

    private IEnumerator WaitForCameraToSettle()
    {
        Camera view = Camera.main;
        CinemachineBrain brain = view != null ? view.GetComponent<CinemachineBrain>() : null;
        Vector3 previousPosition = view != null ? view.transform.position : Vector3.zero;
        Quaternion previousRotation = view != null ? view.transform.rotation : Quaternion.identity;
        float elapsed = 0f;
        float stableTime = 0f;
        float timeout = Mathf.Max(maximumBlackDuration, minimumBlackDuration + cameraStableDuration);

        while (elapsed < timeout)
        {
            // Sample across frames so LateUpdate and Cinemachine can finish first.
            yield return null;
            float deltaTime = Time.unscaledDeltaTime;
            elapsed += deltaTime;

            bool cameraSettled = true;
            if (view != null)
            {
                float allowedMovement = cameraSettleSpeed * deltaTime;
                cameraSettled = (view.transform.position - previousPosition).sqrMagnitude <= allowedMovement * allowedMovement
                    && Quaternion.Angle(view.transform.rotation, previousRotation) <= 0.1f * deltaTime
                    && (brain == null || !brain.IsBlending);
                previousPosition = view.transform.position;
                previousRotation = view.transform.rotation;
            }

            bool playerSettled = respawnPlayer != null
                && (respawnPlayer.transform.position - startingPosition).sqrMagnitude <= 0.0001f;
            stableTime = cameraSettled && playerSettled ? stableTime + deltaTime : 0f;

            if (elapsed >= minimumBlackDuration && stableTime >= cameraStableDuration)
                yield break;
        }

        Debug.LogWarning("Respawn camera did not settle before the black-screen timeout; fading back in.", this);
    }

    public IEnumerator Fadein()
    {
        // Slow down time
        Time.timeScale = 0.2f;

        // Fade the screen to black
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeOverlay.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }
        fadeOverlay.alpha = 1f;
    }
    public IEnumerator Fadeout()
    {
        // Fade the screen back to normal
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            fadeOverlay.alpha = Mathf.Lerp(1f, 0f, timer / fadeDuration);
            yield return null;
        }
        fadeOverlay.alpha = 0f;

        // Restore time scale
        Time.timeScale = 1f;
    }
}
