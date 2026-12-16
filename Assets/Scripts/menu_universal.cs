using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class menu_universal : MonoBehaviour
{
    public void LoadLevelScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void SetAudioVolume(bool isOn)
    {
        AudioListener.volume = isOn ? 1 : 0;
    }

    public void MuteAudio(bool isOn)
    {
        AudioListener.pause = !isOn;
    }

    public void ToggleFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void VsyncToggle(bool isVsyncOn)
    {
        QualitySettings.vSyncCount = isVsyncOn ? 1 : 0;
    }
}
