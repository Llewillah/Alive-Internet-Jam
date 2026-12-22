using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;
    public RectTransform textPos, startTextPos, finalTextPos;
    public TMP_Text textBox;
    public float textTimer, boxMoveSpeed;
    float dist;
    string textToDisplay;
    bool displayingText = false;
    Queue<string> textQueue = new Queue<string>();
    private void Start()
    {
        instance = this;
    }

    public void AddDialogue(string dialogue)
    {
        StopCoroutine(EndDialogue());
        textQueue.Enqueue(dialogue);

        if (!displayingText)
        {
            displayingText = true;
            StartCoroutine(BeginDialogue());
        }
    }

    IEnumerator BeginDialogue() 
    {
        textBox.text = "";
        while (dist < 1)
        {
            dist += Time.deltaTime;
            textPos.anchoredPosition = Vector2.Lerp(startTextPos.anchoredPosition, finalTextPos.anchoredPosition, dist);
            yield return null;
        }

        StartCoroutine(DisplayText());
    }

    IEnumerator DisplayText() 
    {
        while (textQueue.Count > 0)
        {
            textToDisplay = textQueue.Dequeue();
            textBox.text = "";

            for (int i = 0; i < textToDisplay.Length; i++)
            {
                textBox.text += textToDisplay[i];
                yield return new WaitForSeconds(textTimer);
            }

            yield return new WaitForSeconds(3);
        }

        StartCoroutine(EndDialogue());
    }

    IEnumerator EndDialogue() 
    {
        displayingText = false;
        dist = 0;
        while (dist < 1)
        {
            dist += Time.deltaTime;
            textPos.anchoredPosition = Vector2.Lerp(finalTextPos.anchoredPosition, startTextPos.anchoredPosition, dist);
            yield return null;
        }
    }
}
