using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sala de contención (GDD, sección IV-A): cuando el jugador entra, las barreras se cierran y la sala
/// no se abre hasta eliminar todas las oleadas de infectados y, si los hay, destruir sus nidos.
/// Antes de que aparezca cada enemigo se muestra un marcador rojo en el suelo durante 0.9 s.
///
/// Se configura desde el Inspector (o con Configurar, que usa el constructor del Nivel 2).
/// </summary>
public class SalaContencion : MonoBehaviour
{
    [System.Serializable]
    public class Oleada
    {
        public int normales = 3;
        public int corredores;
        public int brutos;
    }

    [System.Serializable]
    public class Puerta
    {
        public Vector2 posicion;
        public Vector2 tamano = new Vector2(1f, 3f);
    }

    [Header("Identidad")]
    [SerializeField] private string nombreSala = "SALA DE CONTENCIÓN";

    [Header("Área interior (esquinas, en unidades del mundo)")]
    [SerializeField] private Vector2 areaMin;
    [SerializeField] private Vector2 areaMax;
    [Tooltip("Cuánto debe adentrarse el jugador para que la sala se selle.")]
    [SerializeField] private float margenEntrada = 1.5f;

    [Header("Combate")]
    [SerializeField] private GameObject prefabInfectado;
    [SerializeField] private Puerta[] puertas = new Puerta[0];
    [SerializeField] private Vector2[] puntosAparicion = new Vector2[0];
    [SerializeField] private Oleada[] oleadas = new Oleada[0];
    [SerializeField] private NidoInfeccion[] nidos = new NidoInfeccion[0];
    [SerializeField] private float multiplicadorVida = 1.1f;
    [SerializeField] private int puntosAlDespejar = 300;

    public string Nombre => nombreSala;
    public bool Sellada { get; private set; }
    public bool Despejada { get; private set; }

    public event System.Action<SalaContencion> AlSellarse;
    public event System.Action<SalaContencion> AlDespejarse;

    private Transform jugador;
    private readonly List<Barrera> barreras = new List<Barrera>();
    private readonly List<GameObject> vivos = new List<GameObject>();

    public void Configurar(string nombre, Vector2 min, Vector2 max, GameObject prefab, Puerta[] puertas,
                           Vector2[] puntos, Oleada[] oleadas, NidoInfeccion[] nidos)
    {
        nombreSala = nombre;
        areaMin = min;
        areaMax = max;
        prefabInfectado = prefab;
        this.puertas = puertas;
        puntosAparicion = puntos;
        this.oleadas = oleadas;
        this.nidos = nidos;
    }

    private void Update()
    {
        if (Sellada || Despejada) return;

        if (jugador == null)
        {
            GameObject j = GameObject.FindGameObjectWithTag("Player");
            if (j == null) return;
            jugador = j.transform;
        }

        Vector2 p = jugador.position;
        bool dentro = p.x >= areaMin.x + margenEntrada && p.x <= areaMax.x - margenEntrada &&
                      p.y >= areaMin.y + 0.5f && p.y <= areaMax.y;
        if (dentro) StartCoroutine(Combate());
    }

    private IEnumerator Combate()
    {
        Sellada = true;
        foreach (Puerta pu in puertas) barreras.Add(Barrera.Crear(pu.posicion, pu.tamano, transform));
        AudioJuego.Reproducir(Sonido.Puerta);
        AudioJuego.Reproducir(Sonido.Alarma, 0.6f);
        AudioJuego.Musica(Pista.Combate);
        HUDJugador.Banner(nombreSala, "CONTENCIÓN ACTIVADA  //  SALIDAS SELLADAS", EstiloUI.RojoAlerta, 3f);
        AlSellarse?.Invoke(this);

        for (int i = 0; i < oleadas.Length; i++)
        {
            HUDJugador.Objetivo(nombreSala + ": oleada " + (i + 1) + " de " + oleadas.Length + TextoNidos());
            yield return new WaitForSeconds(i == 0 ? 1.2f : 2f);
            yield return StartCoroutine(GenerarOleada(oleadas[i]));

            // Esperar a que caiga toda la oleada. Mientras la sala está sellada los infectados siempre
            // persiguen al jugador (si no, uno podría quedarse deambulando en una esquina y bloquear la sala)
            // y el objetivo indica cuántos quedan.
            while (true)
            {
                vivos.RemoveAll(v => v == null);
                if (vivos.Count == 0) break;
                AlertarVivos();
                HUDJugador.Objetivo(nombreSala + ": oleada " + (i + 1) + " de " + oleadas.Length +
                                    "  //  infectados restantes: " + vivos.Count + TextoNidos());
                yield return new WaitForSeconds(0.3f);
            }
        }

        // Los nidos (si hay) también deben caer
        while (NidosRestantes() > 0)
        {
            HUDJugador.Objetivo(nombreSala + ": destruye los nidos de infección" + TextoNidos());
            yield return new WaitForSeconds(0.5f);
        }

        // Y los que hayan salido de los nidos
        while (true)
        {
            vivos.RemoveAll(v => v == null);
            if (vivos.Count == 0 && !HayInfectadosDentro()) break;
            AlertarVivos();
            AlertarDentro();
            HUDJugador.Objetivo(nombreSala + ": elimina a los infectados restantes");
            yield return new WaitForSeconds(0.4f);
        }

        Despejar();
    }

    private IEnumerator GenerarOleada(Oleada o)
    {
        List<TipoInfectado> lista = new List<TipoInfectado>();
        for (int i = 0; i < o.brutos; i++) lista.Add(TipoInfectado.Bruto);
        for (int i = 0; i < o.normales; i++) lista.Add(TipoInfectado.Normal);
        for (int i = 0; i < o.corredores; i++) lista.Add(TipoInfectado.Corredor);

        // Marcadores de aviso
        List<GameObject> marcadores = new List<GameObject>();
        List<Vector2> posiciones = new List<Vector2>();
        for (int i = 0; i < lista.Count; i++)
        {
            Vector2 pos = puntosAparicion.Length > 0
                ? puntosAparicion[i % puntosAparicion.Length] + Random.insideUnitCircle * 0.6f
                : (areaMin + areaMax) * 0.5f;
            posiciones.Add(pos);
            marcadores.Add(CrearMarcador(pos));
        }
        yield return new WaitForSeconds(0.9f);

        for (int i = 0; i < lista.Count; i++)
        {
            Destroy(marcadores[i]);
            GameObject e = VariantesInfectado.Crear(prefabInfectado, lista[i], posiciones[i], multiplicadorVida);
            if (e == null) continue;
            e.GetComponent<Infectado>().Alertar();
            vivos.Add(e);
        }
        AudioJuego.Reproducir(Sonido.Aparicion);
    }

    private void AlertarVivos()
    {
        foreach (GameObject v in vivos)
        {
            if (v == null) continue;
            Infectado inf = v.GetComponent<Infectado>();
            if (inf != null) inf.Alertar();
        }
    }

    private GameObject CrearMarcador(Vector2 pos)
    {
        GameObject m = new GameObject("MarcadorAparicion");
        m.transform.position = pos;
        m.transform.localScale = Vector3.one * 1.3f;
        SpriteRenderer sr = m.AddComponent<SpriteRenderer>();
        sr.sprite = SpritesProcedurales.Marcador();
        sr.sortingOrder = 2;
        return m;
    }

    private int NidosRestantes()
    {
        int n = 0;
        foreach (NidoInfeccion nido in nidos) if (nido != null && !nido.Destruido) n++;
        return n;
    }

    private string TextoNidos()
    {
        if (nidos == null || nidos.Length == 0) return "";
        return "   |   NIDOS: " + NidosRestantes() + " / " + nidos.Length;
    }

    private void AlertarDentro()
    {
        foreach (Infectado inf in FindObjectsOfType<Infectado>())
        {
            Vector2 p = inf.transform.position;
            if (p.x >= areaMin.x - 0.5f && p.x <= areaMax.x + 0.5f && p.y >= areaMin.y - 0.5f && p.y <= areaMax.y + 0.5f)
                inf.Alertar();
        }
    }

    private bool HayInfectadosDentro()
    {
        foreach (Infectado inf in FindObjectsOfType<Infectado>())
        {
            Vector2 p = inf.transform.position;
            Salud s = inf.GetComponent<Salud>();
            if (s != null && s.EstaMuerto) continue;
            if (p.x >= areaMin.x - 0.5f && p.x <= areaMax.x + 0.5f && p.y >= areaMin.y - 0.5f && p.y <= areaMax.y + 0.5f)
                return true;
        }
        return false;
    }

    private void Despejar()
    {
        Despejada = true;
        foreach (Barrera b in barreras) if (b != null) b.Abrir();
        barreras.Clear();
        AudioJuego.Reproducir(Sonido.Puerta);
        AudioJuego.Musica(Pista.Exploracion);
        EstadoPartida.SumarPuntos(puntosAlDespejar);
        HUDJugador.Banner("SALA DESPEJADA", nombreSala + "  //  BARRERAS DESBLOQUEADAS  +" + puntosAlDespejar,
                          EstiloUI.VerdeToxico, 3f);
        AlDespejarse?.Invoke(this);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.85f, 0.02f, 0.16f, 0.5f);
        Vector3 c = (areaMin + areaMax) * 0.5f;
        Gizmos.DrawWireCube(c, areaMax - areaMin);
        Gizmos.color = Color.yellow;
        if (puntosAparicion != null) foreach (Vector2 p in puntosAparicion) Gizmos.DrawWireSphere(p, 0.4f);
    }
}
