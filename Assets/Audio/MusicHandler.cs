using UnityEngine;
using FMODUnity;
using FMOD.Studio;

public class MusicHandler : MonoBehaviour
{
    private EventInstance currentSongInstance = default;
    private EventReference currentSongReference = default;
    public EventReference songReference = default;

    // void Awake()
    // {
    //     // Let MusicHandler persist through scene transitions
    //     DontDestroyOnLoad(gameObject);
    // }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!songReference.IsNull)
        {
            PlaySongFMOD(songReference);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Starts playing a song which will persist until it is stopped,
    // or until a new song is started with this same method.
    // Can (and should) be called from other scripts.
    public void PlaySongFMOD(EventReference newSongReference)
    {
        // Don't do anything if new song is the current song
        if (newSongReference.Guid == currentSongReference.Guid)
        {
            return;
        }

        // Update the EventReference to correspond to the new song
        currentSongReference = newSongReference;

        // Stop current song if one is playing
        if (currentSongInstance.isValid())
        {
            currentSongInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }

        // Play new song
        currentSongInstance = RuntimeManager.CreateInstance(newSongReference);
        currentSongInstance.start();
    }
}
