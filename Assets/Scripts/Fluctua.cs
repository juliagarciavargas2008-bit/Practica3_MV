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

        positiony = Random.Range(positiony - 0.20f, positiony + 0.3f) ;
    }

    void Update()
    {
        positionx = transform.position.x;
        positionz = transform.position.z;
        Vector3 dir = new Vector3(positionx, positiony + (amplitud * Mathf.Sin(frecuencia * Time.time)), positionz);
        transform.position = dir;
    }
}
