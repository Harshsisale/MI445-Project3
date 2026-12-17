using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlanetLoader : MonoBehaviour
{
    [SerializeField] private GameObject spaceGameplay;
    [SerializeField] private PauseManager pauseManager;
    [SerializeField] private FadeToBlack fadeToBlack;
    [SerializeField] private GameSession gameSession;

    private Scene spaceScene;
    private Scene planetScene;
    private bool isTransitioning;

    private void Awake()
    {
        spaceScene = gameObject.scene;
        if (gameSession == null)
            gameSession = GetComponentInParent<GameSession>();
    }

    public bool IsPlanetCleared(string sceneName)
    {
        return gameSession != null && gameSession.IsPlanetCleared(sceneName);
    }

    public void LoadPlanet(string sceneName)
    {
        if (isTransitioning || planetScene.isLoaded || Time.timeScale == 0f)
            return;

        if (IsPlanetCleared(sceneName))
            return;

        if (spaceGameplay == null || pauseManager == null || fadeToBlack == null)
        {
            Debug.LogError("PlanetLoader: Assign Space Gameplay, Pause Manager, and Fade To Black.", this);
            return;
        }

        if (string.IsNullOrWhiteSpace(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("PlanetLoader: Scene is missing or disabled in the build: " + sceneName, this);
            return;
        }

        if (SceneManager.GetSceneByName(sceneName).isLoaded)
            return;

        StartCoroutine(LoadPlanetRoutine(sceneName));
    }

    private IEnumerator LoadPlanetRoutine(string sceneName)
    {
        isTransitioning = true;
        bool pauseWasEnabled = pauseManager.enabled;
        pauseManager.enabled = false;
        try
        {
            yield return fadeToBlack.Fadein();
            spaceGameplay.SetActive(false);
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
            planetScene = SceneManager.GetSceneByName(sceneName);

            if (planetScene.isLoaded){
                SceneManager.SetActiveScene(planetScene);
                yield return fadeToBlack.Fadeout();
            }
                
            else
                Debug.LogError("PlanetLoader: Failed to load scene: " + sceneName, this);
        }
        finally
        {
            if (!planetScene.isLoaded)
                RestoreSpace();

            else
                isTransitioning = false;

            // Resume normal pause handling on the planet, including Escape.
            pauseManager.enabled = pauseWasEnabled;
        }
    }

    // Called by a planet interaction or gameplay event when the player can leave.
    public void LeavePlanet()
    {
        if (isTransitioning || !planetScene.isLoaded || Time.timeScale == 0f)
            return;

        StartCoroutine(LeavePlanetRoutine());
    }

    private IEnumerator LeavePlanetRoutine()
    {
        isTransitioning = true;
        string departingSceneName = planetScene.name;
        
        bool pauseWasEnabled = pauseManager.enabled;
        pauseManager.enabled = false;
        try
        {
            yield return fadeToBlack.Fadein();
            SceneManager.SetActiveScene(spaceScene);
            AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(planetScene);
            yield return unloadOperation;
            if (unloadOperation != null && !planetScene.isLoaded && gameSession != null)
                gameSession.MarkPlanetCleared(departingSceneName);
            planetScene = default;
            spaceGameplay.SetActive(true);
            yield return fadeToBlack.Fadeout();
        }
        finally
        {
            if (!planetScene.isLoaded)
                RestoreSpace();
            else
                isTransitioning = false;

            pauseManager.enabled = pauseWasEnabled;
        }
    }

    private void RestoreSpace()
    {
        SceneManager.SetActiveScene(spaceScene);
        spaceGameplay.SetActive(true);
        isTransitioning = false;
    }
}
