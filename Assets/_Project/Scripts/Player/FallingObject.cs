using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public enum TipoObjeto { Fruta, Herramienta, Bomba, MonedaDorada, MonedaEspecial }

    [Header("Configuración del Objeto")]
    [Tooltip("Elige qué tipo de objeto es este prefab.")]
    public TipoObjeto tipo = TipoObjeto.Fruta;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        if (collision.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                switch (tipo)
                {
                    case TipoObjeto.Fruta:
                        GameManager.Instance.AddScore(10);
                        break;

                    case TipoObjeto.MonedaDorada:
                        GameManager.Instance.AddScore(15);
                        break;

                    case TipoObjeto.MonedaEspecial:
                        GameManager.Instance.AddScore(20);
                        break;

                    case TipoObjeto.Herramienta:
                        GameManager.Instance.AddScore(-10);
                        break;

                    case TipoObjeto.Bomba:
                        GameManager.Instance.LoseLife(1);

                        ChefController chef = collision.GetComponent<ChefController>();
                        if (chef != null)
                        {
                            if (GameManager.Instance.isGameOver)
                                chef.Morir();
                            else
                                chef.RecibirImpacto();
                        }

                        DetonarBomba();
                        return; // Evita que se destruya al instante antes de animarse
                }
            }

            Destroy(gameObject);
        }
        else if (collision.CompareTag("Finish") || collision.name.Contains("Piso"))
        {
            if (tipo == TipoObjeto.Fruta && GameManager.Instance != null)
            {
                GameManager.Instance.MissFruit();
            }

            Destroy(gameObject);
        }
    }

    private void DetonarBomba()
    {
        // 1. Apagar el collider para que no golpee dos veces ni toque el piso
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 2. Congelar la bomba en el punto exacto del impacto
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        // 3. Dibujar la explosión por delante del Chef
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.sortingOrder = 10;

        // 4. Reproducir Anim_Explosion y eliminar el objeto al terminar
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("Explotar");
        }

        Destroy(gameObject, 0.35f);
    }
}