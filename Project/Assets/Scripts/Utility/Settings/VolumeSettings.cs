using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

#region Class Description:
/*
 * 
 */
#endregion

public class VolumeSettings : MonoBehaviour
{
    #region Fields

    // Audio mixer component
    public AudioMixer audioMixer;

    // Slider
    public Slider musicSlider, spatialSlider, sfxSlider;

    #endregion

    #region Intialisations

    private void Start()
    {
        // Music
        if (PlayerPrefs.HasKey("musicVolume"))
        {
            LoadMusicVolume();
        }
        else
        {
            SetMusicVolume();
        }

        // Spatial
        if (PlayerPrefs.HasKey("spatialVolume"))
        {
            LoadSpatialVolume();
        }
        else
        {
            SetSpatialVolume();
        }

        // Sfx
        if (PlayerPrefs.HasKey("sfxVolume"))
        {
            LoadSfxVolume();
        }
        else
        {
            SetSfxVolume();
        }
    }

    #endregion

    #region Set volume

    //This function is called when we adjust the volume slider.
    public void SetMusicVolume()
    {
        //Debug.Log(volume);
        float musicVolume = musicSlider.value;
        audioMixer.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("musicVolume", musicVolume);
    }

    public void SetSpatialVolume()
    {
        //Debug.Log(volume);
        float spatialVolume = spatialSlider.value;
        audioMixer.SetFloat("SpatialVolume", spatialVolume);
        PlayerPrefs.SetFloat("spatialVolume", spatialVolume);
    }

    public void SetSfxVolume()
    {
        //Debug.Log(volume);
        float sfxVolume = sfxSlider.value;
        audioMixer.SetFloat("SfxVolume", sfxVolume);
        PlayerPrefs.SetFloat("sfxVolume", sfxVolume);
    }

    #endregion

    #region Load

    private void LoadMusicVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
        SetMusicVolume();
    }

    private void LoadSpatialVolume()
    {
        spatialSlider.value = PlayerPrefs.GetFloat("spatialVolume");
        SetSpatialVolume();
    }
    
    private void LoadSfxVolume()
    { 
        sfxSlider.value = PlayerPrefs.GetFloat("sfxVolume");
        SetSfxVolume();
    }

    #endregion
}
