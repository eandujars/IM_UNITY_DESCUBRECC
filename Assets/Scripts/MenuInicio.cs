using UnityEngine;

public class MenuInicio : MonoBehaviour
{
    public static MenuInicio Instancia;

    [Header("Paneles de la Portada")]
    public GameObject panelPantallaInicio;
    public GameObject panelControles;
    public GameObject panelCopyright;

    [Header("Escenario Inicial")]
    public GameObject escenarioPlazaMayor;

    private void Awake()
    {
        if (Instancia == null) Instancia = this;
    }

    private void Start()
    {
        if (panelPantallaInicio != null)
        {
            panelPantallaInicio.SetActive(true);
            Time.timeScale = 0f;
        }

        CerrarSubPaneles();
    }

    public bool EstaEnInicio()
    {
        return panelPantallaInicio != null && panelPantallaInicio.activeSelf;
    }

    public void IniciarPartida()
    {
        if (escenarioPlazaMayor != null) escenarioPlazaMayor.SetActive(true);
        if (panelPantallaInicio != null) panelPantallaInicio.SetActive(false);
        Time.timeScale = 1f;
    }

    public void AbrirControles()
    {
        if (panelControles != null) panelControles.SetActive(true);
        if (panelCopyright != null) panelCopyright.SetActive(false);
    }

    public void AbrirCopyright()
    {
        if (panelCopyright != null) panelCopyright.SetActive(true);
        if (panelControles != null) panelControles.SetActive(false);
    }

    public void CerrarSubPaneles()
    {
        if (panelControles != null) panelControles.SetActive(false);
        if (panelCopyright != null) panelCopyright.SetActive(false);
    }
}