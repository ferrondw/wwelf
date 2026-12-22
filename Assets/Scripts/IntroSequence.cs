using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class IntroSequence : MonoBehaviour
{
    public bool SkipIntro;
    public DialogueLine[] DialogueLines;
    public AudioSource Source;
    public TMP_Text Text;
    public UnityEvent OnComplete;

    private void Start()
    {
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        if (SkipIntro)
        {
            OnComplete?.Invoke();
            yield return null;
        }
        
        foreach (var line in DialogueLines)
        {
            Source.PlayOneShot(line.Clip);
            Text.text = line.Text;

            yield return new WaitForSeconds(line.Clip.length);
        }
        yield return new WaitForSeconds(2);

        OnComplete?.Invoke();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnComplete?.Invoke();
        }
    }
}

[Serializable]
public class DialogueLine
{
    public AudioClip Clip;
    public string Text;
}