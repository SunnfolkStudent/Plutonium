using UnityEngine;
using UnityEngine.Audio; 
using UnityEngine.UI; 
public class VolumeSetting : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer; 
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider SFXSlider; 

    private void Start()
    {
        if (PlayerPrefs.HasKey("music"))
        {
            LoadVolume(); 
        }
        else 
        { 
            SetMusicVolume(); 
            SetSFXVolume(); 
        } 
        
        SetMusicVolume(); 
    }
    
    public void SetMusicVolume()
    {
        float volume = musicSlider.value; 
        mixer.SetFloat("music", Mathf.Log10(volume) * 20); 
        PlayerPrefs.SetFloat("musicVolume", volume); 
    }
    
    public void SetSFXVolume()
    {
        float volume = SFXSlider.value; 
        mixer.SetFloat("SFX", Mathf.Log10(volume) * 20); 
        PlayerPrefs.SetFloat("SFXVolume", volume); 
    }
    
    private void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("music"); // "music" 
        SFXSlider.value = PlayerPrefs.GetFloat("SFX"); // "SFX" 
        
        SetMusicVolume(); 
        SetSFXVolume(); 
    }
}
