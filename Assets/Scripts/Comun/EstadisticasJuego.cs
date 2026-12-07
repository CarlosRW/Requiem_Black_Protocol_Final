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
        if (partidaActiva && Time.timeScale > 0f)
        {
            tiempoJugado += Time.deltaTime;
        }
    }

    public void RegistrarEnemigoGenerado(int cantidad = 1)
    {
        enemigosTotales += cantidad;
    }

    public void RegistrarEnemigoEliminado()
    {
        enemigosEliminados++;
    }

    public void RegistrarGolpeRecibido(int cantidad = 1)
    {
        golpesRecibidos += cantidad;
    }

    public void FinalizarPartida()
    {
        partidaActiva = false;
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
