using System.Globalization;

namespace Alquileres;

/// <summary>
/// Clase madre de la jerarquía: un recurso alquilable con código, nombre y precio por día.
/// </summary>
public class Recurso
{
    /// <summary>Días mínimos de un alquiler.</summary>
    public const int DiasMinimos = 1;

    /// <summary>Decimales a los que se redondean los importes (céntimos).</summary>
    protected const int Decimales = 2;

    private const string FormatoNumero = "000";

    /// <summary>Número de recursos creados hasta ahora; es el contador de códigos (R3).</summary>
    public static int TotalCreados { get; private set; }

    /// <summary>Código único: prefijo del tipo y número de tres cifras (p. ej. TAL-001).</summary>
    public string Codigo { get; }

    /// <summary>Nombre del recurso.</summary>
    public string Nombre { get; }

    /// <summary>Precio base por día en euros.</summary>
    public decimal PrecioDia { get; }

    /// <summary>Indica si el recurso está libre para alquilar.</summary>
    public bool Disponible { get; private set; } = true;

    /// <summary>Número de veces que se ha alquilado.</summary>
    public int VecesAlquilado { get; private set; }
    
    
    /// <summary>Crea un recurso validando sus datos y generando su código.</summary>
    /// <param name="prefijo">Prefijo del tipo (TAL, AND…).</param>
    /// <param name="nombre">Nombre no vacío.</param>
    /// <param name="precioDia">Precio por día, mayor que cero.</param>
    /// <exception cref="ArgumentException">Si el prefijo o el nombre están vacíos.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Si el precio no es positivo.</exception>
    public Recurso(string prefijo, string nombre, decimal precioDia)
    {
        if (string.IsNullOrWhiteSpace(prefijo))
        {
            throw new ArgumentException("El prefijo no puede estar vacío.", nameof(prefijo));
        }
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new ArgumentException("El nombre no puede estar vacío.", nameof(nombre));
        }
        if (precioDia <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(precioDia), precioDia, "El precio debe ser mayor que cero.");
        }
        
        TotalCreados++;
        Codigo = prefijo.Trim().ToUpperInvariant() + "-" + TotalCreados.ToString(FormatoNumero, CultureInfo.InvariantCulture);
        Nombre = nombre.Trim();
        PrecioDia = precioDia;
    }
    

    /// <summary>Calcula el precio de alquilar el recurso el número de días indicado.</summary>
    /// <param name="dias">Días de alquiler, al menos 1.</param>
    /// <returns>Importe en euros, redondeado a céntimos.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Si <paramref name="dias"/> es menor que 1.</exception>
    public virtual decimal Precio(int dias)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dias, DiasMinimos);
        return Math.Round(PrecioDia * dias, Decimales);
    }

    /// <summary>
    /// Alquila el recurso. Calcula el precio ANTES de cambiar el estado, así un número
    /// de días no válido no deja el recurso alquilado.
    /// </summary>
    /// <param name="dias">Días de alquiler.</param>
    /// <returns>Importe a cobrar.</returns>
    /// <exception cref="RecursoNoDisponibleException">Si ya está alquilado.</exception>
    public decimal Alquilar(int dias)
    {
        if (!Disponible)
        {
            throw new RecursoNoDisponibleException(Codigo, $"{Codigo} ya está alquilado.");
        }

        decimal importe = Precio(dias);
        Disponible = false;
        VecesAlquilado++;
        return importe;
    }

    /// <summary>Devuelve el recurso y lo deja disponible.</summary>
    public void Devolver()
    {
        Disponible = true;
    }

    /// <summary>Línea de texto con código, nombre, precio por día y disponibilidad.</summary>
    public override string ToString()
    {
        string estado = Disponible ? "disponible" : "alquilado";
        return $"{Codigo} {Nombre} {PrecioDia:N2} €/día {estado}";
    }
}
