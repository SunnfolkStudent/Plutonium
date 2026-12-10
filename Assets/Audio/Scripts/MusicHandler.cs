using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using System;

public class MusicHandler : MonoBehaviour
{
    public enum SongName
    {
        None,
        Swamp,
        Axolotl
    }

    static private EventInstance currentSongInstance = default;
    public SongName songName = SongName.None;
    public bool initializeMusic = false;
    private EventReference allSongs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        allSongs = RuntimeManager.PathToEventReference("event:/music/all_songs");

        if (initializeMusic)
        {
            Debug.Log("init");
            PlaySongFMOD(allSongs);
        }

        PlaySongByName(songName);
    }

    public void PlaySongByName(SongName songName)
    {
        if (currentSongInstance.isValid())
        {
            Debug.Log("set param");
            Debug.Log((float)songName);
            currentSongInstance.setParameterByName("song", (float)songName);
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
            currentSongInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        }

        // Play new song
        Debug.Log(currentSongInstance.isValid());
        currentSongInstance = RuntimeManager.CreateInstance(newSongReference);
        currentSongInstance.start();
        Debug.Log(currentSongInstance.isValid());
    }
}
