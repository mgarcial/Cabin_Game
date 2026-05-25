using UnityEngine;

public class Movimiento_Jugador : MonoBehaviour
{
    [SerializeField] float velMovimiento = 5f;

    Vector2 movimiento;
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        movimiento.Set(Manager_movimiento.movimiento.x, Manager_movimiento.movimiento.y);
        rb.linearVelocity = movimiento * velMovimiento;
    }
}
