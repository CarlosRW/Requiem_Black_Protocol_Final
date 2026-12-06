using UnityEngine;

/// <summary>
/// Un arma tirada en el suelo. El jugador la recoge con E.
/// Si ya lleva 2 armas, la recogida cambia por el arma que tenga en la mano, que cae al suelo.
/// </summary>
public class ArmaSuelo : MonoBehaviour, IInteractuable
{
    private EstadoArma estado;
    private SpriteRenderer sr;
    private float semilla;
    private Vector3 posBase;

    public static ArmaSuelo Crear(EstadoArma estado, Vector3 posicion)
    {
        GameObject go = new GameObject("Arma_" + estado.datos.tipo);
        go.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        ArmaSuelo a = go.AddComponent<ArmaSuelo>();
        a.Configurar(estado);
        return a;
    }

    public void Configurar(EstadoArma e)
    {
        estado = e;
        // Ojo: en el Editor GetComponent devuelve un "falso null" cuando falta el componente,
        // por eso se compara con == null y no con ??
        if (sr == null) sr = gameObject.GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = CatalogoArmas.Icono(e.datos);
        sr.sortingOrder = 4;
        posBase = transform.position;
        semilla = Random.value * 6f;

        if (GetComponent<Collider2D>() == null)
        {
            CircleCollider2D c = gameObject.AddComponent<CircleCollider2D>();
            c.isTrigger = true;
            c.radius = 0.5f;
        }
    }

    private void Update()
    {
        // Flotación suave para que se note que se puede recoger
        transform.position = posBase + Vector3.up * (Mathf.Sin(Time.time * 3f + semilla) * 0.06f);
    }

    public string Texto => "Recoger  " + estado.datos.nombre.ToUpper();
    public bool Disponible => estado != null;

    public void Interactuar(JugadorDisparo jugador)
    {
        if (estado == null) return;

        // Si ya tiene esa misma arma, solo aprovecha la munición
        if (jugador.TieneArma(estado.datos.tipo))
        {
            jugador.AbsorberMunicion(estado);
            AudioJuego.Reproducir(Sonido.Recoger, 0.8f);
            HUDJugador.Mensaje("Munición de " + estado.datos.nombre + " recuperada");
            Destroy(gameObject);
            return;
        }

        AudioJuego.Reproducir(Sonido.Recarga, 0.9f, 0.8f);
        EstadoArma tirada = jugador.RecogerArma(estado);
        HUDJugador.Mensaje("Equipada: " + estado.datos.nombre);
        if (tirada != null)
        {
            Crear(tirada, jugador.transform.position + new Vector3(0.6f, -0.3f, 0f));
            HUDJugador.Mensaje("Equipada: " + estado.datos.nombre + "   (soltaste " + tirada.datos.nombre + ")");
        }
        estado = null;
        Destroy(gameObject);
    }
}
