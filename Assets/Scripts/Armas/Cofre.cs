using UnityEngine;

/// <summary>
/// Cofre de suministros del complejo. El jugador lo abre con E y deja caer un arma.
/// Basta con ponerlo en un objeto vacío: el sprite y el collider se crean solos.
/// </summary>
public class Cofre : MonoBehaviour, IInteractuable
{
    [Tooltip("Arma que contiene. Si marcas 'Arma Aleatoria', se ignora.")]
    [SerializeField] private TipoArma arma = TipoArma.Subfusil;
    [SerializeField] private bool armaAleatoria = false;

    private SpriteRenderer sr;
    private Sprite cerrado;
    private Sprite abierto;
    private bool yaAbierto;

    private void Awake()
    {
        cerrado = Resources.Load<Sprite>("Requiem/cofre_cerrado");
        abierto = Resources.Load<Sprite>("Requiem/cofre_abierto");

        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = cerrado;
        sr.sortingOrder = 3;

        if (GetComponent<Collider2D>() == null)
        {
            BoxCollider2D c = gameObject.AddComponent<BoxCollider2D>();
            c.size = new Vector2(0.9f, 0.6f);
            c.offset = new Vector2(0f, -0.1f);
        }
    }

    /// <summary>Para cofres creados por código (recompensa del jefe).</summary>
    public void Configurar(TipoArma tipo, bool aleatoria)
    {
        arma = tipo;
        armaAleatoria = aleatoria;
    }

    public string Texto => "Abrir cofre de suministros";
    public bool Disponible => !yaAbierto;

    public void Interactuar(JugadorDisparo jugador)
    {
        if (yaAbierto) return;
        yaAbierto = true;
        if (abierto != null) sr.sprite = abierto;

        TipoArma tipo = armaAleatoria ? (TipoArma)Random.Range(1, CatalogoArmas.Cantidad) : arma;
        DatosArma d = CatalogoArmas.Obtener(tipo);
        EstadoArma e = new EstadoArma(d, d.tamanioCargador, d.reservaAlRecoger);

        // El arma cae justo delante del cofre
        ArmaSuelo.Crear(e, transform.position + new Vector3(0f, -0.9f, 0f));
        HUDJugador.Mensaje("Cofre abierto: " + d.nombre);
        AudioJuego.Reproducir(Sonido.Cofre);
        EstadoPartida.SumarPuntos(50);
    }
}
