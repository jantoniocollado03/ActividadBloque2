namespace Alquileres;

/// <summary>
/// Andamio: 2 € por metro y día, con una altura entre 2 y 20 metros.
/// Es el tipo con regla especial: redefine <see cref="Precio"/>.
/// </summary>
public class Andamio : Recurso
{
    private const string Prefijo = "AND";
    private const decimal PrecioPorMetroDia = 2m;
    /// <summary>Metros mínimos permitidos.</summary>
    public const int MetrosMinimos = 2;

    /// <summary>Metros máximos permitidos.</summary>
    public const int MetrosMaximos = 20;

    /// <summary>Metros del andamio.</summary>
    public int Metros { get; }

    /// <summary>Crea un andamio.</summary>
    /// <param name="nombre">Nombre del andamio.</param>
    /// <param name="metros">Metros (2 a 20).</param>
    /// <exception cref="ArgumentOutOfRangeException">Si los metros están fuera de rango.</exception>
    public Andamio(string nombre, int metros) : base(Prefijo, nombre, PrecioPorMetroDia)
    {
        Validacion.Rango(metros, MetrosMinimos, MetrosMaximos, nameof(metros));
        Metros = metros;
    }

    /// <summary>Precio = 2 € × metros × días (la validación de días la hace la clase madre).</summary>
    /// <param name="dias">Días de alquiler, al menos 1.</param>
    public override decimal Precio(int dias)
    {
        return Math.Round(base.Precio(dias) * Metros, Decimales);
    }

    /// <summary>Añade los metros a la línea base.</summary>
    public override string ToString()
    {
        return $"{base.ToString()} · {Metros} m (precio por metro)";
    }
}
