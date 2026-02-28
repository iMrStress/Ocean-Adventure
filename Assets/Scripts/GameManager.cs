using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private float counter;
    private bool detener;
    public LoopingBackground fondo;
    public SpawnObstacles spawner;
    bool isCounting = false;
    public float velocidadFinal = 3f;
    public Transform jugador;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void StartCounting()
    {
        isCounting = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isCounting)
            return;
        counter += Time.deltaTime;
        if (counter >= 50)
        {
            fondo.Pausar();
            jugador.position += Vector3.right * velocidadFinal * Time.deltaTime;
        }
        if (counter >= 40)
        {
            spawner.Pausar();
        }
    }
}
