using UnityEngine;
using UnityEngine.InputSystem;

public class ChefController : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    [SerializeField] float velocidadCaminar = 8f;
    [SerializeField] float velocidadCorrer = 14f;

    Rigidbody2D cuerpo;
    InputAction mover;
    float entradaX;
    float screenLimitX;
    Animator anim;
    bool estaMuerto = false;

    void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        mover = InputSystem.actions.FindAction("Move");

        float camDist = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 rightBoundary = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, camDist));
        screenLimitX = rightBoundary.x - 0.8f;
    }

    void Update()
    {
        if (estaMuerto) return;

        entradaX = mover.ReadValue<Vector2>().x;

        // 1. Efecto Espejo
        if (entradaX > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (entradaX < 0)
        {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }

        // 2. Correr con Shift
        bool estaCorriendo = Keyboard.current.shiftKey.isPressed && Mathf.Abs(entradaX) > 0.1f;

        // 3. Enviar datos al Animator
        if (anim != null)
        {
            anim.SetFloat("Velocidad", Mathf.Abs(entradaX));
            anim.SetBool("EstaCorriendo", estaCorriendo);
        }
    }

    void FixedUpdate()
    {
        if (estaMuerto)
        {
            cuerpo.linearVelocity = Vector2.zero;
            return;
        }

        bool estaCorriendo = Keyboard.current.shiftKey.isPressed && Mathf.Abs(entradaX) > 0.1f;
        float velocidadActual = estaCorriendo ? velocidadCorrer : velocidadCaminar;

        cuerpo.linearVelocity = new Vector2(entradaX * velocidadActual, 0f);

        float clampedX = Mathf.Clamp(cuerpo.position.x, -screenLimitX, screenLimitX);
        cuerpo.position = new Vector2(clampedX, cuerpo.position.y);
    }

    public void RecibirImpacto()
    {
        if (!estaMuerto && anim != null)
        {
            anim.SetTrigger("RecibirGolpe");
        }
    }

    public void Morir()
    {
        estaMuerto = true;
        cuerpo.linearVelocity = Vector2.zero;

        if (anim != null)
        {
            anim.SetBool("EstaMuerto", true);
        }
    }
}