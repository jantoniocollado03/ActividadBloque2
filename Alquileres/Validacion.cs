namespace Alquileres;

/// <summary>
/// Utilidades de validación compartidas por las clases de la librería.
/// Es <c>internal</c>: el programa Mostrador no puede verla.
/// </summary>
internal static class Validacion
{
    /// <summary>
    /// Comprueba que un entero está en el rango [minimo, maximo]; si no, lanza
    /// <see cref="ArgumentOutOfRangeException"/> con el nombre del parámetro.
    /// </summary>
    internal static void Rango(int valor, int minimo, int maximo, string nombre)
    {
        if (valor < minimo || valor > maximo)
        {
            throw new ArgumentOutOfRangeException(
                nombre, valor, $"{nombre} debe estar entre {minimo} y {maximo}.");
        }
    }
}
