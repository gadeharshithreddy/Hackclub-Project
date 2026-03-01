using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ActiveOptions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject button1;
    [SerializeField] GameObject button2;
    [SerializeField] float delay = 0.5f;

    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Invoke("activeButtons", delay);
        }
    }

    void activeButtons()
    {
        button1.SetActive(true);
        button2.SetActive(true);
    }
}
