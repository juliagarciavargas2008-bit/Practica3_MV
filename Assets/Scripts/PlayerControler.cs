using JetBrains.Annotations;
using NUnit.Framework.Constraints;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerControler : MonoBehaviour
{
    private InputAction movimiento;
    private InputAction recogerJoya;
    private InputAction soltarJoya;

    [SerializeField]
    private int energiaTotal;



    void Start()
    {
        movimiento = InputSystem.actions.FindAction("Move");
        if (movimiento != null) movimiento.Enable();
        recogerJoya = InputSystem.actions.FindAction("RecogerJoya");
        if (recogerJoya != null) recogerJoya.Enable();
        soltarJoya = InputSystem.actions.FindAction("SoltarJoya");
        if (soltarJoya != null) soltarJoya.Enable();

        joyasrecogidas = new GameObject[energiaTotal / 20];
        energia = energiaTotal;
}

    void Update()
    {
        GestionMovimiento();
        GestionJoya();
        Debug.Log(energia);
    }


    #region Movimiento
    private Vector2 accion;
    private bool colision;
    private void GestionMovimiento()
    {
        if (movimiento.WasPressedThisFrame()) accion = movimiento.ReadValue<Vector2>();
        else accion = new(0, 0);

        Colisiones();
        Rota();
        Avanza();
    }
    private void Colisiones()
    {
        var posicion = transform.position;
        colision = false;
        var hits = Physics.RaycastAll(posicion + new Vector3(0, 0.5f, 0), transform.forward, 1);
        foreach (var hit in hits)
        {
            Collider collider = hit.collider;
            GameObject gameObject = collider.gameObject;

            if (gameObject.GetComponent<Solido>() != null) colision = true;
        }
    }
    private void Rota()
    {
        if (accion.x < 0) transform.Rotate(0, -90, 0); //A
        if (accion.x > 0) transform.Rotate(0, 90, 0);  //D
    }
    private void Avanza()
    {
        if (!colision && accion.y > 0 && energia>0)
        {
            transform.position += transform.forward;
            DecreaseEnergia(energiaPorPaso);
        }
    }
    #endregion

    #region Joyas
    private int numJoyas = 0;
    GameObject[] joyasrecogidas;


    private void GestionJoya()
    {
        var hits = Physics.OverlapSphere(transform.position + new Vector3(0, 0.5f, 0), 1f);
        foreach (var hit in hits)
        {
            if (hit.gameObject.CompareTag("Joya"))
            {
                RecogeJoya(hit.gameObject);
            }
            else if (hit.gameObject.gameObject.GetComponent<Fantasma>() != null) ; //LLamar al GameManager
        }
        SoltarJoya();
    }
    private void RecogeJoya(GameObject hit)
    {
        if (recogerJoya.WasPressedThisFrame() && energia>(20*(1+numJoyas)))
        {
            joyasrecogidas[numJoyas] = hit.gameObject;
            hit.SetActive(false);
            numJoyas++;
        }
    }
    private void SoltarJoya() 
    {
        if (numJoyas > 0 && (soltarJoya.WasPressedThisFrame() || energia < 20 * (1 + numJoyas)))
        {
            numJoyas--;
            var posicion = joyasrecogidas[numJoyas].transform.position;
            posicion.x = transform.position.x;
            posicion.z = transform.position.z;
            joyasrecogidas[numJoyas].transform.position = posicion;
            joyasrecogidas[numJoyas].SetActive(true);

        }
    }

    public int NumJoyasAcarreadas()
    {
        return numJoyas;
    }
    #endregion

    #region Camara
    #endregion

    #region Energia
    [SerializeField]
    private int energiaPorPaso;
    [SerializeField]
    private int energiaCamara;
    private int energia;
    private void DecreaseEnergia(int num) 
    {
        energia -= num + numJoyas;
    }
    private void DrecreaseEnergíaCamara()
    {
        energia -= energiaCamara;
    }
    public void RecargarEnergia()
    {
        energia = energiaTotal;
    }
    public int GetEnergia()
    {
        return energia;
    }
 
    #endregion




}
