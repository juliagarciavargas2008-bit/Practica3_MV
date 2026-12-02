using UnityEngine;

public class Transparentarse : MonoBehaviour
{
<<<<<<< HEAD
<<<<<<< HEAD
=======
>>>>>>> origin/main
    [SerializeField]
    Material materialFinal;
    private float tiempoentrada;
    [SerializeField]
    private float tiempoActivado;
<<<<<<< HEAD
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
=======
    private Material materialOriginal;
    private Renderer render;
    
    void Start()
    {
        Renderer render = this.gameObject.GetComponent<Renderer>();
        if (render != null) materialOriginal = render.material;
>>>>>>> origin/main
    }

    void Update()
    {
<<<<<<< HEAD
<<<<<<< HEAD
=======
>>>>>>> origin/main
        if (tiempoentrada + tiempoActivado < Time.time)
        {
            if (render != null) render.material = materialOriginal;
        }
    }
<<<<<<< HEAD
    public void Transparentar()
    {
        tiempoentrada = Time.time;
        if (render != null ) render.material = materialFinal;
       
=======
        
>>>>>>> parent of d1487d2 (Player Controles ya tiene cámaras y la cámara ya sigue)
=======
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Activado");
        tiempoentrada = Time.time;
        if (render != null ) render.material = materialFinal;
       
>>>>>>> origin/main
    }
}
