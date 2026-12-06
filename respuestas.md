# Respuestas · Bloque 2 · Variante F (Herramientas)

## 1. Jerarquía de clases

`Recurso` tiene lo común a cualquier herramienta: código, nombre, precio por día, estado (`Disponible`, `VecesAlquilado`) y los métodos `Precio`, `Alquilar`, `Devolver` y `ToString`.  
`Taladro` hereda de `Recurso`, añade `PotenciaW` (entre 300 y 1500) y adapta `ToString()` aprovechando `base.ToString()`. `Andamio` añade `Metros` (de 2 a 20) y adapta tanto `ToString()` como `Precio()` (2 € × metros × días).

`Catalogo` no hereda de `Recurso` porque no es una herramienta, sino donde se guardan: contiene una lista privada (`List<Recurso>`), formando una relación de composición / agregación.

## 2. Por qué se salta un código (ej. AND-002)

Al hacer `new Andamio(...)` o `new Taladro(...)`, C# ejecuta primero el constructor padre (`Recurso`, mediante `base(...)`), que suma 1 al contador `TotalCreados` y genera el código (por ejemplo, `AND-002`). Después comprueba si los metros o la potencia son válidos; si fallan, el objeto no se crea, pero ese número ya se ha gastado y el siguiente salta al `AND-003`. En `03-depuracion.png` se ve que, al detenerse dentro de new `Andamio()` antes de validar los metros, this ya tiene asignado el código `AND-002` porque base(...) se ejecutó antes.

Para evitarlo, habría que validar el dato antes de llamar a `base(...)` o generar el código al final, cuando todo sea correcto.

## 3. Polimorfismo

Se ejecuta `Andamio.Precio(5)` en lugar de `Recurso.Precio(5)`. Como el método está marcado como `virtual` en `Recurso` y sobrescrito (`override`) en `Andamio`, el programa elige la versión que corresponde al tipo real del objeto en ese momento. A esto se le llama **polimorfismo**.

## 4. Encapsulado

`Disponible` tiene `private set` para que nadie desde fuera pueda cambiarlo directamente: la única forma de modificarlo es llamando a `Alquilar()` o `Devolver()`, evitando así alquilar algo ya ocupado o sin registrar el alquiler.  
Por su parte, `Catalogo.Todos()` devuelve una copia de la lista para proteger `_recursos` y que nadie pueda añadir o borrar herramientas desde fuera (como comprueba la prueba `Catalogo_Todos_DevuelveUnaCopia`).

## 5. Estático e instancia

`TotalCreados` es `static` porque pertenece a la clase `Recurso` y no a un objeto suelto; así todos comparten el mismo contador y los códigos son consecutivos.  
Un método estático es `Validacion.Rango`, porque solo comprueba un número y no necesita datos de ningún objeto. Un método de instancia es `Recurso.Alquilar`, porque trabaja sobre una herramienta concreta y cambia su propio estado (`Disponible` y `VecesAlquilado`).

## 6. Excepción propia

`RecursoNoDisponibleException` sirve para distinguir un error concreto del negocio (intentar alquilar una herramienta ya ocupada) y además guarda su `Codigo` para que `Mostrador` (`Program.cs`) muestre un mensaje claro.  
Su `catch` va el primero porque, si hubiera antes uno más general, atraparía el error antes y nunca entraría en el específico.

## 7. internal

`Validacion` es `internal static`, por lo que solo se puede usar dentro de la librería `Alquileres`. Si intento llamarla desde el proyecto `Mostrador`, el compilador da el error `CS0122` porque está oculta fuera de su propio proyecto.

## 8. `out` y tupla

`TryBuscar(string? codigo, out Recurso? recurso)` devuelve un `bool` para indicar si la herramienta existe y usa `out` para entregar el objeto encontrado en la misma llamada, sin necesidad de lanzar excepciones si no aparece.  
`Estado()` devuelve la tupla `(int disponibles, int alquilados)` porque es la forma más sencilla de devolver dos contadores juntos sin tener que crear una clase solo para eso.

## 9. Fundamentos de la orientación a objetos

- **Clase y objeto**: `Taladro` es el molde (clase) y `new Taladro("Bosch", 750)` es una herramienta concreta creada a partir de él (objeto).
- **Estado, comportamiento e identidad**: El estado son sus datos (`Disponible`, `VecesAlquilado`, `PotenciaW`); el comportamiento, lo que hace (`Alquilar`, `Devolver`, `Precio`); y la identidad, su `Codigo` (`TAL-001`), que lo distingue de otro taladro igual.
- **Encapsulado**: Proteger los datos internos con `private set` en `Disponible`, la lista privada en `Catalogo` o `internal` en `Validacion`.
- **Herencia**: `Taladro` y `Andamio` aprovechan lo común de `Recurso` y añaden sus propios datos.
- **Polimorfismo**: Cada herramienta calcula `Precio` o muestra su texto (`ToString`) a su manera mediante `override`.
- **Abstracción**: `Mostrador` usa `Catalogo` y `Recurso` sin necesitar saber cómo calcula cada herramienta su precio por dentro.

## Evidencias

![Ejecución](evidencias/01-ejecucion.png)
![Pruebas](evidencias/02-pruebas.png)
![Depuración](evidencias/03-depuracion.png)
![Diagrama](evidencias/04-diagrama.png)
![Contenedor](evidencias/05-contenedor.png)