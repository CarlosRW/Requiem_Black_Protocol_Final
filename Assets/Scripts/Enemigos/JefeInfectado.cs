using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Comportamiento del mini jefe SUJETO-00 (lo añade Zona1 por código sobre un Infectado).
/// Ciclo: persigue -> AVISO (se pone rojo y se detiene) -> EMBESTIDA en línea recta -> aturdido (momento para disparar).
/// Al bajar al 50% de vida entra en fase 2: más rápido, embiste más seguido y llama a 2 esbirros.
/// </summary>
[RequireComponent(typeof(Infectado), typeof(Salud), typeof(Rigidbody2D))]
public class JefeInfectado : MonoBehaviour
{
    private enum Estado { Persiguiendo, Aviso, Embestida, Aturdido }

    private Infectado infectado;
    private Salud salud;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Transform jugador;
    private GameObject prefabEsbirro;
    private readonly List<GameObject> esbirros = new List<GameObject>();

    private Estado estado = Estado.Persiguiendo;
    private float finEstado;
    private float siguienteEmbestida;
    private Vector2 dirEmbestida;
    private bool fase2;
    private Color colorBase;

    private const float DuracionAviso = 0.9f;
    private const float DuracionEmbestida = 0.65f;
    private const float DuracionAturdido = 1.3f;
    private const float VelocidadEmbestida = 12f;

    public void Iniciar(GameObject prefabEsbirro, Color colorBase)
    {
        this.prefabEsbirro = prefabEsbirro;
        this.colorBase = colorBase;
    }

    private void Awake()
    {
        infectado = GetComponent<Infectado>();
        salud = GetComponent<Salud>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        GameObject j = GameObject.FindGameObjectWithTag("Player");
        if (j != null) jugador = j.transform;
        siguienteEmbestida = Time.time + 3f;
    }

    private void Update()
    {
        if (salud.EstaMuerto || jugador == null) return;

        if (!fase2 && salud.SaludActual <= salud.SaludMaxima / 2) EntrarFase2();

        switch (estado)
        {
            case Estado.Persiguiendo:
                infectado.Detenido = false;
                if (Time.time >= siguienteEmbestida) Cambiar(Estado.Aviso, DuracionAviso);
                break;

            case Estado.Aviso:
                // Parpadeo rojo/blanco como advertencia
                if (sr != null) sr.color = Mathf.PingPong(Time.time * 10f, 1f) > 0.5f ? Color.white : EstiloUI.RojoAlerta;
                if (Time.time >= finEstado)
                {
                    dirEmbestida = ((Vector2)jugador.position - rb.position).normalized;
                    Cambiar(Estado.Embestida, DuracionEmbestida);
                }
                break;

            case Estado.Embestida:
                if (Time.time >= finEstado) Cambiar(Estado.Aturdido, DuracionAturdido);
                break;

            case Estado.Aturdido:
                if (Time.time >= finEstado)
                {
                    Cambiar(Estado.Persiguiendo, 0f);
                    siguienteEmbestida = Time.time + (fase2 ? 2.8f : 4.2f);
                }
                break;
        }
    }

    private void FixedUpdate()
    {
        if (salud.EstaMuerto) return;
        if (estado == Estado.Embestida) rb.velocity = dirEmbestida * VelocidadEmbestida;
        else if (estado == Estado.Aviso || estado == Estado.Aturdido) rb.velocity = Vector2.zero;
    }

    private void Cambiar(Estado nuevo, float duracion)
    {
        estado = nuevo;
        finEstado = Time.time + duracion;
        infectado.Detenido = nuevo != Estado.Persiguiendo;

        if (sr != null)
        {
            if (nuevo == Estado.Aturdido) sr.color = new Color(0.6f, 0.6f, 0.7f); // se nota que está vulnerable
            else if (nuevo != Estado.Aviso) sr.color = fase2 ? Color.Lerp(colorBase, EstiloUI.RojoAlerta, 0.5f) : colorBase;
        }
        if (nuevo == Estado.Aviso) HUDJugador.Mensaje("¡Cuidado! Va a embestir");
    }

    private void EntrarFase2()
    {
        fase2 = true;
        infectado.MultiplicadorVelocidad = 1.35f;
        HUDJugador.Mensaje("¡SUJETO-00 SE ENFURECE!");
        siguienteEmbestida = Mathf.Min(siguienteEmbestida, Time.time + 2f);

        if (prefabEsbirro == null) return;
        for (int i = 0; i < 2; i++)
        {
            Vector2 desfase = Random.insideUnitCircle.normalized * 2f;
            GameObject e = Instantiate(prefabEsbirro, (Vector2)transform.position + desfase, Quaternion.identity);
            Infectado inf = e.GetComponent<Infectado>();
            Salud s = e.GetComponent<Salud>();
            inf.Configurar(3.6f, 8, 30f, 40f, 0.8f);
            s.ConfigurarMaxima(45);
            s.FijarColorBase(new Color(1f, 0.65f, 0.3f));
            e.transform.localScale = Vector3.one * 0.85f;
            inf.Alertar();
            esbirros.Add(e);
        }
    }

    /// <summary>Al caer el jefe, sus esbirros caen con él.</summary>
    public void EliminarEsbirros()
    {
        foreach (GameObject e in esbirros)
        {
            if (e == null) continue;
            Salud s = e.GetComponent<Salud>();
            if (s != null && !s.EstaMuerto) s.RecibirDanio(99999, true);
        }
        esbirros.Clear();
    }
}
