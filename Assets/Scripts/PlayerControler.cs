using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerControler : MonoBehaviour
{
    private InputAction movimiento;
    private Vector2 accion;
    private bool colision;
    
    void Start()
    {
        movimiento = InputSystem.actions.FindAction("Move");
        if (InputSystem.actions.FindAction("Move") != null) movimiento.Enable();

    }

    void Update()
    {
        Colisiones();
        Moverse();
    }

    void Colisiones()
    {
        var posicion = transform.position;
        var hits= Physics.RaycastAll(posicion + new Vector3 (0, 0.5f, 0), transform.forward , 1);
        foreach (var hit in hits)
        {
            Collider collider = hit.collider;
            GameObject gameObject = collider.gameObject;
            Debug.Log(hits.Length);
        }


    }
    void Moverse()
    {
        if (movimiento.WasPressedThisFrame()) accion = movimiento.ReadValue<Vector2>();
        else accion = new (0, 0);

        if (accion.y > 0) transform.position += transform.forward; //W
        else if (accion.x < 0) transform.Rotate(0, -90, 0); //A
        else if (accion.x > 0) transform.Rotate(0, 90, 0); //D
        
    }
}
