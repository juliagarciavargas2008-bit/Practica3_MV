using UnityEngine;

public class Exit : MonoBehaviour
{

    void OnTriggerEnter(Collider other)
    {
        var player = other.gameObject.GetComponent<PlayerControler>();
        if (GameManager.instance != null) GameManager.instance.JugadorFueraDelLaberinto(player.NumJoyasAcarreadas(), this.transform);
    }

}
