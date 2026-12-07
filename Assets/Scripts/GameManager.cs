using JetBrains.Annotations;
using TMPro;
using UnityEditor.ShaderKeywordFilter;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    //atributos serializados

    [SerializeField]
    private TextMeshProUGUI GuiEnergia;
    [SerializeField]
    private TextMeshProUGUI GuiJoyas;
    [SerializeField]
    private GameObject GameOver;
    [SerializeField]
    private GameObject GameWon;
    [SerializeField]
    private GameObject Exit;

    //atributos privados

    public static GameManager instance;
    private PlayerControler player;
    private GameObject entrada;
    private int energia;
    private int joyas;
    private bool capturado;
    private Transform posSalida;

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
        entrada = UnityEngine.Object.FindAnyObjectByType<Exit>().gameObject;
        capturado = false;

        if (entrada == null)
        {
            Debug.Log("el laberinto no tiene entrada");
        }
        else
        {
            posSalida = entrada.transform;
        }
        if (player != null)
        {
            energia = player.GetEnergia();
        }
        if (GuiEnergia != null)
        {
            GuiEnergia.text = "Enería: " + energia;
        }
        if (GuiJoyas != null)
        {
            GuiJoyas.text = "Joyas: " + joyas;
        }
        if (GameOver != null)
        {
            GameOver.SetActive(false);
        }
        if (GameWon  != null)
        {
            GameWon.SetActive(false);
        }
        if (Exit != null)
        {
            Exit.SetActive(false);
        }
    }
    void Update()
    {
        if (joyas == 0 && energia != 0 && !capturado)
        {
            player.enabled = false;
            GameWon.SetActive(true);
        }
        else if (player.MuertePorFaltaDeEnergia())
        {
            player.enabled = false;
            GameOver.SetActive(true);
        }
    }

    public void ActualizaEnergia(int energia)
    {
        if (GuiEnergia != null) GuiEnergia.text = "Energía: " + energia;
    }
    public void ActualizarJoyas()
    {
        if (GuiJoyas != null) GuiJoyas.text = "Joyas: " + joyas;
    }
    public void JugadorFueraDelLaberinto(int joyasAcarreadas)
    {
        joyas -= joyasAcarreadas;
        player.enabled = false; 
        Exit.SetActive(true); //Panel de que se ha salido
        ActualizarJoyas();
    }
    public void EnterLevel()
    {
        player.enabled = true;
        player.EnterLaberinto(posSalida);
        Exit.SetActive(false);
    }
    public void JugadorCapturado()
    {
        capturado = true;
        player.enabled = false;
        GameOver.SetActive(true); //Paneles de has perdido
    }
    public void Reiniciar()
    {
        SceneManager.LoadScene(0);
    }
    public void Menu()
    {
        SceneManager.LoadScene(1 );
    }
}
