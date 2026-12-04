using JetBrains.Annotations;
using TMPro;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI GuiEnergia;

    public static GameManager instance;
    PlayerControler player;
    private int energia;
    private int joyas;
    private bool capturado = false;

    void Start()
    {
        if (instance != null)
        {
            Destroy(this.gameObject);
            return;
        }

        instance = this;
        player = UnityEngine.Object.FindAnyObjectByType<PlayerControler>();
        joyas = GameObject.FindGameObjectsWithTag("Joya").Length;

        if (player != null) energia = player.GetEnergia();
        if (GuiEnergia != null) GuiEnergia.text = "Enería: " + energia;

    }
    void Update()
    {
        if (joyas == 0 && energia != 0 && !capturado)
        {
            Ganado();
        }
    }

    public void ActualizaEnergia(int energia)
    {
        if (GuiEnergia != null) GuiEnergia.text = "Energía: " + energia;

    }

    private Transform posSalida;
    public void JugadorFueraDelLaberinto(int joyasAcarreadas, Transform salida)
    {
        joyas -= joyasAcarreadas;
        player.enabled = false;
        posSalida = salida;

        //Paneles activos y actualizar gui joyas

    }
    public void EnterLevel(Transform posSalida)
    {
        player.enabled = true;
        player.EnterLaberinto(posSalida);
    }
    public void JugadorCapturado()
    {
        capturado = true;
        player.enabled = false;
        //Paneles de has perdido
    }
    public void Ganado()
    {
        // panel de partida ganada
    }
}
