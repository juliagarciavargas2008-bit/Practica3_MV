using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;

public class Camara : MonoBehaviour
{
    [SerializeField]
    private Transform target;
    [SerializeField]
    private float SmoothLevel;

    /* Direccion, en el sistema de coordenadas del target, que une el target
     * con la cámara. Se establece en el arranque y es el que se intenta mantener.*/
    private Vector3 offsetInTargetSpace;
    //Distancia a mantener conn el objetivo
    private float distToTarget;



    void LateUpdate()
    {
        //Posicion que querríamos tener. Transformamos la dirección a coordenadas del mundo y le
        //sumamos la posición actual (también en coordenadas del mundo)
        Vector3 newPos = target.transform.position + target.transform.TransformDirection(offsetInTargetSpace);

        //Movemos la cámara
        transform.position = Vector3.Lerp(transform.position, newPos, Time.deltaTime * SmoothLevel);

        //Y hacemos que mire al target
        SmoothLookAt();

    }
    void Awake()
    {
        if (target == null)
        {
            Debug.LogWarning("Smoth camera sin objeto asignado. Componente deshabilitado");
            this.enabled = false;
            return;
        }
        offsetInTargetSpace = target.transform.InverseTransformDirection(transform.position - target.transform.position);
        distToTarget = (transform.position - target.position).magnitude;
    }

    void SmoothLookAt()
    {
        //Creamos un vector desde la cámara hacia el jugador
        Vector3 relPlayerPosition = target.position - transform.position + 0.5f * Vector3.up;

        //Creamos una rotacion basada en lal posicion relativa del jugador
        Quaternion lookAtRotation = Quaternion.LookRotation(relPlayerPosition, Vector3.up);

        //Intercambia la rotación de la cámara entre su rotación actual y la rotación que mira al jugador
        transform.rotation = Quaternion.Lerp(transform.rotation, lookAtRotation, SmoothLevel * Time.deltaTime);
        Colision(relPlayerPosition);
    }

    void Colision(Vector3 rayo)
    {
        Vector3 tamaño = (target.transform.position - transform.position);
<<<<<<< HEAD
        var hits = Physics.RaycastAll(transform.position, rayo,1 );        foreach(var hit in hits)
        {
            var componente = hit.collider.gameObject.GetComponent<Transparentarse>();
            if (componente != null) componente.Transparentar();
=======
        var hits = Physics.RaycastAll(transform.position, rayo, 2);
        foreach(var hit in hits)
        {
            Debug.Log (hit.collider.gameObject);
>>>>>>> origin/main
        }
    }
}
