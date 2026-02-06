using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public Sound[] musicSounds, sfxSounds; 
    public AudioSource musicSource, sfxSource; 

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
        {
            PlayMusic("MenuTheme");
        }
        else if (scene.name == "Level 1")
        {
            PlayMusic("Theme1");
        }
        else if (scene.name == "Level 2")
        {
            PlayMusic("Theme2");
        }
    }

    public void PlayMusic (string name)
    {
       Sound s = Array.Find(musicSounds, x => x.name == name);

       if (s==null)
       {
        Debug.Log("Sound Not Found");
       } 
       else
       {
        musicSource.clip = s.clip;
        musicSource.Play();
       }
    }

    public void PlaySFX (string name)
    {
       Sound s = Array.Find(sfxSounds, x => x.name == name);

       if (s==null)
       {
        Debug.Log("sfxSound Not Found");
       } 
       else
       {
        sfxSource.PlayOneShot(s.clip);
       }
    }

    public void ToggleMusic()
    {
        musicSource.mute =!musicSource.mute;
    }

    public void ToggleSFX()
    {
        sfxSource.mute =!sfxSource.mute;
    }

    public void MusicVolume(float volume)
    {
        musicSource.volume = volume;
    }

    public void SFXVolume(float volume)
    {
        sfxSource.volume = volume;
    }
}
