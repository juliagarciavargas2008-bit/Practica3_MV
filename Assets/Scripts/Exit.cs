using UnityEngine;

public class Exit : MonoBehaviour
{
    private Vector3 posSalida;

    void onTriggerEnter()
    {
        posSalida = this.transform.forward;
        if (GameManager.instance != null) JugadorFueraDelLaberinto(posSalida);
    }

}
