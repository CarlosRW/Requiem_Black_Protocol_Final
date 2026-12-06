using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TarjetaVictoria : MonoBehaviour
{
    [Header("UI Pantalla Victoria")]
    public GameObject panelVictoria;
    public TextMeshProUGUI textoEstadisticas;

    void Start()
    {
        if (panelVictoria != null) panelVictoria.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        Time.timeScale = 0f;
        if (panelVictoria != null) panelVictoria.SetActive(true);

        if (textoEstadisticas != null && EstadisticasJuego.Instancia != null)
        {
            EstadisticasJuego.Instancia.partidaActiva = false;
            float pct = EstadisticasJuego.Instancia.ObtenerPorcentajeEliminados();
            int elim = EstadisticasJuego.Instancia.enemigosEliminados;
            int tot = EstadisticasJuego.Instancia.enemigosTotales;
            int golpes = EstadisticasJuego.Instancia.golpesRecibidos;
            int segs = Mathf.FloorToInt(EstadisticasJuego.Instancia.tiempoJugado);

            textoEstadisticas.text =
                $"ENEMIGOS ELIMINADOS: {elim} / {tot} ({pct:F0}%)\n" +
                $"DAÑO RECIBIDO: {golpes} impactos\n" +
                $"TIEMPO TOTAL: {segs / 60:00}:{segs % 60:00}";
        }
    }

    public void BotonReiniciarJuego()
    {
        Time.timeScale = 1f;
        if (EstadisticasJuego.Instancia != null) EstadisticasJuego.Instancia.ReiniciarEstadisticas();
        SceneManager.LoadScene("Nivel1");
    }

    public void BotonMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu Principal");
    }
}
