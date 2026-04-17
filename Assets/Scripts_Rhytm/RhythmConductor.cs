using UnityEngine;
using System;

public class RhythmConductor : MonoBehaviour
{
    [Header("Music Settings")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private float bpm = 120f;
    [SerializeField] private float firstBeatOffset = 0f;

    [Header("Timing Window")]
    [SerializeField] private float beatWindow = 0.15f;

    // События
    public event Action OnBeat; 
    public event Action OnStrongBeat;

    private float beatInterval;
    private float songPosition;
    private float dspTimeSong;
    private int beatCount = 0;

    public float BeatInterval => beatInterval;
    public float SongPosition => songPosition;
    public float BeatWindow => beatWindow;

    private void Start()
    {
        beatInterval = 60f / bpm;
        
        if (musicSource != null && musicSource.clip != null)
        {
            musicSource.Play();
            dspTimeSong = (float)AudioSettings.dspTime;
        }
        else
        {
            Debug.LogWarning("RhythmConductor: AudioSource или клип не назначены!");
        }
    }

    private void Update()
    {
        if (musicSource == null || !musicSource.isPlaying) return;

        songPosition = (float)(AudioSettings.dspTime - dspTimeSong) - firstBeatOffset;

        int newBeatCount = Mathf.FloorToInt(songPosition / beatInterval);
        if (newBeatCount > beatCount)
        {
            beatCount = newBeatCount;
            OnBeat?.Invoke();

            if (beatCount % 4 == 0)
                OnStrongBeat?.Invoke();
        }
    }

    public bool IsInBeatWindow()
    {
        float timeSinceLastBeat = songPosition % beatInterval;
        float timeToNextBeat = beatInterval - timeSinceLastBeat;
        return timeSinceLastBeat <= beatWindow || timeToNextBeat <= beatWindow;
    }


    public bool IsTimeInBeatWindow(float time)
    {
        float beatTime = time % beatInterval;
        float timeToNextBeat = beatInterval - beatTime;
        return beatTime <= beatWindow || timeToNextBeat <= beatWindow;
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public bool IsPlaying => musicSource != null && musicSource.isPlaying;
}