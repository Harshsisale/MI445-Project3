using System;
using UnityEngine;
using UnityEngine.Audio;

public class RadioManager : MonoBehaviour
{
    [Serializable]
    public class Station
    {
        public string name;
        public AudioClip clip;
    }

    [SerializeField] private Station[] stations;
    [SerializeField][Range(0f, 1f)] private float listenVolume = 0.7f;
    [SerializeField] private int startingStation = 0;
    [SerializeField] private AudioMixerGroup outputGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    public int CurrentIdx { get; private set; }
    public Station CurrentStation => (stations != null && stations.Length > 0) ? stations[CurrentIdx] : null;

    public event Action<int, Station> StationChanged;

    private AudioSource[] sources;

    void Awake()
    {
        if (stations == null || stations.Length == 0)
        {
            return;
        }

        CurrentIdx = Mathf.Clamp(startingStation, 0, stations.Length - 1);

        sources = new AudioSource[stations.Length];
        
        for (int i = 0; i < stations.Length; i++)
        {
            var child = new GameObject("Station: " + stations[i].name);
            child.transform.SetParent(transform, false);

            var source = child.AddComponent<AudioSource>();
            source.clip = stations[i].clip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.outputAudioMixerGroup = outputGroup;
            source.volume = 0f;

            sources[i] = source;
        }
    }

    void Update()
    {
        if (sources == null || PauseManager.IsPaused || JournalManager.JournalActive) return;

        if (InputManager.navigateRightPressed) NextStation();
        else if (InputManager.navigateLeftPressed) PreviousStation();

        float step = fadeDuration > 0f ? listenVolume / fadeDuration * Time.unscaledDeltaTime : float.MaxValue;

        for (int i = 0; i < sources.Length; i++)
        {
            float target = (i == CurrentIdx) ? listenVolume : 0f;
            sources[i].volume = Mathf.MoveTowards(sources[i].volume, target, step);
        }
    }

    void OnEnable()
    {
        if (sources == null) return;

        double startTime = AudioSettings.dspTime + 0.1f;
        foreach (var source in sources)
        {
            if (source.clip != null) source.PlayScheduled(startTime);
        }

        ApplyVolumes();
    }

    private void ApplyVolumes()
    {
        for (int i = 0; i < sources.Length; i++)
        {
            sources[i].volume = (i == CurrentIdx) ? listenVolume : 0f;
        }   
    }

    public void SetStation(int idx)
    {
        if (sources == null) return;

        idx = Mathf.Clamp(idx, 0, stations.Length - 1);
        if (idx == CurrentIdx) return;

        CurrentIdx = idx;
        StationChanged?.Invoke(CurrentIdx, stations[CurrentIdx]);
    }

    public void NextStation()
    {
        if (sources == null) return;
        SetStation((CurrentIdx + 1) % stations.Length);
    }

    public void PreviousStation()
    {
        if (sources == null) return;
        SetStation((CurrentIdx - 1 + stations.Length) % stations.Length);
    }

    public void ChangeVolume(float volume)
    {
        listenVolume = volume;
    }
    
}
