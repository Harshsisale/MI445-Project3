using UnityEngine;

[RequireComponent(typeof(RangeDetector))]
public class PlanetExit : MonoBehaviour
{
    private RangeDetector rangeDetector;

    private void Awake()
    {
        rangeDetector = GetComponent<RangeDetector>();
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f)
            return;

        if (InputManager.interactPressed && rangeDetector.CheckRange())
            LeavePlanet();
    }

    public void LeavePlanet()
    {
        PlanetLoader loader = FindAnyObjectByType<PlanetLoader>();

        if (loader == null)
        {
            Debug.LogWarning("Enter the planet from space before returning.", this);
            return;
        }

        loader.LeavePlanet();
    }
}