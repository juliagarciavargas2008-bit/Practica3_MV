using Unity.VisualScripting;
using UnityEngine;

public class Fantasma : MonoBehaviour
{
    [SerializeField]
    private float delayInSecs;
    private float tiempoInicioMov = 0;

    void Update()
    {
        if (tiempoInicioMov + delayInSecs < Time.time)
        {
            Movimiento();
        }
    }

    private void Movimiento()
    {
        transform.Rotate(new Vector3(0, 180, 0));
        int i = 0;
        while ((i < 4) && !RotateAndMove()) i++;
    }
    private bool RotateAndMove()
    {
        tiempoInicioMov = Time.time;
        bool colision = false;

        transform.Rotate(0, 90, 0);
        var hits = Physics.RaycastAll(transform.position + Vector3.up*0.5f, transform.forward, 1);
        foreach(var hit in hits)
        {
            if (!hit.collider.isTrigger) colision = true;
            else if (hit.collider.gameObject.GetComponent<PlayerControler>() != null)
            {
                if (GameManager.instance != null)
                {
                    GameManager.instance.JugadorCapturado();
                    this.enabled = false;
                }
            }
            //LLamr al GameManager;
            else if (hit.collider.gameObject.GetComponent<Exit>() != null) colision = true;
        }
        if (!colision) transform.position += transform.forward;
        return !colision;
    }
}
