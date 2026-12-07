using System.Collections.Generic;
using UnityEngine;

public class SalaOleadaTiempo : MonoBehaviour
{
    [Header("Puertas A (Entrada) y B (Salida)")]
    public GameObject puertaA;
    public GameObject puertaB;

    [Header("Spawner por Tiempo")]
    public GameObject[] prefabsEnemigos;  // Arrastra Infectado (y el mutante si tienes)
    public Transform[] puntosSpawn;       // 2 o 3 puntos vacíos dentro de la sala
    public float duracionOleada = 10f;    // Cuántos segundos aparecen enemigos
    public float cadaCuantosSegundos = 2.5f;

    private bool iniciada = false;
    private bool completada = false;
    private float tiempoRestanteOleada;
    private float timerSpawn;
    private List<GameObject> vivos = new List<GameObject>();

    void Start()
    {
        if (puertaA != null) puertaA.SetActive(false); // Abierta para poder entrar
        if (puertaB != null) puertaB.SetActive(true);  // Cerrada hasta limpiar
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (iniciada || completada || !other.CompareTag("Player")) return;

        iniciada = true;
        tiempoRestanteOleada = duracionOleada;
        timerSpawn = 0.2f; // El primero sale casi al instante

        if (puertaA != null) puertaA.SetActive(true); // Se cierra atrás tuyo
        if (puertaB != null) puertaB.SetActive(true); // Sigue cerrada adelante
    }

    void Update()
    {
        if (!iniciada || completada) return;

        // 1. Generar enemigos mientras dure el tiempo de la oleada
        if (tiempoRestanteOleada > 0f)
        {
            tiempoRestanteOleada -= Time.deltaTime;
            timerSpawn -= Time.deltaTime;

            if (timerSpawn <= 0f)
            {
                GenerarEnemigo();
                timerSpawn = cadaCuantosSegundos;
            }
        }

        // 2. Limpiar lista de muertos
        vivos.RemoveAll(e => e == null);

        // 3. Si ya terminó el tiempo de spawn Y mataste a todos -> Abrir Puerta B
        if (tiempoRestanteOleada <= 0f && vivos.Count == 0)
        {
            completada = true;
            if (puertaB != null) puertaB.SetActive(false);
        }
    }

    void GenerarEnemigo()
    {
        if (prefabsEnemigos == null || prefabsEnemigos.Length == 0 || puntosSpawn == null || puntosSpawn.Length == 0) return;

        GameObject prefab = prefabsEnemigos[Random.Range(0, prefabsEnemigos.Length)];
        Transform punto = puntosSpawn[Random.Range(0, puntosSpawn.Length)];

        if (prefab != null && punto != null)
        {
            GameObject enemigo = Instantiate(prefab, punto.position, Quaternion.identity);
            vivos.Add(enemigo);
            if (EstadisticasJuego.Instancia != null)
                EstadisticasJuego.Instancia.enemigosTotales++;
        }
    }
}
