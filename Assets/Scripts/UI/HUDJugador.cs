using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD básico: barra de salud + munición + arma equipada (GDD, sección VII-A).
/// Usa UI clásica (Canvas + Image + Text), no requiere TextMeshPro.
/// </summary>
public class HUDJugador : MonoBehaviour
{
    [Header("Jugador")]
    [SerializeField] private Salud saludJugador;
    [SerializeField] private JugadorDisparo armaJugador;

    [Header("UI")]
    [Tooltip("Image con Image Type = Filled, Fill Method = Horizontal.")]
    [SerializeField] private Image barraSalud;
    [SerializeField] private Text textoSalud;
    [SerializeField] private Text textoMunicion;
    [SerializeField] private Text textoArma;

    [Header("Colores (paleta GDD)")]
    [SerializeField] private Color colorSaludAlta = new Color(0.22f, 1f, 0.08f);    // #39FF14
    [SerializeField] private Color colorSaludMedia = new Color(0.97f, 0.5f, 0f);    // #F77F00
    [SerializeField] private Color colorSaludBaja = new Color(0.85f, 0.016f, 0.16f); // #D90429

    private void OnEnable()
    {
        if (saludJugador != null) saludJugador.AlCambiarSalud.AddListener(ActualizarSalud);
        if (armaJugador != null) armaJugador.AlCambiarMunicion.AddListener(ActualizarMunicion);
    }

    private void OnDisable()
    {
        if (saludJugador != null) saludJugador.AlCambiarSalud.RemoveListener(ActualizarSalud);
        if (armaJugador != null) armaJugador.AlCambiarMunicion.RemoveListener(ActualizarMunicion);
    }

    private void Start()
    {
        if (textoArma != null && armaJugador != null) textoArma.text = armaJugador.NombreArma.ToUpper();
    }

    private void ActualizarSalud(int actual, int maxima)
    {
        float pct = maxima > 0 ? (float)actual / maxima : 0f;
        if (barraSalud != null)
        {
            barraSalud.fillAmount = pct;
            barraSalud.color = pct > 0.6f ? colorSaludAlta : pct > 0.3f ? colorSaludMedia : colorSaludBaja;
        }
        if (textoSalud != null) textoSalud.text = $"VITALES {actual}/{maxima}";
    }

    private void ActualizarMunicion(int cargador, int reserva)
    {
        if (textoMunicion != null) textoMunicion.text = $"{cargador:00} / {reserva:000}";
    }
}
