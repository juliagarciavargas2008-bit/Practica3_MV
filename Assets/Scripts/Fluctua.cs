using UnityEngine;
using UnityEngine.UIElements;

public class Fluctua : MonoBehaviour
{
    [SerializeField]
    private float frecuencia; 
    [SerializeField]
    private float amplitud;

    private float positionx;
    private float positionz;
    private float positiony;
   
    void Start()
    {

        positiony = transform.position.y + Random.Range(-0.15f,0.15f) ;
    }

    void Update()
    {
        positionx = transform.position.x;
        positionz = transform.position.z;
        Vector3 dir = new Vector3(positionx, positiony + (amplitud * Mathf.Sin(frecuencia * Time.time)), positionz);
        transform.position = dir;
    }
}
