
using UnityEngine;
using UnityEngine.InputSystem;

public class ChefController : MonoBehaviour
{
    [SerializeField] float velocidad = 8f;          // ①

    Rigidbody2D cuerpo;
    InputAction mover;
    float entradaX;

    void Awake()                                    // ②
    {
        cuerpo = GetComponent<Rigidbody2D>();
        mover = InputSystem.actions.FindAction("Move");
    }

    void Update()                                   // ③
    {
        entradaX = mover.ReadValue<Vector2>().x;
    }

    void FixedUpdate()                              // ④
    {
        cuerpo.linearVelocity = new Vector2(entradaX * velocidad, 0f);
    }
}