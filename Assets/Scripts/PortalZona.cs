using UnityEngine;

public class TransicionEscenario : MonoBehaviour
{
    [Header("Escenarios")]
    public GameObject escenarioActual;
    public GameObject escenarioDestino;

    [Header("Jugador y Posición")]
    public Transform jugador;
    public Transform puntoAparicionDestino;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // 1. Apaga el mapa actual (desactiva sus muros, carteles y triggers)
            escenarioActual.SetActive(false);

            // 2. Enciende el mapa de destino
            escenarioDestino.SetActive(true);

            // 3. Coloca al jugador en el punto de entrada del nuevo mapa
            jugador.position = puntoAparicionDestino.position;
        }
    }
}
