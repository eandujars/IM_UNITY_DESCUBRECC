using UnityEngine;
using TMPro;

public class MonumentoInteractivo : MonoBehaviour
{
    [Header("Información del Monumento")]
    public string nombreMonumento; // Identificador para la mochila
    [TextArea(3, 10)]
    public string descripcionHistorica;

    [Header("UI (Interfaz)")]
    public GameObject panelFicha;
    public TMP_Text textoFicha;

    private bool jugadorEnZona = false;

    private void Update()
    {
        if (jugadorEnZona && Input.GetKeyDown(KeyCode.Space))
        {
            if (panelFicha != null)
            {
                bool nuevoEstado = !panelFicha.activeSelf;
                panelFicha.SetActive(nuevoEstado);

                if (nuevoEstado)
                {
                    // Muestra solo el texto escrito en Descripcion Historica
                    if (textoFicha != null)
                    {
                        textoFicha.text = descripcionHistorica;
                    }

                    // Marca el objetivo usando nombreMonumento (o el nombre del objeto Trigger si estuviera vacío)
                    if (MenuMochila.Instancia != null)
                    {
                        string idMonumento = string.IsNullOrEmpty(nombreMonumento) ? gameObject.name : nombreMonumento;
                        MenuMochila.Instancia.MarcarMonumentoVisitado(idMonumento);
                    }
                }
            }
            else
            {
                Debug.LogError("¡El panelFicha está vacío en el Inspector de " + gameObject.name + "!");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorEnZona = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorEnZona = false;
            if (panelFicha != null)
            {
                panelFicha.SetActive(false);
            }
        }
    }
}