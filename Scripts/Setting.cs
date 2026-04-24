using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class Setting : MonoBehaviour
{
    public AudioMixer mainmixer;
    public void  SetVolume(float volume)
    {
        mainmixer.SetFloat("volume", volume);
    }
   public void SetFullscreen(bool iFullscreen)
    {
        Screen.fullScreen = iFullscreen;
    }
    public void SetQuality(int iQuality)
    {
        QualitySettings.SetQualityLevel(iQuality);
    }
}
