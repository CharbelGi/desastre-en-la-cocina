using UnityEngine;
using UnityEngine.InputSystem;

public class ChefController : MonoBehaviour
{
    [SerializeField] float velocidad = 8f;

    Rigidbody2D cuerpo;
    InputAction mover;
    float entradaX;
    float screenLimitX; // Límite calculado de la pantalla

    void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        mover = InputSystem.actions.FindAction("Move");

        // Calculamos automáticamente el ancho de la pantalla según la cámara
        float camDist = Mathf.Abs(Camera.main.transform.position.z);
        Vector3 rightBoundary = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, camDist));

        // Ajusta el valor de resta (0.8f) según el ancho del sprite del chef para que tope exacto en el borde
        screenLimitX = rightBoundary.x - 0.8f;
    }

    void Update()
    {
        entradaX = mover.ReadValue<Vector2>().x;
    }

    void FixedUpdate()
    {
        // 1. Aplicamos el movimiento horizontal con físicas
        cuerpo.linearVelocity = new Vector2(entradaX * velocidad, 0f);

        // 2. Restringimos la posición del Rigidbody para que no rebase los límites de la pantalla
        float clampedX = Mathf.Clamp(cuerpo.position.x, -screenLimitX, screenLimitX);
        cuerpo.position = new Vector2(clampedX, cuerpo.position.y);
    }
}