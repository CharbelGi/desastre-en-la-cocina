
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
        bool bloqueadoPorEstado = estaMuerto ||
            (GameManager.Instance != null && (GameManager.Instance.isGameOver || GameManager.Instance.isLevelStarting));

        if (bloqueadoPorEstado)
        {
            entradaX = 0f;
            if (anim != null && !estaMuerto)
            {
                anim.SetFloat("Velocidad mucho", 0f);
                anim.SetBool("EstaCorriendo", false);
            }
            return;
        }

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
        bool estaCorriendo = Keyboard.current != null && Keyboard.current.shiftKey.isPressed && Mathf.Abs(entradaX) > 0.1f;

        // 3. Enviar datos al Animator
        if (anim != null)
        {
            anim.SetFloat("Velocidad", Mathf.Abs(entradaX));
            anim.SetBool("EstaCorriendo", estaCorriendo);
        }
    }

    void FixedUpdate()
    {
        bool bloqueadoPorEstado = estaMuerto ||
            (GameManager.Instance != null && (GameManager.Instance.isGameOver || GameManager.Instance.isLevelStarting));

        if (bloqueadoPorEstado)
        {
            if (cuerpo != null) cuerpo.linearVelocity = Vector2.zero;
            return;
        }

        bool estaCorriendo = Keyboard.current != null && Keyboard.current.shiftKey.isPressed && Mathf.Abs(entradaX) > 0.1f;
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

    public void ReiniciarEstado()
    {
        estaMuerto = false;
        entradaX = 0f;

        if (cuerpo != null)
        {
            cuerpo.linearVelocity = Vector2.zero;
        }

        if (anim != null)
        {
            anim.enabled = true;
            anim.updateMode = AnimatorUpdateMode.Normal;
            anim.SetBool("EstaMuerto", false);
            anim.SetFloat("Velocidad", 0f);
            anim.SetBool("EstaCorriendo", false);
            anim.Play("Chef_Idle", 0, 0f);
            anim.Update(0f);
        }
    }

    public void Morir()
    {
        estaMuerto = true;
        if (cuerpo != null) cuerpo.linearVelocity = Vector2.zero;

        if (anim != null)
        {
            anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            anim.SetBool("EstaMuerto", true);
            anim.Play("Chef_Death", 0, 0f);
            anim.Update(0f);
        }
    }
}
