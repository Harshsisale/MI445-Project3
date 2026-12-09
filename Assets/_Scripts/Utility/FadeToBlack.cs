using System.Collections;
using UnityEngine;

public class FadeToBlack : MonoBehaviour
{
    [Tooltip("A separate Canvas with the CanvasGroup component, and a solid-black Panel covering the entire screen as a child")]
    [SerializeField] private CanvasGroup fadeOverlay; 
    [Tooltip("How long the fade sequence lasts")]   
    [SerializeField] private float fadeDuration = 0.7f;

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

        // Restore time scale
        Time.timeScale = 1f;
    }
}
