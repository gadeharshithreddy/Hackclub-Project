using Unity.VisualScripting;
using UnityEngine;

public class RemoveButton : MonoBehaviour
{
    [SerializeField] GameObject otherButton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void removeButton()
    {
        Destroy(gameObject);
        Destroy(otherButton);
    }
}
