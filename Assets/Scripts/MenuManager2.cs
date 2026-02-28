using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager2: MonoBehaviour
{
    public GameObject jugador;

    public void Reiniciar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
