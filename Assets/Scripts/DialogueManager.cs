using System;
using System.Collections;
using System.Collections.Generic;
using Isak.Typography.Typewriter;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct Dialogue
{
    public int character;
    [TextArea(15,20)]
    public string text;
}
public class DialogueManager : MonoBehaviour
{
    public bool ignoreCharacters;
    [Header("1 is Square, 2 is Circle")]
    [SerializeField] private int character;
    [SerializeField] private string text;

    [Space(50)] [Header("References")] 
    public Dialogue[] startOfSceneDialogue;
    [Space(50)] [Header("References")] 
    [SerializeField] private Material square;
    [SerializeField] private Material circle;
    [SerializeField] private RawImage characterPortrait;
    [SerializeField] private TextMeshProUGUI textField;
    public TypeWriter typeWriter;
    [SerializeField] private GameObject canvas;
    private bool nextDialogue, textFinished;
    
    public static event Action<int> OnDialogue;
    
    private static DialogueManager instance;
    public static DialogueManager Instance
    {
        get { return instance; }
    }
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }
    private void Start()
    {
        displayDialogue(startOfSceneDialogue);
    }
    private void OnEnable()
    {
        TypeWriter.CompleteTextRevealed += OnCompleteTextRevealed;
    }

    private void OnDisable()
    {
        TypeWriter.CompleteTextRevealed -= OnCompleteTextRevealed;
    }

    private Coroutine coroutine;
    public void displayDialogue(Dialogue[] dialogue)
    {
        if (coroutine == null)
            StartCoroutine(DisplayDialogue(dialogue));
    }

    private int dialogueCounter;
    private IEnumerator DisplayDialogue(Dialogue[] dialogue)
    {
        canvas.SetActive(true);
        dialogueCounter = 0;
        foreach (Dialogue dia in dialogue)
        {
            OnDialogue?.Invoke(dialogueCounter);
            dialogueCounter++;
            textFinished = false;
            nextDialogue = false;
            if (!ignoreCharacters)
            {
                switch (dia.character)
                { 
                    case 1: characterPortrait.material = square; break;
                    case 2: characterPortrait.material = circle; break;
                }
            }
            
            textField.text = dia.text;
            yield return new WaitUntil(() => textFinished);
            yield return new WaitUntil(() => nextDialogue);
        }
        canvas.SetActive(false);
        coroutine = null;
    }

    private void Update()
    {
        if (!GameManager.Instance.controls.FindAction("Jump").WasPressedThisFrame())
            return;
        
        if (!typeWriter.IsTyping)
            nextDialogue = true;
    }

    private void OnCompleteTextRevealed(TMP_Text text)
    {
        textFinished = true;
    }
}
