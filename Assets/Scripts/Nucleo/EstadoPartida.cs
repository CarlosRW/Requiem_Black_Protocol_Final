using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Estado global de la partida: puntuación, vidas, bajas, tiempo y las armas que REQUIEM-01
/// lleva de un nivel al siguiente. Es una clase estática, así que sobrevive a los cambios de escena.
///
/// Al entrar a cada nivel se guarda una "foto" (puntuación, bajas y armas). Si el jugador pierde una
/// vida y reintenta, se vuelve a esa foto: así no se pueden acumular puntos muriendo.
///
/// Flujo: Menú principal -> NuevaPartida() -> Zona 1 -> PasarAlSiguienteNivel() -> Zona 2 -> Victoria.
/// </summary>
public static class EstadoPartida
{
    public const int VidasIniciales = 3;
    private const string ClaveRecord = "requiem_record";

    /// <summary>Escenas jugables, en orden. Deben estar en File > Build Settings.</summary>
    public static readonly string[] Niveles = { "NivelPrueba", "Nivel2" };
    public const string EscenaMenu = "Menu Principal";

    /// <summary>Se dispara cuando cambian la puntuación o las vidas (el HUD lo escucha).</summary>
    public static event System.Action AlCambiar;

    public static int Puntuacion { get; private set; }
    public static int Vidas { get; private set; } = VidasIniciales;
    public static int Bajas { get; private set; }
    public static bool Iniciada { get; private set; }

    /// <summary>Segundos jugados (sin contar pausas ni menús).</summary>
    public static float TiempoJugado => tiempoAcumulado + (inicioTramo >= 0f ? Time.time - inicioTramo : 0f);

    public static int Record => PlayerPrefs.GetInt(ClaveRecord, 0);

    // Foto del estado al entrar al nivel actual
    private static int puntuacionAlEntrar;
    private static int bajasAlEntrar;
    private static List<ArmaGuardada> armasAlEntrar;
    private static int armaActivaAlEntrar;

    private static float tiempoAcumulado;
    private static float inicioTramo = -1f;

    /// <summary>Munición de un arma guardada entre escenas.</summary>
    public class ArmaGuardada
    {
        public TipoArma tipo;
        public int cargador;
        public int reserva;
    }

    // Si el proyecto desactiva el "Domain Reload", las variables estáticas no se limpian solas al
    // pulsar Play; esto las deja como nuevas en cada ejecución.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        Puntuacion = 0; Vidas = VidasIniciales; Bajas = 0; Iniciada = false;
        puntuacionAlEntrar = 0; bajasAlEntrar = 0; armasAlEntrar = null; armaActivaAlEntrar = 0;
        tiempoAcumulado = 0f; inicioTramo = -1f;
        AlCambiar = null;
    }

    // ------------------------------------------------------------------ partida

    /// <summary>Empieza una partida desde cero (botón Iniciar misión o Reiniciar partida).</summary>
    public static void NuevaPartida()
    {
        Puntuacion = 0;
        Vidas = VidasIniciales;
        Bajas = 0;
        puntuacionAlEntrar = 0;
        bajasAlEntrar = 0;
        armasAlEntrar = null;
        armaActivaAlEntrar = 0;
        tiempoAcumulado = 0f;
        inicioTramo = -1f;
        Iniciada = true;
        AlCambiar?.Invoke();
    }

    /// <summary>
    /// Lo llama cada nivel al empezar. Si se pulsó Play directamente en un nivel (sin pasar por el menú),
    /// crea la partida en ese momento para que todo funcione igual al probar en el Editor.
    /// </summary>
    public static void AlIniciarNivel()
    {
        if (!Iniciada) NuevaPartida();
        inicioTramo = Time.time;
        AlCambiar?.Invoke();
    }

    public static void SumarPuntos(int puntos)
    {
        if (puntos <= 0) return;
        Puntuacion += puntos;
        AlCambiar?.Invoke();
    }

    public static void RegistrarBaja(int puntos)
    {
        Bajas++;
        SumarPuntos(puntos);
    }

    /// <summary>Resta una vida. Devuelve true si todavía le quedan vidas para reintentar.</summary>
    public static bool PerderVida()
    {
        CerrarTramo();
        Vidas = Mathf.Max(0, Vidas - 1);
        GuardarRecord();
        AlCambiar?.Invoke();
        return Vidas > 0;
    }

    /// <summary>Vuelve al estado con el que se entró al nivel (se usa al reintentar o reiniciar la zona).</summary>
    public static void RestaurarInicioNivel()
    {
        CerrarTramo();
        Puntuacion = puntuacionAlEntrar;
        Bajas = bajasAlEntrar;
        AlCambiar?.Invoke();
    }

    // ------------------------------------------------------------------ niveles

    public static int IndiceNivelActual()
    {
        string nombre = SceneManager.GetActiveScene().name;
        for (int i = 0; i < Niveles.Length; i++) if (Niveles[i] == nombre) return i;
        return -1;
    }

    public static bool HaySiguienteNivel()
    {
        int i = IndiceNivelActual();
        return i >= 0 && i + 1 < Niveles.Length;
    }

    /// <summary>Guarda puntuación y armas del jugador y carga el siguiente nivel.</summary>
    public static void PasarAlSiguienteNivel(JugadorDisparo jugador)
    {
        int i = IndiceNivelActual();
        if (i < 0 || i + 1 >= Niveles.Length) return;

        CerrarTramo();
        GuardarArmas(jugador);
        puntuacionAlEntrar = Puntuacion;
        bajasAlEntrar = Bajas;
        SceneManager.LoadScene(Niveles[i + 1]);
    }

    /// <summary>Recarga el nivel actual restaurando su estado inicial.</summary>
    public static void ReintentarNivel()
    {
        RestaurarInicioNivel();
        Time.timeScale = 1f;
        MenuPausa.EnPausa = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>Partida nueva desde la Zona 1.</summary>
    public static void ReiniciarPartida()
    {
        NuevaPartida();
        Time.timeScale = 1f;
        MenuPausa.EnPausa = false;
        SceneManager.LoadScene(Niveles[0]);
    }

    public static void IrAlMenu()
    {
        CerrarTramo();
        GuardarRecord();
        Time.timeScale = 1f;
        MenuPausa.EnPausa = false;
        SceneManager.LoadScene(EscenaMenu);
    }

    /// <summary>Fin de la misión con éxito: bonificación por vidas y récord.</summary>
    public static void RegistrarVictoria()
    {
        CerrarTramo();
        SumarPuntos(Vidas * 500);
        GuardarRecord();
    }

    // ------------------------------------------------------------------ armas entre escenas

    private static void GuardarArmas(JugadorDisparo jugador)
    {
        armasAlEntrar = new List<ArmaGuardada>();
        armaActivaAlEntrar = 0;
        if (jugador == null) return;

        for (int i = 0; i < JugadorDisparo.MaxArmas; i++)
        {
            EstadoArma e = jugador.Ranura(i);
            if (e == null) { armasAlEntrar.Add(null); continue; }
            ArmaGuardada g = new ArmaGuardada { tipo = e.datos.tipo, cargador = e.cargador, reserva = e.reserva };
            // Suministro de la unidad al cambiar de sector: la pistola nunca llega vacía al nuevo nivel
            if (g.tipo == TipoArma.Pistola)
            {
                g.cargador = Mathf.Max(g.cargador, e.datos.tamanioCargador);
                g.reserva = Mathf.Max(g.reserva, 24);
            }
            armasAlEntrar.Add(g);
        }
        armaActivaAlEntrar = jugador.IndiceActivo;
    }

    /// <summary>Armas con las que se entró al nivel (null si es el primer nivel).</summary>
    public static List<ArmaGuardada> ArmasAlEntrar => armasAlEntrar;
    public static int ArmaActivaAlEntrar => armaActivaAlEntrar;

    // ------------------------------------------------------------------ utilidades

    private static void CerrarTramo()
    {
        if (inicioTramo < 0f) return;
        tiempoAcumulado += Time.time - inicioTramo;
        inicioTramo = -1f;
    }

    private static void GuardarRecord()
    {
        if (Puntuacion > Record)
        {
            PlayerPrefs.SetInt(ClaveRecord, Puntuacion);
            PlayerPrefs.Save();
        }
    }

    public static string FormatoTiempo(float segundos)
    {
        int s = Mathf.Max(0, Mathf.FloorToInt(segundos));
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }
}
