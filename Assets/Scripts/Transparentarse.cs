using UnityEngine;

public class Transparentarse : MonoBehaviour
{
<<<<<<< HEAD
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
=======
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
>>>>>>> parent of d1487d2 (Player Controles ya tiene cámaras y la cámara ya sigue)
    }

    // Update is called once per frame
    void Update()
    {
<<<<<<< HEAD
        if (tiempoentrada + tiempoActivado < Time.time)
        {
            if (render != null) render.material = materialOriginal;
        }
    }
    public void Transparentar()
    {
        tiempoentrada = Time.time;
        if (render != null ) render.material = materialFinal;
       
=======
        
>>>>>>> parent of d1487d2 (Player Controles ya tiene cámaras y la cámara ya sigue)
    }
}
