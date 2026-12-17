using System.Collections.Generic;
using UnityEngine;

public class GameSession : MonoBehaviour
{
    [SerializeField] private List<string> clearedPlanets = new List<string>();

    public bool IsPlanetCleared(string sceneName)
    {
        return !string.IsNullOrWhiteSpace(sceneName) && clearedPlanets.Contains(sceneName);
    }

    public void MarkPlanetCleared(string sceneName)
    {
        if (!string.IsNullOrWhiteSpace(sceneName) && !IsPlanetCleared(sceneName))
            clearedPlanets.Add(sceneName);
    }
}
