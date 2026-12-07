using UnityEngine;

public class Exit : MonoBehaviour
{

    void OnTriggerEnter(Collider other) //avisa al game manager que el jugador ha salido del laberinto
    {
        PlayerControler player = other.gameObject.GetComponent<PlayerControler>();
        if (GameManager.instance != null) GameManager.instance.JugadorFueraDelLaberinto(player.NumJoyasAcarreadas());
    }

}
