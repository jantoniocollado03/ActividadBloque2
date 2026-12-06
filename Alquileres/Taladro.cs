namespace Alquileres;

/// <summary>Taladro: 6 €/día, con potencia en vatios entre 300 y 1500.</summary>
public class Taladro : Recurso
{
    private const string Prefijo = "TAL";
    private const decimal PrecioPorDia = 6m;
    /// <summary>Potencia mínima permitida, en vatios.</summary>
    public const int PotenciaMinima = 300;

    /// <summary>Potencia máxima permitida, en vatios.</summary>
    public const int PotenciaMaxima = 1500;

    /// <summary>Potencia del taladro en vatios.</summary>
    public int PotenciaW { get; }

    /// <summary>Crea un taladro.</summary>
    /// <param name="nombre">Nombre del taladro.</param>
    /// <param name="potenciaW">Potencia en W (300 a 1500).</param>
    /// <exception cref="ArgumentOutOfRangeException">Si la potencia está fuera de rango.</exception>
    public Taladro(string nombre, int potenciaW) : base(Prefijo, nombre, PrecioPorDia)
    {
        Validacion.Rango(potenciaW, PotenciaMinima, PotenciaMaxima, nameof(potenciaW));
        PotenciaW = potenciaW;
    }

    /// <summary>Añade la potencia a la línea base.</summary>
    public override string ToString()
    {
        return $"{base.ToString()} · {PotenciaW} W";
    }
}
