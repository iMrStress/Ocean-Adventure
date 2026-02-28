using UnityEngine;

public class MovimientoEnemigo : MonoBehaviour
{
    public float velocidad = 3f;

    void Update()
    {
        transform.position += Vector3.left * velocidad * Time.deltaTime;

        if (transform.position.x < -15f)
        {
            Destroy(gameObject);
        }
    }
}