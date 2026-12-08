using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System;

public class MusicHandler : MonoBehaviour
{
    static private EventInstance currentSongInstance = default;
    private EventInstance otherSongInstance = default;
    public EventReference songReference = default;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!songReference.IsNull)
        {
            PlaySongFMOD(songReference);
        }
    }

    // Starts playing a song which will persist until it is stopped,
    // or until a new song is started with this same method.
    // Can (and should?) be called from other scripts.
    public void PlaySongFMOD(EventReference newSongReference)
    {
        // Stop current song if one is playing
        if (currentSongInstance.isValid())
        {
            Debug.Log("Another song is already playing, stopping that song");
            currentSongInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }

        // Update the EventReference to correspond to the new song
        // currentSongReference = newSongReference;

        // Play new song
        currentSongInstance = RuntimeManager.CreateInstance(newSongReference);
        currentSongInstance.start();
    }
}
