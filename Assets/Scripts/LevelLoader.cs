using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelLoader : MonoBehaviour
{
    public GameObject loadingScreen;
    public Slider slider;

    public GameObject hideall;
    
    public float minLoadTime = 2f;

    public void LoadLevel(string sceneName)
    {
        StartCoroutine(LoadAsynchronously(sceneName));
    }

    IEnumerator LoadAsynchronously(string sceneName)
    {

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        
        operation.allowSceneActivation = false;

        loadingScreen.SetActive(true);
        slider.gameObject.SetActive(true);
        hideall.SetActive(false);

        float timeElapsed = 0f;

        while (operation.progress < 0.9f || timeElapsed < minLoadTime)
        {
        
            float progress = Mathf.Clamp01(operation.progress / 0.9f);
            
            slider.value = progress;

            timeElapsed += Time.deltaTime;

            yield return null;
        }
        operation.allowSceneActivation = true;
    }
}