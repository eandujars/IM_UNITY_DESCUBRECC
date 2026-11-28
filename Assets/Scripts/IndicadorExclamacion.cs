using UnityEngine;

public class IndicadorExclamacion : MonoBehaviour
{
    [Tooltip("Arrastra aquí el objeto Icono_Exclamacion que está dentro de Personaje")]
    public GameObject iconoExclamacion;

    [Tooltip("Arrastra aquí el panel/cartel que se abre al pulsar Space")]
    public GameObject panelCartel;

    private bool jugadorCerca = false;

    private void Update()
    {
        if (!jugadorCerca || iconoExclamacion == null) return;

        bool cartelAbierto = panelCartel != null && panelCartel.activeInHierarchy;

        // Oculta la exclamación mientras el cartel esté abierto y la muestra si se cierra
        if (iconoExclamacion.activeSelf == cartelAbierto)
        {
            iconoExclamacion.SetActive(!cartelAbierto);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
            bool cartelAbierto = panelCartel != null && panelCartel.activeInHierarchy;

            if (iconoExclamacion != null && !cartelAbierto)
            {
                iconoExclamacion.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (iconoExclamacion != null)
            {
                iconoExclamacion.SetActive(false);
            }
        }
    }

    private void OnDisable()
    {
        jugadorCerca = false;
        if (iconoExclamacion != null)
        {
            iconoExclamacion.SetActive(false);
        }
    }
}