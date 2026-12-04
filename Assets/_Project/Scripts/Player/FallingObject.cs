
using UnityEngine;

public class FallingObject : MonoBehaviour
{
    public enum TipoObjeto { Fruta, Herramienta, Bomba, MonedaDorada, MonedaEspecial }

    [Header("Configuración del Objeto")]
    [Tooltip("Elige qué tipo de objeto es este prefab.")]
    public TipoObjeto tipo = TipoObjeto.Fruta;

    private SonidosObjetos sonidos;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.Instance != null && GameManager.Instance.isGameOver)
            return;

        if (collision.CompareTag("Player"))
        {
            sonidos = GetComponent<SonidosObjetos>();

            if (sonidos != null)
                sonidos.ReproducirSonido(tipo);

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
                        return;
                }
            }

            Destroy(gameObject);
        }
        else if (EsPiso(collision))
        {
            if (tipo == TipoObjeto.Fruta && GameManager.Instance != null)
            {
                GameManager.Instance.MissFruit();
            }

            Destroy(gameObject);
        }
    }

    private bool EsPiso(Collider2D collision)
    {
        Transform actual = collision.transform;

        while (actual != null)
        {
            if (actual.CompareTag("Finish") || actual.name.Contains("Piso"))
                return true;

            actual = actual.parent;
        }

        return false;
    }

    private void DetonarBomba()
    {
        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
            col.enabled = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            sr.sortingOrder = 10;

        Animator anim = GetComponent<Animator>();

        if (anim != null)
            anim.SetTrigger("Explotar");

        Destroy(gameObject, 0.35f);
    }
}
