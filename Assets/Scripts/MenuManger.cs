using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManger : MonoBehaviour
{
    public GameObject menuInicio;
    public GameObject jugador;

    void Start()
    {
        Time.timeScale = 0; // juego pausado al inicio
        jugador.SetActive(false);
    }

    public void Jugar()
    {
        menuInicio.SetActive(false);
        jugador.SetActive(true);
        Time.timeScale = 1;
    }
    public void Reiniciar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
