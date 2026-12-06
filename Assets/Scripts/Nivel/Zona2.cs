using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Director de la Zona 2 "Sector B: Laboratorios de contención" (poner UN objeto con este script en la escena).
///
/// Mecánicas propias de este nivel (distintas de la Zona 1, que es exploración libre + jefe):
///  1. Salas de contención que se sellan y lanzan oleadas (SalaContencion).
///  2. Criadero con nidos de infección que generan enemigos hasta destruirlos (NidoInfeccion).
///  3. Charcos de residuo tóxico que dañan al pisarlos (ZonaToxica).
///  4. Objetivo final: recuperar la MUESTRA GÉNESIS y sobrevivir una cuenta atrás hasta que el
///     ascensor de extracción esté listo. Al usar el ascensor se gana la partida.
/// </summary>
public class Zona2 : MonoBehaviour
{
    [SerializeField] private GameObject prefabInfectado;
    [SerializeField] private SalaContencion[] salas = new SalaContencion[0];
    [SerializeField] private MuestraGenesis muestra;
    [SerializeField] private Ascensor ascensorExtraccion;

    [Header("Cuenta atrás de extracción")]
    [SerializeField] private float segundosExtraccion = 45f;
    [SerializeField] private float intervaloRefuerzos = 5.5f;
    [SerializeField] private Vector2[] puntosRefuerzo = new Vector2[0];
    [SerializeField] private Vector2 puertaLaboratorio = new Vector2(80.5f, -3.5f);

    private readonly List<GameObject> refuerzos = new List<GameObject>();
    private bool extraccionLista;

    public void Configurar(GameObject prefab, SalaContencion[] salas, MuestraGenesis muestra, Ascensor ascensor,
                           Vector2[] puntosRefuerzo, Vector2 puertaLaboratorio)
    {
        prefabInfectado = prefab;
        this.salas = salas;
        this.muestra = muestra;
        ascensorExtraccion = ascensor;
        this.puntosRefuerzo = puntosRefuerzo;
        this.puertaLaboratorio = puertaLaboratorio;
    }

    private void Start()
    {
        HUDJugador.Banner("SECTOR B", "LABORATORIOS DE CONTENCIÓN  //  ZONA 2", EstiloUI.Naranja, 4f);
        HUDJugador.Objetivo("Atraviesa las salas de contención y llega al laboratorio central");

        foreach (SalaContencion s in salas)
        {
            if (s == null) continue;
            s.AlDespejarse += AlDespejarSala;
        }
        if (muestra != null) muestra.AlRecogerse += IniciarExtraccion;
        if (ascensorExtraccion != null) ascensorExtraccion.FijarActivo(false);
    }

    private void AlDespejarSala(SalaContencion sala)
    {
        int restantes = 0;
        foreach (SalaContencion s in salas) if (s != null && !s.Despejada) restantes++;

        if (restantes > 0)
            HUDJugador.Objetivo("Continúa hacia el este. Salas de contención restantes: " + restantes);
        else
            HUDJugador.Objetivo("Recupera la MUESTRA GÉNESIS en el laboratorio central");
    }

    private void IniciarExtraccion()
    {
        StartCoroutine(Extraccion());
    }

    private IEnumerator Extraccion()
    {
        Barrera puerta = Barrera.Crear(puertaLaboratorio, new Vector2(1f, 3f), transform);
        AudioJuego.Reproducir(Sonido.Alarma);
        AudioJuego.Musica(Pista.Jefe);
        HUDJugador.Banner("ALERTA BIOLÓGICA", "MUESTRA RETIRADA  //  PROTOCOLO NEGRO EN CURSO", EstiloUI.RojoAlerta, 3.5f);

        float fin = Time.time + segundosExtraccion;
        float siguienteRefuerzo = Time.time + 2f;
        int oleada = 0;

        while (Time.time < fin)
        {
            int resta = Mathf.CeilToInt(fin - Time.time);
            HUDJugador.Objetivo("RESISTE: ascensor de extracción listo en " + resta + " s");

            if (Time.time >= siguienteRefuerzo)
            {
                siguienteRefuerzo = Time.time + intervaloRefuerzos;
                StartCoroutine(Refuerzo(oleada));
                oleada++;
            }
            yield return new WaitForSeconds(0.25f);
        }

        extraccionLista = true;
        if (ascensorExtraccion != null) ascensorExtraccion.FijarActivo(true);
        if (puerta != null) puerta.Abrir();
        AudioJuego.Reproducir(Sonido.Puerta);
        AudioJuego.Musica(Pista.Combate);
        HUDJugador.Banner("EXTRACCIÓN DISPONIBLE", "LLEGA AL ASCENSOR Y PULSA [E]", EstiloUI.VerdeToxico, 4f);
        HUDJugador.Objetivo("Llega al ascensor de extracción (esquina inferior izquierda del laboratorio) y pulsa E");
    }

    private IEnumerator Refuerzo(int numero)
    {
        if (prefabInfectado == null || puntosRefuerzo.Length == 0) yield break;

        refuerzos.RemoveAll(r => r == null);
        if (refuerzos.Count >= 9) yield break; // límite para no saturar la sala

        List<TipoInfectado> tipos = new List<TipoInfectado> { TipoInfectado.Normal, TipoInfectado.Corredor };
        if (numero % 3 == 2) tipos.Add(TipoInfectado.Bruto);
        if (numero >= 4) tipos.Add(TipoInfectado.Corredor);

        List<Vector2> posiciones = new List<Vector2>();
        List<GameObject> marcas = new List<GameObject>();
        foreach (TipoInfectado _ in tipos)
        {
            Vector2 p = puntosRefuerzo[Random.Range(0, puntosRefuerzo.Length)] + Random.insideUnitCircle * 0.7f;
            posiciones.Add(p);
            GameObject m = new GameObject("MarcadorAparicion");
            m.transform.position = p;
            m.transform.localScale = Vector3.one * 1.3f;
            SpriteRenderer sr = m.AddComponent<SpriteRenderer>();
            sr.sprite = SpritesProcedurales.Marcador();
            sr.sortingOrder = 2;
            marcas.Add(m);
        }
        yield return new WaitForSeconds(0.9f);

        for (int i = 0; i < tipos.Count; i++)
        {
            Destroy(marcas[i]);
            GameObject e = VariantesInfectado.Crear(prefabInfectado, tipos[i], posiciones[i], 1.15f);
            // Los refuerzos sí pueden soltar munición o botiquines: la cuenta atrás es larga.
            e.GetComponent<Infectado>().Alertar();
            refuerzos.Add(e);
        }
        AudioJuego.Reproducir(Sonido.Aparicion);
    }

    public bool ExtraccionLista => extraccionLista;
}
