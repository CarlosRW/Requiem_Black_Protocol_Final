using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Rigidbody2D), typeof(Salud))]
public class JefeFinal : MonoBehaviour
{
    [Header("Movimiento y Dificultad")]
    public float velocidadNormal = 3.0f;
    public float velocidadFase2 = 4.2f;
    public int danioContacto = 15;
    public float tiempoEntreGolpes = 0.85f;

    [Header("1. Golpe en Área + Stuneo")]
    public float tiempoEntreAtaquesArea = 5.5f;
    public float tiempoAvisoArea = 0.75f; // Se pone amarillo antes de golpear
    public float radioAreaStun = 3.4f;
    public int danioArea = 20;
    public float duracionStun = 1.4f;
    public float fuerzaEmpuje = 7f;
    public GameObject efectoVisualArea; // Opcional: círculo semitransparente hijo del jefe

    [Header("2. Proyectiles Tóxicos")]
    public Bala prefabBalaToxica;
    public float tiempoEntreRafagasToxicas = 3.2f;
    public float velocidadBalaToxica = 8.5f;
    public int danioBalaToxica = 15;

    [Header("3. Invocación de Mobs cada 10s")]
    public GameObject prefabInfectado;
    public float intervaloInvocacion = 10f;
    public int cantidadPorOleada = 2;

    [Header("UI Barra Estilo Dark Souls")]
    public GameObject panelBarraJefe;
    public Image barraVidaRelleno;
    public TextMeshProUGUI textoNombreJefe;
    public string nombreJefe = "SUJETO ALFA-09 // MUTACIÓN TÓXICA";

    [Header("Al Morir")]
    public GameObject objetoActivarAlMorir;    // Ej: TarjetaAcceso o Ascensor
    public GameObject objetoDesactivarAlMorir; // Ej: PuertaSalidaCerrada

    private Rigidbody2D rb;
    private Salud salud;
    private SpriteRenderer sr;
    private Transform jugador;

    private float timerArea;
    private float timerToxico;
    private float timerMobs;
    private float siguienteGolpeContacto;

    private bool preparandoArea = false;
    private bool enFase2 = false;
    private bool combateIniciado = false;
    private int saludMaxCache = 550;
    private Color colorBase;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        salud = GetComponent<Salud>();
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) colorBase = sr.color;

        salud.AlCambiarSalud.AddListener(ActualizarBarraVida);
        salud.AlMorir.AddListener(MorirJefe);
    }

    void Start()
    {
        GameObject j = GameObject.FindGameObjectWithTag("Player");
        if (j != null) jugador = j.transform;

        saludMaxCache = salud.SaludMaxima;
        timerArea = 3.5f;
        timerToxico = 2f;
        timerMobs = 4f; // Primera oleada rápida, luego cada 10s

        if (panelBarraJefe != null) panelBarraJefe.SetActive(false);
        if (objetoActivarAlMorir != null) objetoActivarAlMorir.SetActive(false);
        if (efectoVisualArea != null) efectoVisualArea.SetActive(false);
    }

    void FixedUpdate()
    {
        if (salud.EstaMuerto || jugador == null) return;

        float dist = Vector2.Distance(transform.position, jugador.position);

        if (!combateIniciado && dist <= 12f)
        {
            combateIniciado = true;
            if (panelBarraJefe != null) panelBarraJefe.SetActive(true);
            if (textoNombreJefe != null) textoNombreJefe.text = nombreJefe;
            ActualizarBarraVida(salud.SaludActual, saludMaxCache);
        }

        if (!combateIniciado) return;

        if (preparandoArea)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        Vector2 dir = ((Vector2)jugador.position - rb.position).normalized;
        float vel = enFase2 ? velocidadFase2 : velocidadNormal;
        rb.velocity = dir * vel;
    }

    void Update()
    {
        if (!combateIniciado || salud.EstaMuerto || jugador == null) return;

        // 1. Temporizador Golpe en Área + Stun
        if (!preparandoArea)
        {
            timerArea -= Time.deltaTime;
            if (timerArea <= 0f)
            {
                StartCoroutine(EjecutarAtaqueAreaStun());
                timerArea = enFase2 ? tiempoEntreAtaquesArea * 0.75f : tiempoEntreAtaquesArea;
            }
        }

        // 2. Temporizador Proyectiles Tóxicos
        timerToxico -= Time.deltaTime;
        if (timerToxico <= 0f)
        {
            DispararToxico();
            timerToxico = enFase2 ? tiempoEntreRafagasToxicas * 0.7f : tiempoEntreRafagasToxicas;
        }

        // 3. Temporizador Invocación Mobs cada 10 segundos
        timerMobs -= Time.deltaTime;
        if (timerMobs <= 0f)
        {
            InvocarMobsNormales();
            timerMobs = intervaloInvocacion; // 10 segundos exactos
        }
    }

    IEnumerator EjecutarAtaqueAreaStun()
    {
        preparandoArea = true;
        if (sr != null) sr.color = Color.yellow; // Aviso visual antes del golpe
        if (efectoVisualArea != null)
        {
            efectoVisualArea.transform.localScale = Vector3.one * (radioAreaStun * 2f);
            efectoVisualArea.SetActive(true);
        }

        yield return new WaitForSeconds(tiempoAvisoArea);

        if (efectoVisualArea != null) efectoVisualArea.SetActive(false);
        if (sr != null) sr.color = enFase2 ? new Color(1f, 0.2f, 0.2f, 1f) : colorBase;

        // Verificar si el jugador está dentro del radio de impacto
        if (jugador != null && !salud.EstaMuerto)
        {
            float dist = Vector2.Distance(transform.position, jugador.position);
            if (dist <= radioAreaStun)
            {
                Salud saludJugador = jugador.GetComponentInParent<Salud>();
                if (saludJugador != null) saludJugador.RecibirDanio(danioArea);

                StartCoroutine(AplicarStunJugador(jugador.gameObject));
            }
        }

        preparandoArea = false;
    }

    IEnumerator AplicarStunJugador(GameObject objJugador)
    {
        JugadorMovimiento mov = objJugador.GetComponent<JugadorMovimiento>();
        JugadorDisparo disp = objJugador.GetComponent<JugadorDisparo>();
        Rigidbody2D rbJugador = objJugador.GetComponent<Rigidbody2D>();
        SpriteRenderer srJugador = objJugador.GetComponentInChildren<SpriteRenderer>();

        if (mov != null) mov.enabled = false;
        if (disp != null) disp.enabled = false;

        if (rbJugador != null)
        {
            Vector2 empujeDir = ((Vector2)objJugador.transform.position - (Vector2)transform.position).normalized;
            rbJugador.velocity = empujeDir * fuerzaEmpuje;
        }

        if (srJugador != null) srJugador.color = new Color(1f, 0.9f, 0.1f, 1f); // Amarillo aturdido

        yield return new WaitForSeconds(0.25f);
        if (rbJugador != null) rbJugador.velocity = Vector2.zero;

        yield return new WaitForSeconds(Mathf.Max(0.1f, duracionStun - 0.25f));

        if (mov != null) mov.enabled = true;
        if (disp != null) disp.enabled = true;
        if (srJugador != null) srJugador.color = Color.white;
    }

    void DispararToxico()
    {
        if (prefabBalaToxica == null || jugador == null) return;

        // En Fase 1 dispara abanico de 5 balas tóxicas hacia el jugador; en Fase 2 dispara 10 en círculo
        if (!enFase2)
        {
            Vector2 dirBase = ((Vector2)jugador.position - (Vector2)transform.position).normalized;
            float anguloCentro = Mathf.Atan2(dirBase.y, dirBase.x) * Mathf.Rad2Deg;
            float[] offsets = { -28f, -14f, 0f, 14f, 28f };

            foreach (float off in offsets)
                CrearProyectilToxico(anguloCentro + off);
        }
        else
        {
            int total = 10;
            float paso = 360f / total;
            for (int i = 0; i < total; i++)
                CrearProyectilToxico(i * paso);
        }
    }

    void CrearProyectilToxico(float angulo)
    {
        Vector2 dir = new Vector2(Mathf.Cos(angulo * Mathf.Deg2Rad), Mathf.Sin(angulo * Mathf.Deg2Rad));
        Vector3 pos = transform.position + (Vector3)(dir * 0.9f);

        Bala b = Instantiate(prefabBalaToxica, pos, Quaternion.Euler(0f, 0f, angulo));
        b.Inicializar(dir, velocidadBalaToxica, danioBalaToxica, gameObject);
    }

    void InvocarMobsNormales()
    {
        if (prefabInfectado == null) return;

        int cantidad = enFase2 ? cantidadPorOleada + 1 : cantidadPorOleada;
        for (int i = 0; i < cantidad; i++)
        {
            Vector2 offset = Random.insideUnitCircle.normalized * 2.5f;
            GameObject mob = Instantiate(prefabInfectado, (Vector2)transform.position + offset, Quaternion.identity);
            mob.SendMessage("Alertar", SendMessageOptions.DontRequireReceiver);

            if (EstadisticasJuego.Instancia != null)
                EstadisticasJuego.Instancia.enemigosTotales++;
        }
    }

    void ActualizarBarraVida(int actual, int max)
    {
        if (barraVidaRelleno != null)
            barraVidaRelleno.fillAmount = Mathf.Clamp01(actual / (float)Mathf.Max(1, max));

        if (!enFase2 && actual <= max * 0.5f && actual > 0)
        {
            enFase2 = true;
            colorBase = new Color(0.95f, 0.15f, 0.35f, 1f);
            if (sr != null && !preparandoArea) sr.color = colorBase;
            InvocarMobsNormales(); // Invocación extra inmediata al entrar en Fase 2
        }
    }

    void OnCollisionStay2D(Collision2D col)
    {
        if (salud.EstaMuerto || !col.collider.CompareTag("Player") || Time.time < siguienteGolpeContacto) return;

        Salud saludJugador = col.collider.GetComponentInParent<Salud>();
        if (saludJugador != null)
        {
            saludJugador.RecibirDanio(danioContacto);
            siguienteGolpeContacto = Time.time + tiempoEntreGolpes;
        }
    }

    void MorirJefe()
    {
        StopAllCoroutines();
        rb.velocity = Vector2.zero;
        if (panelBarraJefe != null) panelBarraJefe.SetActive(false);

        // Asegura que el jugador no quede stuneado si el jefe muere justo tras golpear
        if (jugador != null)
        {
            var mov = jugador.GetComponent<JugadorMovimiento>();
            var disp = jugador.GetComponent<JugadorDisparo>();
            if (mov != null) mov.enabled = true;
            if (disp != null) disp.enabled = true;
        }

        if (EstadisticasJuego.Instancia != null)
            EstadisticasJuego.Instancia.enemigosEliminados++;

        if (objetoDesactivarAlMorir != null) objetoDesactivarAlMorir.SetActive(false);
        if (objetoActivarAlMorir != null) objetoActivarAlMorir.SetActive(true);

        Destroy(gameObject, 0.2f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.9f, 0f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, radioAreaStun);
    }
}
