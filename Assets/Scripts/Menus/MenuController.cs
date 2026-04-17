using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;

public class MenuController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("Pong");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void AdjustVolume(float value)
    {
        AudioListener.volume = value;
    }
}
