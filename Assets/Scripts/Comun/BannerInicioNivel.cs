using System.Collections;
using UnityEngine;
using TMPro;

public class BannerInicioNivel : MonoBehaviour
{
    public GameObject panelBanner;
    public TextMeshProUGUI textoObjetivo;
    [TextArea] public string mensaje = "NIVEL 2: SUBSUELO - Encuentra la tarjeta de acceso y escapa";
    public float duracion = 4f;

    void Start()
    {
        if (panelBanner != null)
        {
            if (textoObjetivo != null) textoObjetivo.text = mensaje;
            StartCoroutine(OcultarBanner());
        }
    }

    IEnumerator OcultarBanner()
    {
        panelBanner.SetActive(true);
        yield return new WaitForSeconds(duracion);
        panelBanner.SetActive(false);
    }
}
