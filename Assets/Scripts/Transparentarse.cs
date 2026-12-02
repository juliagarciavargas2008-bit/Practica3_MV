using UnityEngine;

public class Transparentarse : MonoBehaviour
{
    [SerializeField]
    Material materialFinal;
    private float tiempoentrada;
    [SerializeField]
    private float tiempoActivado;
    private Material materialOriginal;
    private Renderer render;
    
    void Start()
    {
        Renderer render = this.gameObject.GetComponent<Renderer>();
        if (render != null) materialOriginal = render.material;
    }

    void Update()
    {
        if (tiempoentrada + tiempoActivado < Time.time)
        {
            if (render != null) render.material = materialOriginal;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Activado");
        tiempoentrada = Time.time;
        if (render != null ) render.material = materialFinal;
       
    }
}
