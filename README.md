# ActividadBloque2 · Servicio de alquiler de herramientas (variante F)

Módulo 0485 Programación · 1.º CFGS DAM · Bloque 2.

Librería de clases y programa de consola en C# (.NET 10) para gestionar el catálogo,
los alquileres y la recaudación de un servicio de alquiler de herramientas.

## Tipos de recurso

| Tipo | Prefijo | Dato propio | Precio |
|------|---------|-------------|--------|
| `Taladro` | TAL | Potencia en W (300 a 1500) | 6 €/día |
| `Andamio` | AND | Metros (2 a 20) | 2 € por metro y día |

Un alquiler es de 1 día como mínimo. No hay descuentos en esta variante.

## Estructura

- `Alquileres/` · biblioteca de clases: `Recurso`, `Taladro`, `Andamio`, `RecursoNoDisponibleException`, `Catalogo` y `Validacion` (internal).
- `Mostrador/` · programa de consola (no calcula precios, solo usa la librería).
- `Alquileres.Pruebas/` · pruebas xUnit.
- `evidencias/` · capturas y `diagrama.puml`.
- `respuestas.md` · respuestas a las preguntas.

## Cómo ejecutarlo

```bash
dotnet run --project Mostrador      # programa
dotnet test                         # pruebas
```

Con Docker (imagen pública):

```bash
docker run -it --rm josecollado8/alquiler-bloque2:1.0
```

## Menú

`1. Catálogo · 2. Alta · 3. Alquilar · 4. Devolver · 5. Resumen · 0. Salir`

## Requisitos y dónde están

| Requisito | Dónde |
|-----------|-------|
| R1 catálogo inicial | `Program.Precargar` |
| R2 menú | `Program.Main` |
| R3 códigos | constructor de `Recurso` |
| R4 catálogo | `Program.MostrarCatalogo` + `ToString()` |
| R5 alta | `Program.Alta` |
| R6 alquilar | `Program.Alquilar`, `Catalogo.Alquilar`, `Recurso.Alquilar` |
| R7 devolver | `Program.Devolver`, `Recurso.Devolver` |
| R8 resumen | `Program.Resumen` (usa `is` y `Estado()`) |
| R9 sin errores / sin entrada | `PedirTexto`, `PedirEntero`, `_sinEntrada` |
| T6 `internal` | `Validacion` |

## Cómo se ha trabajado

- Los requisitos R1–R9 y T1–T10 están localizados con comentarios `// Rn` / `// Tn` en el código.
- Los límites de datos (potencia, metros, días mínimos) son constantes de las clases y el programa las reutiliza en sus mensajes.
- Las pruebas incluyen valores extremos (`int.MaxValue`, `int.MinValue`).

## Nota sobre los códigos

El contador de códigos se incrementa en el constructor de `Recurso`, que se ejecuta antes que
la validación del dato propio de la hija. Si el alta falla (p. ej. 2000 W), el número queda
consumido y el siguiente recurso se salta un código. Se explica en la pregunta 2 de `respuestas.md`.
