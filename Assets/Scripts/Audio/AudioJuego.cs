using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Sonido
{
    Disparo, DisparoPesado, Recarga, SinMunicion, Impacto, DanioJugador, MuerteInfectado,
    MuerteJugador, Recoger, Cofre, Interfaz, Alarma, RugidoJefe, Puerta, Aparicion, NidoDestruido, Victoria
}

public enum Pista { Ninguna, Menu, Exploracion, Combate, Jefe, Victoria }

/// <summary>
/// Música y efectos de sonido de REQUIEM: BLACK PROTOCOL (GDD, sección VI).
///
/// Todos los sonidos se SINTETIZAN por código al iniciar el juego (ondas, ruido y envolventes), igual
/// que los sprites de la puerta o de la barra de vida. Así el proyecto no depende de archivos de audio
/// de terceros ni de sus licencias.
///
/// Se crea solo antes de cargar la primera escena y no se destruye al cambiar de escena.
/// Uso desde cualquier script:
///     AudioJuego.Reproducir(Sonido.Disparo);
///     AudioJuego.Musica(Pista.Combate);
/// El volumen general lo controla el slider de Opciones (AudioListener.volume, ver EstiloUI).
/// </summary>
public class AudioJuego : MonoBehaviour
{
    private const int FrecuenciaSfx = 44100;
    private const int FrecuenciaMusica = 22050;
    private const float VolumenMusica = 0.32f;
    private const float VolumenSfx = 0.75f;
    private const float DuracionFundido = 1.2f;

    private static AudioJuego instancia;

    private readonly AudioSource[] fuentesMusica = new AudioSource[2];
    private AudioSource[] fuentesSfx;
    private int siguienteFuente;
    private int musicaActiva;
    private Pista pistaActual = Pista.Ninguna;

    private readonly Dictionary<Sonido, AudioClip> sfx = new Dictionary<Sonido, AudioClip>();
    private readonly Dictionary<Pista, AudioClip> musica = new Dictionary<Pista, AudioClip>();
    private readonly Dictionary<Sonido, float> ultimaVez = new Dictionary<Sonido, float>();

    // ------------------------------------------------------------------ API pública

    public static void Reproducir(Sonido sonido, float volumen = 1f, float tono = 1f)
    {
        if (instancia != null) instancia.ReproducirInterno(sonido, volumen, tono);
    }

    public static void Musica(Pista pista)
    {
        if (instancia != null) instancia.CambiarMusica(pista);
    }

    public static Pista PistaActual => instancia != null ? instancia.pistaActual : Pista.Ninguna;

    // ------------------------------------------------------------------ ciclo de vida

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CrearInstancia()
    {
        if (instancia != null) return;
        GameObject go = new GameObject("AudioJuego");
        DontDestroyOnLoad(go);
        go.AddComponent<AudioJuego>();
    }

    private void Awake()
    {
        if (instancia != null && instancia != this) { Destroy(gameObject); return; }
        instancia = this;

        for (int i = 0; i < 2; i++)
        {
            fuentesMusica[i] = gameObject.AddComponent<AudioSource>();
            fuentesMusica[i].loop = true;
            fuentesMusica[i].playOnAwake = false;
            fuentesMusica[i].volume = 0f;
        }

        fuentesSfx = new AudioSource[12];
        for (int i = 0; i < fuentesSfx.Length; i++)
        {
            fuentesSfx[i] = gameObject.AddComponent<AudioSource>();
            fuentesSfx[i].playOnAwake = false;
        }

        GenerarEfectos();
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        if (instancia == this) instancia = null;
    }

    private void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        // Música por defecto de cada escena; los directores de nivel la cambian en combate.
        CambiarMusica(escena.name == EstadoPartida.EscenaMenu ? Pista.Menu : Pista.Exploracion);
    }

    private void Update()
    {
        // Fundido cruzado entre la pista que entra y la que sale (con tiempo real: funciona en pausa).
        float paso = Time.unscaledDeltaTime / DuracionFundido * VolumenMusica;
        for (int i = 0; i < 2; i++)
        {
            AudioSource f = fuentesMusica[i];
            float objetivo = (i == musicaActiva && pistaActual != Pista.Ninguna) ? VolumenMusica : 0f;
            f.volume = Mathf.MoveTowards(f.volume, objetivo, paso);
            if (i != musicaActiva && f.volume <= 0f && f.isPlaying) f.Stop();
        }
    }

    private void ReproducirInterno(Sonido sonido, float volumen, float tono)
    {
        if (!sfx.TryGetValue(sonido, out AudioClip clip)) return;

        // Evita que muchos sonidos iguales en el mismo instante saturen (perdigones de la escopeta)
        float ahora = Time.unscaledTime;
        if (ultimaVez.TryGetValue(sonido, out float t) && ahora - t < 0.035f) return;
        ultimaVez[sonido] = ahora;

        AudioSource f = fuentesSfx[siguienteFuente];
        siguienteFuente = (siguienteFuente + 1) % fuentesSfx.Length;
        f.pitch = tono * Random.Range(0.95f, 1.05f);
        f.PlayOneShot(clip, VolumenSfx * volumen);
    }

    private void CambiarMusica(Pista pista)
    {
        if (pista == pistaActual) return;
        pistaActual = pista;
        if (pista == Pista.Ninguna) return;

        if (!musica.TryGetValue(pista, out AudioClip clip))
        {
            clip = GenerarMusica(pista);
            musica[pista] = clip;
        }

        musicaActiva = 1 - musicaActiva;
        AudioSource f = fuentesMusica[musicaActiva];
        f.clip = clip;
        f.volume = 0f;
        f.Play();
    }

    // ================================================================== SÍNTESIS

    private static System.Random azar = new System.Random(1337);
    private static float Ruido() => (float)(azar.NextDouble() * 2.0 - 1.0);
    private static float Seno(float fase) => Mathf.Sin(fase * 2f * Mathf.PI);
    private static float Sierra(float fase) => 2f * (fase - Mathf.Floor(fase + 0.5f));
    private static float Cuadrada(float fase) => (fase - Mathf.Floor(fase)) < 0.5f ? 1f : -1f;
    private static float Saturar(float x, float k) => (float)System.Math.Tanh(x * k);

    private delegate float Generador(float t, float dur);

    private static AudioClip Crear(string nombre, float duracion, int frecuencia, Generador g)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(duracion * frecuencia));
        float[] datos = new float[n];
        for (int i = 0; i < n; i++) datos[i] = g(i / (float)frecuencia, duracion);
        Normalizar(datos, 0.9f);
        AudioClip clip = AudioClip.Create(nombre, n, 1, frecuencia, false);
        clip.SetData(datos, 0);
        return clip;
    }

    private static void Normalizar(float[] datos, float pico)
    {
        float max = 0.0001f;
        for (int i = 0; i < datos.Length; i++) max = Mathf.Max(max, Mathf.Abs(datos[i]));
        float k = pico / max;
        for (int i = 0; i < datos.Length; i++) datos[i] *= k;
    }

    /// <summary>Barrido de frecuencia exponencial: fase acumulada de un tono que va de f0 a f1.</summary>
    private static float FaseBarrido(float t, float f0, float f1, float velocidad)
    {
        // f(t) = f1 + (f0 - f1) * e^(-v t)  -> integral analítica
        return f1 * t + (f0 - f1) * (1f - Mathf.Exp(-velocidad * t)) / velocidad;
    }

    private void GenerarEfectos()
    {
        int sr = FrecuenciaSfx;

        // Ruido filtrado con un pasa-bajos de un polo (el estado se guarda entre muestras)
        float lp = 0f;

        sfx[Sonido.Disparo] = Crear("sfx_disparo", 0.16f, sr, (t, d) =>
        {
            float golpe = Seno(FaseBarrido(t, 180f, 55f, 30f)) * Mathf.Exp(-t * 25f);
            lp += 0.45f * (Ruido() - lp);
            return golpe * 0.8f + lp * Mathf.Exp(-t * 35f) * 0.9f;
        });

        lp = 0f;
        sfx[Sonido.DisparoPesado] = Crear("sfx_disparo_pesado", 0.42f, sr, (t, d) =>
        {
            float golpe = Seno(FaseBarrido(t, 120f, 38f, 14f)) * Mathf.Exp(-t * 9f);
            lp += 0.25f * (Ruido() - lp);
            return Saturar(golpe * 1.2f + lp * Mathf.Exp(-t * 10f) * 1.4f, 1.6f);
        });

        sfx[Sonido.Recarga] = Crear("sfx_recarga", 0.42f, sr, (t, d) =>
        {
            float s = 0f;
            float[] clics = { 0f, 0.2f, 0.3f };
            foreach (float c in clics)
            {
                float u = t - c;
                if (u < 0f || u > 0.06f) continue;
                s += (Ruido() * 0.6f + Seno(u * 2300f) * 0.7f + Seno(u * 3400f) * 0.3f) * Mathf.Exp(-u * 90f);
            }
            return s;
        });

        sfx[Sonido.SinMunicion] = Crear("sfx_vacio", 0.06f, sr, (t, d) =>
            (Seno(t * 1900f) * 0.7f + Ruido() * 0.3f) * Mathf.Exp(-t * 110f));

        lp = 0f;
        sfx[Sonido.Impacto] = Crear("sfx_impacto", 0.09f, sr, (t, d) =>
        {
            lp += 0.35f * (Ruido() - lp);
            return (lp + Seno(t * 260f) * 0.4f) * Mathf.Exp(-t * 55f);
        });

        sfx[Sonido.DanioJugador] = Crear("sfx_danio_jugador", 0.3f, sr, (t, d) =>
        {
            float tono = Seno(FaseBarrido(t, 160f, 70f, 12f));
            return Saturar((tono + Ruido() * 0.35f) * Mathf.Exp(-t * 11f), 2.5f);
        });

        lp = 0f;
        sfx[Sonido.MuerteInfectado] = Crear("sfx_muerte_infectado", 0.6f, sr, (t, d) =>
        {
            float vibrato = 1f + 0.08f * Seno(t * 23f);
            float grunido = Sierra(FaseBarrido(t, 190f, 55f, 4f) * vibrato);
            lp += 0.12f * (Ruido() - lp);
            float env = Mathf.Min(1f, t / 0.02f) * Mathf.Exp(-t * 5f);
            return Saturar((grunido * 0.8f + lp * 1.5f) * env, 2f);
        });

        sfx[Sonido.MuerteJugador] = Crear("sfx_muerte_jugador", 1.3f, sr, (t, d) =>
        {
            float tono = Seno(FaseBarrido(t, 420f, 60f, 2.2f));
            return (tono * 0.8f + Ruido() * 0.15f) * Mathf.Exp(-t * 2.2f);
        });

        sfx[Sonido.Recoger] = Crear("sfx_recoger", 0.2f, sr, (t, d) =>
        {
            float f = t < 0.08f ? 660f : 990f;
            float u = t < 0.08f ? t : t - 0.08f;
            return (Seno(t * f) * 0.7f + Cuadrada(t * f) * 0.15f) * Mathf.Exp(-u * 22f);
        });

        lp = 0f;
        sfx[Sonido.Cofre] = Crear("sfx_cofre", 0.75f, sr, (t, d) =>
        {
            lp += 0.05f * (Ruido() - lp);
            float chirrido = lp * (1f + Seno(t * 31f)) * (t < 0.3f ? 3f : 0f);
            float u = t - 0.28f;
            float campana = u > 0f ? (Seno(u * 1320f) + 0.5f * Seno(u * 1980f)) * Mathf.Exp(-u * 6f) : 0f;
            return chirrido + campana * 0.6f;
        });

        sfx[Sonido.Interfaz] = Crear("sfx_interfaz", 0.05f, sr, (t, d) =>
            Seno(t * 880f) * Mathf.Exp(-t * 70f));

        sfx[Sonido.Alarma] = Crear("sfx_alarma", 1.6f, sr, (t, d) =>
        {
            // Frecuencia que sube y baja entre 400 y 900 Hz dos veces por segundo (fase integrada)
            float w = 2f * Mathf.PI * 2f;
            float faseAlarma = 650f * t + 250f * (1f - Mathf.Cos(w * t)) / w;
            float env = Mathf.Min(1f, t / 0.05f) * Mathf.Min(1f, (d - t) / 0.2f);
            return Saturar(Seno(faseAlarma), 2.5f) * env * 0.8f;
        });

        lp = 0f;
        sfx[Sonido.RugidoJefe] = Crear("sfx_rugido", 1.5f, sr, (t, d) =>
        {
            float a = Sierra(t * 68f) + Sierra(t * 71.5f) + 0.5f * Sierra(t * 34f);
            lp += 0.08f * (Ruido() - lp);
            float trem = 0.7f + 0.3f * Seno(t * 9f);
            float env = Mathf.Min(1f, t / 0.15f) * Mathf.Exp(-t * 1.6f);
            return Saturar((a * 0.5f + lp * 2f) * trem * env, 2.2f);
        });

        sfx[Sonido.Puerta] = Crear("sfx_puerta", 0.8f, sr, (t, d) =>
        {
            float metal = Seno(t * 182f) + 0.7f * Seno(t * 263f) + 0.5f * Seno(t * 417f) + 0.3f * Seno(t * 731f);
            return (metal * Mathf.Exp(-t * 5f) * 0.5f + Ruido() * Mathf.Exp(-t * 40f));
        });

        lp = 0f;
        sfx[Sonido.Aparicion] = Crear("sfx_aparicion", 0.4f, sr, (t, d) =>
        {
            float corte = Mathf.Lerp(0.02f, 0.4f, t / d);
            lp += corte * (Ruido() - lp);
            return lp * Mathf.Sin(Mathf.PI * t / d) * 1.5f + Seno(FaseBarrido(t, 90f, 200f, 5f)) * 0.3f * Mathf.Exp(-t * 6f);
        });

        lp = 0f;
        sfx[Sonido.NidoDestruido] = Crear("sfx_nido", 1.0f, sr, (t, d) =>
        {
            lp += Mathf.Lerp(0.5f, 0.03f, t / d) * (Ruido() - lp);
            float golpe = Seno(FaseBarrido(t, 90f, 32f, 6f)) * Mathf.Exp(-t * 5f);
            return Saturar((lp * 1.6f + golpe) * Mathf.Exp(-t * 3f), 1.8f);
        });

        sfx[Sonido.Victoria] = Crear("sfx_victoria", 1.9f, sr, (t, d) =>
        {
            float[] notas = { 523.25f, 659.25f, 783.99f, 1046.5f };
            float s = 0f;
            for (int i = 0; i < notas.Length; i++)
            {
                float inicio = i * 0.14f;
                float u = t - inicio;
                if (u < 0f) continue;
                float sostener = i == notas.Length - 1 ? 1.2f : 0.5f;
                s += (Seno(u * notas[i]) + 0.3f * Seno(u * notas[i] * 2f)) * Mathf.Exp(-u / sostener * 2f);
            }
            return s;
        });
    }

    // ------------------------------------------------------------------ música

    private static AudioClip GenerarMusica(Pista pista)
    {
        switch (pista)
        {
            case Pista.Menu: return MusicaAmbiente("mus_menu", 55f, 16f, 0.25f, 4242);
            case Pista.Exploracion: return MusicaAmbiente("mus_exploracion", 73.42f, 16f, 0.5f, 777);
            case Pista.Combate: return MusicaRitmica("mus_combate", 120f, 73.42f, false);
            case Pista.Jefe: return MusicaRitmica("mus_jefe", 140f, 61.74f, true);
            case Pista.Victoria: return MusicaVictoria();
        }
        return null;
    }

    /// <summary>Dark ambient: dron grave con quinta, latido lento y notas disonantes que aparecen al azar.</summary>
    private static AudioClip MusicaAmbiente(string nombre, float raiz, float duracion, float latido, int semilla)
    {
        int sr = FrecuenciaMusica;
        int n = Mathf.RoundToInt(duracion * sr);
        float[] datos = new float[n];
        System.Random rnd = new System.Random(semilla);
        float lp = 0f, lpRuido = 0f;

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            // LFO entero sobre la duración: el bucle no salta al repetirse
            float lfo = 0.6f + 0.4f * Seno(t / duracion * 2f);
            float dron = Sierra(t * raiz) * 0.5f + Sierra(t * raiz * 1.498f) * 0.3f + Seno(t * raiz * 0.5f) * 0.6f;
            lp += 0.03f * (dron - lp);
            lpRuido += 0.01f * ((float)(rnd.NextDouble() * 2 - 1) - lpRuido);
            datos[i] = lp * lfo * 0.7f + lpRuido * 0.8f;
        }

        // Latido grave
        if (latido > 0f)
        {
            float periodo = 1.6f;
            for (float inicio = 0f; inicio < duracion; inicio += periodo)
            {
                AgregarGolpe(datos, sr, inicio, 55f, 0.35f * latido);
                AgregarGolpe(datos, sr, inicio + 0.28f, 50f, 0.25f * latido);
            }
        }

        // Notas metálicas disonantes (tritono / segunda menor sobre la raíz)
        float[] intervalos = { 1.414f, 1.059f, 2.828f, 2.118f };
        for (int k = 0; k < 7; k++)
        {
            float inicio = (float)rnd.NextDouble() * duracion;
            float f = raiz * 8f * intervalos[rnd.Next(intervalos.Length)];
            int i0 = Mathf.RoundToInt(inicio * sr);
            int largo = Mathf.RoundToInt(3f * sr);
            for (int j = 0; j < largo; j++)
            {
                float u = j / (float)sr;
                datos[(i0 + j) % n] += (Seno(u * f) + 0.3f * Seno(u * f * 2.76f)) * Mathf.Exp(-u * 1.5f) * 0.12f;
            }
        }

        Normalizar(datos, 0.85f);
        AudioClip clip = AudioClip.Create(nombre, n, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }

    /// <summary>Industrial / EBM: bombo en negras, caja, charles y bajo distorsionado en corcheas.</summary>
    private static AudioClip MusicaRitmica(string nombre, float bpm, float raiz, bool jefe)
    {
        int sr = FrecuenciaMusica;
        float negra = 60f / bpm;
        int pulsos = 16;
        int n = Mathf.RoundToInt(negra * pulsos * sr);
        float duracion = n / (float)sr;
        float[] datos = new float[n];
        System.Random rnd = new System.Random(99);

        for (int p = 0; p < pulsos; p++)
        {
            float t0 = p * negra;
            AgregarGolpe(datos, sr, t0, 50f, 1f);
            if (jefe) AgregarGolpe(datos, sr, t0 + negra * 0.5f, 50f, 0.6f);
            if (p % 2 == 1) AgregarRuido(datos, sr, t0, 0.16f, 18f, 0.55f, rnd);   // caja
            AgregarRuido(datos, sr, t0 + negra * 0.5f, 0.04f, 80f, 0.25f, rnd);       // charles
        }

        // Bajo: patrón de 8 corcheas en semitonos sobre la raíz
        int[] patron = jefe ? new[] { 0, 0, 1, 0, 0, 6, 0, 1 } : new[] { 0, 0, 3, 0, 0, 0, 1, -2 };
        float lp = 0f;
        float corchea = negra * 0.5f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            int c = Mathf.FloorToInt(t / corchea);
            float u = t - c * corchea;
            float f = raiz * Mathf.Pow(2f, patron[c % patron.Length] / 12f);
            float bajo = Sierra(t * f) * Mathf.Exp(-u * 6f);
            lp += 0.08f * (bajo - lp);
            datos[i] += Saturar(lp * 2.2f, 1.5f) * 0.55f;

            if (jefe) // sirena de fondo
            {
                float sirena = Seno(t * (440f + 60f * Seno(t / duracion * 4f)));
                datos[i] += sirena * 0.06f;
            }
        }

        Normalizar(datos, 0.85f);
        AudioClip clip = AudioClip.Create(nombre, n, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }

    private static AudioClip MusicaVictoria()
    {
        int sr = FrecuenciaMusica;
        float duracion = 8f;
        int n = Mathf.RoundToInt(duracion * sr);
        float[] datos = new float[n];
        float[] acorde = { 146.83f, 185f, 220f, 293.66f };
        float lp = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)sr;
            float s = 0f;
            foreach (float f in acorde) s += Sierra(t * f) * 0.25f + Seno(t * f * 2f) * 0.1f;
            lp += 0.05f * (s - lp);
            float arpegio = Seno(t * acorde[Mathf.FloorToInt(t * 4f) % acorde.Length] * 4f) * 0.12f;
            datos[i] = lp * (0.75f + 0.25f * Seno(t / duracion * 2f)) + arpegio;
        }
        Normalizar(datos, 0.8f);
        AudioClip clip = AudioClip.Create("mus_victoria", n, 1, sr, false);
        clip.SetData(datos, 0);
        return clip;
    }

    private static void AgregarGolpe(float[] datos, int sr, float inicio, float fFinal, float vol)
    {
        int n = datos.Length;
        int i0 = Mathf.RoundToInt(inicio * sr);
        int largo = Mathf.RoundToInt(0.3f * sr);
        for (int j = 0; j < largo; j++)
        {
            float u = j / (float)sr;
            float s = Seno(FaseBarrido(u, 140f, fFinal, 25f)) * Mathf.Exp(-u * 9f);
            datos[(i0 + j) % n] += s * vol;
        }
    }

    private static void AgregarRuido(float[] datos, int sr, float inicio, float dur, float caida, float vol, System.Random rnd)
    {
        int n = datos.Length;
        int i0 = Mathf.RoundToInt(inicio * sr);
        int largo = Mathf.RoundToInt(dur * sr);
        for (int j = 0; j < largo; j++)
        {
            float u = j / (float)sr;
            datos[(i0 + j) % n] += (float)(rnd.NextDouble() * 2 - 1) * Mathf.Exp(-u * caida) * vol;
        }
    }
}
