using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuPrincipalCompleto : MonoBehaviour
{
    [Header("Escena a Cargar")]
    public string nombreEscenaNivel1 = "Nivel1";

    [Header("Paneles UI")]
    public GameObject panelPrincipal; // Panel con botones Jugar, Créditos, Salir
    public GameObject panelCreditos;  // Panel de Créditos (inicia oculto)
    public TextMeshProUGUI textoCreditos;

    void Start()
    {
        Time.timeScale = 1f;
        if (panelPrincipal != null) panelPrincipal.SetActive(true);
        if (panelCreditos != null) panelCreditos.SetActive(false);

        if (textoCreditos != null)
        {
            textoCreditos.text =
                "REQUIEM: BLACK PROTOCOL\n\n" +
                "Estructura y Arquitectura de Videojuegos:\n" +
                "• Carlos Eduardo Ramírez Wong\n" +
                "• Yoel Castillo Madrigal\n\n" +
                "Universidad Fidélitas - 2026";
        }
    }

    public void BotonJugar()
    {
        Time.timeScale = 1f;
        if (EstadisticasJuego.Instancia != null)
            EstadisticasJuego.Instancia.ReiniciarEstadisticas();

        SceneManager.LoadScene(nombreEscenaNivel1);
    }

    public void BotonAbrirCreditos()
    {
        if (panelPrincipal != null) panelPrincipal.SetActive(false);
        if (panelCreditos != null) panelCreditos.SetActive(true);
    }

    public void BotonCerrarCreditos()
    {
        if (panelCreditos != null) panelCreditos.SetActive(false);
        if (panelPrincipal != null) panelPrincipal.SetActive(true);
    }

    public void BotonSalir()
    {
        Debug.Log("Saliendo de Requiem: Black Protocol...");
        Application.Quit();
    }
}
