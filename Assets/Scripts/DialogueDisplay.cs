using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class DialogueDisplay : MonoBehaviour
{
    public Transform messageUI;
    TextMeshProUGUI textObject;
    // Use this for initialization 
    void Start()
    {
        textObject = messageUI.GetChild(1).GetComponent<TextMeshProUGUI>();//reference to tmpGUI component of the second child
    }

    IEnumerator DoMultilineMessage(string message)
    {
        messageUI.gameObject.SetActive(true);
        string[] lines = message.Split('\n');//splits the message string using \n
        foreach (string line in lines)
        {
            textObject.text = line;//displays the current line as text
            yield return null;
            while (true)
            {
                if (Input.GetButtonDown("Jump"))//when the spacebar is pressed
                    break;//move to next line of string
                yield return null;
            }
        }
        messageUI.gameObject.SetActive(false);//deactivates the message UI object
    }
    public void ShowMultilineMessage(string message)//publiuc method used to call the IEnumerator method while passing in the message string
    {
        StartCoroutine(DoMultilineMessage(message));
    }
}
