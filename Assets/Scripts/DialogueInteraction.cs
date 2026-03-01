using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class DialogueInteraction : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] GameObject Dialogue;
    [SerializeField] TextMeshProUGUI DialoguePerson;
    [SerializeField] TextMeshProUGUI DialogueText;

    [Header("Dialogue Data")]
    [SerializeField] NPCTalkSO currentTalk;
    
    float flipTime;
    float time;

    bool isRunning = false;

    void Start()
    {
        flipTime = currentTalk.flipTime;
        time = currentTalk.time;

    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && currentTalk != null && !isRunning)
        {
            StartCoroutine(RunDialogue());
        }
    }

    IEnumerator RunDialogue()
    {
        isRunning = true;

        Dialogue.SetActive(true);
        DialoguePerson.text = currentTalk.title;

        for (int i = 0; i < currentTalk.dialogue.Count; i++)
        {
            DialogueText.text = currentTalk.dialogue[i];
            yield return new WaitForSeconds(flipTime);
        }

        yield return new WaitForSeconds(time);

        Dialogue.SetActive(false);
        isRunning = false;
    }
}
