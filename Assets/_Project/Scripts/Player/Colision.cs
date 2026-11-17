using UnityEngine;

public class DetectorColision : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Imprime el mensaje en la consola
        Debug.Log("Un objeto colisionó");

        // Destruye el objeto
        Destroy(gameObject);
    }
}