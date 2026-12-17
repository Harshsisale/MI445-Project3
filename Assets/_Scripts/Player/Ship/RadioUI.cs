using TMPro;
using UnityEngine;

public class RadioUI : MonoBehaviour
{
    [SerializeField] private RadioManager radio;
    [SerializeField] private TMP_Text label;
    [SerializeField] private string prefix = "Now playing: ";

    void OnEnable()
    {
        if (radio != null) radio.StationChanged += OnStationChanged;
        if (started) Refresh();
    }

    void OnDisable()
    {
        if (radio != null) radio.StationChanged -= OnStationChanged;
    }

    private bool started;

    void Start()
    {
        started = true;
        Refresh();
    }

    private void OnStationChanged(int index, RadioManager.Station station)
    {
        label.text = prefix + station.name;
    }

    private void Refresh()
    {
        if (radio == null || label == null) return;

        RadioManager.Station current = radio.CurrentStation;
        label.text = current != null ? prefix + current.name : "";
    }
}