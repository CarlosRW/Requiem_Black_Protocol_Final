using UnityEngine;

/// <summary>
/// Sprites sencillos generados por código para los elementos nuevos de la Zona 2 (nidos, charcos
/// tóxicos, ascensor, muestra, marcadores de aparición). Siguen la misma técnica y paleta que la
/// puerta sellada de Zona1 y la barra de vida de los enemigos: pixel art de 16x16 sin archivos extra.
/// Cada sprite se crea una sola vez y se reutiliza.
/// </summary>
public static class SpritesProcedurales
{
    private static Sprite nido, charco, ascensor, ascensorActivo, muestra, marcador, pedestal;

    private static Sprite Crear(int n, System.Func<int, int, Color> pixel, float ppu = 16f)
    {
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
                tex.SetPixel(x, y, pixel(x, y));
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), ppu);
    }

    private static float Dist(int x, int y, float cx, float cy) => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));

    /// <summary>Nido de infección: masa orgánica morada con núcleos verdes.</summary>
    public static Sprite Nido()
    {
        if (nido != null) return nido;
        nido = Crear(16, (x, y) =>
        {
            float d = Dist(x, y, 7.5f, 7.5f);
            float borde = 7.2f + Mathf.Sin(x * 1.7f + y * 0.9f) * 0.6f;
            if (d > borde) return Color.clear;
            if (d > borde - 1.2f) return EstiloUI.MoradoViral;
            bool nucleo = Dist(x, y, 5f, 9f) < 1.6f || Dist(x, y, 10f, 6f) < 1.4f || Dist(x, y, 7f, 4f) < 1.1f;
            if (nucleo) return EstiloUI.VerdeToxico;
            float vena = Mathf.Abs(Mathf.Sin((x + y) * 0.8f));
            return Color.Lerp(EstiloUI.Hex("800020"), EstiloUI.Hex("4A0E17"), vena);
        });
        return nido;
    }

    /// <summary>Charco tóxico verde semitransparente.</summary>
    public static Sprite Charco()
    {
        if (charco != null) return charco;
        charco = Crear(16, (x, y) =>
        {
            float d = Dist(x, y, 7.5f, 7.5f) + Mathf.Sin(x * 1.3f) * 0.7f + Mathf.Cos(y * 1.1f) * 0.7f;
            if (d > 7.5f) return Color.clear;
            // Borde oscuro + interior verde tóxico saturado: se distingue bien sobre el suelo blanco del laboratorio
            if (d > 6.3f) return EstiloUI.Hex("1E7A0A", 0.95f);
            bool burbuja = (x * 7 + y * 3) % 11 == 0;
            return burbuja ? EstiloUI.Hex("D4FFC4", 0.95f) : EstiloUI.Hex("2FD10F", 0.85f);
        });
        return charco;
    }

    /// <summary>Plataforma de ascensor: metal oscuro con flechas (rojas = bloqueado, verdes = activo).</summary>
    public static Sprite Ascensor(bool activo)
    {
        if (activo && ascensorActivo != null) return ascensorActivo;
        if (!activo && ascensor != null) return ascensor;
        Color flecha = activo ? EstiloUI.VerdeToxico : EstiloUI.RojoAlerta;
        Sprite s = Crear(16, (x, y) =>
        {
            bool borde = x == 0 || y == 0 || x == 15 || y == 15;
            if (borde) return EstiloUI.Amarillo;
            bool marco = x == 1 || y == 1 || x == 14 || y == 14;
            if (marco) return EstiloUI.Fondo;
            int cx = Mathf.Abs(x - 7) + (x > 7 ? -1 : 0);
            bool chevron = (y - 4 == cx || y - 8 == cx) && y >= 4 && y <= 12;
            if (chevron) return flecha;
            return ((x + y) % 4 == 0) ? EstiloUI.GrisAcero : EstiloUI.AzulMetalico;
        });
        if (activo) ascensorActivo = s; else ascensor = s;
        return s;
    }

    /// <summary>Vial con la Muestra Génesis.</summary>
    public static Sprite Muestra()
    {
        if (muestra != null) return muestra;
        muestra = Crear(16, (x, y) =>
        {
            if (x >= 6 && x <= 9 && y >= 12 && y <= 14) return EstiloUI.GrisAcero;      // tapa
            if (x >= 5 && x <= 10 && y >= 2 && y <= 11)
            {
                if (x == 5 || x == 10 || y == 2) return EstiloUI.TextoClaro;           // vidrio
                return y <= 8 ? EstiloUI.VerdeToxico : EstiloUI.Hex("B6FF9E", 0.6f);     // líquido
            }
            return Color.clear;
        });
        return muestra;
    }

    /// <summary>Pedestal del laboratorio donde reposa la muestra.</summary>
    public static Sprite Pedestal()
    {
        if (pedestal != null) return pedestal;
        pedestal = Crear(16, (x, y) =>
        {
            if (y > 9 || x < 2 || x > 13) return Color.clear;
            if (y == 9 || x == 2 || x == 13) return EstiloUI.Amarillo;
            return (y % 3 == 0) ? EstiloUI.GrisAcero : EstiloUI.AzulMetalico;
        });
        return pedestal;
    }

    /// <summary>Marcador de aparición (anillo rojo) que avisa dónde va a salir un enemigo.</summary>
    public static Sprite Marcador()
    {
        if (marcador != null) return marcador;
        marcador = Crear(16, (x, y) =>
        {
            float d = Dist(x, y, 7.5f, 7.5f);
            if (d > 7.5f) return Color.clear;
            if (d > 6f) return EstiloUI.Hex("D90429", 0.9f);
            return EstiloUI.Hex("D90429", 0.18f);
        });
        return marcador;
    }
}
