using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class NPCGuia : MonoBehaviour
{
    public static NPCGuia dialogoActualActivo;

    [Header("Interfaz Estilo Layton")]
    public GameObject panelDialogo;
    public Image retratoJugador;
    public Image retratoNPC;
    public Sprite spriteRetratoNPC;
    public TextMeshProUGUI textoDialogo;

    [Header("NPC en la Plaza")]
    public GameObject indicadorExclamacion;

    [Header("Páginas de Historia y Mecánicas")]
    [TextArea(3, 5)]
    public string[] paginasDialogo;

    private int indicePagina = 0;
    private bool dialogoActivo = false;
    private bool jugadorCerca = false;

    private void Awake()
    {
        if (!dialogoActivo && panelDialogo != null) panelDialogo.SetActive(false);
        if (indicadorExclamacion != null) indicadorExclamacion.SetActive(false);
    }

    private void Update()
    {
        if (dialogoActivo)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SiguientePagina();
            }
            return;
        }

        if (jugadorCerca && Input.GetKeyDown(KeyCode.Space))
        {
            IniciarDialogo();
        }
    }

    public void IniciarDialogo()
    {
        if (paginasDialogo == null || paginasDialogo.Length == 0) return;

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        dialogoActualActivo = this;
        dialogoActivo = true;
        indicePagina = 0;

        if (panelDialogo != null)
        {
            panelDialogo.SetActive(true);
            panelDialogo.transform.SetAsLastSibling();
        }

        if (indicadorExclamacion != null) indicadorExclamacion.SetActive(false);

        if (retratoNPC != null)
        {
            if (spriteRetratoNPC != null) retratoNPC.sprite = spriteRetratoNPC;
            retratoNPC.color = Color.white;
        }

        if (retratoJugador != null) retratoJugador.color = new Color(0.7f, 0.7f, 0.7f, 1f);

        if (textoDialogo != null) textoDialogo.text = paginasDialogo[indicePagina];
        Time.timeScale = 0f;
    }

    public void AvanzarDialogoActual()
    {
        if (dialogoActualActivo != null)
        {
            dialogoActualActivo.SiguientePagina();
        }
    }

    public void SiguientePagina()
    {
        if (!dialogoActivo) return;

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        indicePagina++;

        if (indicePagina < paginasDialogo.Length)
        {
            if (textoDialogo != null) textoDialogo.text = paginasDialogo[indicePagina];
        }
        else
        {
            CerrarDialogo();
        }
    }

    private void CerrarDialogo()
    {
        if (dialogoActualActivo == this) dialogoActualActivo = null;
        dialogoActivo = false;
        indicePagina = 0;

        if (panelDialogo != null) panelDialogo.SetActive(false);
        if (indicadorExclamacion != null && jugadorCerca) indicadorExclamacion.SetActive(true);

        Time.timeScale = 1f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (!dialogoActivo && indicadorExclamacion != null)
            {
                indicadorExclamacion.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jugadorCerca = false;
            if (indicadorExclamacion != null) indicadorExclamacion.SetActive(false);
        }
    }
}