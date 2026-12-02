using UnityEngine;

public class Transparentarse : MonoBehaviour
{
    [SerializeField]
    Material materialFinal;
    private float tiempoentrada;
    [SerializeField]
    private float tiempoActivado;
    [SerializeField]
    private GameObject dibujo;
    private Material materialOriginal;
    private Renderer render;

    
    void Start()
    {
        render = dibujo.gameObject.GetComponent<Renderer>();
        if (render != null) materialOriginal = render.material;
    }

    void Update()
    {
        if (tiempoentrada + tiempoActivado < Time.time)
        {
            if (render != null) render.material = materialOriginal;
        }
    }
    public void Transparentar()
    {
        tiempoentrada = Time.time;
        if (render != null ) render.material = materialFinal;
       
    }
}
