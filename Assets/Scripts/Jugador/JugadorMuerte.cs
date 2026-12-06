using UnityEngine;

/// <summary>
/// Qué pasa cuando REQUIEM-01 muere: se detiene y, tras una breve espera, aparece la pantalla de
/// "MISIÓN FALLIDA" (GameOverUI) con las opciones Reintentar y Menú principal.
/// Se conecta solo a Salud.AlMorir en Awake; no hace falta configurar nada en el Inspector.
/// </summary>
public class JugadorMuerte : MonoBehaviour
{
    // Se mantiene el nombre del campo para no perder el valor ya guardado en el prefab.
    [Tooltip("Segundos entre que muere el jugador y aparece la pantalla de Game Over.")]
    [SerializeField] private float esperaAntesDeReiniciar = 2f;

    private void Awake()
    {
        Salud salud = GetComponent<Salud>();
        if (salud != null) salud.AlMorir.AddListener(Morir);

        // Crea la pantalla de Game Over en la escena si todavía no existe
        GameOverUI.Asegurar();
    }

    public void Morir()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;

        // Sistema de vidas: se resta una; GameOverUI decide si se puede reintentar la zona
        bool quedanVidas = EstadoPartida.PerderVida();
        AudioJuego.Reproducir(Sonido.MuerteJugador);
        AudioJuego.Musica(Pista.Ninguna);

        Debug.Log("REQUIEM-01 caído. Vidas restantes: " + EstadoPartida.Vidas + (quedanVidas ? "" : "  -> Misión fallida."));
        GameOverUI.Instancia.Mostrar(esperaAntesDeReiniciar);
    }
}
