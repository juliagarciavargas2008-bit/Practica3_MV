using Unity.Mathematics;
using UnityEngine;

public class Rota : MonoBehaviour
{
    [SerializeField]
    private float speed;
    private float rotationy;
    void Start()
    {
        rotationy = transform.rotation.y + UnityEngine.Random.Range(-30f, 30f);
    }

    void Update()
    {
        transform.Rotate(0, speed, 0);
    }
}
