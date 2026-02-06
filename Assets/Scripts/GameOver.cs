using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public void Home()
    {
        AudioManager.Instance.PlaySFX("Click");
        SceneManager.LoadScene("MainMenu");
    }

    public void Retry()
    {
        AudioManager.Instance.PlaySFX("Click");
        SceneManager.LoadScene(GameData.lastLevelSceneName);
    }
}
