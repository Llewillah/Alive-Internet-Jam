using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;
    public RectTransform textPos, startTextPos, finalTextPos;
    public TMP_Text textBox;
    public float textTimer;
    float dist;
    string textToDisplay;
    bool displayingDialogue = false;
    private void Start()
    {
        instance = this;
        WriteText("Hello does this work?");
    }

    public void WriteText(string text) 
    {
        StopCoroutine(EndDialogue());
        textToDisplay = text;
        StartCoroutine(BeginDialogue());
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
        for (int i = 0; i < textToDisplay.Length; i++) 
        {
            textBox.text += textToDisplay[i];
            yield return new WaitForSeconds(textTimer);
        }

        yield return new WaitForSeconds(5);

        StartCoroutine(EndDialogue());
    }

    IEnumerator EndDialogue() 
    {
        dist = 0;
        while (dist < 1)
        {
            dist += Time.deltaTime;
            textPos.anchoredPosition = Vector2.Lerp(finalTextPos.anchoredPosition, startTextPos.anchoredPosition, dist);
            yield return null;
        }
    }
}
