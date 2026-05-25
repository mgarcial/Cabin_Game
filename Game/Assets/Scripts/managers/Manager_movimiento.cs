using UnityEngine;
using UnityEngine.InputSystem;

public class Manager_movimiento : MonoBehaviour
{
    public static Vector2 movimiento;

    PlayerInput playerInput;
    InputAction accionMovimiento;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        accionMovimiento = playerInput.actions["Movimiento"];
    }

    private void Update()
    {
        movimiento = accionMovimiento.ReadValue<Vector2>();
    }
}
