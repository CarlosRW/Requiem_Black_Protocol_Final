/// <summary>Cualquier objeto con el que el jugador puede interactuar pulsando E (cofres, armas en el suelo).</summary>
public interface IInteractuable
{
    /// <summary>Texto que se muestra sobre el HUD, por ejemplo "Abrir cofre".</summary>
    string Texto { get; }

    /// <summary>false si ya no se puede usar (cofre abierto).</summary>
    bool Disponible { get; }

    void Interactuar(JugadorDisparo jugador);
}
