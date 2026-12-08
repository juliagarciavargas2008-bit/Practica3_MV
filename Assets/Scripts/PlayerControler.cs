using JetBrains.Annotations;
using NUnit.Framework.Constraints;
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerControler : MonoBehaviour
{
    // acciones

    private InputAction movimiento;
    private InputAction recogerJoya;
    private InputAction soltarJoya;
    private InputAction cambioCamaras;

    //atributos serializados

    [SerializeField]
    private int energiaTotal;
    [SerializeField]
    private GameObject camera1;
    [SerializeField]
    private GameObject camera2;
    [SerializeField]
    private float delayCameraInSecs;

    //atributos privados

    private GameObject[] joyasrecogidas;
    private Vector2 accion;
    private float tiempoUltimaActivacion;
    private int numJoyas;
    private int energia;
    private bool colision;
    private bool topcamara;

    void Start()
    {
        //inicializar todas las acciones que se necesitan
        movimiento = InputSystem.actions.FindAction("Move");    
        if (movimiento != null) movimiento.Enable();
        recogerJoya = InputSystem.actions.FindAction("RecogerJoya");
        if (recogerJoya != null) recogerJoya.Enable();
        soltarJoya = InputSystem.actions.FindAction("SoltarJoya");
        if (soltarJoya != null) soltarJoya.Enable();
        cambioCamaras = InputSystem.actions.FindAction("Enter");
        if (cambioCamaras != null) cambioCamaras.Enable();

        joyasrecogidas = new GameObject[energiaTotal / 20]; //contenedor de las joyas
        energia = energiaTotal;                             //se pone la energía disponible al máximo al comienzo
        numJoyas = 0;
        tiempoUltimaActivacion = 0;
        topcamara = false;
    }

    void Update()
    {
        if (!topcamara)
        {
            GestionMovimiento();
            GestionJoya();
        }
        GestionCamara();
    }


    #region Movimiento
    private void GestionMovimiento()
    {
        if (movimiento.WasPressedThisFrame()) accion = movimiento.ReadValue<Vector2>();
        else accion = new(0, 0);

        Colisiones();
        if (accion.y > 0 && !colision) Avanza();
        else if (accion.x < 0) Rota(-90); //A
        else if (accion.x > 0) Rota(90); //D
    }
    private void Colisiones()
    {
        var posicion = transform.position + Vector3.up * 0.5f;
        colision = false;
        var hits = Physics.RaycastAll(posicion, transform.forward, 1);
        foreach (var hit in hits)
        {
            Collider collider = hit.collider;
            if (!collider.isTrigger) colision = true;
        }
    }
    private void Rota(float degrees)
    {
        transform.Rotate(new Vector3(0, degrees, 0));
    }
    private void Avanza()
    {
        transform.position += transform.forward;
        DecreaseEnergia(1 + numJoyas);
    }
    #endregion

    #region Joyas
    
    private void GestionJoya()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position + new Vector3(0, 0.5f, 0), 0.5f);
        foreach (var hit in hits)
        {
            if (hit.gameObject.tag == "Joya")
            {
                if (recogerJoya.WasPressedThisFrame() && energia > (20 * (1 + numJoyas))) RecogeJoya(hit.gameObject);
            }
            else if (hit.gameObject.GetComponent<Fantasma>() != null)
            {
                if (GameManager.instance != null) GameManager.instance.JugadorCapturado();
            }
        }
        if (numJoyas > 0 && (soltarJoya.WasPressedThisFrame() || energia < 20 * (numJoyas))) SoltarJoya();
    }
    private void RecogeJoya(GameObject hit)
    {
        joyasrecogidas[numJoyas] = hit.gameObject;
        hit.SetActive(false);
        numJoyas++;
    }
    private void SoltarJoya()
    {
        numJoyas--;
        var posicion = joyasrecogidas[numJoyas].transform.position;
        posicion.x = transform.position.x;
        posicion.z = transform.position.z;
        joyasrecogidas[numJoyas].transform.position = posicion;
        joyasrecogidas[numJoyas].SetActive(true);
        joyasrecogidas[numJoyas] = null;
    }

    public int NumJoyasAcarreadas()
    {
        return numJoyas;
    }

    public void DestruirJoyas()
    {
        foreach( GameObject joya in joyasrecogidas)
        {
            Destroy(joya);
        }
    }
    #endregion

    #region Camara

    private void GestionCamara()
    {
        if (cambioCamaras.WasPressedThisFrame() && tiempoUltimaActivacion + delayCameraInSecs < Time.time && energia > 2)
        {
            tiempoUltimaActivacion = Time.time;
            SwitchCameras();
            DecreaseEnergia(2);
        }
        if (topcamara && tiempoUltimaActivacion + delayCameraInSecs < Time.time)
        {
            SwitchCameras();
        }

    }
    private void SwitchCameras()
    {
        if (camera1.activeInHierarchy)
        {
            camera1.SetActive(false);
            camera2.SetActive(true);
            topcamara = true;
        }
        else
        {
            camera1.SetActive(true);
            camera2.SetActive(false);
            topcamara = false;
        }
    }

    #endregion

    #region Energia
   
    private void DecreaseEnergia(int num)
    {
        energia -= num;
        if (GameManager.instance != null) GameManager.instance.ActualizaEnergia(energia);
    }
    
    public void RecargarEnergia()
    {
        energia = energiaTotal;
        if (GameManager.instance != null) GameManager.instance.ActualizaEnergia(energia);

    }
    public bool MuertePorFaltaDeEnergia()
    {
        if (energia == 0)
        {
            return true;
        }
        return false;
    }
    public int GetEnergia()
    {
        return energia;
    }

    #endregion

    public void EnterLaberinto(Transform posSalida)
    {
        DestruirJoyas();
        numJoyas = 0;

        RecargarEnergia(); 

        transform.Rotate(0, 180, 0);
        transform.position = posSalida.position + transform.forward;
    }




}
