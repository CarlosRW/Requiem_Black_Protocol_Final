using UnityEngine;

public class EstadisticasJuego : MonoBehaviour
{
    public static EstadisticasJuego Instancia;

    public int enemigosTotales = 0;
    public int enemigosEliminados = 0;
    public int golpesRecibidos = 0;
    public float tiempoJugado = 0f;
    public bool partidaActiva = true;

    void Awake()
    {
        if (Instancia == null)
        {
            Instancia = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (partidaActiva)
            tiempoJugado += Time.deltaTime;
    }

    public void ReiniciarEstadisticas()
    {
        enemigosTotales = 0;
        enemigosEliminados = 0;
        golpesRecibidos = 0;
        tiempoJugado = 0f;
        partidaActiva = true;
    }

    public float ObtenerPorcentajeEliminados()
    {
        if (enemigosTotales <= 0) return 100f;
        return (enemigosEliminados / (float)enemigosTotales) * 100f;
    }
}
