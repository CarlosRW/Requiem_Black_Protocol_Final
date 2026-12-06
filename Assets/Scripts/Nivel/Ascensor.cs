using System.Collections;
using UnityEngine;

/// <summary>
/// Ascensor del complejo. Dos usos:
///  - SiguienteNivel: lleva al jugador a la siguiente zona (aparece en la Zona 1 al derrotar al jefe).
///  - Extraccion: punto de extracción final de la Zona 2; al usarlo se gana la partida.
/// Mientras está bloqueado se ve con flechas rojas y no se puede usar.
/// </summary>
public class Ascensor : MonoBehaviour, IInteractuable
{
    public enum Modo { SiguienteNivel, Extraccion }

    [SerializeField] private Modo modo = Modo.SiguienteNivel;
    [SerializeField] private bool activo = true;

    public event System.Action AlUsarse;

    private SpriteRenderer sr;
    private bool usado;

    public static Ascensor Crear(Vector2 posicion, Modo modo, bool activo)
    {
        GameObject go = new GameObject(modo == Modo.Extraccion ? "Ascensor (Extracción)" : "Ascensor (Siguiente zona)");
        go.transform.position = posicion;
        Ascensor a = go.AddComponent<Ascensor>();
        a.modo = modo;
        a.FijarActivo(activo);
        return a;
    }

    public void Configurar(Modo modo, bool activo)
    {
        this.modo = modo;
        this.activo = activo;
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sortingOrder = 1;
        transform.localScale = new Vector3(2f, 2f, 1f);

        if (GetComponent<Collider2D>() == null)
        {
            BoxCollider2D c = gameObject.AddComponent<BoxCollider2D>();
            c.isTrigger = true;
            c.size = new Vector2(0.9f, 0.9f);
        }
        ActualizarSprite();
    }

    public void FijarActivo(bool valor)
    {
        activo = valor;
        ActualizarSprite();
    }

    private void ActualizarSprite()
    {
        if (sr != null) sr.sprite = SpritesProcedurales.Ascensor(activo);
    }

    public string Texto => modo == Modo.Extraccion ? "Activar extracción" : "Tomar el ascensor al Sector B";
    public bool Disponible => activo && !usado;

    public void Interactuar(JugadorDisparo jugador)
    {
        if (!Disponible) return;
        usado = true;
        AudioJuego.Reproducir(Sonido.Puerta);
        AlUsarse?.Invoke();

        if (modo == Modo.SiguienteNivel) StartCoroutine(Descender(jugador));
        else VictoriaUI.Mostrar();
    }

    private IEnumerator Descender(JugadorDisparo jugador)
    {
        HUDJugador.Banner("DESCENDIENDO", "ASCENSOR DE SERVICIO  //  DESTINO: SECTOR B", EstiloUI.Naranja, 2f);
        // Congela al jugador mientras baja el ascensor
        Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
        JugadorMovimiento mov = jugador.GetComponent<JugadorMovimiento>();
        if (mov != null) mov.enabled = false;
        if (rb != null) rb.velocity = Vector2.zero;
        jugador.enabled = false;

        yield return new WaitForSecondsRealtime(1.8f);
        EstadoPartida.PasarAlSiguienteNivel(jugador);
    }
}
