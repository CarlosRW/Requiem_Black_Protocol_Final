using UnityEditor;
using UnityEngine;

/// <summary>
/// Atajos de prueba para el equipo (solo existen en el Editor: esta carpeta no se incluye en el juego
/// compilado). Sirven para verificar rápidamente salas, oleadas y transiciones sin jugar cada combate.
/// Usan la ruta normal de daño (Salud.RecibirDanio), así que puntos, botín y eventos se comportan igual
/// que en una partida real. Menú: Requiem > Pruebas.
/// </summary>
public static class HerramientasPrueba
{
    [MenuItem("Requiem/Pruebas/Eliminar infectados y nidos cercanos (radio 14)")]
    private static void EliminarCercanos()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null) return;
        int n = 0;
        foreach (Salud s in Object.FindObjectsOfType<Salud>())
        {
            if (s.gameObject == jugador || s.EstaMuerto) continue;
            if (Vector2.Distance(s.transform.position, jugador.transform.position) > 14f) continue;
            s.RecibirDanio(99999, true);
            n++;
        }
        Debug.Log("[Pruebas] Eliminados " + n + " objetivos cercanos.");
    }

    [MenuItem("Requiem/Pruebas/Eliminar infectados y nidos cercanos (radio 14)", true)]
    private static bool ValidarEnJuego() => Application.isPlaying;

    [MenuItem("Requiem/Pruebas/Curar al jugador")]
    private static void Curar()
    {
        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador != null) jugador.GetComponent<Salud>().Curar(9999);
    }

    [MenuItem("Requiem/Pruebas/Curar al jugador", true)]
    private static bool ValidarCurar() => Application.isPlaying;
}
