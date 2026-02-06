using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Playables;

public class Victory : MonoBehaviour
{
     public PlayableDirector cutsceneDirector; // Reference to the PlayableDirector for the cutscene
    public GameObject cutsceneObject; // Reference to the cutscene GameObject
    public GameObject victoryUI; // Reference to the victory UI GameObject

    public void Home()
    {
        AudioManager.Instance.PlaySFX("Click");
        SceneManager.LoadScene("MainMenu");
    }

    public void Retry()
    {
        AudioManager.Instance.PlaySFX("Click");
        SceneManager.LoadScene("Level 1");
    }
    

    void Start()
    {
        StartCoroutine(PlayCutsceneAndLoadMainMenu());
    }

    private IEnumerator PlayCutsceneAndLoadMainMenu()
    {
        cutsceneObject.SetActive(true); // Activate the cutscene object
        cutsceneDirector.Play(); // Play the cutscene
        yield return new WaitForSeconds((float)cutsceneDirector.duration); // Wait for the cutscene to finish
        cutsceneObject.SetActive(false); // Deactivate the cutscene object
        Destroy(cutsceneObject); // Destroy the cutscene object
        victoryUI.SetActive(true); // Show the victory UI
    }
}