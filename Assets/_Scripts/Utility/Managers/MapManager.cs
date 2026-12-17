using UnityEngine;

public class MapManager : MonoBehaviour
{
    [SerializeField] private GameObject map;
    [SerializeField] private bool mapIsActive;

    void Awake()
    {
        map.SetActive(false);
        mapIsActive = false;
    }

    void Update()
    {
        if (InputManager.mapPressed)
        {
            ToggleMap();
        }
    }

    void ToggleMap()
    {
        mapIsActive = !mapIsActive;
        map.SetActive(mapIsActive);
    }
}
