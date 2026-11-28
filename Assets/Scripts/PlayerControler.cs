using JetBrains.Annotations;
using NUnit.Framework.Constraints;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerControler : MonoBehaviour
{
    [SerializeField]
    private GameObject prefab;
    private InputAction movimiento;
    private InputAction pillarJoya;
    private InputAction soltarJoya;
    private GameObject joya;
    private Vector2 accion;
    private bool colision;
    private bool hayjoya = false;
   

    void Start()
    {
        movimiento = InputSystem.actions.FindAction("Move");
        if (movimiento != null) movimiento.Enable();
        pillarJoya = InputSystem.actions.FindAction("PillarJoya");
        if (pillarJoya != null) pillarJoya.Enable();
        soltarJoya = InputSystem.actions.FindAction("SoltarJoya");
        if (soltarJoya != null) soltarJoya.Enable();

    }

    void Update()
    {
        Colisiones();
        Acciones();
    }

    void Colisiones()
    {
        var posicion = transform.position;
        colision = hayjoya = false;


        var hits= Physics.RaycastAll(posicion + new Vector3 (0, 0.5f, 0), transform.forward , 1);
        foreach (var hit in hits) //Objetos en la siguiente posicion
        {
            Collider collider = hit.collider;
            GameObject gameObject = collider.gameObject;

            if (gameObject.CompareTag("Joya"));
            else if (gameObject.GetComponent<Exit>()) Debug.Log("Exit");
            else colision = true;
        }
        var esfera = Physics.OverlapSphere(posicion + new Vector3(0, 0.5f, 0), 1);
        foreach (var elem in esfera) //Objetos en nuestra posicion
        {
            GameObject gameObject = elem.gameObject;
            if (gameObject.CompareTag("Joya"))
            {
                joya = gameObject;
                hayjoya = true;
            }
        }

    }
    void Acciones()
    {
        if (movimiento.WasPressedThisFrame()) accion = movimiento.ReadValue<Vector2>();
        else accion = new (0, 0);

        if (!colision && accion.y > 0) transform.position += transform.forward; //W
        else if (accion.x < 0) transform.Rotate(0, -90, 0); //A
        else if (accion.x > 0) transform.Rotate(0, 90, 0); //D
        else if (pillarJoya.WasPressedThisFrame() && hayjoya) //E
        {
            Destroy(joya);
            if (GameManager.instance!=null) GameManager.instance.JoyasEnLosBolsillos(1); //Suma 1 al bolsillo.
        }
        else if (soltarJoya.WasPressedThisFrame())//C
        {
                //if (GameManager.instance != null && GameManager.instance.JoyasEnLosBolsillos(0)!=0)//Poner limite con el GameManager
                prefab.transform.position = transform.position;
                Instantiate(prefab);
                GameManager.instance.JoyasEnLosBolsillos(-1);
        }
    }
}
