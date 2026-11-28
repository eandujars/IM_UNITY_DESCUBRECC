using UnityEngine;

public class IconoReboteUI : MonoBehaviour
{
    public float amplitud = 5f;
    public float velocidad = 6f;

    private RectTransform rectTransform;
    private Vector2 posicionInicial;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        posicionInicial = rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = posicionInicial;
        }
    }

    private void Update()
    {
        // Usa unscaledTime para que siga rebotando aunque Time.timeScale sea 0
        float offsetY = Mathf.Sin(Time.unscaledTime * velocidad) * amplitud;
        rectTransform.anchoredPosition = posicionInicial + new Vector2(0f, offsetY);
    }
}