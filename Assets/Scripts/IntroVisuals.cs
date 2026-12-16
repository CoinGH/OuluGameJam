using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.ComTypes;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

public class IntroVisuals : MonoBehaviour
{
    [SerializeField] private RawImage video;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Texture[]  textures;
    [SerializeField] private VideoPlayer videoPlayer;
    private void OnEnable()
    {
        DialogueManager.OnDialogue += displayImage;
        videoPlayer.loopPointReached += OnVideoFinished;
        video.gameObject.SetActive(false);
    }
    private void Start()
    {
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        SceneManager.LoadScene("LevelsMenu0");
    }
    private void displayImage(int which)
    {
        Debug.Log(which);
        if (which == 6/*>= DialogueManager.Instance.startOfSceneDialogue.Length*/)
        {
            video.gameObject.SetActive(true);
            StartCoroutine(textTimer());
        }

    }

    private IEnumerator textTimer()
    {
        yield return new WaitForSeconds(7f);
        text.gameObject.SetActive(true);
        yield return new WaitForSeconds(14f);
        SceneManager.LoadScene("LevelsMenu0");
    }
}
