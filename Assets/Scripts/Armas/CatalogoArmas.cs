using UnityEngine;

/// <summary>Armas que existen en el juego. La Pistola es la que lleva el jugador al empezar.</summary>
public enum TipoArma
{
    Pistola = 0,
    Subfusil = 1,
    Escopeta = 2,
    Rifle = 3,
    Francotirador = 4
}

/// <summary>Estadísticas de un arma (no cambian durante la partida).</summary>
public class DatosArma
{
    public TipoArma tipo;
    public string nombre;
    public string descripcion;
    public int danio;
    public float cadencia;          // segundos entre disparos
    public float velocidadBala;
    public int tamanioCargador;
    public int reservaMaxima;
    public int reservaAlRecoger;    // munición de reserva que trae un arma nueva
    public float tiempoRecarga;
    public int perdigones = 1;      // balas por disparo (escopeta = varias)
    public float dispersion;        // grados de desvío a cada lado
    public float vidaBala = -1f;    // alcance (segundos de vida de la bala); -1 = el del prefab
    public bool automatica = true;  // true: mantener el clic dispara en ráfaga
    public float factorMunicion = 1f; // cuánto rinde una caja de munición con esta arma
    public Color color = Color.white;
    public string sprite;           // nombre del PNG en Resources/Requiem
}

/// <summary>Munición de un arma concreta que lleva (o tiró) el jugador.</summary>
public class EstadoArma
{
    public DatosArma datos;
    public int cargador;
    public int reserva;

    public EstadoArma(DatosArma datos, int cargador, int reserva)
    {
        this.datos = datos;
        this.cargador = cargador;
        this.reserva = reserva;
    }
}

/// <summary>
/// Tabla de armas. Para ajustar el equilibrio del juego basta con cambiar números aquí.
/// </summary>
public static class CatalogoArmas
{
    private static DatosArma[] tabla;

    public static int Cantidad => 5;

    public static DatosArma Obtener(TipoArma tipo)
    {
        if (tabla == null) Construir();
        return tabla[(int)tipo];
    }

    /// <summary>La pistola inicial usa los valores guardados en el prefab del jugador.</summary>
    public static DatosArma PistolaInicial(string nombre, int danio, float cadencia, float velocidad,
                                           int cargador, float recarga)
    {
        DatosArma d = new DatosArma();
        d.tipo = TipoArma.Pistola;
        d.nombre = nombre;
        d.descripcion = "Fiable y precisa. Munición abundante.";
        d.danio = danio;
        d.cadencia = cadencia;
        d.velocidadBala = velocidad;
        d.tamanioCargador = cargador;
        d.reservaMaxima = 96;
        d.reservaAlRecoger = 24;
        d.tiempoRecarga = recarga;
        d.automatica = true;
        d.factorMunicion = 1f;
        d.color = EstiloUI.Amarillo;
        d.sprite = "arma_pistola";
        return d;
    }

    private static void Construir()
    {
        tabla = new DatosArma[CatalogoArmas.Cantidad];
        tabla[(int)TipoArma.Pistola] = PistolaInicial("Pistola M9-R", 25, 0.25f, 14f, 12, 1.2f);

        tabla[(int)TipoArma.Subfusil] = new DatosArma
        {
            tipo = TipoArma.Subfusil, nombre = "Subfusil V-9",
            descripcion = "Cadencia altísima, poco daño por bala.",
            danio = 14, cadencia = 0.08f, velocidadBala = 16f, tamanioCargador = 30,
            reservaMaxima = 180, reservaAlRecoger = 60, tiempoRecarga = 1.5f,
            dispersion = 5f, automatica = true, factorMunicion = 2f,
            color = EstiloUI.Naranja, sprite = "arma_subfusil"
        };
        tabla[(int)TipoArma.Escopeta] = new DatosArma
        {
            tipo = TipoArma.Escopeta, nombre = "Escopeta Rompemuros",
            descripcion = "Letal a corta distancia. Lenta de recargar.",
            danio = 12, cadencia = 0.8f, velocidadBala = 13f, tamanioCargador = 6,
            reservaMaxima = 36, reservaAlRecoger = 12, tiempoRecarga = 1.9f,
            perdigones = 7, dispersion = 16f, vidaBala = 0.45f, automatica = false, factorMunicion = 0.5f,
            color = EstiloUI.RojoAlerta, sprite = "arma_escopeta"
        };
        tabla[(int)TipoArma.Rifle] = new DatosArma
        {
            tipo = TipoArma.Rifle, nombre = "Rifle de asalto AR-12",
            descripcion = "Equilibrado: buen daño, buena cadencia.",
            danio = 22, cadencia = 0.12f, velocidadBala = 18f, tamanioCargador = 25,
            reservaMaxima = 150, reservaAlRecoger = 50, tiempoRecarga = 1.7f,
            dispersion = 2.5f, automatica = true, factorMunicion = 1.5f,
            color = EstiloUI.VerdeToxico, sprite = "arma_rifle"
        };
        tabla[(int)TipoArma.Francotirador] = new DatosArma
        {
            tipo = TipoArma.Francotirador, nombre = "Francotirador Halcón",
            descripcion = "Un disparo, mucho daño. Alcance enorme.",
            danio = 90, cadencia = 1.1f, velocidadBala = 28f, tamanioCargador = 5,
            reservaMaxima = 30, reservaAlRecoger = 10, tiempoRecarga = 2.2f,
            automatica = false, factorMunicion = 0.5f,
            color = new Color(0.62f, 0.45f, 1f), sprite = "arma_francotirador"
        };
    }

    /// <summary>Carga el icono del arma desde Resources/Requiem (devuelve null si no existe).</summary>
    public static Sprite Icono(DatosArma datos)
    {
        return datos == null ? null : Resources.Load<Sprite>("Requiem/" + datos.sprite);
    }
}
