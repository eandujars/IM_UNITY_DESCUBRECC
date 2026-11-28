using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMochila : MonoBehaviour
{
    public static MenuMochila Instancia;

    [Header("Paneles Principales")]
    public GameObject panelMochilaBase;    // Contenedor principal
    public GameObject subPanelMenuGrid;    // Cuadrícula con los iconos
    public GameObject subPanelObjetivos;  // Detalle de Objetivos 
    public GameObject subPanelTeclas;     // Detalle de Controles
    public GameObject panelPantallaFinal;  // Imagen final al completar todo

    [Header("Ajustes Victoria")]
    public float retrasoPantallaFinal = 2.5f;

    [Header("Velos de Objetivos (arrastra el hijo 'Velo' de cada tarjeta)")]
    public GameObject veloAyuntamiento;
    public GameObject veloTorreBujaco;
    public GameObject veloArcoEstrella;
    public GameObject veloLetras;
    public GameObject veloGolfines;
    public GameObject veloConcatedral;
    public GameObject veloSanJorge;
    public GameObject veloCanovas;
    public GameObject veloParquePrincipe;
    public GameObject veloSantuario;

    // --- Estado de Visitas ---
    private bool visitadoAyuntamiento = false;
    private bool visitadoTorreBujaco = false;
    private bool visitadoArcoEstrella = false;
    private bool visitadoLetras = false;
    private bool visitadoGolfines = false;
    private bool visitadoConcatedral = false;
    private bool visitadoSanJorge = false;
    private bool visitadoCanovas = false;
    private bool visitadoParquePrincipe = false;
    private bool visitadoSantuario = false;

    private bool juegoCompletado = false;

    private void Awake()
    {
        Instancia = this;
    }

    private void Start()
    {
        if (panelMochilaBase != null) panelMochilaBase.SetActive(false);
        if (panelPantallaFinal != null) panelPantallaFinal.SetActive(false);
        ActualizarVelosObjetivos();
        MostrarMenuPrincipal();
    }

    private void Update()
    {
        if (MenuInicio.Instancia != null && MenuInicio.Instancia.EstaEnInicio()) return;
        if (panelPantallaFinal != null && panelPantallaFinal.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleMochila();
        }
    }

    public void ToggleMochila()
    {
        if (panelMochilaBase == null) return;

        bool estado = !panelMochilaBase.activeSelf;
        panelMochilaBase.SetActive(estado);

        Time.timeScale = estado ? 0f : 1f;

        if (estado)
        {
            MostrarMenuPrincipal();
        }
    }

    // --- NAVEGACIÓN ENTRE PANTALLAS ---

    public void MostrarMenuPrincipal()
    {
        if (subPanelMenuGrid != null) subPanelMenuGrid.SetActive(true);
        if (subPanelObjetivos != null) subPanelObjetivos.SetActive(false);
        if (subPanelTeclas != null) subPanelTeclas.SetActive(false);
    }

    public void MostrarObjetivos()
    {
        if (subPanelMenuGrid != null) subPanelMenuGrid.SetActive(false);
        if (subPanelObjetivos != null) subPanelObjetivos.SetActive(true);
        if (subPanelTeclas != null) subPanelTeclas.SetActive(false);
        ActualizarVelosObjetivos();
    }

    public void MostrarTeclas()
    {
        if (subPanelMenuGrid != null) subPanelMenuGrid.SetActive(false);
        if (subPanelObjetivos != null) subPanelObjetivos.SetActive(false);
        if (subPanelTeclas != null) subPanelTeclas.SetActive(true);
    }

    public void SalirMochila()
    {
        if (panelMochilaBase != null)
        {
            panelMochilaBase.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void MarcarMonumentoVisitado(string nombreMonumento)
    {
        if (string.IsNullOrEmpty(nombreMonumento)) return;

        string nombre = nombreMonumento.ToLower();

        if (nombre.Contains("ayuntamiento")) visitadoAyuntamiento = true;
        else if (nombre.Contains("torre") || nombre.Contains("bujaco")) visitadoTorreBujaco = true;
        else if (nombre.Contains("arco") || nombre.Contains("estrella")) visitadoArcoEstrella = true;
        else if (nombre.Contains("letras") || nombre.Contains("letrero") || nombre.Contains("caceres") || nombre.Contains("cáceres")) visitadoLetras = true;
        else if (nombre.Contains("golfines")) visitadoGolfines = true;
        else if (nombre.Contains("concatedral") || nombre.Contains("catedral") || nombre.Contains("santa maría") || nombre.Contains("santa maria") || nombre.Contains("stamaria")) visitadoConcatedral = true;
        else if (nombre.Contains("jorge")) visitadoSanJorge = true;
        else if (nombre.Contains("cánovas") || nombre.Contains("canovas")) visitadoCanovas = true;
        else if (nombre.Contains("príncipe") || nombre.Contains("principe")) visitadoParquePrincipe = true;
        else if (nombre.Contains("santuario") || nombre.Contains("montaña") || nombre.Contains("montana")) visitadoSantuario = true;

        ActualizarVelosObjetivos();
        ComprobarTodosLosObjetivos();
    }

    private void ActualizarVelosObjetivos()
    {
        // Si el monumento aún NO está visitado (!visitado), el velo sigue activo (true).
        // Al visitarlo (true), el velo se desactiva (false) y revela la imagen.
        if (veloAyuntamiento != null) veloAyuntamiento.SetActive(!visitadoAyuntamiento);
        if (veloTorreBujaco != null) veloTorreBujaco.SetActive(!visitadoTorreBujaco);
        if (veloArcoEstrella != null) veloArcoEstrella.SetActive(!visitadoArcoEstrella);
        if (veloLetras != null) veloLetras.SetActive(!visitadoLetras);
        if (veloGolfines != null) veloGolfines.SetActive(!visitadoGolfines);
        if (veloConcatedral != null) veloConcatedral.SetActive(!visitadoConcatedral);
        if (veloSanJorge != null) veloSanJorge.SetActive(!visitadoSanJorge);
        if (veloCanovas != null) veloCanovas.SetActive(!visitadoCanovas);
        if (veloParquePrincipe != null) veloParquePrincipe.SetActive(!visitadoParquePrincipe);
        if (veloSantuario != null) veloSantuario.SetActive(!visitadoSantuario);
    }

    private void ComprobarTodosLosObjetivos()
    {
        if (juegoCompletado) return;

        bool todosCompletados =
            visitadoAyuntamiento &&
            visitadoTorreBujaco &&
            visitadoArcoEstrella &&
            visitadoLetras &&
            visitadoGolfines &&
            visitadoConcatedral &&
            visitadoSanJorge &&
            visitadoCanovas &&
            visitadoParquePrincipe &&
            visitadoSantuario;

        if (todosCompletados)
        {
            juegoCompletado = true;
            StartCoroutine(MostrarVictoriaConRetraso());
        }
    }

    private IEnumerator MostrarVictoriaConRetraso()
    {
        yield return new WaitForSecondsRealtime(retrasoPantallaFinal);

        if (panelMochilaBase != null) panelMochilaBase.SetActive(false);
        if (panelPantallaFinal != null) panelPantallaFinal.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}