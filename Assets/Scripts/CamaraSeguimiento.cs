using UnityEngine;
using UnityEngine.SceneManagement;

public class CamaraSeguimiento : MonoBehaviour
{
    public Transform objetivo; // Arrastra aquí a Personaje
    public float suavizado = 8f;

    private Camera cam;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        if (objetivo == null || cam == null) return;

        Vector3 destino = new Vector3(objetivo.position.x, objetivo.position.y, transform.position.z);
        Bounds? limites = ObtenerLimitesEscenarioActivo();

        if (limites.HasValue)
        {
            Bounds b = limites.Value;
            float mitadAltoCam = cam.orthographicSize;
            float mitadAnchoCam = mitadAltoCam * cam.aspect;

            // Eje X: si el mapa es más estrecho que la pantalla, centra la cámara. Si es más ancho, la limita a los bordes
            if (b.size.x <= mitadAnchoCam * 2f)
            {
                destino.x = b.center.x;
            }
            else
            {
                destino.x = Mathf.Clamp(destino.x, b.min.x + mitadAnchoCam, b.max.x - mitadAnchoCam);
            }

            // Eje Y: si el mapa es más bajo que la pantalla, centra la cámara. Si es más alto, la limita a los bordes
            if (b.size.y <= mitadAltoCam * 2f)
            {
                destino.y = b.center.y;
            }
            else
            {
                destino.y = Mathf.Clamp(destino.y, b.min.y + mitadAltoCam, b.max.y - mitadAltoCam);
            }
        }

        transform.position = Vector3.Lerp(transform.position, destino, suavizado * Time.deltaTime);
    }

    private Bounds? ObtenerLimitesEscenarioActivo()
    {
        GameObject[] raices = SceneManager.GetActiveScene().GetRootGameObjects();
        SpriteRenderer fondoPrincipal = null;
        float mayorArea = 0f;

        foreach (GameObject obj in raices)
        {
            if (obj.activeInHierarchy && obj.name.StartsWith("Escenario"))
            {
                foreach (SpriteRenderer sr in obj.GetComponentsInChildren<SpriteRenderer>())
                {
                    float area = sr.bounds.size.x * sr.bounds.size.y;
                    if (area > mayorArea)
                    {
                        mayorArea = area;
                        fondoPrincipal = sr;
                    }
                }
            }
        }

        return fondoPrincipal != null ? fondoPrincipal.bounds : null;
    }
}