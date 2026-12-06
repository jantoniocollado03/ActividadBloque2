using System.Diagnostics.CodeAnalysis;

namespace Alquileres;

/// <summary>Catálogo de recursos: los guarda, los busca y lleva la recaudación.</summary>
public class Catalogo
{
    private readonly List<Recurso> _recursos = new List<Recurso>();

    /// <summary>Total recaudado en euros.</summary>
    public decimal Recaudado { get; private set; }

    /// <summary>Añade un recurso al catálogo.</summary>
    /// <param name="recurso">Recurso a añadir.</param>
    public void Añadir(Recurso recurso)
    {
        ArgumentNullException.ThrowIfNull(recurso);
        _recursos.Add(recurso);
    }

    /// <summary>Busca un recurso por su código, sin distinguir mayúsculas.</summary>
    /// <param name="codigo">Código escrito por el usuario (puede ser null).</param>
    /// <param name="recurso">Recurso encontrado, o null.</param>
    /// <returns>true si se ha encontrado.</returns>
    public bool TryBuscar(string? codigo, [NotNullWhen(true)] out Recurso? recurso)
    {
        recurso = null;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return false;
        }

        string buscado = codigo.Trim();
        foreach (Recurso candidato in _recursos)
        {
            if (string.Equals(candidato.Codigo, buscado, StringComparison.OrdinalIgnoreCase))
            {
                recurso = candidato;
                return true;
            }
        }
        return false;
    }

    /// <summary>Alquila un recurso y suma el importe a lo recaudado.</summary>
    /// <param name="recurso">Recurso a alquilar.</param>
    /// <param name="dias">Días de alquiler.</param>
    /// <returns>Importe cobrado.</returns>
    /// <exception cref="RecursoNoDisponibleException">Si ya estaba alquilado.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Si los días no son válidos.</exception>
    public decimal Alquilar(Recurso recurso, int dias)
    {
        ArgumentNullException.ThrowIfNull(recurso);
        decimal importe = recurso.Alquilar(dias);
        Recaudado += importe;
        return importe;
    }

    /// <summary>Cuenta los recursos disponibles y los alquilados.</summary>
    /// <returns>Tupla (disponibles, alquilados).</returns>
    public (int disponibles, int alquilados) Estado()
    {
        int disponibles = 0;
        int alquilados = 0;
        foreach (Recurso r in _recursos)
        {
            if (r.Disponible)
            {
                disponibles++;
            }
            else
            {
                alquilados++;
            }
        }
        return (disponibles, alquilados);
    }

    /// <summary>Devuelve una COPIA de la lista (los mismos objetos, otra lista).</summary>
    public List<Recurso> Todos()
    {
        return new List<Recurso>(_recursos);
    }
}
