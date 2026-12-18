using UnityEngine;
using FMODUnity;
using FMOD.Studio;
using UnityEngine.UIElements;
using System;
using System.Security.Cryptography;

public class MusicHandler : MonoBehaviour
{
    public enum SongName
    {
        None,
        Swamp,
        Axolotl,
        Frog,
        Menu,
        Toad,
        Salamander,
    }

    static public String[] menuLayers =
    {
        "menu_axolotl",
        "menu_toad",
        "menu_frog",
        "menu_salamander",
        "menu_perc",
    };

    static public String[] selectJingles =
    {
        "event:/sfx/character/character_selected/axolotl_selected",
        "event:/sfx/character/character_selected/toad_selected",
        "event:/sfx/character/character_selected/frog_selected",
        "event:/sfx/character/character_selected/sally_selected",
    };

    static private EventInstance currentSongInstance = default;
    public SongName songName = SongName.None;
    public bool initializeMusic = false;
    public SongName[] randomizedTracks = default;
    private EventReference allSongs;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        allSongs = RuntimeManager.PathToEventReference("event:/music/all_songs");

        if (initializeMusic)
        {
            PlaySongFMOD(allSongs);
        }

        if (!(randomizedTracks == default) && randomizedTracks.Length != 0)
        {
            assignRandomSong();
        }

        PlaySongByName(songName);
    }

    public void PlaySongByName(SongName songName)
    {
        if (currentSongInstance.isValid())
        {
            currentSongInstance.setParameterByName("song", (float)songName);
        }
    }

    static public void SetMenuBGMLayer(int i, float value)
    {
        String parameterName = menuLayers[i];
        currentSongInstance.setParameterByName(parameterName, value);
    }

    // Starts playing a song which will persist until it is stopped,
    // or until a new song is started with this same method.
    // Can (and should?) be called from other scripts.
    public void PlaySongFMOD(EventReference newSongReference)
    {
        // Stop current song if one is playing
        if (currentSongInstance.isValid())
        {
            Debug.Log("A song is already playing, stopping that song Green Gaster heeheehaahaa AHHHHHH HEEEELP AAHHHH");
            currentSongInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        }

        // Play new song
        currentSongInstance = RuntimeManager.CreateInstance(newSongReference);
        currentSongInstance.start();
    }

    static public void PlaySFXFromPath(String path)
    {
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference(path));
    }

    static public void PlaySFX(EventReference eventReference)
    {
        RuntimeManager.PlayOneShot(eventReference);
    }

    public void assignRandomSong()
    {
        songName = randomizedTracks[UnityEngine.Random.Range(0, randomizedTracks.Length)];
    }
}
