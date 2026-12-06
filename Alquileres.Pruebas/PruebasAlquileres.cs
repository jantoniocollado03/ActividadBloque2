namespace Alquileres.Pruebas;

/// <summary>Pruebas de la librería Alquileres (variante F: herramientas).</summary>
public class PruebasAlquileres
{
    [Theory]
    [InlineData(1, 6)]
    [InlineData(5, 30)]
    [InlineData(30, 180)]
    public void Taladro_Precio_EsSeisPorDia(int dias, int esperado)
    {
        Taladro t = new Taladro("Bosch", 750);
        Assert.Equal(esperado, t.Precio(dias));
    }
    
    [Theory]
    [InlineData(2, 1, 4)]
    [InlineData(10, 5, 100)]
    [InlineData(20, 3, 120)]
    public void Andamio_Precio_EsDosPorMetroYDia(int metros, int dias, int esperado)
    {
        Andamio a = new Andamio("Fachada", metros);
        Assert.Equal(esperado, a.Precio(dias));
    }

    [Fact]
    public void Polimorfismo_VariableRecurso_EjecutaElPrecioDelAndamio()
    {
        Recurso r = new Andamio("Fachada", 10);
        Assert.Equal(100m, r.Precio(5));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void Precio_DiasNoValidos_Lanza(int dias)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Taladro("Bosch", 750).Precio(dias));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Andamio("Fachada", 5).Precio(dias));
    }
    
    [Theory]
    [InlineData(300)]
    [InlineData(1500)]
    public void Taladro_PotenciaEnLimites_Valida(int potencia)
    {
        Assert.Equal(potencia, new Taladro("Bosch", potencia).PotenciaW);
    }

    [Theory]
    [InlineData(299)]
    [InlineData(1501)]
    public void Taladro_PotenciaFueraDeRango_Lanza(int potencia)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Taladro("Bosch", potencia));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(20)]
    public void Andamio_MetrosEnLimites_Valida(int metros)
    {
        Assert.Equal(metros, new Andamio("Fachada", metros).Metros);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(21)]
    public void Andamio_MetrosFueraDeRango_Lanza(int metros)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Andamio("Fachada", metros));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NombreVacio_Lanza(string nombre)
    {
        Assert.Throws<ArgumentException>(() => new Taladro(nombre, 750));
        Assert.Throws<ArgumentException>(() => new Andamio(nombre, 5));
    }

    [Fact]
    public void Recurso_PrecioNoPositivo_Lanza()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Recurso("TST", "Prueba", 0m));
    }
    
    [Fact]
    public void Codigo_LlevaPrefijoDelTipo()
    {
        Assert.StartsWith("TAL-", new Taladro("Bosch", 750).Codigo);
        Assert.StartsWith("AND-", new Andamio("Fachada", 5).Codigo);
    }

    [Fact]
    public void Codigo_EsConsecutivoParaTodosLosTipos()
    {
        Taladro t = new Taladro("Bosch", 750);
        Andamio a = new Andamio("Fachada", 5);
        int numeroT = int.Parse(t.Codigo.Substring(4));
        int numeroA = int.Parse(a.Codigo.Substring(4));
        Assert.Equal(numeroT + 1, numeroA);
        Assert.Equal(3, t.Codigo.Substring(4).Length);
    }

    [Fact]
    public void TotalCreados_AumentaConCadaRecurso()
    {
        int antes = Recurso.TotalCreados;
        _ = new Taladro("Bosch", 750);
        Assert.Equal(antes + 1, Recurso.TotalCreados);
    }
    
    [Fact]
    public void Alquilar_CambiaEstadoYDevuelveImporte()
    {
        Taladro t = new Taladro("Bosch", 750);
        decimal importe = t.Alquilar(4);
        Assert.Equal(24m, importe);
        Assert.False(t.Disponible);
        Assert.Equal(1, t.VecesAlquilado);
    }

    [Fact]
    public void Alquilar_YaAlquilado_LanzaExcepcionPropiaConCodigo()
    {
        Taladro t = new Taladro("Bosch", 750);
        t.Alquilar(1);
        RecursoNoDisponibleException ex = Assert.Throws<RecursoNoDisponibleException>(() => t.Alquilar(2));
        Assert.Equal(t.Codigo, ex.Codigo);
        Assert.Equal(1, t.VecesAlquilado);
    }

    [Fact]
    public void Alquilar_DiasNoValidos_NoCambiaElEstado()
    {
        Andamio a = new Andamio("Fachada", 5);
        Assert.Throws<ArgumentOutOfRangeException>(() => a.Alquilar(0));
        Assert.True(a.Disponible);
        Assert.Equal(0, a.VecesAlquilado);
    }

    [Fact]
    public void Devolver_DejaElRecursoDisponible()
    {
        Taladro t = new Taladro("Bosch", 750);
        t.Alquilar(1);
        t.Devolver();
        Assert.True(t.Disponible);
    }

    [Fact]
    public void ToString_UsaLaBaseYAñadeElDatoPropio()
    {
        Taladro t = new Taladro("Bosch", 750);
        Andamio a = new Andamio("Fachada", 10);
        Assert.Contains(t.Codigo, t.ToString());
        Assert.Contains("750 W", t.ToString());
        Assert.Contains("10 m", a.ToString());
    }
    
    [Fact]
    public void Catalogo_TryBuscar_NoDistingueMayusculas()
    {
        Catalogo c = new Catalogo();
        Taladro t = new Taladro("Bosch", 750);
        c.Añadir(t);
        Assert.True(c.TryBuscar(t.Codigo.ToLowerInvariant(), out Recurso? encontrado));
        Assert.Same(t, encontrado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("XXX-999")]
    public void Catalogo_TryBuscar_CodigoInexistente_DevuelveFalse(string? codigo)
    {
        Catalogo c = new Catalogo();
        c.Añadir(new Taladro("Bosch", 750));
        Assert.False(c.TryBuscar(codigo, out Recurso? encontrado));
        Assert.Null(encontrado);
    }

    [Fact]
    public void Catalogo_Alquilar_SumaRecaudado()
    {
        Catalogo c = new Catalogo();
        Taladro t = new Taladro("Bosch", 750);
        Andamio a = new Andamio("Fachada", 10);
        c.Añadir(t);
        c.Añadir(a);
        c.Alquilar(t, 2);       // 12
        c.Alquilar(a, 1);       // 20
        Assert.Equal(32m, c.Recaudado);
    }

    [Fact]
    public void Catalogo_AlquilerFallido_NoSumaNiCambiaNada()
    {
        Catalogo c = new Catalogo();
        Taladro t = new Taladro("Bosch", 750);
        c.Añadir(t);
        c.Alquilar(t, 1);
        Assert.Throws<RecursoNoDisponibleException>(() => c.Alquilar(t, 3));
        Assert.Equal(6m, c.Recaudado);

        Andamio a = new Andamio("Fachada", 5);
        c.Añadir(a);
        Assert.Throws<ArgumentOutOfRangeException>(() => c.Alquilar(a, 0));
        Assert.True(a.Disponible);
        Assert.Equal(6m, c.Recaudado);
    }

    [Fact]
    public void Catalogo_Estado_DevuelveTuplaDisponiblesYAlquilados()
    {
        Catalogo c = new Catalogo();
        Taladro t = new Taladro("Bosch", 750);
        c.Añadir(t);
        c.Añadir(new Andamio("Fachada", 5));
        c.Alquilar(t, 1);
        (int disponibles, int alquilados) = c.Estado();
        Assert.Equal(1, disponibles);
        Assert.Equal(1, alquilados);
    }

    [Fact]
    public void Catalogo_Todos_DevuelveUnaCopia()
    {
        Catalogo c = new Catalogo();
        c.Añadir(new Taladro("Bosch", 750));
        List<Recurso> copia = c.Todos();
        copia.Clear();
        Assert.Single(c.Todos());
    }
    
    [Fact]
    public void Precio_ConIntMaxValue_NoDesbordaYEsPositivo()
    {
        Taladro t = new Taladro("Bosch", 750);
        Andamio a = new Andamio("Fachada", 20);
        Assert.Equal(6m * int.MaxValue, t.Precio(int.MaxValue));
        Assert.Equal(40m * int.MaxValue, a.Precio(int.MaxValue));
    }

    [Fact]
    public void Precio_ConIntMinValue_Lanza()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Taladro("Bosch", 750).Precio(int.MinValue));
    }

    [Fact]
    public void Constructor_ConIntMaxValue_Lanza()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Taladro("Bosch", int.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Andamio("Fachada", int.MaxValue));
    }
    
    [Fact]
    public void ToString_ReflejaElEstadoAlquilado()
    {
        Taladro t = new Taladro("Bosch", 750);
        Assert.Contains("disponible", t.ToString());
        t.Alquilar(1);
        Assert.Contains("alquilado", t.ToString());
    }

    [Fact]
    public void Catalogo_Vacio_EstadoYRecaudadoEnCero()
    {
        Catalogo c = new Catalogo();
        (int disponibles, int alquilados) = c.Estado();
        Assert.Equal(0, disponibles);
        Assert.Equal(0, alquilados);
        Assert.Equal(0m, c.Recaudado);
        Assert.Empty(c.Todos());
    }

    [Fact]
    public void Catalogo_Todos_ContieneLosMismosObjetos()
    {
        Catalogo c = new Catalogo();
        Taladro t = new Taladro("Bosch", 750);
        c.Añadir(t);
        Assert.Same(t, c.Todos()[0]);
    }

    [Fact]
    public void Catalogo_Añadir_Null_Lanza()
    {
        Assert.Throws<ArgumentNullException>(() => new Catalogo().Añadir(null!));
    }

    [Fact]
    public void Excepcion_LlevaElMensaje()
    {
        Taladro t = new Taladro("Bosch", 750);
        t.Alquilar(1);
        RecursoNoDisponibleException ex = Assert.Throws<RecursoNoDisponibleException>(() => t.Alquilar(1));
        Assert.Contains("ya está alquilado", ex.Message);
    }
}
