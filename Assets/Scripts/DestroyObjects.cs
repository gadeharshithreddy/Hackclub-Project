using Unity.VisualScripting;
using UnityEngine;

public class DestroyObjects : MonoBehaviour
{
    [SerializeField] GameObject GameObject1;
    [SerializeField] GameObject GameObject2;
    [SerializeField] GameObject GameObject3;
    [SerializeField] float delay;
    [SerializeField] GameObject Bridge;
    [SerializeField] GameObject BrokenBridge;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void startDestruction()
    {
        Invoke("DestoryItems", delay);
    }

    void DestroyItems()
    {
        GameObject1.SetActive(false);
        GameObject2.SetActive(false);
        GameObject3.SetActive(false);
    }

    public void ChangeLayers()
    {
        Bridge.SetActive(true);
        BrokenBridge.SetActive(false);
    }
}
