using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Nido de infección (Zona 2): masa orgánica fija que genera infectados cada cierto tiempo mientras
/// el jugador esté cerca. Tiene Salud, así que se destruye a disparos. Destruir todos los nidos de
/// una sala de contención es necesario para abrirla.
/// Se coloca en un objeto vacío: el sprite, el collider y la salud se crean solos.
/// </summary>
[RequireComponent(typeof(Salud))]
public class NidoInfeccion : MonoBehaviour
{
    [SerializeField] private GameObject prefabInfectado;
    [SerializeField] private float radioActivacion = 11f;
    [SerializeField] private float intervalo = 5f;
    [Tooltip("Máximo de criaturas vivas de este nido a la vez.")]
    [SerializeField] private int maximoVivos = 3;
    [Tooltip("Total de criaturas que puede generar (evita que se 'farmeen' puntos).")]
    [SerializeField] private int maximoTotal = 8;
    [SerializeField] private int vida = 320;
    [SerializeField] private int puntos = 500;

    public bool Destruido { get; private set; }
    public event System.Action<NidoInfeccion> AlDestruirse;

    private Salud salud;
    private Transform jugador;
    private float siguiente;
    private int generados;
    private readonly List<GameObject> vivos = new List<GameObject>();
    private SpriteRenderer sr;

    public void Configurar(GameObject prefab, float intervalo, int maximoVivos, int maximoTotal)
    {
        prefabInfectado = prefab;
        this.intervalo = intervalo;
        this.maximoVivos = maximoVivos;
        this.maximoTotal = maximoTotal;
    }

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = SpritesProcedurales.Nido();
        sr.sortingOrder = 4;
        transform.localScale = Vector3.one * 1.8f;

        if (GetComponent<Collider2D>() == null)
        {
            CircleCollider2D c = gameObject.AddComponent<CircleCollider2D>();
            c.radius = 0.42f;
        }

        salud = GetComponent<Salud>();
        salud.AlMorir.AddListener(Destruir);
        if (GetComponent<BarraVidaEnemigo>() == null) gameObject.AddComponent<BarraVidaEnemigo>();
    }

    private void Start()
    {
        salud.ConfigurarMaxima(vida);
        siguiente = Time.time + 2f;
    }

    private void Update()
    {
        if (Destruido) return;

        // Pulso orgánico
        float p = 1f + Mathf.Sin(Time.time * 3f) * 0.05f;
        transform.localScale = new Vector3(1.8f * p, 1.8f / p, 1f);

        if (jugador == null)
        {
            GameObject j = GameObject.FindGameObjectWithTag("Player");
            if (j == null) return;
            jugador = j.transform;
        }

        vivos.RemoveAll(v => v == null);
        if (Time.time < siguiente || generados >= maximoTotal || vivos.Count >= maximoVivos) return;
        if (Vector2.Distance(jugador.position, transform.position) > radioActivacion) return;

        siguiente = Time.time + intervalo;
        Generar();
    }

    private void Generar()
    {
        if (prefabInfectado == null) return;
        Vector2 dir = ((Vector2)(jugador.position - transform.position)).normalized;
        Vector2 pos = (Vector2)transform.position + dir * 1.3f + Random.insideUnitCircle * 0.3f;
        TipoInfectado tipo = generados % 3 == 2 ? TipoInfectado.Corredor : TipoInfectado.Normal;
        GameObject e = VariantesInfectado.Crear(prefabInfectado, tipo, pos, 1.1f);
        Infectado inf = e.GetComponent<Infectado>();
        inf.SinBotin();
        inf.Alertar();
        vivos.Add(e);
        generados++;
        AudioJuego.Reproducir(Sonido.Aparicion, 0.7f);
    }

    private void Destruir()
    {
        if (Destruido) return;
        Destruido = true;
        EstadoPartida.SumarPuntos(puntos);
        AudioJuego.Reproducir(Sonido.NidoDestruido);
        HUDJugador.Mensaje("Nido de infección destruido  +" + puntos);
        AlDestruirse?.Invoke(this);

        // Deja una mancha en el suelo y desaparece
        // Se usa FijarColorBase (no sr.color) para que el parpadeo de daño de Salud no le devuelva el color original
        salud.FijarColorBase(new Color(0.3f, 0.1f, 0.15f, 0.8f));
        if (sr != null) sr.sortingOrder = 1;
        foreach (Collider2D c in GetComponents<Collider2D>()) c.enabled = false;
        transform.localScale = new Vector3(2.2f, 1.2f, 1f);
        Transform barra = transform.Find("BarraVida");
        if (barra != null) barra.gameObject.SetActive(false);
        enabled = false;
    }
}
