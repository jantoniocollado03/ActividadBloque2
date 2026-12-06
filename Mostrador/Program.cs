using System.Globalization;
using System.Text;
using Alquileres;

namespace Mostrador;

/// <summary>Programa de consola del servicio de alquiler de herramientas (variante F).</summary>
internal static class Program
{
    private static bool _sinEntrada;

    private const string AvisoSinEntrada = "Entrada cerrada: se termina el programa por falta de teclado.";

    private static void Main()
    {
        CultureInfo cultura = new CultureInfo("es-ES");
        CultureInfo.CurrentCulture = cultura;
        CultureInfo.CurrentUICulture = cultura;
        CultureInfo.DefaultThreadCurrentCulture = cultura;
        CultureInfo.DefaultThreadCurrentUICulture = cultura;
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Catalogo catalogo = new Catalogo();
        Precargar(catalogo);

        bool continuar = true;
        while (continuar)
        {
            MostrarMenu();
            string? opcion = PedirTexto("Opción: ");
            if (opcion is null)
            {
                break;
            }

            continuar = opcion.Trim() switch
            {
                "1" => MostrarCatalogo(catalogo),
                "2" => Alta(catalogo),
                "3" => Alquilar(catalogo),
                "4" => Devolver(catalogo),
                "5" => Resumen(catalogo),
                "0" => Salir(),
                _ => OpcionDesconocida()
            };
        }
    }

    // TODO: guardar el catálogo en un fichero para no perderlo al cerrar.

    
    private static void Precargar(Catalogo catalogo)
    {
        catalogo.Añadir(new Taladro("Taladro Bosch", 750));
        catalogo.Añadir(new Andamio("Andamio de fachada", 10));
        catalogo.Añadir(new Taladro("Taladro Makita", 1200));
    }

    private static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("1. Catálogo  2. Alta  3. Alquilar  4. Devolver  5. Resumen  0. Salir");
    }
    
    private static bool OpcionDesconocida()
    {
        Console.WriteLine("Opción desconocida. Elige una de las del menú.");
        return true;
    }

    private static bool Salir()
    {
        Console.WriteLine("Hasta pronto.");
        return false;
    }
    

    /// <summary>Pide un texto. Devuelve null y marca _sinEntrada si no hay entrada (R9).</summary>
    private static string? PedirTexto(string mensaje)
    {
        Console.Write(mensaje);
        string? texto = Console.ReadLine();
        if (texto is null)
        {
            _sinEntrada = true;
            Console.WriteLine();
            Console.WriteLine(AvisoSinEntrada);
        }
        return texto;
    }

    /// <summary>Pide un entero. Devuelve null si no hay entrada o si no es un número.</summary>
    private static int? PedirEntero(string mensaje)
    {
        string? texto = PedirTexto(mensaje);
        if (texto is null)
        {
            return null;
        }
        if (int.TryParse(texto.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int valor))
        {
            return valor;
        }
        Console.WriteLine("Eso no es un número entero.");
        return null;
    }

    private static void AvisarRango(string? parametro)
    {
        Console.WriteLine($"Valor fuera de rango ({parametro}). Los días empiezan en {Recurso.DiasMinimos}, " +
                          $"la potencia va de {Taladro.PotenciaMinima} a {Taladro.PotenciaMaxima} W " +
                          $"y los metros de {Andamio.MetrosMinimos} a {Andamio.MetrosMaximos}.");
    }
    

    private static bool MostrarCatalogo(Catalogo catalogo)
    {
        foreach (Recurso recurso in catalogo.Todos())
        {
            Console.WriteLine(recurso);
        }
        return true;
    }

    private static bool Alta(Catalogo catalogo)
    {
        string? tipo = PedirTexto("Tipo (T = taladro, A = andamio): ");
        if (tipo is null)
        {
            return false;
        }
        string letra = tipo.Trim().ToUpperInvariant();
        if (letra != "T" && letra != "A")
        {
            Console.WriteLine("Tipo no válido. No se da de alta.");
            return true;
        }

        string? nombre = PedirTexto("Nombre: ");
        if (nombre is null)
        {
            return false;
        }

        bool esTaladro = letra == "T";
        int? dato = PedirEntero(esTaladro
            ? $"Potencia en W ({Taladro.PotenciaMinima}-{Taladro.PotenciaMaxima}): "
            : $"Metros ({Andamio.MetrosMinimos}-{Andamio.MetrosMaximos}): ");
        if (_sinEntrada)
        {
            return false;
        }
        if (dato is null)
        {
            return true;
        }

        try
        {
            Recurso nuevo = esTaladro ? new Taladro(nombre, dato.Value) : new Andamio(nombre, dato.Value);
            catalogo.Añadir(nuevo);
            Console.WriteLine($"Dado de alta: {nuevo.Codigo}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            AvisarRango(ex.ParamName);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Dato no válido ({ex.ParamName}). El nombre no puede estar vacío.");
        }
        return true;
    }

    private static bool Alquilar(Catalogo catalogo)
    {
        string? codigo = PedirTexto("Código: ");
        if (codigo is null)
        {
            return false;
        }
        int? dias = PedirEntero("Días: ");
        if (_sinEntrada)
        {
            return false;
        }
        if (dias is null)
        {
            return true;
        }
        if (!catalogo.TryBuscar(codigo, out Recurso? recurso))
        {
            Console.WriteLine("No existe ningún recurso con ese código.");
            return true;
        }

        try
        {
            decimal importe = catalogo.Alquilar(recurso, dias.Value);
            Console.WriteLine($"Alquilado {recurso.Codigo}. Importe: {importe:N2} €");
        }
        catch (RecursoNoDisponibleException ex)
        {
            Console.WriteLine($"No se puede alquilar: {ex.Message}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            AvisarRango(ex.ParamName);
        }
        return true;
    }

    private static bool Devolver(Catalogo catalogo)
    {
        string? codigo = PedirTexto("Código: ");
        if (codigo is null)
        {
            return false;
        }
        if (!catalogo.TryBuscar(codigo, out Recurso? recurso))
        {
            Console.WriteLine("No existe ningún recurso con ese código.");
        }
        else if (recurso.Disponible)
        {
            Console.WriteLine($"{recurso.Codigo} no estaba alquilado.");
        }
        else
        {
            recurso.Devolver();
            Console.WriteLine($"Devuelto {recurso.Codigo}.");
        }
        return true;
    }

    private static bool Resumen(Catalogo catalogo)
    {
        List<Recurso> todos = catalogo.Todos();
        (int disponibles, int alquilados) = catalogo.Estado();

        int taladros = 0;
        int andamios = 0;
        foreach (Recurso r in todos)
        {
            if (r is Taladro)
            {
                taladros++;
            }
            else if (r is Andamio)
            {
                andamios++;
            }
        }

        Console.WriteLine($"Recursos: {todos.Count} · disponibles {disponibles} · alquilados {alquilados}");
        Console.WriteLine($"Recaudado: {catalogo.Recaudado:N2} €");
        Console.WriteLine($"Taladros: {taladros} · Andamios: {andamios}");
        return true;
    }
}
