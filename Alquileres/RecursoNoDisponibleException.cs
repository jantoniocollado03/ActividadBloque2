namespace Alquileres;

/// <summary>
/// Se lanza al intentar alquilar un recurso que ya está alquilado
/// </summary>
public class RecursoNoDisponibleException : Exception
{
    /// <summary>Código del recurso que no estaba disponible.</summary>
    public string Codigo { get; }

    /// <summary>Crea la excepción con el código del recurso y un mensaje.</summary>
    /// <param name="codigo">Código del recurso afectado.</param>
    /// <param name="mensaje">Mensaje descriptivo.</param>
    public RecursoNoDisponibleException(string codigo, string mensaje) : base(mensaje)
    {
        Codigo = codigo;
    }
}
