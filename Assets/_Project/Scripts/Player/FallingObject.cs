using UnityEngine;

public class FallingObject : MonoBehaviour
{
    [Header("Configuración del Objeto")]
    [Tooltip("Marca esta casilla si es una herramienta pesada (peligro). Déjala desmarcada si es fruta/verdura.")]
    public bool isTool = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Si choca con el Chef Tomás
        if (collision.CompareTag("Player"))
        {
            if (isTool)
            {
                // Si le cae una herramienta, pierde vida directamente
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LoseLife(1);
                    Debug.Log("💥 ¡Auch! Al chef le cayó una herramienta.");
                }
            }
            else
            {
                // Si atrapa la fruta, gana puntos
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(10);
                }
            }

            Destroy(gameObject); // Destruir el objeto al atraparlo o golpearlo
        }
        // Si choca con el suelo de la cocina
        else if (collision.CompareTag("Finish") || collision.name.Contains("Piso"))
        {
            if (!isTool)
            {
                // Si una fruta toca el suelo sin ser atrapada, cuenta como fruta perdida
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.MissFruit();
                }
            }

            Destroy(gameObject); // Destruir el objeto al tocar el suelo
        }
    }
}