using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;

public class MainMenu : MonoBehaviour
{
    public PlayableDirector playableDirector;
    public GameObject storylineObject;

    public void Quit()
    {
        AudioManager.Instance.PlaySFX("Click");
        Application.Quit();
    }

    public void Skip()
    {
        SceneManager.LoadScene("Level 1");
    }

    public void Play()
    {
        AudioManager.Instance.PlaySFX("Click");
        StartCoroutine(PlayStorylineAndLoadLevel());
    }

    private IEnumerator PlayStorylineAndLoadLevel()
    {
        storylineObject.SetActive(true);
        playableDirector.Play();
        yield return new WaitForSeconds((float)playableDirector.duration);
        SceneManager.LoadScene("Level 1");
    }

    public void Setting()
    {
        AudioManager.Instance.PlaySFX("Click");
        SceneManager.LoadScene("SettingMenu");
    }
}
