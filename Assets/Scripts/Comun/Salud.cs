using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Sistema de salud genérico. Se usa tanto en REQUIEM-01 como en los Infectados.
/// </summary>
public class Salud : MonoBehaviour
{
    [Header("Salud")]
    [SerializeField] private int saludMaxima = 100;
    [SerializeField] private float invulnerabilidadTrasGolpe = 0.5f; // segundos

    [Header("Feedback visual")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Color colorGolpe = new Color(0.85f, 0.016f, 0.16f); // #D90429

    [Header("Eventos")]
    public UnityEvent<int, int> AlCambiarSalud;   // (actual, maxima)
    public UnityEvent AlMorir;

    public int SaludActual { get; private set; }
    public int SaludMaxima => saludMaxima;
    public bool EstaMuerto => SaludActual <= 0;

    private float tiempoInvulnerable;
    private Color colorOriginal;

    private void Awake()
    {
        SaludActual = saludMaxima;
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) colorOriginal = spriteRenderer.color;
    }

    private void Start()
    {
        AlCambiarSalud?.Invoke(SaludActual, saludMaxima);
    }

    public void RecibirDanio(int cantidad) => RecibirDanio(cantidad, false);

    /// <summary>
    /// ignorarInvulnerabilidad = true lo usan las balas contra enemigos: así cada perdigón de la
    /// escopeta y cada bala del subfusil cuentan (si no, solo contaría un impacto cada 0.5 s).
    /// </summary>
    public void RecibirDanio(int cantidad, bool ignorarInvulnerabilidad)
    {
        if (EstaMuerto || (!ignorarInvulnerabilidad && Time.time < tiempoInvulnerable)) return;

        SaludActual = Mathf.Max(SaludActual - cantidad, 0);
        tiempoInvulnerable = Time.time + invulnerabilidadTrasGolpe;
        AlCambiarSalud?.Invoke(SaludActual, saludMaxima);

        // Sonido del golpe: distinto si el herido es el jugador
        if (CompareTag("Player")) AudioJuego.Reproducir(Sonido.DanioJugador);
        else AudioJuego.Reproducir(Sonido.Impacto, 0.55f);

        if (spriteRenderer != null)
        {
            CancelInvoke(nameof(RestaurarColor));
            spriteRenderer.color = colorGolpe;
            Invoke(nameof(RestaurarColor), 0.1f);
        }

        if (EstaMuerto) AlMorir?.Invoke();
    }

    /// <summary>Cambia la vida máxima (variantes de infectado y jefe) y la llena.</summary>
    public void ConfigurarMaxima(int maxima)
    {
        saludMaxima = maxima;
        SaludActual = maxima;
        AlCambiarSalud?.Invoke(SaludActual, saludMaxima);
    }

    /// <summary>Cambia el color base del sprite (el parpadeo de daño vuelve a este color).</summary>
    public void FijarColorBase(Color color)
    {
        colorOriginal = color;
        if (spriteRenderer != null) spriteRenderer.color = color;
    }

    public void Curar(int cantidad)
    {
        if (EstaMuerto) return;
        SaludActual = Mathf.Min(SaludActual + cantidad, saludMaxima);
        AlCambiarSalud?.Invoke(SaludActual, saludMaxima);
    }

    private void RestaurarColor()
    {
        if (spriteRenderer != null) spriteRenderer.color = colorOriginal;
    }
}
