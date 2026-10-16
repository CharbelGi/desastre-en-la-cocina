using UnityEngine;

public class Fruta : MonoBehaviour
{
    [SerializeField] int puntos = 1;                // ①

    void OnTriggerEnter2D(Collider2D otro)           // ②
    {
        if (otro.CompareTag("Player"))               // ③
        {
            Debug.Log("¡Atrapada! +" + puntos);
            Destroy(gameObject);
        }
        else if (otro.CompareTag("Piso"))            // ④
        {
            Debug.Log("¡Se hizo puré!");
            Destroy(gameObject);
        }
    }
}
