using System;
using UnityEngine;
using UnityEngine.Audio;

public class BeatsSpawner : MonoBehaviour
{
    [SerializeField]private AudioSource musicSource;
    [SerializeField]private float BPM = 90.80f;

    public static event Action OnBeats;

    private float beatInterval;
    private float nextBeatTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        beatInterval = 60f / BPM;
        nextBeatTime = musicSource.time + beatInterval;
        musicSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        if (musicSource.isPlaying && musicSource.time > nextBeatTime)
        {
            Debug.Log("Beat Triggered at time: " + musicSource.time);
            OnBeats?.Invoke();
            nextBeatTime += beatInterval;
        }  
    }
}
