using JetBrains.Annotations;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private int numjoyas;
    private int numjoyasenlosbolsillos;

    void Start()
    {
        if (instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;

        numjoyas = GameObject.FindGameObjectsWithTag("Joya").Length;
    }

    void Update()
    {
        
    }

    public int NumJoyas()
    {
        return numjoyas;
    }
    public int JoyasEnLosBolsillos(int i)
    {
        numjoyasenlosbolsillos += i;
        return numjoyasenlosbolsillos;
    }
}
