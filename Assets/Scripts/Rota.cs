using Unity.Mathematics;
using UnityEngine;

public class Rota : MonoBehaviour
{
    [SerializeField]
    private float vueltasPorSegundo;
    private float rotationy;
    void Start()
    {
        rotationy = transform.rotation.y + UnityEngine.Random.Range(-30f, 30f);
        transform.rotation = new quaternion (0f,rotationy ,0f, 1f);
    }

    void Update()
    {
        transform.Rotate(0, vueltasPorSegundo*360*Time.deltaTime, 0);
    }
}
