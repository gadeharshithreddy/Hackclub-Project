using UnityEngine;
using UnityEngine.Tilemaps;

public class HideLayer : MonoBehaviour
{
    [SerializeField] GameObject TileLayer;
    [SerializeField] float delay = 4f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Invoke("deactivateLayer", delay);
        }
    }

    void deactivateLayer()
    {
        if (TileLayer != null)
            {
                var tmr = TileLayer.GetComponent<TilemapRenderer>();
                var collider = TileLayer.GetComponent<TilemapCollider2D>();
                if (tmr != null && collider != null) {
                    tmr.enabled = false;
                    collider.enabled = false;
                }
                    
            }
    }
}
